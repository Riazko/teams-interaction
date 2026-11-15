<template>
    <Modal size="md">
        <template #header>Удаление итерации</template>

        <div>
            <p>Подтвердите удаление итерации «{{ iteration.title }}».</p>
        </div>

        <template #footer="{ close }">
            <button class="btn btn-secondary" @click="close()">Отмена</button>
            <button class="btn btn-danger" @click="remove(close)" :disabled="deleting"><font-awesome-icon icon="trash" />Удалить</button>
        </template>
    </Modal>
</template>

<script>
import datasource from '../../../services/datasource';
import eventBus, { ITERATION_DELETED } from '../../../services/event-bus';
import { MESSAGE_DELETED, MESSAGE_NOT_DELETED } from '../../../constants/messages';
import toaster from '../../../services/toaster';
import Modal from '../../shared/modal.vue';

export default {
    props: {
        iteration: Object,
    },
    data: function () {
        return {
            deleting: false,
        };
    },
    methods: {
        remove: async function (close) {
            const vm = this;
            vm.deleting = true;

            let success = false;

            try {
                await datasource.deleteIteration(vm.iteration.id);
                success = true;
            }
            catch {
                success = false;
            }
            finally {
                vm.deleting = false;
            }

            if (success) {
                toaster.success(MESSAGE_DELETED);
                eventBus.emit(ITERATION_DELETED, {
                    id: vm.iteration.id,
                });

                if (close) {
                    close();
                }
            } else {
                toaster.error(MESSAGE_NOT_DELETED);
            }
        },
    },
    components: {
        Modal,
    },
}
</script>