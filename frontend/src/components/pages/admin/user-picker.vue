<template>
    <div>
        <input type="text" v-model="search" placeholder="Поиск по ФИО" />
        <div class="mb-2" v-if="search">
            <label class="form-label">Результаты поиска:</label>
            <table class="search-result" v-if="0 < users.length">
                <tr v-for="user in users" :key="user.id">
                    <td>{{ user.id }}</td>
                    <td>{{ user.username }}</td>
                    <td>{{ user.fullname }}</td>
                    <td><button class="btn btn-secondary" title="Выбрать" @click="setUserImpersonation(user)"><font-awesome-icon icon="check" /></button></td>
                </tr>
            </table>
            <span v-else>Поиск не дал результатов</span>
            <div class="row d-flex justify-content-center mb-1 mt-1" v-if="pageSize < total">
                <Paginator :pagesize="pageSize" :count="total" v-model="pageNum" />
            </div>
        </div>
    </div>
</template>

<script>
import datasource from '../../../services/datasource';
import Paginator from '../../shared/paginator.vue';

export default {
    emits: [
        'select',
    ],
    data: function () {
        return {
            isLoading: false,
            search: null,
            users: [],
            total: 0,
            pageNum: 1,
            pageSize: 10,
        };
    },
    methods: {
        findUsers: async function () {
            const vm = this;

            vm.isLoading = true;
            try {
                const responseData = await datasource.getUsers(vm.search, vm.pageNum, vm.pageSize);
                vm.users = responseData.users;
                vm.total = responseData.total;
            }
            finally {
                vm.isLoading = false;
            }
        },
        setUserImpersonation: async function (user) {
            this.$emit('select', user);
        },
    },
    watch: {
        search: function () {
            this.pageNum = 1;
            this.findUsers();
        },
        pageSize: function () {
            this.pageNum = 1;
            this.findUsers();
        },
        pageNum: function () {
            this.findUsers();
        },
    },
    components: {
        Paginator,
    },
}
</script>