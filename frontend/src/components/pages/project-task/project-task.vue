<template>
    <div class="modal" tabindex="-1" role="dialog">
        <div class="modal-dialog modal-xl" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title">Редактирование карточки задачи</h4>

                    <button type="button" class="btn-close" data-dismiss="modal" aria-label="Закрыть" @click="close()"></button>
                </div>
                <div class="modal-body">
                    <Loader :isLoading="loading" :hasFailed="loadingFailed">
                        <div class="task-form d-flex flex-row justify-content-between gap-3" v-if="details">
                            <section class="flex-grow-1">
                                <div class="mb-3">
                                    <label class="form-label">Заголовок</label>
                                    <input type="text" placeholder="Краткое название задачи" v-model="details.task.title" :disabled="loading || !canChange" />
                                </div>

                                <div class="mb-3">
                                    <label class="form-label">Описание</label>
                                    <textarea placeholder="Описание задачи" v-model="details.task.description" ref="tarea" :disabled="loading || !canChange"></textarea>
                                </div>

                                <div class="task-form-row d-flex flex-row justify-content-between align-items-start gap-2 mb-3">
                                    <div class="flex-grow-1">
                                        <label class="form-label">Назначить на</label>
                                        <select class="custom-select" v-model="details.task.studentId" :disabled="loading || !canChange">
                                            <option :value="null">Не выбрано</option>
                                            <option v-for="student in students" :key="student.id" :value="student.id">{{ student.fullname }}</option>
                                        </select>
                                    </div>

                                    <div>
                                        <label class="form-label">Срок выполнения</label>
                                        <div>
                                            <datepicker v-model="details.task.deadline" v-if="canChange" />
                                            <input type="text" disabled="disabled" :value="formatDate(details.task.deadline)" v-else />
                                        </div>
                                    </div>
                                </div>
                            </section>

                            <aside>
                                <div class="wrapper">
                                    <div class="form-label">Добавить на карточку</div>
                                    <div class="mb-3">
                                        <FileSerializer @read="addFile">
                                            <template #trigger="{ pick }">
                                                <button class="btn btn-secondary mb-2" @click="pick()"><font-awesome-icon icon="paperclip" />Вложение</button>
                                            </template>
                                        </FileSerializer>
                                        <button class="btn btn-secondary" @click="isNewCommentFormDisplayed=true"><font-awesome-icon icon="comments" />Комментарий</button>
                                    </div>

                                    <div class="form-label" v-if="canChange || canDelete">Действия</div>
                                    <div>
                                        <button class="btn btn-success mb-2" @click="move()" v-if="canChange"><font-awesome-icon icon="arrow-right" />Перемещение</button>
                                        <button class="btn btn-danger" @click="remove()" v-if="canDelete"><font-awesome-icon icon="trash" />Удаление</button>
                                    </div>
                                </div>
                            </aside>
                        </div>

                        <div class="mb-3" v-if="isNewCommentFormDisplayed">
                            <label class="form-label">Комментарий</label>
                            <textarea placeholder="Напишите комментарий" v-model="newComment"></textarea>
                            <div class="d-flex justify-content-end align-items-center mt-2">
                                <button class="btn btn-primary" style="margin-right: 6px; width: 126px;" @click="addComment()"><font-awesome-icon icon="plus" />Добавить</button>
                                <button class="btn btn-secondary" @click="isNewCommentFormDisplayed=false">Отмена</button>
                            </div>
                        </div>

                        <div v-if="details">
                            <label class="form-label">Журнал событий</label>
                            <Scrollable class="task-event-list" :vertical="true">
                                <TaskEvents :task="details.task" :attachments="details.attachments" :comments="details.comments" :stateChanges="details.stateChanges" />
                            </Scrollable>
                        </div>
                    </Loader>
                </div>
                <div class="modal-footer">
                    <button class="btn btn-secondary" @click="close()">Отмена</button>
                    <button class="btn btn-primary sv" :disabled="loading || !canChange" @click="save()"><font-awesome-icon icon="save" /> Сохранить</button>
                </div>
            </div>
        </div>
    </div>
</template>

<script>
import datasource from '../../../services/datasource';
import toaster from '../../../services/toaster';
import messages from '../../../services/messages';
import navigation from '../../../routing/navigation';
import dateutils, { DATE_FORMAT_SHORT } from '../../../services/dateutils';
import { MESSAGE_SAVED, MESSAGE_NOT_SAVED, MESSAGE_DELETED, MESSAGE_NOT_DELETED } from '../../../constants/messages';
import eventBus, { TASK_LIST_CHANGED_EVENT } from '../../../services/event-bus';

import FileSerializer from '../../shared/file-serializer.vue';
import Loader from '../../shared/loader.vue';
import Scrollable from '../../shared/scrollable.vue';

import TaskMoveModal from './project-task-modal-task-move.vue';
import TaskEvents from './project-task-events.vue';

const backdrop = document.createElement('div');
backdrop.classList.add('modal-backdrop');
backdrop.classList.add('fade');
backdrop.classList.add('show');

export default {
    props: {
        workspaceId: String,
        taskId: [Number, String],
    },
    data: function () {
        return {
            loading: true,
            loadingFailed: false,
            details: null,
            students: [],
            isNewCommentFormDisplayed: false,
            newComment: null,
            is_curator: false,
            saveErrors: {},
        };
    },
    computed: {
        instanceId: vm => vm.workspaceId,
        canChange: vm => !!(vm.details && vm.details.permissions && vm.details.permissions.canChange),
        canDelete: vm => !!(vm.details && vm.details.permissions && vm.details.permissions.canDelete),
    },
    methods: {
        close: function () {
            this.$router.push(navigation.getRouterLinkToTasksPage(this.workspaceId));
        },
        init: async function () {
            await this.loadDictionaries();
            await this.load();
        },
        formatDate: function (value) {
            return dateutils.formatIsoDateTime(value, DATE_FORMAT_SHORT);
        },
        loadDictionaries: async function () {
            const vm = this;
            try {
                vm.students = await datasource.getStudents(vm.instanceId);
            }
            catch {
                toaster.error('Не удалось получить список студентов');
            }
        },
        load: async function () {
            const vm = this;
            vm.loading = true;
            try {
                vm.details = await datasource.getTask(vm.taskId);
                vm.loadingFailed = false;
            }
            catch (e) {
                console.error(e);
                vm.loadingFailed = true;
            }
            finally {
                vm.loading = false;
            }
        },
        save: async function () {
            const vm = this;
            let success = false;
            try {
                await datasource.updateTask(vm.taskId, {
                    title: vm.details.task.title,
                    description: vm.details.task.description,
                    deadline: vm.details.task.deadline,
                    isKey: vm.details.task.isKey,
                    studentId: vm.details.task.studentId,
                });
                success = true;
            }
            catch (e) {
                let details = null;

                if (e.response.status === 400) {
                    details = messages.getMessage(e.response.data.message);
                }

                if (details) {
                    toaster.error(details, MESSAGE_NOT_SAVED);
                } else {
                    toaster.error(MESSAGE_NOT_SAVED);
                }
            }

            if (success) {
                toaster.success(MESSAGE_SAVED);
                eventBus.emit(TASK_LIST_CHANGED_EVENT);
                vm.close();
            }
        },
        move: function () {
            const vm = this;
            vm.$modals.open(TaskMoveModal, {
                instanceId: vm.instanceId,
                taskId: vm.taskId,
            });
        },
        remove: async function () {
            const vm = this;
            let success = false;
            try {
                await datasource.deleteTask(vm.taskId);
                success = true;
            }
            catch {
                toaster.error(MESSAGE_NOT_DELETED);
            }

            if (success) {
                toaster.success(MESSAGE_DELETED);
                eventBus.emit(TASK_LIST_CHANGED_EVENT);
                vm.close();
            }
        },
        addComment: async function () {
            const vm = this;
            let success = false;
            try {
                await datasource.createTaskComment(vm.taskId, {
                    message: vm.newComment,
                });
                success = true;
            }
            catch {
                toaster.error(MESSAGE_NOT_SAVED);
            }

            if (success) {
                eventBus.emit(TASK_LIST_CHANGED_EVENT);
                vm.newComment = null;
                vm.isNewCommentFormDisplayed = false;
                vm.load();
            }
        },
        addFile: async function (file) {
            const vm = this;
            let success = false;
            try {
                await datasource.createTaskAttachment(vm.taskId, {
                    file,
                });
                success = true;
            }
            catch {
                toaster.error(MESSAGE_NOT_SAVED);
            }

            if (success) {
                eventBus.emit(TASK_LIST_CHANGED_EVENT);
                vm.load();
            }
        },
    },
    mounted: function () {
        document.body.appendChild(backdrop);
        document.body.style.overflowY = 'hidden';

        this.$el.style.display = 'block';

        this.init();
    },
    unmounted: function () {
        document.body.removeChild(backdrop);
        document.body.style.overflowY = 'auto';

        this.$el.style.display = 'none';
    },
    watch: {
        projectId: function () {
            this.init();
        },
        taskId: function () {
            this.init();
        },
    },
    components: {
        FileSerializer,
        Loader,
        Scrollable,
        TaskEvents,
    },
}
</script>

<style lang="less" scoped>
    @import url("@/styles/rules.less");

    .task-event-list {
        max-height: 200px;
    }

    aside {
        width: 240px;

        .btn {
            width: 100%;
            display: block;
        }
    }

    @media @mobile-version {
        .modal {
            overflow-y: scroll !important;
        }

        .task-form {
            flex-direction: column !important;

            .task-form-row {
                flex-direction: column !important;
            }

            aside {
                width: 100% !important;
                margin-bottom: 10px;
            }
        }
    }
</style>