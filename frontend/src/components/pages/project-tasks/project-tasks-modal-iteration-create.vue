<template>
    <Modal size="md">
        <template #header>Добавление новой итерации</template>

        <div class="mb-3">
            <label class="form-label">Название </label>
            <input type="text" placeholder="Краткое название итерации" v-model="iteration.title" />
        </div>
        <div class="mb-3">
            <label class="form-label">Описание </label>
            <textarea placeholder="Краткое описание итерации" v-model="iteration.description"></textarea>
        </div>
        <div class="d-flex flex-row justify-content-between align-items-center">
            <div>
                <label class="form-label">Начало </label>
                <datepicker v-model="iteration.beginning" :isDisable="true" :iteration="iteration" :iterations="iterations" :isBeginning="true"/>
            </div>
            <div>
                <label class="form-label">Окончание </label>
                <datepicker v-model="iteration.ending" :isDisable="true" :iteration="iteration" :iterations="iterations" :isEnding="true"/>
            </div>
        </div>

        <template #footer="{ close }">
            <button class="btn btn-secondary" @click="close()">Отмена</button>
            <button class="btn btn-primary" @click="save(close)" :disabled="saving"><font-awesome-icon icon="save" />Сохранить</button>
        </template>
    </Modal>
</template>

<script>
import datasource from '../../../services/datasource';
import eventBus, { ITERATION_CREATED } from '../../../services/event-bus';
import { MESSAGE_SAVED, MESSAGE_NOT_SAVED } from '../../../constants/messages';
import toaster from '../../../services/toaster';
import Modal from '../../shared/modal.vue';
import messages from '../../../services/messages';

export default {
    props: {
        instanceId: String,
        iterations: {
            type: Array,
            default: []
        }
    },
    data: function () {
        return {
            iteration: {},
            saving: false,
        };
    },
    methods: {
        save: async function (close) {
            const vm = this;
            vm.saving = true;

            let success = false;
            let createdIterationId = null;
            let errorMessage = null;
            try {
                const responseData = await datasource.createIteration(vm.instanceId, vm.iteration);
                if (responseData.id) {
                    createdIterationId = responseData.id;
                }
                success = true;
            }
            catch (e) {
                success = false;

                if (e.response.data?.errors) {
                    errorMessage = 'Заполните обязательные поля'
                }

                if (e.response.data.message) {
                    errorMessage = e.response.data.message;
                }
            }
            finally {
                vm.saving = false;
            }

            if (success) {
                toaster.success(MESSAGE_SAVED);
                eventBus.emit(ITERATION_CREATED, {
                    id: createdIterationId,
                });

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
        disabledDates(date) {
            if(this.iteration?.beginning && this.iteration?.beginning >= date) return true 
            if(this.iteration?.ending && this.iteration?.ending <= date) return true 
        }
    },
    created: function () {
        if (!this.instanceId) {
            toaster.error('Ошибка');
        }
    },
    components: {
        Modal,
    },
};
</script>