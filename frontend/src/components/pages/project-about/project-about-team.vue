<template>
    <Card class="h-100">
        <template #header>
            <div class="d-flex flex-row justify-content-between align-items-center">
                <h2 class="fw-normal fst-normal">Команда</h2>
                <span class="header-icon-wrapper">
                    <font-awesome-icon icon="users" size="2x" />
                </span>
            </div>
        </template>

        <Scrollable :vertical="true">
            <Loader :isLoading="loading" :hasFailed="loadingFailed">
                <div class="mb-4">
                    <TeamLeader class="mb-2" :user="mainCurator" role-title="Главный куратор проекта" />
                    <TeamLeader class="mb-2" :user="curator" role-title="Куратор проекта" v-for="(curator, index) in additionalCurators" :key="index" />
                    <TeamLeader class="mb-2" :user="teamlead" role-title="Руководитель проекта" />
                    <TeamLeader class="mb-2" :user="admin" role-title="Администратор" />
                </div>

                <div class="students" v-if="students.length">
                    <h3 class="mb-3">Участники: {{ students.length }}</h3>

                    <TeamMember class="mb-2" :user="student" v-for="(student, index) in students" :key="index" />
                </div>
            </Loader>
        </Scrollable>
    </Card>
</template>

<script>
import datasource from '../../../services/datasource';
import Card from '../../shared/card.vue';
import Loader from '../../shared/loader.vue';
import Scrollable from '../../shared/scrollable.vue';
import TeamLeader from './project-about-team-leader.vue';
import TeamMember from './project-about-team-member.vue';

export default {
    props: {
        instanceId: String,
    },
    data: function () {
        return {
            loading: true,
            loadingFailed: false,
            mainCurator: null,
            additionalCurators: [],
            teamlead: null,
            admin: null,
            students: [],
        };
    },
    methods: {
        reset: function () {
            this.mainCurator = null;
            this.additionalCurators = [];
            this.teamlead = null;
            this.admin = null;
            this.students = [];
        },
        load: async function () {
            const vm = this;
            if (vm.instanceId) {
                vm.loading = true;
                try {
                    const widgetData = await datasource.getTeamWidget(vm.instanceId);
                    vm.mainCurator = widgetData.mainCurator;
                    vm.additionalCurators = widgetData.additionalCurators;
                    vm.teamlead = widgetData.teamLeader;
                    vm.admin = widgetData.administrator;
                    vm.students = widgetData.students;
                    vm.loadingFailed = false;
                }
                catch {
                    vm.reset();
                    vm.loadingFailed = true;
                }
                finally {
                    vm.loading = false;
                }
            } else {
                vm.reset();
            }
        },
    },
    created: function () {
        this.load();
    },
    watch: {
        instanceId: function () {
            this.load();
        },
    },
    components: {
        Card,
        Loader,
        Scrollable,
        TeamLeader,
        TeamMember,
    },
}
</script>

<style lang="less" scoped>
    h2 {
        font-size: 20px;
        color: #4ca7ff;
    }

    .header-icon-wrapper {
        color: #c55348;
    }
</style>