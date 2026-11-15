<template>
    <Modal size="md">
        <template #header>Разрешения для пользователя</template>

        <Loader :isLoading="loading" :hasFailed="loadingFailed">
            <div class="mb-2">
                <p><strong>{{ user.fullname }}</strong></p>
                <p><span class="fst-italic">{{ user.username }}</span></p>
            </div>
            <div class="mb-2">
                <label class="custom-control custom-checkbox form-label">
                    <input type="checkbox" class="custom-control-input" v-model="user.isReader" />
                    <span class="custom-control-label">Доступ на просмотр всех данных</span>
                </label>
            </div>
            <div class="mb-2">
                <label class="custom-control custom-checkbox form-label">
                    <input type="checkbox" class="custom-control-input" v-model="user.isAdmin" />
                    <span class="custom-control-label">Доступ на изменение всех данных</span>
                </label>
            </div>
            <div class="mb-2">
                <label class="custom-control custom-checkbox form-label">
                    <input type="checkbox" class="custom-control-input" v-model="user.isSuperuser" />
                    <span class="custom-control-label">Доступ к функциям администратора</span>
                </label>
            </div>
        </Loader>

        <template #footer="{ close }">
            <button class="btn btn-secondary" @click="close()">Отмена</button>
            <button class="btn btn-primary" :disabled="saving" @click="save(close)" v-if="showSaveButton"><font-awesome-icon icon="save" />Сохранить</button>
        </template>
    </Modal>
</template>

<script>
import datasource from '../../../services/datasource';
import eventBus, { USER_ROLE_CHANGED } from '../../../services/event-bus';
import toaster from '../../../services/toaster';
import { MESSAGE_SAVED, MESSAGE_NOT_SAVED } from '../../../constants/messages';
import Loader from '../../shared/loader.vue';
import Modal from '../../shared/modal.vue';

export default {
    props: {
        userId: Number,
    },
    data: function () {
        return {
            loading: true,
            loadingFailed: false,
            user: {},
            saving: false,
        };
    },
    computed: {
        showSaveButton: vm => !(vm.loading || vm.loadingFailed),
    },
    methods: {
        load: async function () {
            const vm = this;
            vm.loading = true;
            try {
                vm.user = await datasource.getUserPermissions(vm.userId);
                vm.loadingFailed = false;
            }
            catch {
                vm.loadingFailed = true;
            }
            finally {
                vm.loading = false;
            }
        },
        save: async function (close) {
            const vm = this;
            vm.saving = true;
            let success = false;
            try {
                await datasource.setUserPermissions(vm.userId, vm.user);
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
                eventBus.emit(USER_ROLE_CHANGED, {
                    username: vm.user.username,
                });

                if (close) {
                    close();
                }
            }
        },
    },
    created: function () {
        this.load();
    },
    components: {
        Loader,
        Modal,
    },
}
</script>