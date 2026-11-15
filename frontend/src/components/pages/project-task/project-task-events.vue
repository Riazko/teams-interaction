<template>
    <div>
        <div class="mt-2" v-for="event in eventlog" :key="event.data.id">
            <div class="d-flex justify-content-start align-items-start gap-2">
                <UserAvatar :user="event.data.person" />
                <div>
                    <p>
                        <strong class="me-1">{{ event.data.person.fullname }}</strong>
                        <span v-if="event.type === 'comment'">добавил(а) комментарий</span>
                        <span v-if="event.type === 'status'">изменил(а) статус задачи</span>
                        <span v-if="event.type === 'attachment'">загрузил(а) файл</span>
                    </p>
                    <div><small class="text-body-secondary">{{ formatDate(event.data.createdAt) }} в {{ formatTime(event.data.createdAt) }}</small></div>
                    <div class="action" v-if="event.type === 'comment'">{{ event.data.message }}</div>
                    <div class="action" v-if="event.type === 'attachment'"><a href="javascript:void(0)" @click="download(event.data.id)">{{ event.data.filename }}</a></div>
                    <div class="action" v-if="event.type === 'status'">{{ getTaskStateTitle(event.data.fromState) }} <span class="status-change-sign"><font-awesome-icon icon="arrow-right" /></span> {{ getTaskStateTitle(event.data.toState) }}</div>
                </div>
            </div>
        </div>

        <div class="mt-2" v-if="task.creator">
            <div class="d-flex justify-content-start align-items-start gap-2">
                <UserAvatar :user="task.creator" />
                <div>
                    <p><strong>{{ task.creator.fullname }}</strong> создал(а) задачу</p>
                    <div><small class="text-body-secondary">{{ formatDate(task.createdAt) }} в {{ formatTime(task.createdAt) }}</small></div>
                </div>
            </div>
        </div>
    </div>
</template>

<script>
import _ from 'lodash';
import toaster from '../../../services/toaster';
import dateutils, { DATE_FORMAT_LONG, TIME_FORMAT_SHORT } from '../../../services/dateutils';
import { getTaskStateTitle } from '../../../constants/task-state';
import UserAvatar from '../../shared/user-avatar.vue';
import datasource from '@/services/datasource';

export default {
    props: {
        task: Object,
        attachments: Array,
        comments: Array,
        stateChanges: Array,
    },
    computed: {
        eventlog: function () {
            const vm = this;
            if (vm.task !== null) {
                const datetimes = _.union(
                    vm.attachments.map(x => x.createdAt),
                    vm.comments.map(x => x.createdAt),
                    vm.stateChanges.map(x => x.createdAt)
                ).sort().reverse();

                const events = [];

                datetimes.forEach(function (datetime) {
                    const attachment = _.find(vm.attachments, x => x.createdAt === datetime);
                    if (!_.isUndefined(attachment)) {
                        events.push({
                            type: 'attachment',
                            data: attachment,
                        });
                    }
                    const comment = _.find(vm.comments, x => x.createdAt === datetime);
                    if (!_.isUndefined(comment)) {
                        events.push({
                            type: 'comment',
                            data: comment,
                        });
                    }
                    const stateChange = _.find(vm.stateChanges, x => x.createdAt === datetime);
                    if (!_.isUndefined(stateChange)) {
                        events.push({
                            type: 'status',
                            data: stateChange,
                        });
                    }
                });

                return events;
            }
            return [];
        },
    },
    methods: {
        formatDate: function (value) {
            return dateutils.formatIsoDateTime(value, DATE_FORMAT_LONG);
        },
        formatTime: function (value) {
            return dateutils.formatIsoDateTime(value, TIME_FORMAT_SHORT);
        },
        getTaskStateTitle: function (taskStateId) {
            return getTaskStateTitle(taskStateId);
        },
        download: async function (docId) {
            try {
                await datasource.downloadTaskAttachment(docId);
            }
            catch {
                toaster.error('Не удалось скачать файл');
            }
        },
    },
    components: {
        UserAvatar,
    },
}
</script>

<style lang="less" scoped>
    .status-change-sign {
        margin-left: 9px;
        margin-right: 5px;
    }
</style>