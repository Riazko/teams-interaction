<template>
    <div class="row">
        <div class="col-xl-12">
            <h2 class="mb-2">Имперсонация</h2>

            <Card>
                <Loader :isLoading="loading" :hasFailed="loadingFailed">
                    <table class="table">
                        <thead>
                            <tr>
                                <th colspan="3">Оригинальный пользователь</th>
                                <th colspan="3">Будет входить от имени пользователя</th>
                                <th rowspan="2" style="width: 1%;"></th>
                                <th rowspan="2" style="width: 1%;"></th>
                            </tr>
                            <tr>
                                <th>ID</th>
                                <th>Active Directory / KeyCloak</th>
                                <th>Фамилия, имя, отчество</th>
                                <th>ID</th>
                                <th>Active Directory / KeyCloak</th>
                                <th>Фамилия, имя, отчество</th>
                            </tr>
                        </thead>
                        <tbody>
                            <tr v-for="mapping in mappings" :key="mapping.original.id">
                                <td>{{ mapping.original.id }}</td>
                                <td>{{ mapping.original.username }}</td>
                                <td>{{ mapping.original.fullname }}</td>
                                <td>{{ mapping.impersonation.id }}</td>
                                <td>{{ mapping.impersonation.username }}</td>
                                <td>{{ mapping.impersonation.fullname }}</td>
                                <td><button class="btn btn-secondary" title="Редактировать" @click="changeUserImpersonation(mapping.original.id)"><font-awesome-icon icon="edit" class="m-0" /></button></td>
                                <td><button class="btn btn-secondary" title="Удалить" @click="deleteUserImpersonation(mapping.original.id)"><font-awesome-icon icon="trash" class="m-0" /></button></td>
                            </tr>
                        </tbody>
                    </table>
                </Loader>
                <div class="mt-3">
                    <button class="btn btn-secondary" title="Добавить" @click="createUserImpersonation()"><font-awesome-icon icon="plus" /></button>
                </div>
            </Card>
        </div>
    </div>
</template>

<script>
import datasource from '../../../services/datasource';
import eventBus, { USER_IMPERSONATION_CREATED, USER_IMPERSONATION_CHANGED, USER_IMPERSONATION_DELETED } from '../../../services/event-bus';
import Card from '../../shared/card.vue';
import Loader from '../../shared/loader.vue';

import CreateImpersonationModal from './modal-impersonation-create.vue';
import ChangeImpersonationModal from './modal-impersonation-change.vue';
import DeleteImpersonationModal from './modal-impersonation-delete.vue';

export default {
    data: function () {
        return {
            loading: true,
            loadingFailed: false,
            mappings: [],
        };
    },
    methods: {
        load: async function () {
            const vm = this;
            vm.loading = true;
            try {
                vm.mappings = await datasource.getImpersonatedUsers();
                vm.loadingFailed = false;
            }
            catch {
                vm.loadingFailed = true;
            }
            finally {
                vm.loading = false;
            }
        },
        createUserImpersonation: function () {
            this.$modals.open(CreateImpersonationModal);
        },
        changeUserImpersonation: function (userId) {
            this.$modals.open(ChangeImpersonationModal, {
                userId: userId,
            });
        },
        deleteUserImpersonation: function (userId) {
            this.$modals.open(DeleteImpersonationModal, {
                userId: userId,
            });
        },
    },
    created: function () {
        eventBus.on(USER_IMPERSONATION_CREATED, this.load);
        eventBus.on(USER_IMPERSONATION_CHANGED, this.load);
        eventBus.on(USER_IMPERSONATION_DELETED, this.load);

        this.load();
    },
    unmounted: function () {
        eventBus.off(USER_IMPERSONATION_CREATED, this.load);
        eventBus.off(USER_IMPERSONATION_CHANGED, this.load);
        eventBus.off(USER_IMPERSONATION_DELETED, this.load);
    },
    components: {
        Card,
        Loader,
    },
}
</script>