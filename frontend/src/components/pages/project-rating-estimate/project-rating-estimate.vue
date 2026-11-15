<template>
    <div>
        <PageTitle title="Оценка по итерациям">
            <select class="custom-select" v-model="iterationId" v-if="!loading">
                <option :value="null" disabled="disabled">Итерация не выбрана</option>
                <option v-for="iteration in iterations" :key="iteration.id" :value="iteration.id">{{ iteration.title }}</option>
            </select>
        </PageTitle>

        <div class="row">
            <div class="col-xl-12">
                <Loader :isLoading="loading" :hasFailed="loadingFailed">
                    <div class="mb-3">
                        <EstimationWeights />
                    </div>

                    <template v-if="iterationId !== null">
                        <IterationScores :iterationId="iterationId" />
                    </template>

                    <template v-else>
                        <IterationNotSelected />
                    </template>
                </Loader>
            </div>
        </div>
    </div>
</template>

<script>
import datasource from '../../../services/datasource';
import PageTitle from '../../shared/page-title.vue';
import Loader from '../../shared/loader.vue';
import EstimationWeights from './project-rating-estimate-weights.vue';
import IterationScores from './project-rating-estimate-iteration.vue';
import IterationNotSelected from './project-rating-estimate-not-selected.vue';

export default {
    props: {
        workspaceId: String,
    },
    data: function () {
        return {
            loading: true,
            loadingFailed: false,
            iterations: [],
            iterationId: null,
        };
    },
    methods: {
        load: async function () {
            const vm = this;
            vm.loading = true;
            try {
                vm.iterations = await datasource.getIterations(vm.workspaceId);
                vm.loadingFailed = false;
            }
            catch {
                vm.loadingFailed = true;
            }
            finally {
                vm.loading = false;
            }

            const iterationId = localStorage.getItem(`workspace_${vm.workspaceId}_iteration`);

            if (iterationId !== null) {
                const iteration = vm.iterations.find(item => item.id == iterationId);
                vm.iterationId = iteration !== undefined ? iteration.id : null;
            }
        },
    },
    created: function () {
        this.load();
    },
    watch: {
        workspaceId: function () {
            this.load();
        },
        iterationId: function (newValue) {
            if (newValue) {
                localStorage.setItem(`workspace_${this.workspaceId}_iteration`, newValue);
            }
        },
    },
    components: {
        PageTitle,
        Loader,
        EstimationWeights,
        IterationScores,
        IterationNotSelected,
    },
};
</script>