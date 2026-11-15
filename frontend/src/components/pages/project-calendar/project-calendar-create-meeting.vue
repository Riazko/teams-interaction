<template>
    <div>
        <PageTitle title="Создать встречу" />

        <div class="row">
            <div class="col-xl-12">
                <Card>
                    <MeetingForm
                        v-model="event"
                        :errors="errors"
                        :workspaceId="workspaceId"
                        :permissions="permissions"
                        :team="team"
                        @change-participants="openParticipantsModal()"
                    />
                </Card>

                <Card style="position: sticky; bottom: 0; z-index: 100;">
                    <div style="display: flex; justify-content: space-between;">
                        <div style="color: #9e9fa1;">Автор: {{ $root.user.person.fullname }}</div>
                        <div class="d-flex flex-row justify-content-end align-items-center gap-2">
                            <button class="btn btn-secondary" @click="goBack()">Отмена</button>
                            <button
                                class="btn btn-primary"
                                :disabled="saving || (!event.type && (userRoles?.isMainCurator || $root.user.roles.isAdmin))"
                                @click="handleSaveButton()"
                            >
                                <font-awesome-icon icon="save" />Сохранить
                            </button>
                        </div>
                    </div>
                </Card>
            </div>
        </div>
    </div>
</template>

<script>
import dateutils, {DATE_FORMAT_ISO} from '../../../services/dateutils';
import eventBus, {MEETING_PARTICIPANTS_SELECTED} from '../../../services/event-bus';
import navigation from '../../../routing/navigation';
import datasource from '../../../services/datasource';
import {processLoadedThematicGroups, getTeam} from '../../../services/formatTeam';
import toaster from '../../../services/toaster';
import Card from '../../shared/card.vue';
import PageTitle from '../../shared/page-title.vue';
import MeetingForm from './meeting-form.vue';
import AddParticipantModal from './project-calendar-add-participant.vue';
import ConfirmProtectionModal from './Confirm-protection-modal.vue';
import {useWorkspaceStore} from '../../../stores/workspace-store';
import {mapStores} from 'pinia';

const tomorrow = new Date();
tomorrow.setDate(tomorrow.getDate() + 1);

export default {
    props: {
        workspaceId: String,
        meetingId: String,
    },
    data: function () {
        return {
            event: {
                date: dateutils.format(tomorrow, DATE_FORMAT_ISO),
                beginTime: '08:00:00',
                endTime: null,
                participants: [],
                format: null,
                type: null,
                location: null,
            },
            team: [],
            allParcipants: {},
            errors: {},
            saving: false,
            permissions: null,
        };
    },
    computed: {
        ...mapStores(useWorkspaceStore),
        userRoles: (vm) => vm.workspaceStore.roles,
        eventId: (vm) => vm.meetingId,
        instanceId: (vm) => vm.workspaceId,
    },
    methods: {
        handleSaveButton: function () {
            if (this.event.type === 'protection') {
                if (
                    !this.event?.date ||
                    !this.event?.format ||
                    !this.event?.beginTime ||
                    !this.event?.endTime ||
                    !this.event?.location
                ) {
                    toaster.error('Заполните все обязательные поля!');
                } else {
                    this.$modals.open(ConfirmProtectionModal, {
                        save: () => this.save(),
                        allParcipants: this.allParcipants,
                    });
                }
            } else {
                this.save();
            }
        },
        goBack: function () {
            this.$router.push(navigation.getRouterLinkToCalendarPage(this.workspaceId));
        },
        save: async function () {
            const vm = this;
            vm.saving = true;
            let saved = false;
            try {
                if (vm.permissions?.canCreateMeeting && vm.permissions?.canCreateProjectProtection) {
                    if (vm.event.type === 'regular') {
                        const requestData = {
                            date: vm.event.date,
                            beginTime: vm.event.beginTime,
                            endTime: vm.event.endTime,
                            location: vm.event.location,
                            description: vm.event.description,
                            title: vm.event.title,
                            participantIds: vm.event.participants.map((user) => user.id),
                        };

                        await datasource.createEvent(vm.instanceId, requestData);
                    } else if (vm.event.type === 'protection') {
                        const requestData = {
                            date: vm.event.date,
                            beginTime: vm.event.beginTime,
                            endTime: vm.event.endTime,
                            location: vm.event.location,
                            description: vm.event.description,
                            online: vm.event.format === 'online' ? true : vm.event.format === 'fullTime' ? false : null,
                        };
                        await datasource.createProtection(vm.instanceId, requestData);
                    }
                } else if (vm.permissions?.canCreateMeeting) {
                    const requestData = {
                        date: vm.event.date,
                        beginTime: vm.event.beginTime,
                        endTime: vm.event.endTime,
                        location: vm.event.location,
                        description: vm.event.description,
                        title: vm.event.title,
                        participantIds: vm.event.participants.map((user) => user.id),
                    };

                    await datasource.createEvent(vm.instanceId, requestData);
                } else if (vm.permissions?.canCreateProjectProtection) {
                    const requestData = {
                        date: vm.event.date,
                        beginTime: vm.event.beginTime,
                        endTime: vm.event.endTime,
                        location: vm.event.location,
                        description: vm.event.description,
                        online: vm.event.format === 'online' ? true : vm.event.format === 'fullTime' ? false : null,
                    };
                    await datasource.createProtection(vm.instanceId, requestData);
                }

                vm.errors = {};
                saved = true;
            } catch (error) {
                toaster.error(error?.response?.data?.message || 'Не удалось выполнить сохранение');

                // if ((e.response.status === 400) && e.response.data && e.response.data.errors) {
                //     vm.errors = e.response.data.errors;
                // }
            } finally {
                vm.saving = false;
            }

            if (saved) {
                toaster.success('Сохранение выполнено');
                vm.goBack();
            }
        },
        openParticipantsModal: function () {
            const vm = this;
            vm.$modals.open(AddParticipantModal, {
                instanceId: vm.instanceId,
                selectedUserIds: vm.event.participants.map((x) => x.id),
            });
        },
    },
    created: async function () {
        const vm = this;
        eventBus.on(MEETING_PARTICIPANTS_SELECTED, function (participants) {
            vm.event.participants = participants;
        });
        const responseData = await datasource.getTeam(vm.instanceId);
        vm.allParcipants = responseData;
        const thematicGroup = processLoadedThematicGroups(responseData.thematicGroups);
        vm.team = getTeam(thematicGroup);

        const dataForCreating = await datasource.getMeetingDataForCreation(vm.instanceId);
        vm.permissions = dataForCreating?.permissions;

        if (vm.permissions.canCreateProjectProtection && !vm.permissions?.canCreateMeeting) vm.event.participants = vm.team;
    },
    unmounted: function () {
        eventBus.off(MEETING_PARTICIPANTS_SELECTED);
    },
    components: {
        Card,
        PageTitle,
        MeetingForm,
        ConfirmProtectionModal,
    },
};
</script>
