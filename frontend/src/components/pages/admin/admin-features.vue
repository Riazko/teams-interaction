<template>
    <div class="row">
        <div class="col-xl-12">
            <h2 class="mb-2">Feature Flags</h2>
            <Card>
                <Loader :isLoading="loading" :hasFailed="loadingFailed">
                    <table class="table">
                        <thead>
                            <tr>
                                <th>Описание</th>
                                <th>Состояние</th>
                                <th></th>
                            </tr>
                        </thead>
                        <tbody>
                            <tr v-for="feature in features" :key="feature.name">
                                <td>{{ feature.description }}</td>
                                <td style="width: 1px;">
                                    <span class="badge rounded-pill text-bg-success" v-if="feature.enabled">Включено</span>
                                    <span class="badge rounded-pill text-bg-danger" v-else>Отключено</span>
                                </td>
                                <td style="width: 1px;">
                                    <button class="btn btn-sm btn-outline-danger" @click="disableFeature(feature.name)" v-if="feature.enabled">Отключить</button>
                                    <button class="btn btn-sm btn-outline-success" @click="enableFeature(feature.name)" v-else>Включить</button>
                                </td>
                            </tr>
                        </tbody>
                    </table>
                </Loader>
            </Card>
        </div>
    </div>
</template>

<script>
import datasource from '../../../services/datasource';
import toaster from '../../../services/toaster';
import Card from '../../shared/card.vue';
import Loader from '../../shared/loader.vue';

export default {
    data: function () {
        return {
            loading: true,
            loadingFailed: false,
            features: [],
        };
    },
    methods: {
        load: async function () {
            const vm = this;
            vm.loading = true;
            try {
                vm.features = await datasource.getFeatureFlags();
                vm.loadingFailed = false;
            }
            catch {
                vm.loadingFailed = true;
            }
            finally {
                vm.loading = false;
            }
        },
        enableFeature: async function (featureName) {
            try {
                await datasource.setFeatureFlag(featureName, true);
            }
            catch (e) {
                console.error(e);
                toaster.error('Не удалось выполнить сохранение');
            }
            await this.load();
        },
        disableFeature: async function (featureName) {
            try {
                await datasource.setFeatureFlag(featureName, false);
            }
            catch (e) {
                console.error(e);
                toaster.error('Не удалось выполнить сохранение');
            }
            await this.load();
        },
    },
    mounted: function () {
        this.load();
    },
    components: {
        Card,
        Loader,
    },
}
</script>

<style scoped>
    .green {
        color: green;
    }

    .red {
        color: red;
    }
</style>