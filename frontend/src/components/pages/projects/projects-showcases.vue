<template>
    <h2 v-if="projectsCount" class="mb-3 pb-2 summary">Всего проектов: {{ projectsCount }}</h2>

    <div class="loading d-flex justify-content-center align-items-center" v-if="loading">
        <Spinner />
    </div>

    <Alert v-if="!loading && (projectsCount === 0)">Нет витрин</Alert>

    <div class="mb-3">
        <div class="projects-container mb-3">
            <ShowcaseCard class="align-self-stretch" v-for="item in projectsItems" :key="item.id" :workspace="getShowcaseNamesByIds(item)" />
        </div>

        <div class="d-flex justify-content-center">
            <Paginator :pagesize="countOnPage" :count="projectsCount" v-model="pageNum" />
        </div>
    </div>
</template>

<script>
import { mapStores } from 'pinia';

import { useUserStore } from '../../../stores/user-store';
import datasource from '../../../services/datasource';
import delay from '../../../services/delay';
import toaster from '../../../services/toaster';
import tracker from '../../../services/tracker';
import {
    URL_PARAM_STATUS, URL_PARAM_EDU_YEAR, URL_PARAM_SEMESTER,
    URL_PARAM_NUMBER_OF_ITERATIONS, URL_PARAM_NUMBER_OF_STUDENTS,
    URL_PARAM_WITHOUT_CURATOR, URL_PARAM_EXTERNAL_CURATOR,
    URL_PARAM_PROGRAM,
    URL_PARAM_SEARCH,
    URL_PARAM_PROGRAM_ID,
    URL_PARAM_CATEGORY,
    URL_PARAM_CURATOR,
    URL_PARAM_EXPERT,
    URL_PARAM_EXPERTS_SCORE,
    URL_PARAM_DIFFICULTY_LEVEL,
    URL_PARAM_CUSTOMER,
} from '../../../services/project_filter';

import Alert from '../../shared/alert.vue';
import Paginator from '../../shared/paginator.vue';
import Spinner from '../../shared/spinner.vue';
import ShowcaseCard from './projects-showcase-card.vue'

const getBooleanFilter = function (routeQuery, paramName) {
    return routeQuery[paramName] ? '1' : null;
};
const getArrayFilter = function (routeQuery, paramName) {
    if (routeQuery[paramName]) {
        if (Array.isArray(routeQuery[paramName]) && (0 < routeQuery[paramName].length)) {
            return routeQuery[paramName].join(',');
        } else {
            return routeQuery[paramName];
        }
    }
    return null;
};

export default {
    data: function () {
        return {
            loading: true,
            countOnPage: 6,
            projectsItems: [],
            projectsCount: 0,
            pageNum: 1,
            showcaseTypes: [],
            isFilterChanging: false
        };
    },

    methods: {
        loadShowcases: async function () {
            const vm = this;
            const urlParams = {
                status: 'published',
                page_size: vm.countOnPage,
                page_num: vm.pageNum,
                ...vm.filters,
            };
            vm.loading = true;
            try {
                const responseData = await datasource.getShowcaseCatalogue(urlParams);

                if (vm.canViewAll) {
                    const responseShowcaseTypes = await datasource.getShowcaseTypes();
                    this.showcaseTypes = responseShowcaseTypes;
                }

                await delay.delay_ms(300);

                vm.projectsItems = responseData.items;
                vm.projectsCount = responseData.total;
            }
            catch {
                vm.projectsItems = [];
                vm.projectsCount = 0;
                toaster.error('Не удалось получить данные');
            }
            finally {
                vm.loading = false;
            }
        },
        getShowcaseNamesByIds: function(showcase) {
            const showcaseNames = this.showcaseTypes.filter(showcaseType => showcase.showcaseIds.includes(showcaseType.id));
            showcase.showcases = showcaseNames;
            return showcase
        },
    },
    computed: {
        ...mapStores(useUserStore),
        filterStatus: vm => vm.$route.query[URL_PARAM_STATUS] === 'all' ? '' : vm.$route.query[URL_PARAM_STATUS],
        filterYear: vm => vm.$route.query[URL_PARAM_EDU_YEAR] ? parseInt(vm.$route.query[URL_PARAM_EDU_YEAR]) : null,
        filterTerm: vm => vm.$route.query[URL_PARAM_SEMESTER] ? parseInt(vm.$route.query[URL_PARAM_SEMESTER]) : null,
        filterNumberOfIterations: vm => getArrayFilter(vm.$route.query, URL_PARAM_NUMBER_OF_ITERATIONS),
        filterNumberOfMembers: vm => getArrayFilter(vm.$route.query, URL_PARAM_NUMBER_OF_STUDENTS),
        filterWithoutCurator: vm => getBooleanFilter(vm.$route.query, URL_PARAM_WITHOUT_CURATOR),
        filterExternalCurator: vm => getBooleanFilter(vm.$route.query, URL_PARAM_EXTERNAL_CURATOR),
        filterPrograms: vm => vm.$route.query[URL_PARAM_PROGRAM] || null,
        filterText: vm => vm.$route.query[URL_PARAM_SEARCH] || null,
        filterProgrammId: vm => vm.$route.query[URL_PARAM_PROGRAM_ID] || null,
        filterCategoryProject: vm => vm.$route.query[URL_PARAM_CATEGORY] || null,
        filterCurator: vm => vm.$route.query[URL_PARAM_CURATOR] || null,
        filterExpert: vm => vm.$route.query[URL_PARAM_EXPERT] || null,
        filterExpertsScore: vm => vm.$route.query[URL_PARAM_EXPERTS_SCORE] || null,
        filterDifficultyLevel: vm => vm.$route.query[URL_PARAM_DIFFICULTY_LEVEL] || null,
        filterCustomer: vm => vm.$route.query[URL_PARAM_CUSTOMER] || null,
        canViewAll: vm => vm.userStore.isAdmin || vm.userStore.isHeadOfAnyProgram,

        filters: function () {
            const vm = this;
            return {
                status: vm.filterStatus,
                edu_year: vm.filterYear,
                edu_term: vm.filterTerm,
                search: vm.filterText,
                program_id: vm.filterPrograms,
                category: vm.filterCategoryProject,
                has_experts: vm.filterExpert,
                external_curator: vm.filterCurator,
                experts_score: vm.filterExpertsScore,
                difficulty_level: vm.filterDifficultyLevel,
                customer_org: vm.filterCustomer,
            };
        },
    },
    watch: {
         filters: {
            handler: async function () {
                this.isFilterChanging = true;
                this.pageNum = 1;
                await this.$nextTick();
                this.isFilterChanging = false;
                this.loadShowcases();
            },
            deep: true
        },
        pageNum: function () {
            if (!this.isFilterChanging) {
                this.loadShowcases();
            }
        },
    },
    created: function () {
        if (!Number.isNaN(this.filterYear) && !Number.isNaN(this.filterTerm)) {
            this.loadShowcases();
        }
    },
    mounted: function () {
        try {
            tracker.trackShowcaseVisited(this.$keycloak.token);
        }
        catch (e) {
            console.error(e);
        }
    },
    components: {
        Alert,
        Paginator,
        Spinner,
        ShowcaseCard,
    },
}
</script>

<style lang="less" scoped>
.projects-container {
    display: grid;
    grid-template-columns: repeat(3, 1fr);
    gap: 30px;

    @media (width <= 1440px) {
        grid-template-columns: repeat(2, 1fr);
        gap: 10px;
    }

    @media (width <= 900px) {
        grid-template-columns: repeat(1, 1fr);
    }
}

.summary {
    border-bottom: 1px solid #e8e8e8;
}

.loading {
    z-index: 999999;
    position: fixed;
    top: 0;
    height: 100vh;
    left: 0;
    width: 100%;
    background-color: #e8e8e8;
    background-size: cover;
    opacity: 0.5;
}
</style>