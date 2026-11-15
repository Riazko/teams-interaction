<template>
    <div>
        <PageTitle title="Детализация">
            <button class="btn btn-primary" @click="load()"><font-awesome-icon icon="sync" />Обновить</button>
        </PageTitle>

        <div class="row">
            <div class="col-xl-12">
                <Loader :isLoading="loading" :hasFailed="loadingFailed">
                    <div class="mb-2" v-for="iteration in details.iterations" :key="iteration.id">
                        <IterationDetails :iteration="iteration" :students="details.students" :showCurator="details.showStudentToCuratorScores" @change="load()" />
                    </div>
                </Loader>
            </div>
        </div>
    </div>
</template>

<script>
import datasource from '../../../services/datasource';
import IterationDetails from './project-rating-details-iteration.vue';
import PageTitle from '../../shared/page-title.vue';
import Loader from '../../shared/loader.vue';

export default {
    props: {
        workspaceId: String,
    },
    data: function () {
        return {
            loading: true,
            loadingFailed: false,
            details: [],
        };
    },
    computed: {
        instanceId: vm => vm.workspaceId,
    },
    methods: {
        load: async function () {
            const vm = this;
            vm.loading = true;

            try {
                vm.details = await datasource.getGradingDetails(vm.instanceId);
                vm.loadingFailed = false;
            }
            catch {
                vm.loadingFailed = true;
                vm.details = [];
            }
            finally {
                vm.loading = false;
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
    },
    components: {
        PageTitle,
        Loader,
        IterationDetails,
    },
}
</script>