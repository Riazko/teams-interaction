<template>
    <Modal size="md">
        <template #header>Досрочное завершение периода оценивания</template>

        <p>Период оценивания завершится, студенты не проставившие оценки получат 0 за оценку ВТОС</p>

        <template #footer="{ close }">
            <button class="btn btn-secondary" @click="close()">Отмена</button>
            <button class="btn btn-danger" :disabled="saving" @click="send(close)"><font-awesome-icon icon="paper-plane" />Продолжить</button>
        </template>
    </Modal>
</template>

<script>
import datasource from '../../../services/datasource';
import eventBus, { PROJECT_STATE_CHANGED } from '../../../services/event-bus';
import toaster from '../../../services/toaster';
import Modal from '../../shared/modal.vue';

export default {
    props: {
        instanceId: String,
    },
    data: function () {
        return {
            saving: false,
        };
    },
    methods: {
        send: async function (close) {
            const vm = this;
            vm.saving = true;
            let success = false;
            try {
                await datasource.closeGrading(vm.instanceId);
                success = true;
            }
            catch (e) {
                if (e.response) {
                    toaster.error(e.response.data.message);
                } else {
                    toaster.error('Не удалось выполнить');
                }
            }
            finally {
                vm.saving = false;
            }

            if (success) {
                toaster.success('Выполнено');
                eventBus.emit(PROJECT_STATE_CHANGED);

                if (close) {
                    close();
                }
            }
        },
    },
    components: {
        Modal,
    },
}
</script>