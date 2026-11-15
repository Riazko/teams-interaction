<template>
    <div class="projects-counters d-flex justify-content-between">
        <span class="d-flex flex-column flex-sm-row justify-content-start align-items-start align-items-sm-center gap-0 column-gap-3">
            <span v-if="totalNum !== null">Всего проектов: {{ totalNum }}</span>
            <span v-if="numberOfFilteredProjects">Выбрано: {{ numberOfFilteredProjects }}</span>
            <span v-if="showUserRoleStat">Кураторов: {{ numberOfCurators }}</span>
            <span v-if="showUserRoleStat">Студентов: {{ numberOfStudents }}</span>
        </span>

        <span class="projects-counters__actions">
            <span
                v-if="bulkActionsEnabled && hasSelectedProjects"
                class="projects-counters__bulk-actions"
            >
                <button
                    type="button"
                    class="projects-counters__bulk-action"
                    @click="$emit('assign-iterations')"
                >
                    Назначение итераций
                </button>

            </span>

            <span
                v-if="showViewSwitcher"
                class="projects-counters__view-switcher"
            >
                <button
                    type="button"
                    class="projects-counters__view-button"
                    :class="{ 'projects-counters__view-button--active': viewMode === 'tile' }"
                    @click="$emit('update:viewMode', 'tile')"
                >
                    <span class="projects-counters__view-icon projects-counters__view-icon--tile"></span>
                </button>

                <button
                    type="button"
                    class="projects-counters__view-button"
                    :class="{ 'projects-counters__view-button--active': viewMode === 'list' }"
                    @click="$emit('update:viewMode', 'list')"
                >
                    <span class="projects-counters__view-icon projects-counters__view-icon--list"></span>
                </button>
            </span>
        </span>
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

    import datasource from '../../../services/datasource';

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
        props: {
            numberOfFilteredProjects: Number,
            viewMode: {
                type: String,
                default: 'tile',
            },
            hasSelectedProjects: {
                type: Boolean,
                default: false,
            },
            bulkActionsEnabled: {
                type: Boolean,
                default: true,
            },
            showViewSwitcher: {
                type: Boolean,
                default: false,
            },
        },
        emits: [
            'update:viewMode',
            'assign-iterations',
        ],
        data: function () {
            return {
                totalNum: null,
                showUserRoleStat: false,
                numberOfCurators: null,
                numberOfStudents: null,
            };
        },
        computed: {
            filterStatus:             vm => vm.$route.query[URL_PARAM_STATUS],
            filterYear:               vm => parseInt(vm.$route.query[URL_PARAM_EDU_YEAR]),
            filterTerm:               vm => parseInt(vm.$route.query[URL_PARAM_SEMESTER]),
            filterNumberOfIterations: vm => getArrayFilter(vm.$route.query, URL_PARAM_NUMBER_OF_ITERATIONS),
            filterNumberOfMembers:    vm => getArrayFilter(vm.$route.query, URL_PARAM_NUMBER_OF_STUDENTS),
            filterWithoutCurator:     vm => getBooleanFilter(vm.$route.query, URL_PARAM_WITHOUT_CURATOR),
            filterExternalCurator:    vm => getBooleanFilter(vm.$route.query, URL_PARAM_EXTERNAL_CURATOR),
            filterIAmACurator: vm => getBooleanFilter(vm.$route.query, URL_PARAM_I_AM_A_CURATOR),
            filterPrograms:           vm => getArrayFilter(vm.$route.query, URL_PARAM_PROGRAM),
            filterText:               vm => vm.$route.query[URL_PARAM_SEARCH] || null,

            filters: function () {
                const vm = this;
                return {
                    status:             vm.filterStatus,
                    year:               vm.filterYear,
                    semester:           vm.filterTerm,
                    iterations:         vm.filterNumberOfIterations,
                    members:            vm.filterNumberOfMembers,
                    'without-curator':  vm.filterWithoutCurator,
                    'external-curator': vm.filterExternalCurator,
                    'i-am-a-curator':   vm.filterIAmACurator,
                    programs:           vm.filterPrograms,
                    search:             vm.filterText,
                };
            },
        },
        methods: {
            load: function () {
                this.loadTotalNumberOfProjects();
                this.loadNumberOfCuratorsAndStudents();
            },
            loadTotalNumberOfProjects: async function () {
                try {
                    const responseData = await datasource.getNumberOfWorkspaces(this.filterYear, this.filterTerm);

                    this.totalNum = responseData.amount;
                }
                catch {
                    this.totalNum = null;
                }
            },
            loadNumberOfCuratorsAndStudents: async function () {
                try {
                    const responseData = await datasource.getUserRoleStat(this.filters);
                    this.numberOfCurators = responseData.numberOfCurators;
                    this.numberOfStudents = responseData.numberOfStudents;
                    this.showUserRoleStat = true;
                }
                catch {
                    this.showUserRoleStat = false;
                    this.numberOfCurators = null;
                    this.numberOfStudents = null;
                }
            },
        },
        created: function () {
            if (!Number.isNaN(this.filterYear) && !Number.isNaN(this.filterTerm)) {
                this.load();
            }
        },
        watch: {
            filters: function () {
                this.load();
            },
        },
    }
</script>

<style lang="less" scoped>
.projects-counters {
    min-height: 34px;
}

.projects-counters__actions {
    display: inline-flex;
    align-items: center;
    gap: 10px;
}

.projects-counters__bulk-actions,
.projects-counters__view-switcher {
    display: inline-flex;
    align-items: center;
    gap: 8px;
}

.projects-counters__bulk-action {
    height: 34px;
    padding: 0 14px;
    border: 1px solid #4ca7ff;
    border-radius: 4px;
    background: #4ca7ff;
    color: #fff;
    font-size: 14px;
}

.projects-counters__bulk-action:hover {
    background: #fff;
    color: #4ca7ff;
}

.projects-counters__view-button {
    display: inline-flex;
    align-items: center;
    justify-content: center;
    width: 24px;
    height: 24px;
    padding: 0;
    border: 0;
    background: transparent;
}

.projects-counters__view-icon {
    width: 14px;
    height: 14px;
    background-color: #787c85;
    mask-repeat: no-repeat;
    mask-position: center;
    mask-size: contain;
}

.projects-counters__view-button--active .projects-counters__view-icon {
    background-color: #4ca7ff;
}

.projects-counters__view-icon--tile {
    mask-image: url("@/assets/img/tileView.svg");
}

.projects-counters__view-icon--list {
    mask-image: url("@/assets/img/listView.svg");
}
</style>
