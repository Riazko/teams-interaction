<template>
    <Modal size="md">
        <template #header>Публикация итогов проекта</template>

        <h4>Вы отправите итоги проекта заказчику проекта. У вас есть возможность оставить сопроводительный комментарий.</h4>
        <div>
            <textarea placeholder="Комментарий" v-model="comment"></textarea>
        </div>

        <template #footer="{ close }">
            <button class="btn btn-secondary" @click="close()">Отмена</button>
            <button class="btn btn-primary" :disabled="saving" @click="publish(close)"><font-awesome-icon icon="share" />Отправить</button>
        </template>
    </Modal>
</template>

<script>
import datasource from '../../../services/datasource';
import eventBus, { PROJECT_RESULT_PUBLISHED } from '../../../services/event-bus';
import toaster from '../../../services/toaster';
import Modal from '../../shared/modal.vue';

export default {
    props: {
        instanceId: String,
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
                await datasource.publishResultDocuments(vm.instanceId, {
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
                eventBus.emit(PROJECT_RESULT_PUBLISHED);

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