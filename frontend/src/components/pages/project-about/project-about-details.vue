<template>
    <Loader :isLoading="loading" :hasFailed="loadingFailed">
        <div class="project-details" v-if="project">
            <h2>О проекте &laquo;{{ project.title }}&raquo;</h2>

            <ProjectDetails class="mt-4" :value="project" :instanceId="instanceId" />

            <template v-if="isInterprogram">
                <div class="mt-4" v-if="0 < tGroups.length">
                    <ul class="d-flex flex-row justify-content-start align-items-center list-unstyled">
                        <li
                            v-for="(tGroup, i) in tGroups"
                            :key="tGroup.program.code"
                            class="tab-control-header"
                            :class="{ active: i === selectedTabIndex }"
                            v-tooltip:top="tGroup.program.title"
                            @click="selectedTabIndex = i"
                        >
                            {{ shortTheTitle(tGroup.program.title) }}
                        </li>
                    </ul>
                </div>

                <ProjectGroupDetails class="mt-4" :value="selectedTGroup" v-if="selectedTGroup" />
            </template>
        </div>
    </Loader>
</template>

<script>
import _ from 'lodash';
import datasource from '@/services/datasource';
import { PROJECT_KIND_INTERPROGRAM } from '../../../constants/project-kind';

import Loader from '../../shared/loader.vue';
import ProjectDetails from './project-about-details-project.vue';
import ProjectGroupDetails from './project-about-details-group.vue';

export default {
    props: {
        instanceId: String,
    },
    data: function () {
        return {
            loading: true,
            loadingFailed: false,
            project: null,
            selectedTabIndex: 0,
        };
    },
    computed: {
        isInterprogram: vm => vm.project.kind === PROJECT_KIND_INTERPROGRAM,
        tGroups: function () {
            const vm = this;
            const result = [];

            if (vm.project && vm.project.thematicGroups) {
                result.push(vm.project.thematicGroups.main);

                vm.project.thematicGroups.additional.forEach(function (tGroup) {
                    result.push(tGroup);
                });
            }

            return result;
        },
        selectedTGroup: vm => vm.tGroups.length ? vm.tGroups[vm.selectedTabIndex] : null,
    },
    methods: {
        load: async function () {
            const vm = this;

            if (vm.instanceId) {
                vm.loading = true;
                try {
                    vm.project = await datasource.getProjectDetails(vm.instanceId);
                    vm.loadingFailed = false;
                }
                catch {
                    vm.loadingFailed = true;
                }
                finally {
                    vm.loading = false;
                }
            } else {
                vm.project = null;
            }
        },
        shortTheTitle: function (title) {
            return _.truncate(title, {
                'length': 30,
                'separator': ' ',
            });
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
        Loader,
        ProjectDetails,
        ProjectGroupDetails,
    },
}
</script>

<style lang="less" scoped>
    .tab-control-header {
        padding: 10px 20px;
        border-bottom: 1px solid #e3e3e3;
        cursor: pointer;

        &.active {
            border-bottom: 2px solid #4ca7ff;
        }
    }
</style>