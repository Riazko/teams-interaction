<template>
    <Loader :isLoading="loading" :hasFailed="loadingFailed">
        <template v-if="iteration">
            <EstimationRules class="mb-2" />

            <div class="d-flex flex-row align-items-stretch mb-2">
                <div class="me-2" v-if="!iteration.isCurator">
                    <CuratorScore :value="(iteration.gradeFromCurator !== null) ? iteration.gradeFromCurator.score : null" />
                </div>
                <EstimationStatus class="flex-grow-1" :value="iteration" />
            </div>

            <MembersWithScores :iterationId="iterationId" :value="iteration" @saved="reload()" :class="{ 'mb-2': hasComments }" />

            <Comments :curator="iteration.curator" :comments="comments" v-if="hasComments" />
        </template>
    </Loader>
</template>

<script>
import datasource from '../../../services/datasource';

import EstimationRules from '../../shared/estimation-rules.vue';
import Loader from '../../shared/loader.vue';

import Comments from './project-rating-estimate-comments.vue';
import CuratorScore from './project-rating-estimate-curator-score.vue';
import EstimationStatus from './project-rating-estimate-status.vue';
import MembersWithScores from './project-rating-estimate-scores.vue';

export default {
    props: {
        iterationId: Number,
    },
    data: function () {
        return {
            loading: true,
            loadingFailed: false,
            iteration: {},
        };
    },
    computed: {
        hasCuratorComment: vm => !!(vm.iteration && vm.iteration.gradeFromCurator && vm.iteration.gradeFromCurator.comment),
        hasStudentsComments: vm => !!(vm.iteration && vm.iteration.comments && vm.iteration.comments.length),
        hasComments: vm => vm.hasCuratorComment || vm.hasStudentsComments,
        comments: function () {
            const vm = this;
            return {
                fromCurator: vm.hasCuratorComment ? vm.iteration.gradeFromCurator.comment : null,
                fromStudents: vm.hasStudentsComments ? vm.iteration.comments : [],
            };
        },
    },
    methods: {
        load: async function () {
            const vm = this;
            vm.loading = true;

            try {
                vm.iteration = await datasource.getEstimations(vm.iterationId);
                vm.loadingFailed = false;
            }
            catch {
                vm.loadingFailed = true;
            }
            finally {
                vm.loading = false;
            }
        },
        reload: async function () {
            const vm = this;

            try {
                const responseData = await datasource.getEstimations(vm.iterationId);

                vm.iteration.curator = responseData.curator;
                //vm.iteration.curator.comment = responseData.curator.comment;
                vm.iteration.mutualGradingInfo = responseData.mutualGradingInfo;

                vm.iteration.thematicGroups = responseData.thematicGroups;
            }
            catch (e) {
                console.error(e);
            }
        },
    },
    mounted: function () {
        this.load();
    },
    watch: {
        iterationId: function () {
            this.load();
        },
    },
    components: {
        Comments,
        CuratorScore,
        EstimationRules,
        EstimationStatus,
        Loader,
        MembersWithScores,
    },
}
</script>