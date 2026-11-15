<template>
    <Modal size="md">
        <template #header>Публикация итогов итерации</template>

        <h4>Вы отправите результаты итерации заказчику проекта. У вас есть возможность оставить сопроводительный комментарий.</h4>
        <div>
            <textarea placeholder="Комментарий" v-model="comment"></textarea>
        </div>

        <template #footer="{ close }">
            <button class="btn btn-secondary" @click="close()">Отмена</button>
            <button class="btn btn-primary" @click="publish(close)" :disabled="saving"><font-awesome-icon icon="file-export" />Отправить</button>
        </template>
    </Modal>
</template>

<script>
import datasource from '../../../services/datasource';
import eventBus, { ITERATION_RESULT_PUBLISHED } from '../../../services/event-bus';
import toaster from '../../../services/toaster';
import Modal from '../../shared/modal.vue';

export default {
    props: {
        iterationId: [Number, String],
    },
    data: function () {
        return {
            saving: false,
            comment: null,
        };
    },
    methods: {
        publish: async function (close) {
            const vm = this;
            vm.saving = true;
            let success = false;
            try {
                await datasource.publishIterationResultDocuments(vm.iterationId, {
                    comment: vm.comment,
                });
                success = true;
            }
            catch {
                toaster.error('Не удалось опубликовать результаты');
            }
            finally {
                vm.saving = false;
            }

            if (success) {
                toaster.success('Документы опубликованы');
                eventBus.emit(ITERATION_RESULT_PUBLISHED, {
                    iterationId: vm.iterationId,
                });

                if (close) {
                    close();
                }
            }
        },
    },
    components: {
        Modal,
    },
};
</script>