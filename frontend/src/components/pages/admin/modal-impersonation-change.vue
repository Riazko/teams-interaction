<template>
    <Modal size="md">
        <template #header>Изменить настройки имперсонации</template>

        <template #default="{ close }">
            <div class="mb-2">
                <label class="form-label">Поиск пользователя, от имени которого будет производиться вход</label>
                <UserPicker @select="setUserImpersonation($event, close)" />
            </div>
        </template>

        <template #footer="{ close }">
            <button class="btn btn-secondary" @click="close()">Отмена</button>
        </template>
    </Modal>
</template>

<script>
import datasource from '../../../services/datasource';
import eventBus, { USER_IMPERSONATION_CHANGED } from '../../../services/event-bus';
import toaster from '../../../services/toaster';
import Modal from '../../shared/modal.vue';
import UserPicker from './user-picker.vue';
import { MESSAGE_SAVED, MESSAGE_NOT_SAVED } from '../../../constants/messages';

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
        setUserImpersonation: async function (impersonatedUser, close) {
            const vm = this;
            vm.saving = true;
            let success = false;

            try {
                await datasource.changeUserImpersonation(vm.userId, {
                    userId: impersonatedUser.id,
                });
                success = true;
            }
            catch (e) {
                console.error(e);
                success = false;
                toaster.error(MESSAGE_NOT_SAVED);
            }
            finally {
                vm.saving = false;
            }
            
            if (success) {
                toaster.success(MESSAGE_SAVED);
                eventBus.emit(USER_IMPERSONATION_CHANGED);

                if (close) {
                    close();
                }
            }
        },
    },
    components: {
        Modal,
        UserPicker,
    },
}
</script>