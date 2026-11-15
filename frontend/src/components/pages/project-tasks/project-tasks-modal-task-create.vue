<template>
    <Modal size="md">
        <template #header>Добавление карточки задачи</template>

        <Loader :isLoading="loading" :hasFailed="loadingFailed">
            <div class="mb-3">
                <label class="form-label">Заголовок</label>
                <input type="text" placeholder="Краткое название задачи" v-model="task.title" />
            </div>

            <div class="mb-3">
                <label class="form-label">Описание</label>
                <textarea placeholder="Описание задачи" v-model="task.description"></textarea>
            </div>

            <div class="d-flex flex-row justify-content-between align-items-center gap-3">
                <div>
                    <label class="form-label">Назначить на</label>
                    <select class="custom-select" v-model="task.studentId">
                        <option :value="null">Не выбрано</option>
                        <option v-for="student in students" :key="student.id" :value="student.id">{{ student.fullname }}</option>
                    </select>
                </div>

                <div>
                    <label class="form-label">Срок выполнения</label>
                    <datepicker :disabledDates="range" v-model="task.deadline" />
                </div>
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
import datasource from '../../../services/datasource';
import eventBus, { TASK_LIST_CHANGED_EVENT } from '../../../services/event-bus';
import toaster from '../../../services/toaster';
import Loader from '../../shared/loader.vue';
import Modal from '../../shared/modal.vue';

export default {
    props: {
        instanceId: String,
        statusId: Number,
        iterationId: Number,
        range: Object,
    },
    data: function() {
        return {
            loading: true,
            loadingFailed: false,
            saving: false,
            task: {
                state: this.statusId,
                studentId: null,
            },
            students: [],
        };
    },
    methods: {
        load: async function() {
            const vm = this;
            vm.loading = true;
            try {
                vm.students = await datasource.getStudents(vm.instanceId);
                vm.loadingFailed = false;
            }
            catch {
                vm.loadingFailed = true;
            }
            finally {
                vm.loading = false;
            }
        },
        save: async function(close) {
            const vm = this;
            vm.saving = true;

            let success = false;
            let errorMessage = null;
            try {
                await datasource.createTask(vm.iterationId, vm.task);
                success = true;
            }
            catch (e) {
                if (e.response.data.message) {
                    errorMessage = e.response.data.message;
                }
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
            } else {
                if (errorMessage) {
                    toaster.error(errorMessage, MESSAGE_NOT_SAVED);
                } else {
                    toaster.error(MESSAGE_NOT_SAVED);
                }
            }
        },
    },
    created: function() {
        this.load();
    },
    components: {
        Loader,
        Modal,
    },
};
</script>