<template>
    <Modal size="md">
        <template #header>Перемещение задачи</template>

        <Loader :isLoading="loading" :hasFailed="loadingFailed">
            <div class="mb-3">
                <label class="form-label">Итерация</label>
                <select class="custom-select" v-model="iterationId">
                    <option :value="null">Оставить в текущей итерации</option>
                    <optgroup label="Переместить в другую итерацию проекта:" v-if="0 < iterations.length">
                        <option v-for="iteration in iterations" :key="iteration.id" :value="iteration.id">{{ iteration.title }}</option>
                    </optgroup>
                </select>
            </div>

            <div>
                <label class="form-label">Состояние задачи</label>
                <select class="custom-select" v-model="statusId">
                    <option :value="TASK_STATE_ID_PLANNED">{{ getTaskStateTitle(TASK_STATE_ID_PLANNED) }}</option>
                    <option :value="TASK_STATE_ID_IN_PROGRESS">{{ getTaskStateTitle(TASK_STATE_ID_IN_PROGRESS) }}</option>
                    <option :value="TASK_STATE_ID_ON_CHECKING">{{ getTaskStateTitle(TASK_STATE_ID_ON_CHECKING) }}</option>
                    <option :value="TASK_STATE_ID_COMPLETED">{{ getTaskStateTitle(TASK_STATE_ID_COMPLETED) }}</option>
                </select>
            </div>
        </Loader>

        <template #footer="{ close }">
            <button class="btn btn-secondary" @click="close()">Отмена</button>
            <button class="btn btn-primary" @click="save(close)" :disabled="saving"><font-awesome-icon icon="save" />Сохранить</button>
        </template>
    </Modal>
</template>

<script>
import { MESSAGE_SAVED, MESSAGE_NOT_SAVED } from '../../../constants/messages';
import { TASK_STATE_ID_PLANNED, TASK_STATE_ID_IN_PROGRESS, TASK_STATE_ID_ON_CHECKING, TASK_STATE_ID_COMPLETED, getTaskStateTitle } from '../../../constants/task-state';
import eventBus, { TASK_LIST_CHANGED_EVENT } from '../../../services/event-bus';
import datasource from '../../../services/datasource';
import toaster from '../../../services/toaster';
import Loader from '../../shared/loader.vue';
import Modal from '../../shared/modal.vue';

export default {
    props: {
        instanceId: String,
        taskId: [Number, String],
    },
    data: function () {
        return {
            TASK_STATE_ID_PLANNED,
            TASK_STATE_ID_IN_PROGRESS,
            TASK_STATE_ID_ON_CHECKING,
            TASK_STATE_ID_COMPLETED,
            loading: true,
            loadingFailed: false,
            iterations: [],
            iterationId: null,
            statusId: null,
            saving: false,
        };
    },
    methods: {
        getTaskStateTitle: function (taskStateId) {
            return getTaskStateTitle(taskStateId);
        },
        save: async function (close) {
            const vm = this;
            vm.saving = true;
            let success = false;
            try {
                await datasource.moveTask(vm.taskId, {
                    iterationId: vm.iterationId,
                    taskState: vm.statusId,
                    position: 0,
                });
                success = true;
            }
            catch {
                toaster.error(MESSAGE_NOT_SAVED);
            }
            finally {
                vm.saving = false;
            }

            if (success) {
                toaster.success(MESSAGE_SAVED);
                eventBus.emit(TASK_LIST_CHANGED_EVENT);

                if (close) {
                    close();
                }
            }
        },
    },
    created: async function () {
        const vm = this;
        try {
            vm.iterations = await datasource.getIterations(vm.instanceId);
            vm.loadingFailed = false;
        }
        catch {
            vm.loadingFailed = true;
        }
        finally {
            vm.loading = false;
        }
    },
    components: {
        Loader,
        Modal,
    },
};
</script>