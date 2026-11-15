<template>
    <div>
        <Loader :isLoading="loading" :hasFailed="loadingFailed">
            <PageTitle title="Задачи">
                <button class="btn btn-success" @click="exportTasks()"><font-awesome-icon icon="file-export" />Экспорт</button>
                <button class="btn btn-primary" @click="createIteration()" v-if="canCreateIteration"><font-awesome-icon icon="plus" />Добавить итерацию</button>
                <select class="custom-select iteration-select" v-model="iterationId">
                    <option :value="null" disabled="disabled">Не выбрана</option>
                    <option v-for="iteration in iterations" :key="iteration.id" :value="iteration.id">{{ iteration.title }}</option>
                </select>
            </PageTitle>

            <Iteration :workspaceId="workspaceId" :iterationId="iterationId" @updated="onIterationUpdated" v-if="iterationId" :iterations="iterations" />

            <Card class="mb-2" v-else>
                <p class="fw-bold">Итерация проекта не выбрана</p>
            </Card>
        </Loader>

        <router-view />
    </div>
</template>

<script>
import _ from 'lodash';
import { mapStores } from 'pinia';

import { useWorkspaceStore } from '../../../stores/workspace-store';
import datasource from '../../../services/datasource';
import eventBus, { ITERATION_CREATED, ITERATION_CHANGED, ITERATION_DELETED } from '../../../services/event-bus';
import toaster from '../../../services/toaster';

import Card from '../../shared/card.vue';
import Loader from '../../shared/loader.vue';
import PageTitle from '../../shared/page-title.vue';

import CreateIterationModal from './project-tasks-modal-iteration-create.vue';
import Iteration from './project-tasks-iteration.vue';

export default {
    props: {
        workspaceId: String,
    },
    data: function() {
        return {
            loading: true,
            loadingFailed: false,
            iterations: [],
            iterationId: null,
        };
    },
    computed: {
        ...mapStores(useWorkspaceStore),
        instanceId: vm => vm.workspaceId,
        canCreateIteration: vm => vm.workspaceStore.permissions.canCreateIteration, // TODO: реализовать проверку project.new_iteration_can_be_added на бэке
    },
    methods: {
        load: async function () {
            const vm = this;
            vm.loading = true;
            try {
                vm.iterations = await datasource.getIterations(vm.instanceId);
                vm.loadingFailed = false;
            }
            catch {
                vm.loadingFailed = true;
            }
            finally {
                vm.loading = false;
            }
        },
        onIterationCreated: async function (iterationData) {
            const vm = this;

            console.log(iterationData);

            await vm.load();

            vm.iterationId = iterationData.id;
        },
        onIterationUpdated: function (iterationData) {
            const vm = this;

            console.log(iterationData);

            const iteration = _.find(vm.iterations, x => x.id === iterationData.id);

            if (!_.isUndefined(iteration)) {
                iteration.title = iterationData.title;
            }
            this.load()
        },
        reload: async function () {
            this.iterationId = null;
            await this.load();
        },
        createIteration: function () {
            const vm = this
            vm.$modals.open(CreateIterationModal, {
                instanceId: vm.instanceId,
                iterations: vm.iterations
            });
        },
        exportTasks: async function () {
            const vm = this;
            try {
                await datasource.downloadTaskList(vm.instanceId);
            }
            catch (e) {
                console.error(e);
                toaster.error('Не удалось скачать файл');
            }
        },
    },
    created: function () {
        const vm = this;

        eventBus.on(ITERATION_CREATED, this.onIterationCreated);
        eventBus.on(ITERATION_CHANGED, this.onIterationUpdated);
        eventBus.on(ITERATION_DELETED, this.reload);

        let savedIterationId = null;
        try {
            savedIterationId = parseInt(localStorage.getItem(`workspace_${vm.workspaceId}_iteration`));
        }
        catch {
            savedIterationId = null;
        }

        vm.iterationId = !isNaN(savedIterationId) ? savedIterationId : null;
        vm.load();
    },
    unmounted: function () {
        eventBus.off(ITERATION_CREATED, this.onIterationCreated);
        eventBus.off(ITERATION_CHANGED, this.onIterationUpdated);
        eventBus.off(ITERATION_DELETED, this.reload);
    },
    watch: {
        instanceId: function () {
            this.load();
        },
        iterationId: function () {
            const vm = this;
            localStorage.setItem(`workspace_${vm.workspaceId}_iteration`, vm.iterationId);
        },
    },
    components: {
        Card,
        Loader,
        Iteration,
        PageTitle,
    },
};
</script>

<style lang="less" scoped>
    @import url("@/styles/rules.less");

    .iteration-select {
        width: 300px;
    }

    @media @mobile-version-phone {
        .iteration-select {
            width: 100% !important;
            margin-left: 0 !important;
            margin-bottom: 15px;
        }
    }
</style>