<template>
    <div class="row">
        <div class="col-xl-12">
            <h2 class="mb-2">Пользователи</h2>

            <Card>
                <template #header>
                    <div class="row">
                        <div class="col-lg-4">
                            <input type="text" placeholder="Поиск по ФИО" v-model="searchWrapper" />
                        </div>
                        <div class="col-lg-4">
                            <select class="custom-select" disabled>
                                <option selected disabled>Все пользователи</option>
                                <option>Администраторы сервиса</option>
                                <option>Пользователи с правом просмотра всех данных</option>
                            </select>
                        </div>
                        <div class="col-lg-4"></div>
                    </div>
                </template>

                <Loader :isLoading="loading" :hasFailed="loadingFailed">
                    <table class="table">
                        <colgroup>
                            <col style="width: 1%;" />
                            <col style="width: 1%;" />
                            <col style="width: 20%;" />
                            <col style="width: 15%;" />
                            <col />
                            <col style="width: 1%;" />
                        </colgroup>
                        <thead>
                            <tr>
                                <th class="text-nowrap">Внутренний ID</th>
                                <th class="text-nowrap">Внешний ID</th>
                                <th>ФИО</th>
                                <th>Роль</th>
                                <th></th>
                                <th></th>
                            </tr>
                        </thead>
                        <tbody>
                            <tr v-for="user in users" :key="user.id">
                                <td>{{ user.id }}</td>
                                <td>{{ user.username }}</td>
                                <td>{{ user.fullname }}</td>
                                <td class="fw-bold">
                                    <span v-if="user.isAdmin">Администратор сервиса</span>
                                    <span v-else-if="user.isReader">Просмотр всех данных</span>
                                </td>
                                <td></td>
                                <td class="text-nowrap">
                                    <button class="btn btn-secondary me-2" title="Обновить ФИО" @click="updateUserFullName(user.id)"><font-awesome-icon icon="sync" class="m-0" /></button>
                                    <button class="btn btn-secondary" title="Редактировать права" @click="changeUserPermissions(user.id)"><font-awesome-icon icon="edit" class="m-0" /></button>
                                </td>
                            </tr>
                        </tbody>
                        <tfoot>
                            <tr>
                                <td colspan="5"></td>
                                <td><button class="btn btn-secondary" title="Добавить пользователя" @click="createPrivilegedUser()"><font-awesome-icon icon="plus" class="m-0" /></button></td>
                            </tr>
                        </tfoot>
                    </table>
                </Loader>

                <template #footer>
                    <div class="row d-flex justify-content-center" v-if="pageSize < total">
                        <Paginator :pagesize="pageSize" :count="total" v-model="pageNum" />
                    </div>
                </template>
            </Card>
        </div>
    </div>
</template>

<script>
import delay from '../../../services/delay';
import toaster from '../../../services/toaster';
import datasource from '../../../services/datasource';
import eventBus, { USER_ROLE_CHANGED } from '../../../services/event-bus';
import Card from '../../shared/card.vue';
import Loader from '../../shared/loader.vue';
import Paginator from '../../shared/paginator.vue';

import UserPermissionsModal from './modal-user-permissions.vue';

const DEFAULT_PAGE_SIZE = 10;

export default {
    data: function () {
        return {
            timeout: null,
            search: null,
            loading: true,
            loadingFailed: false,
            pageNum: 1,
            pageSize: DEFAULT_PAGE_SIZE,
            users: [],
            total: 0,
        };
    },
    computed: {
        searchWrapper: {
            get: function () {
                return this.search || null;
            },
            set: function (value) {
                const vm = this;
                if (vm.timeout) {
                    clearTimeout(vm.timeout);
                }
                vm.timeout = setTimeout(function () {
                    vm.search = value;
                }, 500);
            },
        },
    },
    methods: {
        load: async function () {
            const vm = this;
            vm.loading = true;
            try {
                const responseData = await datasource.getUsers(vm.search, vm.pageNum, vm.pageSize);

                vm.users = responseData.users;
                vm.total = responseData.total;
                vm.loadingFailed = false;
            }
            catch {
                vm.loadingFailed = true;
            }
            finally {
                vm.loading = false;
            }
        },
        changeUserPermissions: function (userId) {
            this.$modals.open(UserPermissionsModal, {
                userId: userId,
            });
        },
        updateUserFullName: async function (userId) {
            try {
                await datasource.updateUserFullname(userId);

                toaster.info('Запрос на обновление данных отправлен');
            }
            catch (e) {
                console.error(e);
                toaster.error('Не удалось выполнить операцию');
            }

            await delay.delay_ms(1000);

            this.load();
        },
    },
    created: function () {
        eventBus.on(USER_ROLE_CHANGED, this.load);
        this.load();
    },
    unmounted: function () {
        eventBus.off(USER_ROLE_CHANGED);
    },
    watch: {
        search: function () {
            this.pageNum = 1;
            this.load();
        },
        pageNum: function () {
            this.load();
        },
        pageSize: function () {
            this.pageNum = 1;
            this.load();
        },
    },
    components: {
        Card,
        Loader,
        Paginator,
    },
}
</script>

<style scoped>
    table tr th,
    table tr td {
        padding: 0.25rem 0.5rem;
    }
</style>