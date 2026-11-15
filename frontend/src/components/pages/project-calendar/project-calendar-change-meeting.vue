<template>
    <Loader :isLoading="loading" :hasFailed="loadingFailed">
        <PageTitle :title="meetingId === 'protection' ? 'Сведения о защите' : 'Сведения о встрече'" />

        <div class="row">
            <div class="col-xl-12">
                <Card>
                    <MeetingForm v-model="event" :errors="errors" :workspaceId="workspaceId" :action="'edit'" @change-participants="openParticipantsModal()" />
                </Card>
                <Card style="position: sticky; bottom: 0; z-index: 100;">
                    <div style=" display: flex; justify-content: space-between;">
                        <div style="color: #9e9fa1;" v-if="event.authorName">Автор: {{ event.authorName }}</div>
                        <div class="d-flex flex-row justify-content-end align-items-center gap-2">
                            <button class="btn btn-secondary" @click="goBack()">Отмена</button>
                            <button class="btn btn-primary" :disabled="saving" @click="save()" v-if="event.isEditable"><font-awesome-icon icon="save" />Сохранить</button>
                        </div>
                    </div>
                </Card>
            </div>
        </div>
    </Loader>
</template>

<script>
import { MESSAGE_SAVED, MESSAGE_NOT_SAVED } from '../../../constants/messages';
import navigation from '../../../routing/navigation';
import datasource from '../../../services/datasource';
import {processLoadedThematicGroups, getTeam} from '../../../services/formatTeam';
import eventBus, { MEETING_PARTICIPANTS_SELECTED } from '../../../services/event-bus';
import toaster from '../../../services/toaster';
import Card from '../../shared/card.vue';
import Loader from '../../shared/loader.vue';
import PageTitle from '../../shared/page-title.vue';
import MeetingForm from './meeting-form.vue';
import AddParticipantModal from './project-calendar-add-participant.vue';
import { useWorkspaceStore } from '../../../stores/workspace-store';
import { mapStores } from 'pinia';

export default {
    props: {
        workspaceId: String,
        meetingId: String,
    },
    data: function () {
        return {
            loading: true,
            loadingFailed: false,
            saving: false,
            event: {},
            errors: {},
            team: []
        };
    },
    computed: {
        ...mapStores(useWorkspaceStore),
        userRoles: vm => vm.workspaceStore.roles,
        eventId: vm => vm.meetingId,
        instanceId: vm => vm.workspaceId,
    },
    methods: {
        goBack: function () {
            this.$router.push(navigation.getRouterLinkToCalendarMeetingPage(this.workspaceId, this.meetingId));
        },
        load: async function () {
            const vm = this;
            vm.loading = true;
            try {
                if(vm.eventId === 'protection') {
                    vm.event = await datasource.getProtection(vm.workspaceId)
                    vm.event.type = 'protection'
                    const responseData = await datasource.getTeam(vm.instanceId);
                    const thematicGroup = processLoadedThematicGroups(responseData.thematicGroups)
                    vm.team = getTeam(thematicGroup)
                    vm.event.participants = vm.team
                    vm.event.format = vm.event.online ? 'online' : 'fullTime'
                } else {
                    vm.event = await datasource.getEvent(vm.eventId);
                    vm.event.type = 'regular'
                }
                vm.loadingFailed = false;
            }
            catch {
                vm.loadingFailed = true;
            }
            finally {
                vm.loading = false;
            }
        },
        save: async function () {
            const vm = this;
            vm.saving = true;
            let saved = false;
            try {
                if(vm.userRoles?.isMainCurator || vm.userRoles?.isMainProgramHead || vm.$root.user.roles.isAdmin) {
                    if(vm.event.type === 'regular') {
                        const requestData = {
                            ...JSON.parse(JSON.stringify(vm.event)),
                            participantIds: vm.event.participants.map(user => user.id),
                        };
                        delete(requestData.participants);

                        await datasource.updateEvent(vm.eventId, requestData);
                    } else {
                        const requestData = {
                            date: vm.event.date,
                            beginTime: vm.event.beginTime,
                            endTime: vm.event.endTime,
                            location: vm.event.location,
                            description: vm.event.description,
                            online: vm.event.format === 'online' ? true : vm.event.format === 'fullTime' ? false : null
                        }
                        await datasource.createProtection(vm.instanceId, requestData);
                    }
                } else {
                     const requestData = {
                        ...JSON.parse(JSON.stringify(vm.event)),
                        participantIds: vm.event.participants.map(user => user.id),
                    };
                    delete(requestData.participants);

                    await datasource.updateEvent(vm.eventId, requestData);
                }
                
                saved = true;
            }
            catch (error) {
                toaster.error(error?.response?.data?.message || 'Не удалось выполнить сохранение');

                // if ((e.response.status === 400) && e.response.data && e.response.data.errors) {
                //     vm.errors = e.response.data.errors;
                // }
            }
            finally {
                vm.saving = false;
            }

            if (saved) {
                toaster.success(MESSAGE_SAVED);
                vm.goBack();
            }
        },
        openParticipantsModal: function () {
            const vm = this;
            vm.$modals.open(AddParticipantModal, {
                instanceId: vm.instanceId,
                selectedUserIds: vm.event.participants.map(x => x.id),
            });
        },
    },
    created: function () {
        const vm = this;
        eventBus.on(MEETING_PARTICIPANTS_SELECTED, function (participants) {
            vm.event.participants = participants;
        });
        vm.load();
    },
    unmounted: function () {
        eventBus.off(MEETING_PARTICIPANTS_SELECTED);
    },
    components: {
        Card,
        Loader,
        MeetingForm,
        PageTitle,
    },
}
</script>

<style lang="less" scoped>
    .author {
        color: #9e9fa1;
    }
</style>