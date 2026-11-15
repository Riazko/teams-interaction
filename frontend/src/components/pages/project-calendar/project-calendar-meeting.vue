<template>
        <Loader :isLoading="loading" :hasFailed="loadingFailed">
            <div v-if="meeting">
                <PageTitle :title="meeting.title" v-if="meeting && meeting.title" />

                <div class="row">
                    <div class="col-xl-12">
                        <Card>
                            <div class="property">
                                <div class="property-title">Тема:</div>
                                <div class="property-value">{{ meeting.title }}</div>
                            </div>

                            <div class="property" v-if="meeting.description">
                                <div class="property-title">Описание:</div>
                                <div class="property-value">{{ meeting.description }}</div>
                            </div>

                            <div class="property" v-if="meeting.location">
                                <div class="property-title">Место:</div>
                                <div class="property-value">{{ meeting.location }}</div>
                            </div>

                            <div class="property">
                                <div class="property-title">Начало / окончание:</div>
                                <div class="property-value">{{ formatDate(meeting.date) }} {{ formatTime(meeting.beginTime) }}-{{ formatTime(meeting.endTime) }}</div>
                            </div>

                            <div class="property">
                                <div class="property-title">Участники:</div>
                                <div class="property-value">
                                    <div class="d-flex flex-row justify-content-start align-items-center mb-2" v-for="participant in meeting.participants" :key="participant.id">
                                        <UserAvatar :user="participant" />
                                        <div class="ms-2"><template v-if="participant.role"><span class="participant-role">{{ participant.role }}</span><br /></template>{{ participant.fullname }}</div>
                                    </div>
                                </div>
                            </div>

                            <template #footer>
                                <div class="d-flex flex-row justify-content-between align-items-center">
                                    <span class="author" v-if="meeting.authorName">Автор: {{ meeting.authorName }}</span>

                                    <div class="d-flex flex-row justify-content-end align-items-center gap-2">
                                        <button class="btn btn-secondary" @click="goBack()">Назад</button>
                                        <button class="btn btn-primary" @click="changeMeeting()" v-if="meeting.isEditable">Редактировать</button>
                                        <button class="btn btn-danger" @click="removeMeeting()" v-if="meeting.isEditable">Удалить</button>
                                    </div>
                                </div>
                            </template>
                        </Card>
                    </div>
                </div>
            </div>

            <div v-else-if="protection">
                <PageTitle :title="'Защита проекта'" />

                <div class="row">
                    <div class="col-xl-12">
                        <Card>
                            <div class="property" v-if="protection.description">
                                <div class="property-title">Описание:</div>
                                <div class="property-value">{{ protection.description }}</div>
                            </div>

                            <div class="property">
                                <div class="property-title">Формат:</div>
                                <div class="property-value">{{ protection.online ? 'Онлайн' : 'Очно'}}</div>
                            </div>

                            <div class="property" v-if="protection.location">
                                <div class="property-title">Место:</div>
                                <div class="property-value">{{ protection.location }}</div>
                            </div>

                            <div class="property">
                                <div class="property-title">Начало / окончание:</div>
                                <div class="property-value">{{ formatDate(protection.date) }} {{ formatTime(protection.beginTime) }}-{{ formatTime(protection.endTime) }}</div>
                            </div>

                            <div class="property">
                                <div class="property-title">Участники:</div>
                                <div class="property-value">
                                    <div class="d-flex flex-row justify-content-start align-items-center mb-2" v-for="participant in protection.participants" :key="participant.id">
                                        <UserAvatar :user="participant" />
                                        <div class="ms-2"><template v-if="participant.role"><span class="participant-role">{{ participant.role }}</span><br /></template>{{ participant.fullname }}</div>
                                    </div>
                                </div>
                            </div>

                            <template #footer>
                                <div class="d-flex flex-row justify-content-between align-items-center">
                                    <span class="author" v-if="protection.authorName">Автор: {{ protection.authorName }}</span>

                                    <div class="d-flex flex-row justify-content-end align-items-center gap-2">
                                        <button class="btn btn-secondary" @click="goBack()">Назад</button>
                                        <button class="btn btn-primary" @click="changeMeeting()" v-if="protection.isEditable">Редактировать</button>
                                    </div>
                                </div>
                            </template>
                        </Card>
                    </div>
                </div>
            </div>
        </Loader>
</template>

<script>
import dateutils, { DATE_FORMAT_SHORT } from '../../../services/dateutils';
import eventBus, { MEETING_DELETED } from '../../../services/event-bus';
import datasource from '../../../services/datasource';
import {processLoadedThematicGroups, getTeam} from '../../../services/formatTeam';
import navigation from '../../../routing/navigation';
import Card from '../../shared/card.vue';
import Loader from '../../shared/loader.vue';
import PageTitle from '../../shared/page-title.vue';
import UserAvatar from '../../shared/user-avatar.vue';
import DeleteEventModal from './project-calendar-delete-meeting.vue';
import FeedbackForm from './feedback-form.vue';

export default {
    props: {
        workspaceId: String,
        meetingId: String,
    },
    data: function () {
        return {
            loading: true,
            loadingFailed: false,
            meeting: null,
            protection: null
        };
    },
    methods: {
        load: async function () {
            const vm = this;
            vm.loading = true;
            try {
                if(vm.meetingId === 'protection') {
                    vm.protection = await datasource.getProtection(vm.workspaceId)
                    const responseData = await datasource.getTeam(vm.workspaceId);
                    const thematicGroup = processLoadedThematicGroups(responseData.thematicGroups)
                    vm.protection.participants = getTeam(thematicGroup)
                    vm.loadingFailed
                } else {
                    vm.meeting = await datasource.getEvent(vm.meetingId);
                    vm.loadingFailed = false;
                }
            }
            catch {
                vm.loadingFailed = true;
            }
            finally {
                vm.loading = false;
            }
        },
        formatDate: function (value) {
            return dateutils.formatIsoDateTime(value, DATE_FORMAT_SHORT);
        },
        formatTime: function (value) {
            return (value && (5 <= value.length)) ? value.substring(0, 5) : null;
        },
        goBack: function () {
            this.$router.push(navigation.getRouterLinkToCalendarPage(this.workspaceId));
        },
        changeMeeting: function () {
            this.$router.push(navigation.getRouterLinkToChangeMeetingPage(this.workspaceId, this.meetingId));
        },
        removeMeeting: function () {
            const vm = this;
            vm.$modals.open(DeleteEventModal, {
                meetingId: vm.meetingId,
            });
        },
        onMeetingDeleted: function () {
            const vm = this;
            // без задержки не работало ¯\_(ツ)_/¯
            setTimeout(function () {
                vm.goBack();
            }, 1000);
        },
    },
    created: async function () {
        eventBus.on(MEETING_DELETED, this.onMeetingDeleted);
        await this.load();
    },
    unmounted: function () {
        eventBus.off(MEETING_DELETED, this.onMeetingDeleted);
    },
    watch: {
        workspaceId: function () {
            this.load();
        },
        meetingId: function () {
            this.load();
        },
    },
    components: {
        Card,
        Loader,
        PageTitle,
        UserAvatar,
        FeedbackForm
    },
}
</script>

<style lang="less" scoped>
    .property {
        display: grid;
        grid-template-columns: 130px auto;
        padding: 0 12px 24px 0;

        &-title {
            font-size: 14px;
            line-height: 20px;
            color: #adaeb0;
            grid-column: 1;
            padding: 0 24px 0 0;
        }

        &-value {
            font-size: 14px;
            line-height: 20px;
            color: #45474b;
            grid-column: 2;
            padding: 0 24px 0 0;
        }
    }

    .participant-role {
        color: #adaeb0;
    }

    .author {
        color: #9e9fa1;
    }
</style>