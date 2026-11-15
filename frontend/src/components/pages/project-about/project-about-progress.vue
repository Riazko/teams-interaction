<template>
    <Card class="h-100">
        <template #header>
            <div class="d-flex flex-row justify-content-between align-items-center">
                <h2 class="fw-normal fst-normal">Прогресс проекта</h2>
                <span class="header-icon-wrapper">
                    <font-awesome-icon icon="thumbtack" size="2x" />
                </span>
            </div>
        </template>

        <Scrollable :vertical="true">
            <Loader :isLoading="loading" :hasFailed="loadingFailed">
                <IterationInfo class="iteration" :iteration="iteration" v-for="(iteration, i) in iterations" :key="i" />
            </Loader>
        </Scrollable>
    </Card>
</template>

<script>
import datasource from '../../../services/datasource';
import IterationInfo from './project-about-progress-iteration.vue';
import Card from '../../shared/card.vue';
import Loader from '../../shared/loader.vue';
import Scrollable from '../../shared/scrollable.vue';

export default {
    props: {
        instanceId: String,
    },
    data: function () {
        return {
            loading: true,
            loadingFailed: false,
            iterations: [],
        };
    },
    methods: {
        load: async function () {
            const vm = this;
            if (vm.instanceId) {
                vm.loading = true;
                try {
                    const widgetData = await datasource.getProgressWidget(vm.instanceId);
                    vm.iterations = widgetData.iterations;
                    vm.loadingFailed = false;
                }
                catch {
                    vm.iterations = [];
                    vm.loadingFailed = true;
                }
                finally {
                    vm.loading = false;
                }
            } else {
                vm.iterations = [];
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
        IterationInfo,
        Loader,
        Scrollable,
    },
}
</script>

<style lang="less" scoped>
    h2 {
        font-size: 20px;
        color: #4ca7ff;
    }

    .header-icon-wrapper {
        color: #4fb7d1;
    }

    .iteration {
        border-top: 1px none transparent;
        padding-top: 0;

        &:not(:first-child) {
            border-top: 1px solid #e9eaea;
            padding-top: 12px;
        }
    }
</style>