<template>
    <Loader :isLoading="loading" :hasFailed="loadingFailed">
        <div>
            <!-- TODO: Без обертывания в div верстка почему то разъезжается. Нужно пофиксить, если время будет. -->
            <div class="row">
                <div class="col-xl-3 col-sm-6 first-col">
                    <div class="task-wrapper">
                        <h4 class="fw-bold mb-2">{{ getTaskStateTitle(TASK_STATE_ID_PLANNED) }}</h4>
                        <Draggable class="draggable-items-wrapper" :forceFallback="true" handle=".task-drag-handle" group="tasks" v-model="tasks.planned" item-key="id" @change="move(TASK_STATE_ID_PLANNED, $event)">
                            <template #item="{element}">
                                <TaskCard :task="element" :workspaceId="workspaceId" />
                            </template>
                        </Draggable>
                        <button class="btn btn-outline-primary btn-xs mt-2" @click="createTask(TASK_STATE_ID_PLANNED)" v-if="canAddTask"><font-awesome-icon icon="plus" /> Добавить карточку</button>
                    </div>
                </div>

                <div class="col-xl-3 col-sm-6">
                    <div class="task-wrapper">
                        <h4 class="fw-bold mb-2">{{ getTaskStateTitle(TASK_STATE_ID_IN_PROGRESS) }}</h4>
                        <Draggable class="draggable-items-wrapper" :forceFallback="true" handle=".task-drag-handle" group="tasks" v-model="tasks.inProgress" item-key="id" @change="move(TASK_STATE_ID_IN_PROGRESS, $event)">
                            <template #item="{element}">
                                <TaskCard :task="element" :workspaceId="workspaceId" />
                            </template>
                        </Draggable>
                        <button class="btn btn-outline-primary btn-xs mt-2" @click="createTask(TASK_STATE_ID_IN_PROGRESS)" v-if="canAddTask"><font-awesome-icon icon="plus" /> Добавить карточку</button>
                    </div>
                </div>

                <div class="col-xl-3 col-sm-6">
                    <div class="task-wrapper">
                        <h4 class="fw-bold mb-2">{{ getTaskStateTitle(TASK_STATE_ID_ON_CHECKING) }}</h4>
                        <Draggable class="draggable-items-wrapper" :forceFallback="true" handle=".task-drag-handle" group="tasks" item-key="id" v-model="tasks.onChecking" @change="move(TASK_STATE_ID_ON_CHECKING, $event)">
                            <template #item="{element}">
                                <TaskCard :task="element" :workspaceId="workspaceId" />
                            </template>
                        </Draggable>
                        <button class="btn btn-outline-primary btn-xs mt-2" @click="createTask(TASK_STATE_ID_ON_CHECKING)" v-if="canAddTask"><font-awesome-icon icon="plus" /> Добавить карточку</button>
                    </div>
                </div>

                <div class="col-xl-3 col-sm-6">
                    <div class="task-wrapper">
                        <h4 class="fw-bold mb-2">{{ getTaskStateTitle(TASK_STATE_ID_COMPLETED) }}</h4>
                        <Draggable class="draggable-items-wrapper" :forceFallback="true" handle=".task-drag-handle" group="tasks" item-key="id" v-model="tasks.completed" @change="move(TASK_STATE_ID_COMPLETED, $event)">
                            <template #item="{element}">
                                <TaskCard :task="element" :workspaceId="workspaceId" />
                            </template>
                        </Draggable>
                        <button class="btn btn-outline-primary btn-xs mt-2" @click="createTask(TASK_STATE_ID_COMPLETED)" v-if="canAddTask && !isUserAStudent"><font-awesome-icon icon="plus" /> Добавить карточку</button>
                    </div>
                </div>
            </div>
        </div>
    </Loader>
</template>

<script>
import { mapStores } from 'pinia';

import { useWorkspaceStore } from '../../../stores/workspace-store';
import { MESSAGE_SAVED, MESSAGE_NOT_SAVED } from '../../../constants/messages';
import { TASK_STATE_ID_PLANNED, TASK_STATE_ID_IN_PROGRESS, TASK_STATE_ID_ON_CHECKING, TASK_STATE_ID_COMPLETED, getTaskStateTitle } from '../../../constants/task-state';
import eventBus, { TASK_LIST_CHANGED_EVENT } from '../../../services/event-bus';
import datasource from '../../../services/datasource';
import toaster from '../../../services/toaster';

import Draggable from 'vuedraggable';
import Loader from '../../shared/loader.vue';
import TaskCard from './project-tasks-task-card.vue';
import CreateTaskModal from './project-tasks-modal-task-create.vue';

export default {
    props: {
        workspaceId: String,
        iteration: Object,
        canAddTask: Boolean,
    },
    data: function () {
        return {
            TASK_STATE_ID_PLANNED,
            TASK_STATE_ID_IN_PROGRESS,
            TASK_STATE_ID_ON_CHECKING,
            TASK_STATE_ID_COMPLETED,
            loading: true,
            loadingFailed: false,
            items: [],
            tasks: {},
        };
    },
    computed: {
        ...mapStores(useWorkspaceStore),
        instanceId: vm => vm.workspaceId,
        isUserAStudent: vm => vm.workspaceStore.roles.isStudent,
    },
    methods: {
        getTaskStateTitle: function (taskStateId) {
            return getTaskStateTitle(taskStateId);
        },
        load: async function () {
            const vm = this;
            vm.loading = true;
            try {
                vm.tasks = await datasource.getIterationTasks(vm.iteration.id);
                vm.loadingFailed = false;
            }
            catch {
                vm.loadingFailed = true;
            }
            finally {
                vm.loading = false;
            }
        },
        createTask: function (statusId) {
            const vm = this;
            vm.$modals.open(CreateTaskModal, {
                instanceId: vm.instanceId,
                statusId: statusId,
                iterationId: vm.iteration.id,
                range: {
                    from: new Date(vm.iteration.date_end),
                    to: new Date(vm.iteration.date_begin),
                },
            });
        },
        move: async function (status_id, e) {
            console.log(e);
            const vm = this;
            let success = false;

            if (e.added) {
                try {
                    await datasource.moveTask(e.added.element.id, {
                        taskState: status_id,
                        position: e.added.newIndex,
                        iterationId: vm.iteration.id,
                    });
                    success = true;
                }
                catch (error) {
                    console.error(error);
                    toaster.error(MESSAGE_NOT_SAVED);
                    vm.load();
                }
            } else if (e.moved) {
                try {
                    await datasource.moveTask(e.moved.element.id, {
                        taskState: status_id,
                        position: e.moved.newIndex,
                        iterationId: vm.iteration.id,
                    });
                    success = true;
                }
                catch (error) {
                    console.error(error);
                    toaster.error(MESSAGE_NOT_SAVED);
                    vm.load();
                }
            }

            if (success) {
                toaster.success(MESSAGE_SAVED);
            }
        },
    },
    mounted: function () {
        eventBus.on(TASK_LIST_CHANGED_EVENT, this.load);

        this.load();
    },
    unmounted: function () {
        eventBus.off(TASK_LIST_CHANGED_EVENT, this.load);
    },
    components: {
        Loader,
        Draggable,
        TaskCard,
    },
}
</script>

<style lang="less" scoped>
    // TODO: переделать на гриды
    .col-xl-3 {
        padding-right: 5px;
        padding-left: 5px;
    }

    .row {
        margin-right: -5px;
        margin-left: -5px;
    }

    .task-wrapper {
        background-color: rgb(24 28 33 / 4%);
        border-radius: 0.25rem;
        padding: 10px;
        min-height: 97px;
    }

    .first-col .task-wrapper {
        background-color: #d9534f21;
    }

    .draggable-items-wrapper {
        min-height: 20px;
    }
</style>

<style>
/* Этот класс программно добавляется к перетаскиваемым объектам */
.sortable-chosen {
    opacity: 0.4;
}
</style>