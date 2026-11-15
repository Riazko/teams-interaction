<template>
    <ProjectsStickyActions class="projects-all-projects__sticky-actions">
        <Counters
            :numberOfFilteredProjects="projectsCount"
            v-model:view-mode="viewMode"
            :has-selected-projects="hasSelectedProjects"
            :bulk-actions-enabled="bulkProjectActionsEnabled"
            :show-view-switcher="canUseProjectsViewSwitcher"
            @assign-iterations="openAssignIterationsModal"
        />
    </ProjectsStickyActions>

    <div class="mb-3">
        <div
            class="loading d-flex justify-content-center align-items-center"
            v-if="loading"
        >
            <Spinner />
        </div>

        <Alert v-if="!loading && (projectsCount === 0)">Нет проектов</Alert>

        <div
            v-if="effectiveViewMode === 'tile'"
            class="projects-container mb-3"
        >
            <ProjectCard
                class="align-self-stretch"
                v-for="item in projectsItems"
                :key="item.id"
                :workspace="item"
            />
        </div>

        <ProjectsListTable
            v-else
            class="mb-3"
            :projects="projectsItems"
            :projects-count="projectsCount"
            :page-num="pageNum"
            :page-size="countOnPage"
            :selection-enabled="bulkProjectActionsEnabled"
            @selection-change="onProjectSelectionChange"
            @update:page-num="pageNum = $event"
            @update:page-size="onPageSizeChange"
        />

        <div
            v-if="effectiveViewMode === 'tile'"
            class="d-flex justify-content-center"
        >
            <Paginator
                :pagesize="countOnPage"
                :count="projectsCount"
                v-model="pageNum"
            />
        </div>
    </div>
</template>

<script>
    import {
        URL_PARAM_STATUS, URL_PARAM_EDU_YEAR, URL_PARAM_SEMESTER,
        URL_PARAM_NUMBER_OF_ITERATIONS, URL_PARAM_NUMBER_OF_STUDENTS,
        URL_PARAM_WITHOUT_CURATOR, URL_PARAM_EXTERNAL_CURATOR, URL_PARAM_I_AM_A_CURATOR,
        URL_PARAM_PROGRAM,
        URL_PARAM_SEARCH,
    } from '../../../services/project_filter';
    import { mapStores } from 'pinia';
    import { useUserStore } from '../../../stores/user-store';

    import datasource from '../../../services/datasource';
    import delay from '../../../services/delay';
    import eventBus, { USER_PROFILE_CHANGED } from '../../../services/event-bus';

    import Alert from '../../shared/alert.vue';
    import Paginator from '../../shared/paginator.vue';
    import ProjectCard from './projects-card.vue';
    import Spinner from '../../shared/spinner.vue';
    import Counters from './projects-counters.vue';
    import ProjectsListTable from './projects-list-table.vue';
    import AssignIterationsModal from './assign-iterations-modal.vue';
    import ProjectsStickyActions from './projects-sticky-actions.vue';

    const VIEW_MODE_STORAGE_KEY = 'projects-view-mode';
    const VIEW_MODES = ['tile', 'list'];
    const DEFAULT_TILE_PAGE_SIZE = 9;
    const DEFAULT_LIST_PAGE_SIZE = 50;

    const getDefaultPageSize = function (viewMode) {
        return viewMode === 'list' ? DEFAULT_LIST_PAGE_SIZE : DEFAULT_TILE_PAGE_SIZE;
    };

    const getSavedViewMode = function () {
        const value = window.localStorage.getItem(VIEW_MODE_STORAGE_KEY);

        return VIEW_MODES.includes(value) ? value : 'tile';
    };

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
                totalNum: null,
                projectsItems: [],
                projectsCount: 0,
                countOnPage: null,
                pageNum: 1,
                loading: true,
                numberOfCurators: 0,
                numberOfStudents: 0,
                viewMode: getSavedViewMode(),
                selectedProjectIds: [],
                bulkProjectActionsEnabled: true,
            };
        },
        computed: {
            filterStatus: vm => vm.$route.query[URL_PARAM_STATUS],
            filterYear: vm => parseInt(vm.$route.query[URL_PARAM_EDU_YEAR]),
            filterTerm: vm => parseInt(vm.$route.query[URL_PARAM_SEMESTER]),
            filterNumberOfIterations: vm => getArrayFilter(vm.$route.query, URL_PARAM_NUMBER_OF_ITERATIONS),
            filterNumberOfMembers: vm => getArrayFilter(vm.$route.query, URL_PARAM_NUMBER_OF_STUDENTS),
            filterWithoutCurator: vm => getBooleanFilter(vm.$route.query, URL_PARAM_WITHOUT_CURATOR),
            filterExternalCurator: vm => getBooleanFilter(vm.$route.query, URL_PARAM_EXTERNAL_CURATOR),
            filterIAmACurator: vm => getBooleanFilter(vm.$route.query, URL_PARAM_I_AM_A_CURATOR),
            filterPrograms: vm => getArrayFilter(vm.$route.query, URL_PARAM_PROGRAM),
            filterText: vm => vm.$route.query[URL_PARAM_SEARCH] || null,
            hasSelectedProjects: vm => vm.selectedProjectIds.length > 0,
        
            filters: function () {
                const vm = this;
                return {
                    status: vm.filterStatus,
                    year: vm.filterYear,
                    semester: vm.filterTerm,
                    iterations: vm.filterNumberOfIterations,
                    members: vm.filterNumberOfMembers,
                    'without-curator': vm.filterWithoutCurator,
                    'external-curator': vm.filterExternalCurator,
                    'i-am-a-curator': vm.filterIAmACurator,
                    programs: vm.filterPrograms,
                    search: vm.filterText,
                };
            },

            ...mapStores(useUserStore),

            userSystemSpaceRoles: vm => vm.userStore.user.roles || {},

            canUseProjectsViewSwitcher: vm => {
                const systemSpaceRoles = vm.userSystemSpaceRoles;

                return systemSpaceRoles.isCurator
                    || systemSpaceRoles.isAdmin
                    || systemSpaceRoles.isProgramHead;
            },

            effectiveViewMode: vm => vm.canUseProjectsViewSwitcher ? vm.viewMode : 'tile',
        },
        methods: {
            openAssignIterationsModal: function () {
                this.$modals.open(AssignIterationsModal, {
                    selectedProjectIds: this.selectedProjectIds,
                    onAssigned: this.onIterationsAssigned,
                });
            },

            onPageSizeChange: function (pageSize) {
                this.setPageSize(pageSize);
            },

            setPageSize: function (pageSize) {
                const nextPageSize = Number(pageSize);

                if (this.countOnPage === nextPageSize) {
                    return;
                }

                this.countOnPage = nextPageSize;

                if (this.pageNum === 1) {
                    this.loadProjects();
                    return;
                }

                this.pageNum = 1;
            },
            onProjectSelectionChange: function (projectIds) {
                this.selectedProjectIds = projectIds;
            },
            onIterationsAssigned: function ({ projectIds }) {
                const assignedProjectIds = new Set(projectIds);

                this.projectsItems = this.projectsItems.map(project => {
                    const projectId = project.id || project.projectInstanceId;

                    if (!assignedProjectIds.has(projectId)) {
                        return project;
                    }

                    return {
                        ...project,
                        numberOfIterations: (Number(project.numberOfIterations) || 0) + 1,
                    };
                });
            },
            resetSelectedProjects: function () {
                this.selectedProjectIds = [];
            },
            reset: function () {
                this.pageNum = 1;
                this.loadProjects();
            },
            loadProjects: async function () {
                const vm = this;
                const urlParams = {
                    ...vm.filters,
                    size: vm.countOnPage,
                    page: vm.pageNum,
                };
                vm.loading = true;
                try {
                    const responseData = await datasource.getWorkspaceCatalogue(urlParams);

                    await delay.delay_ms(300);

                    vm.projectsItems = responseData.items;
                    vm.projectsCount = responseData.total;
                }
                catch {
                    vm.projectsItems = [];
                    vm.projectsCount = 0;
                }
                finally {
                    vm.loading = false;
                    vm.resetSelectedProjects();
                }
            },
            onUserProfileChanged: async function () {
                await delay.delay_ms(1000);
                await this.loadProjects();
            },
        },
        created: function () {
            this.countOnPage = getDefaultPageSize(this.effectiveViewMode);

            eventBus.on(USER_PROFILE_CHANGED, this.onUserProfileChanged);

            if (!Number.isNaN(this.filterYear) && !Number.isNaN(this.filterTerm)) {
                this.loadProjects();
            }
        },
        unmounted: function () {
            eventBus.off(USER_PROFILE_CHANGED, this.onUserProfileChanged);
        },
        watch: {
            filters: function () {
                this.reset();
            },
            pageNum: function () {
                this.loadProjects();
            },
            viewMode: function (value) {
                if (!VIEW_MODES.includes(value)) {
                    this.viewMode = 'tile';
                    return;
                }

                window.localStorage.setItem(VIEW_MODE_STORAGE_KEY, value);
                this.resetSelectedProjects();
            },
            effectiveViewMode: function (value) {
                this.setPageSize(getDefaultPageSize(value));
            },
        },
        components: {
            Alert,
            Counters,
            Paginator,
            ProjectCard,
            Spinner,
            ProjectsListTable,
            ProjectsStickyActions,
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

.projects-all-projects__sticky-actions {
    padding: 8px 16px;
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
