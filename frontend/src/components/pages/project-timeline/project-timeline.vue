<template>
    <div>
        <PageTitle title="Лента событий" />

        <div class="timeline">
            <Loader :isLoading="loading" :hasFailed="loadingFailed">
                <font-awesome-icon class="clock-img" icon="clock" />
                <div>
                    <div class="row date-wrapper" v-for="(eventsOnTheDate, i) in timeline" :key="eventsOnTheDate.date" :data-date="formatDate(eventsOnTheDate.date)">
                        <div class="col-xl-12" v-for="(event, j) in eventsOnTheDate.events" :key="j" :class="{ 'last-event': i === timeline.length - 1 }">
                            <DiscussionCreatedInfo :event="event" :workspaceId="workspaceId" v-if="event.eventType.code === DISCUSSION_CREATED" />
                            <DocumentCreatedInfo :event="event" v-if="event.eventType.code === DOCUMENT_CREATED" />
                            <ParticipantCreatedInfo :event="event" v-if="event.eventType.code === PARTICIPANT_CREATED" />
                            <TaskCreatedInfo :event="event" :workspaceId="workspaceId" v-if="event.eventType.code === TASK_CREATED" />
                        </div>
                    </div>
                    <p class="text-body-secondary" v-if="timeline.length === 0">Пока что событий не было...</p>
                </div>
            </Loader>
        </div>
    </div>
</template>

<script>
import datasource from '@/services/datasource';
import dateutils, { DATE_FORMAT_SHORT } from '../../../services/dateutils';
import Loader from '../../shared/loader.vue';
import PageTitle from '../../shared/page-title.vue';

import DiscussionCreatedInfo from './project-timeline-discussion.vue';
import DocumentCreatedInfo from './project-timeline-document.vue';
import ParticipantCreatedInfo from './project-timeline-participant.vue';
import TaskCreatedInfo from './project-timeline-task.vue';

const DISCUSSION_CREATED = 'DISCUSSION_CREATED';
const DOCUMENT_CREATED = 'DOCUMENT_CREATED';
const TASK_CREATED = 'TASK_CREATED';
const PARTICIPANT_CREATED = 'PARTICIPANT_CREATED';

export default {
    props: {
        workspaceId: String,
    },
    data: function () {
        return {
            loading: true,
            loadingFailed: false,
            timeline: [],
            DISCUSSION_CREATED,
            DOCUMENT_CREATED,
            TASK_CREATED,
            PARTICIPANT_CREATED,
        };
    },
    methods: {
        load: async function () {
            const vm = this;
            vm.loading = true;
            try {
                vm.timeline = await datasource.getTimeline(vm.workspaceId);
                vm.loadingFailed = false;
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
    },
    created: function () {
        this.load();
    },
    watch: {
        projectId: function () {
            this.load();
        },
    },
    components: {
        Loader,
        PageTitle,
        DiscussionCreatedInfo,
        DocumentCreatedInfo,
        ParticipantCreatedInfo,
        TaskCreatedInfo,
    },
}
</script>

<style lang="less" scoped>
    @import url("@/styles/rules");

    .timeline {
        border-left: 4px solid #ddd;
        padding-left: 30px;
        margin-left: 30px;
        position: relative;

        @media @mobile-version {
            margin-left: 10px !important;
            padding-left: 20px !important;
        }

        .last-event {
            margin-bottom: 20px;
        }

        .clock-img {
            position: absolute;
            width: 30px;
            height: 30px;
            left: -17px;
            bottom: 0;
            border-radius: 50%;
            padding: 8px;
            color: #fff;
            background: #ddd;
        }
    }

    .date-wrapper::before {
        content: attr(data-date);
        background-color: #02bc77;
        color: #fff;
        display: inline-block;
        padding: 0.25em 0.417em;
        font-size: 0.858em;
        font-weight: 500;
        line-height: 1;
        text-align: center;
        white-space: nowrap;
        vertical-align: baseline;
        border-radius: 0.125rem;
        margin-left: -49px;
        margin-bottom: 20px;

        @media @mobile-version {
            margin-left: -20px !important;
        }
    }
</style>