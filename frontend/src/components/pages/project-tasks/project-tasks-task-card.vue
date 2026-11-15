<template>
    <router-link class="task-item-wrapper d-block mb-2" :to="routerLinkToTaskPage" :data-task-id="task.id">
        <Card>
            <p class="task-title">{{ task.title }}</p>

            <template #footer>
                <div class="d-flex flex-row justify-content-between align-items-center" style="width: 100%;">
                    <div class="d-flex flex-column justify-content-between align-items-start">
                        <div v-tooltip:top="'Срок выполнения'" v-if="task.deadline">
                            <small class="text-body-secondary"><font-awesome-icon icon="clock" class="me-1" /><span>{{ formatDate(task.deadline) }}</span></small>
                        </div>

                        <div class="d-flex flex-row justify-content-start align-items-center gap-2">
                            <div v-tooltip:top="'Вложения'" v-if="task.numberOfAttachments">
                                <small class="text-body-secondary"><font-awesome-icon icon="paperclip" class="me-1" /><span>{{ task.numberOfAttachments }}</span></small>
                            </div>

                            <div v-tooltip:top="'Комментарии'" v-if="task.numberOfComments">
                                <small class="text-body-secondary"><font-awesome-icon icon="comments" class="me-1" /><span>{{ task.numberOfComments }}</span></small>
                            </div>
                        </div>
                    </div>

                    <UserAvatar :user="task.executor" v-tooltip:top="task.executor.fullname" v-if="task.executor" />
                </div>
            </template>
        </Card>
    </router-link>
</template>

<script>
import dateutils, { DATE_FORMAT_SHORT } from '../../../services/dateutils';
import navigation from '../../../routing/navigation';

import Card from '../../shared/card.vue';
import UserAvatar from '../../shared/user-avatar.vue';

export default {
    props: {
        workspaceId: String,
        task: Object,
    },
    computed: {
        routerLinkToTaskPage: vm => navigation.getRouterLinkToTaskPage(vm.workspaceId, vm.task.id),
    },
    methods: {
        formatDate: function (value) {
            return dateutils.formatIsoDateTime(value, DATE_FORMAT_SHORT);
        },
    },
    components: {
        Card,
        UserAvatar,
    },
};
</script>

<style lang="less" scoped>
    .task-item-wrapper .card:hover {
        background-color: #fafafa;
    }
</style>