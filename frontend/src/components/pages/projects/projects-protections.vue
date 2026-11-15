<template>
    <ProjectsStickyActions
        v-if="protectionsCount"
        class="projects-protections__summary"
    >
        <span>Команды: {{ protectionsCount }}</span>

        <button
            v-if="canAssignProtections && hasSelectedProjects"
            class="btn btn-primary"
            type="button"
            @click="openAssignProtectionsModal"
        >
            Назначение защиты
        </button>
    </ProjectsStickyActions>

    <div
        class="loading d-flex justify-content-center align-items-center"
        v-if="loading"
    >
        <Spinner />
    </div>

    <Alert v-if="!loading && (protectionsCount === 0)">Нет защит</Alert>

    <div
        v-if="protectionsCount"
        class="mb-3"
    >
        <div class="projects-container mb-3">
            <ProtectionsTableResolver
                :protections="protectionsItems"
                :selection-enabled="canAssignProtections"
                :selected-project-ids="selectedProjectIds"
                @feedback-saved="loadProtections"
                @selection-change="selectedProjectIds = $event"
            />
        </div>

        <ProjectsListPagination
            class="projects-protections__pagination"
            :count="protectionsCount"
            :model-value="pageNum"
            :page-size="countOnPage"
            @update:model-value="pageNum = $event"
            @update:page-size="onPageSizeChange"
        />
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
        URL_PARAM_STATUS,
        URL_PARAM_PROGRAM,
        URL_PARAM_SEARCH,
        URL_PARAM_HAS_FEEDBACK,
        URL_PARAM_HAS_PROTECTION,
        URL_PARAM_HAS_URFU_FEEDBACK,
    } from '../../../services/project_filter';

    import Alert from '../../shared/alert.vue';
    import Spinner from '../../shared/spinner.vue';
    import ProtectionsTableResolver from './protections-table-resolver.vue';
    import AssignProtectionsModal from './assign-protections-modal.vue';
    import ProjectsListPagination from './projects-list-pagination.vue';
    import ProjectsStickyActions from './projects-sticky-actions.vue';

    const URL_PARAM_EDU_YEAR = 'edu_year';
    const URL_PARAM_EDU_TERM = 'edu_term';
    const URL_PARAM_HAS_PARTNER_FEEDBACK = 'has_partner_feedback';
    const URL_PARAM_COMPANY = 'company_id';

    export default {
        data: function () {
            return {
                loading: true,
                countOnPage: 15,
                protectionsItems: [],
                protectionsCount: 0,
                pageNum: 1,
                showcaseTypes: [],
                isFilterChanging: false,
                selectedProjectIds: [],
            };
        },

        methods: {
            loadProtections: async function () {
                const vm = this;

                const urlParams = {
                    size: vm.countOnPage,
                    page: vm.pageNum,
                    ...vm.filters,
                };
                vm.loading = true;
                try {
                    const responseData = await datasource.getProtections(urlParams);

                    await delay.delay_ms(300);

                    vm.protectionsItems = responseData.items;
                    vm.protectionsCount = responseData.total;
                }
                catch {
                    vm.protectionsItems = [];
                    vm.protectionsCount = 0;
                    toaster.error('Не удалось получить данные');
                }
                finally {
                    vm.loading = false;
                    vm.selectedProjectIds = [];
                }
            },
            openAssignProtectionsModal: function () {
                this.$modals.open(AssignProtectionsModal, {
                    selectedProjectIds: this.selectedProjectIds,
                    onAssigned: this.loadProtections,
                });
            },
            onPageSizeChange: function (pageSize) {
                const nextPageSize = Number(pageSize);

                if (this.countOnPage === nextPageSize) {
                    return;
                }

                this.countOnPage = nextPageSize;

                if (this.pageNum === 1) {
                    this.loadProtections();
                    return;
                }

                this.pageNum = 1;
            },
        },
        computed: {
            ...mapStores(useUserStore),
            hasSelectedProjects: vm => vm.selectedProjectIds.length > 0,
            canAssignProtections: vm => {
                const roles = vm.userStore.user.roles || {};

                return !roles.isExternal
                    && (roles.isAdmin || roles.isCurator || roles.isProgramHead);
            },
            filterStatus: vm => vm.$route.query[URL_PARAM_STATUS] || null,
            filterYear: vm => vm.$route.query[URL_PARAM_EDU_YEAR] ? parseInt(vm.$route.query[URL_PARAM_EDU_YEAR]) : null,
            filterTerm: vm => vm.$route.query[URL_PARAM_EDU_TERM] ? parseInt(vm.$route.query[URL_PARAM_EDU_TERM]) : null,
            filterPrograms: vm => vm.$route.query[URL_PARAM_PROGRAM] || null,
            filterText: vm => vm.$route.query[URL_PARAM_SEARCH] || null,
            filterHasFeedback: vm => vm.$route.query[URL_PARAM_HAS_FEEDBACK] || null,
            filterHasUrfuFeedback: vm => vm.$route.query[URL_PARAM_HAS_URFU_FEEDBACK] || null,
            filterHasPartnerFeedback: vm => vm.$route.query[URL_PARAM_HAS_PARTNER_FEEDBACK] || null,
            filterHasProtection: vm => vm.$route.query[URL_PARAM_HAS_PROTECTION] || null,
            filterCompanies: vm => vm.$route.query[URL_PARAM_COMPANY] || null,
            filters: function () {
                const vm = this;

                return {
                    status: vm.filterStatus,
                    edu_year: vm.filterYear,
                    edu_term: vm.filterTerm,
                    search: vm.filterText,
                    program_id: vm.filterPrograms,
                    has_feedback: vm.filterHasFeedback,
                    has_urfu_feedback: vm.filterHasUrfuFeedback,
                    has_partner_feedback: vm.filterHasPartnerFeedback,
                    has_protection: vm.filterHasProtection,
                    company_id: vm.filterCompanies,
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
                    this.loadProtections();
                },
                deep: true,
            },
            pageNum: function () {
                if (!this.isFilterChanging) {
                    this.loadProtections();
                }
            },
        },
        created: function () {
            this.loadProtections();
        },
        mounted: function () {
            try {
                tracker.trackProtectionVisited(this.$keycloak.token);
            }
            catch (e) {
                console.error(e);
            }
        },
        components: {
            Alert,
            Spinner,
            ProtectionsTableResolver,
            ProjectsListPagination,
            ProjectsStickyActions,
        },
    }
</script>

<style lang="less" scoped>
.projects-protections__summary {
    display: flex;
    align-items: center;
    justify-content: space-between;
    min-height: 60px;
    padding: 8px 16px;
}

.projects-protections__pagination.projects-list-pagination {
    border-top: 1px solid #e9eaea;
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
