<template>
    <Modal size="md">
        <template #header>Редактирование итерации</template>

        <div class="mb-3">
            <label class="form-label">Название </label>
            <input type="text" placeholder="Краткое название итерации" v-model="entity.title" />
        </div>
        <div class="mb-3">
            <label class="form-label">Описание </label>
            <textarea placeholder="Краткое описание итерации" v-model="entity.description"></textarea>
        </div>
        <div class="d-flex flex-row justify-content-between align-items-center">
            <div>
                <label class="form-label">Начало </label>
                <datepicker v-model="entity.beginning" :enabled="iteration.canChangeDates" :isDisable="true" :iteration="iteration.dates" :iterations="iterations" :isBeginning="true" />
            </div>
            <div>
                <label class="form-label">Окончание </label>
                <datepicker v-model="entity.ending" :enabled="iteration.canChangeDates" :isDisable="true" :iteration="iteration.dates" :iterations="iterations" :isEnding="true"/>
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
import eventBus, { ITERATION_CHANGED } from '../../../services/event-bus';
import messages from '../../../services/messages';
import { MESSAGE_SAVED, MESSAGE_NOT_SAVED } from '../../../constants/messages';
import toaster from '../../../services/toaster';
import Modal from '../../shared/modal.vue';

export default {
    props: {
        iteration: Object,
        iterations: []
    },
    data: function () {
        return {
            entity: {
                id: this.iteration.id,
                title: this.iteration.title,
                description: this.iteration.description,
                beginning: this.iteration.dates.beginning,
                ending: this.iteration.dates.ending,
            },
            saving: false,
            error: '',
        };
    },
    methods: {
        save: async function (close) {
            const vm = this;

            if (vm.entity.title.length > 255) {
                toaster.error('Название итерации не должно превышать 255 символов');
                return;
            }

            vm.saving = true;

            let success = false;
            let errorMessage = null;
            try {
                await datasource.updateIteration(vm.iteration.id, vm.entity);
                success = true;
            }
            catch (e) {
                success = false;

                if (e.response.status === 400) {
                    errorMessage = messages.getMessage(e.response.data.message);
                }
                if(e.response.status === 422) {
                    errorMessage = e.response.data.message
                }
            }
            finally {
                vm.saving = false;
            }

            if (success) {
                toaster.success(MESSAGE_SAVED);
                eventBus.emit(ITERATION_CHANGED, JSON.parse(JSON.stringify(this.entity)));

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
    watch: {
        iterationId: function () {
            this.entity.id = this.iteration.id;
            this.entity.title = this.iteration.title;
            this.entity.description = this.iteration.description;
            this.entity.beginning = this.iteration.dates.beginning;
            this.entity.ending = this.iteration.dates.ending;
        },
    },
    components: {
        Modal,
    },
};
</script>
