<template>
    <Loader :isLoading="loading" :hasFailed="loadingFailed">
        <template v-if="iteration">
            <div class="mb-2">
                <IterationInfo :iteration="iteration" :iterations="iterations.filter((item) => item?.id !== iterationId)"/>
            </div>
            <Kanban :workspaceId="workspaceId" :iteration="iteration" :canAddTask="iteration.canCreateTask" />
        </template>
    </Loader>
</template>

<script>
import datasource from '../../../services/datasource';
import eventBus, { ITERATION_CHANGED, TASK_LIST_CHANGED_EVENT } from '../../../services/event-bus';
import Loader from '../../shared/loader.vue';
import IterationInfo from './project-tasks-iteration-info.vue';
import Kanban from './project-tasks-iteration-kanban.vue';

export default {
    props: {
        workspaceId: String,
        iterationId: [Number, String],
        iterations: []
    },
    data: function() {
        return {
            loading: true,
            loadingFailed: false,
            iteration: null,
        };
    },
    computed: {
    },
    methods: {
        load: async function () {
            const vm = this;
            vm.loading = true;
            try {
                vm.iteration = await datasource.getIteration(vm.iterationId);
                vm.loadingFailed = false;
            }
            catch {
                vm.loadingFailed = true;
            }
            finally {
                vm.loading = false;
            }
        },
    },
    created: function () {
        eventBus.on(ITERATION_CHANGED, this.load);
        eventBus.on(TASK_LIST_CHANGED_EVENT, this.load); // TODO: отрефакторить, обновлять данные только при удалении всех задач из итерации

        this.load();
    },
    unmounted: function () {
        eventBus.off(ITERATION_CHANGED, this.load);
        eventBus.off(TASK_LIST_CHANGED_EVENT, this.load);
    },
    watch: {
        iterationId: function () {
            this.load();
        },
    },
    components: {
        Loader,
        IterationInfo,
        Kanban,
    },
}
</script>