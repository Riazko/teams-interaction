<template>
    <Card class="h-100">
        <template #header>
            <div class="d-flex flex-row justify-content-between align-items-center">
                <h2 class="fw-normal fst-normal">Документы</h2>
                <span class="header-icon-wrapper">
                    <font-awesome-icon icon="file-alt" size="2x" />
                </span>
            </div>
        </template>

        <Scrollable :vertical="true">
            <Loader :isLoading="loading" :hasFailed="loadingFailed">
                <table class="table documents">
                    <thead>
                        <tr>
                            <th class="text-left align-top p-1">Итерация</th>
                            <th class="text-center align-top p-1">Всего</th>
                            <th class="text-center align-top p-1">Опубликовано<br />заказчику</th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr v-for="(iteration, i) in iterations" :key="i">
                            <td class="text-left p-1">Итерация {{ i + 1 }}</td>
                            <td class="text-center p-1">{{ iteration.total }}</td>
                            <td class="text-center p-1">{{ iteration.published }}</td>
                        </tr>
                    </tbody>
                </table>
            </Loader>
        </Scrollable>
    </Card>
</template>

<script>
import datasource from '../../../services/datasource';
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
                    const widgetData = await datasource.getDocumentsWidget(vm.instanceId);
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
        Loader,
        Scrollable,
    },
}
</script>

<style scoped>
h2 {
    font-size: 20px;
    color: #4ca7ff;
}

.header-icon-wrapper {
    color: #f3b33e;
}
</style>