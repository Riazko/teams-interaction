<template>
    <Modal size="md">
        <template #header>Подтвердите удаление</template>

        <p>Удалить имперсонацию для пользователя?</p>

        <template #footer="{ close }">
            <button class="btn btn-secondary" @click="close()">Отмена</button>
            <button class="btn btn-danger" :disabled="saving" @click="deleteUserImpersonation(close)"><font-awesome-icon icon="trash" />Удалить</button>
        </template>
    </Modal>
</template>

<script>
import datasource from '../../../services/datasource';
import eventBus, { USER_IMPERSONATION_DELETED } from '../../../services/event-bus';
import toaster from '../../../services/toaster';
import { MESSAGE_DELETED, MESSAGE_NOT_DELETED } from '../../../constants/messages';
import Modal from '../../shared/modal.vue';

export default {
    props: {
        userId: Number,
    },
    data: function () {
        return {
            saving: false,
        };
    },
    methods: {
        deleteUserImpersonation: async function (close) {
            const vm = this;
            vm.saving = true;
            let success = false;

            try {
                await datasource.deleteUserImpersonation(vm.userId);
                success = true;
            }
            catch (e) {
                console.error(e);
                success = false;
                toaster.error(MESSAGE_NOT_DELETED);
            }
            finally {
                vm.saving = false;
            }
            
            if (success) {
                toaster.success(MESSAGE_DELETED);
                eventBus.emit(USER_IMPERSONATION_DELETED);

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