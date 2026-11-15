<template>
    <div class="filters">
        <FilterGroup
            v-if="!isExternal"
            title="Статус проекта"
            :isExpanded="true"
        >
            <ul class="list-unstyled">
                <li>
                    <CustomChoice
                        v-model="filterStatus"
                        type="radio"
                        :option-value="projectStatusActive"
                    >
                        Активный
                    </CustomChoice>
                </li>
                <li>
                    <CustomChoice
                        v-model="filterStatus"
                        type="radio"
                        :option-value="projectStatusClosed"
                    >
                        Завершенный
                    </CustomChoice>
                </li>
                <li>
                    <CustomChoice
                        v-model="filterStatus"
                        type="radio"
                        :option-value="projectStatusAny"
                    >
                        Все
                    </CustomChoice>
                </li>
            </ul>
        </FilterGroup>

        <FilterGroup
            title="Учебный год и семестр"
            :collapsable="true"
            :isExpanded="true"
        >
            <select
                class="custom-select filter-edu-year"
                v-model="filterEduYear"
            >
                <option disabled>Фильтр по году</option>
                <option
                    :value="null"
                    :disabled="$route.query.semester"
                >
                    Все периоды
                </option>
                <option
                    v-for="year in years"
                    :key="year"
                    :value="year"
                >
                    {{ getEduYearTitle(year) }}
                </option>
            </select>
            <ul class="list-unstyled filter-edu-term">
                <li>
                    <CustomChoice
                        v-model="filterEduTerm"
                        type="radio"
                        :option-value="semesterAutumn"
                        :disabled="!filterEduYear"
                    >
                        Осенний
                    </CustomChoice>
                </li>
                <li>
                    <CustomChoice
                        v-model="filterEduTerm"
                        type="radio"
                        :option-value="semesterSpring"
                        :disabled="!filterEduYear"
                    >
                        Весенний
                    </CustomChoice>
                </li>
                <li>
                    <CustomChoice
                        v-model="filterEduTerm"
                        type="radio"
                        :option-value="null"
                    >
                        Учебный год
                    </CustomChoice>
                </li>
            </ul>
        </FilterGroup>

        <FilterGroup
            v-if="isExternal"
            title="Статус проекта"
            :isExpanded="true"
        >
            <ul class="list-unstyled">
                <li>
                    <CustomChoice
                        v-model="filterExternalStatus"
                        type="radio"
                        :option-value="true"
                    >
                        Оценен
                    </CustomChoice>
                </li>
                <li>
                    <CustomChoice
                        v-model="filterExternalStatus"
                        type="radio"
                        :option-value="false"
                    >
                        Ждет оценку
                    </CustomChoice>
                </li>
                <li>
                    <CustomChoice
                        v-model="filterExternalStatus"
                        type="radio"
                        :option-value="'all'"
                    >
                        Все
                    </CustomChoice>
                </li>
            </ul>
        </FilterGroup>

        <FilterGroup
            v-if="!isExternal"
            title="Отзывы УрФУ"
            :isExpanded="true"
        >
            <ul class="list-unstyled">
                <li>
                    <CustomChoice
                        v-model="filterHasUrfuFeedback"
                        type="radio"
                        :option-value="true"
                    >
                        Получен
                    </CustomChoice>
                </li>
                <li>
                    <CustomChoice
                        v-model="filterHasUrfuFeedback"
                        type="radio"
                        :option-value="false"
                    >
                        Не получен
                    </CustomChoice>
                </li>
                <li>
                    <CustomChoice
                        v-model="filterHasUrfuFeedback"
                        type="radio"
                        option-value="all"
                    >
                        Все
                    </CustomChoice>
                </li>
            </ul>
        </FilterGroup>

        <FilterGroup
            v-if="!isExternal"
            title="Отзывы партнеров"
            :isExpanded="true"
        >
            <ul class="list-unstyled">
                <li>
                    <CustomChoice
                        v-model="filterHasPartnerFeedback"
                        type="radio"
                        :option-value="true"
                    >
                        Получен
                    </CustomChoice>
                </li>
                <li>
                    <CustomChoice
                        v-model="filterHasPartnerFeedback"
                        type="radio"
                        :option-value="false"
                    >
                        Не Получен
                    </CustomChoice>
                </li>
                <li>
                    <CustomChoice
                        v-model="filterHasPartnerFeedback"
                        type="radio"
                        :option-value="'all'"
                    >
                        Все
                    </CustomChoice>
                </li>
            </ul>
        </FilterGroup>

        <FilterGroup
            title="Назначение защит"
            :isExpanded="true"
        >
            <ul class="list-unstyled">
                <li>
                    <CustomChoice
                        v-model="filterHasProtection"
                        type="radio"
                        :option-value="true"
                    >
                        Назначена
                    </CustomChoice>
                </li>
                <li>
                    <CustomChoice
                        v-model="filterHasProtection"
                        type="radio"
                        :option-value="false"
                    >
                        Не Назначена
                    </CustomChoice>
                </li>
                <li>
                    <CustomChoice
                        v-model="filterHasProtection"
                        type="radio"
                        :option-value="'all'"
                    >
                        Все
                    </CustomChoice>
                </li>
            </ul>
        </FilterGroup>

        <FilterGroup
            title="Обр. программа"
            :isExpanded="true"
        >
            <ul
                v-if="selectedPrograms.length > 0"
                class="list-unstyled filter-program"
            >
                <li
                    v-for="program in selectedPrograms"
                    :key="program.id"
                >
                    <CustomChoice
                        v-model="filterProgram"
                        type="checkbox"
                        :option-value="program.id"
                    >
                        {{ program.code }}<br />{{ program.title }}
                    </CustomChoice>
                </li>
            </ul>
        </FilterGroup>

        <button
            class="select-button"
            @click="handleOpenModal"
        >
            <img
                src="@/assets/img/plus-icon.svg"
                alt=""
            />Выбрать
        </button>

        <FilterGroup
            v-if="!isExternal"
            title="Партнёры"
            :isExpanded="true"
        >
            <ul
                v-if="selectedPartners.length > 0"
                class="list-unstyled filter-program"
            >
                <li
                    v-for="partner in selectedPartners"
                    :key="partner.id"
                >
                    <CustomChoice
                        v-model="filterCompany"
                        type="checkbox"
                        :option-value="partner.id"
                    >
                        {{ partner.title }}
                    </CustomChoice>
                </li>
            </ul>
        </FilterGroup>

        <button
            v-if="!isExternal"
            class="select-button"
            @click="handleOpenPartnersModal"
        >
            <img
                src="@/assets/img/plus-icon.svg"
                alt=""
            />Выбрать
        </button>

        <button
            class="clear-filter-button"
            @click="resetFilters"
            v-if="showClearFilterButton"
        >
            <img
                src="@/assets/img/close.svg"
                alt=""
            />Очистить фильтры
        </button>
    </div>
</template>

<script>
    import _ from 'lodash';
    import { mapStores } from 'pinia';

    import { useUserStore } from '../../../stores/user-store';
    import {
        URL_PARAM_STATUS,
        URL_PARAM_PROGRAM,
        URL_PARAM_HAS_URFU_FEEDBACK,
        URL_PARAM_HAS_PROTECTION,
        URL_PARAM_HAS_FEEDBACK,
    } from '../../../services/project_filter';
    import { ROUTE_NAME_PROJECTS } from '../../../routing/route_name';
    import datasource from '../../../services/datasource';
    import projectStatus from '../../../constants/project-status';
    import semester from '../../../constants/semester';
    import toaster from '../../../services/toaster';
    import FilterGroup from './projects-menu-filter-group.vue';
    import ModalPrograms from './modal-programs.vue';
    import ModalPartners from './modal-partners.vue';
    import CustomChoice from '@/components/shared/forms/custom-choice.vue';

    const URL_PARAM_EDU_YEAR = 'edu_year';
    const URL_PARAM_EDU_TERM = 'edu_term';
    const URL_PARAM_HAS_PARTNER_FEEDBACK = 'has_partner_feedback';
    const URL_PARAM_COMPANY = 'company_id';

    export default {
        data: function () {
            return {
                projectStatusActive: projectStatus.active,
                projectStatusClosed: projectStatus.closed,
                projectStatusAny: projectStatus.any,
                semesterAutumn: semester.autumn,
                semesterSpring: semester.spring,
                years: [],
                programs: [],
                localSelectedPrograms: [],
                localSelectedPartners: [],
            };
        },
        computed: {
            ...mapStores(useUserStore),
            userRoles: vm => vm.userStore.user.roles,
            isAdmin: vm => vm.userStore.isAdmin,
            isROP: vm => vm.userRoles.isProgramHead,
            isAuditor: vm => vm.userRoles.isAuditor,
            isCurator: vm => !!(vm.userStore.user && vm.userStore.user.roles && vm.userStore.user.roles.isCurator),
            isExternal: vm => vm.userStore.user.roles.isExternal,

            filterStatus: {
                get: function () {
                    return this.$route.query[URL_PARAM_STATUS] || this.projectStatusAny;
                },
                set: function (value) {
                    this.setQueryParam(URL_PARAM_STATUS, value === this.projectStatusAny ? null : value);
                },
            },
            filterExternalStatus: {
                get: function () {
                    const value = this.$route.query[URL_PARAM_HAS_FEEDBACK]

                    if (!value) return 'all';
                    if (Array.isArray(value)) return 'all';

                    return value === 'true' || value === true;
                },
                set: function (value) {
                    this.setQueryParam(URL_PARAM_HAS_FEEDBACK, value === 'all' ? null : value);
                },
            },
            filterEduYear: {
                get: vm => vm.$route.query[URL_PARAM_EDU_YEAR]
                    ? parseInt(vm.$route.query[URL_PARAM_EDU_YEAR])
                    : null,
                set: function (value) {
                    this.setQueryParams({
                        [URL_PARAM_EDU_YEAR]: value,
                        [URL_PARAM_EDU_TERM]: value ? this.filterEduTerm : null,
                    });
                },
            },
            filterEduTerm: {
                get: vm => vm.$route.query[URL_PARAM_EDU_TERM] ? parseInt(vm.$route.query[URL_PARAM_EDU_TERM]) : null,
                set: function (value) {
                    if (this.filterEduYear) {
                        this.setQueryParam(URL_PARAM_EDU_TERM, value);
                    }
                },
            },
            filterHasUrfuFeedback: {
                get: function() {
                    const value = this.$route.query[URL_PARAM_HAS_URFU_FEEDBACK]

                    if (!value) return 'all';
                    if (Array.isArray(value)) return 'all';

                    return value === 'true' || value === true;
                },
                set: function (value) {
                    this.setQueryParam(URL_PARAM_HAS_URFU_FEEDBACK, value === 'all' ? null : value);
                },
            },
            filterHasPartnerFeedback: {
                get: function() {
                    const value = this.$route.query[URL_PARAM_HAS_PARTNER_FEEDBACK];

                    if (!value) return 'all';
                    if (Array.isArray(value)) return 'all';

                    return value === 'true' || value === true;
                },
                set: function (value) {
                    this.setQueryParam(URL_PARAM_HAS_PARTNER_FEEDBACK, value === 'all' ? null : value);
                },
            },
            filterHasProtection: {
                get: function() {
                    const value = this.$route.query[URL_PARAM_HAS_PROTECTION]

                    if (!value) return 'all';
                    if (Array.isArray(value)) return 'all';

                    return value === 'true' || value === true;
                },
                set: function (value) {
                    this.setQueryParam(URL_PARAM_HAS_PROTECTION, value === 'all' ? null : value);
                },
            },
            filterProgram: {
                get: function () {
                    const value = this.$route.query[URL_PARAM_PROGRAM];
                    if (value) {
                        return Array.isArray(value) ? value : [value];
                    } else {
                        return [];
                    }
                },
                set: function (value) {
                    this.setQueryParam(URL_PARAM_PROGRAM, value);
                    this.selectedPrograms = value.map(id => this.programs?.find(p => String(p.id) === String(id)))
                        .filter(Boolean);
                },
            },
            selectedPrograms: {
                get() {
                    if (this.localSelectedPrograms && this.localSelectedPrograms.length > 0) {
                        return this.localSelectedPrograms;
                    }

                    const programIds = this.filterProgram;
                    if (!programIds.length) return [];
                
                    return programIds
                        .map(id => this.programs?.find(p => String(p.id) === String(id)))
                        .filter(Boolean);
                },
                set(programs) {
                
                    this.localSelectedPrograms = programs;
                
                    const programIds = programs.map(p => String(p.id));
                    setTimeout(() => this.setQueryParam('program',  programIds), 300);
                },
            },
            filterCompany: {
                get: function () {
                    const value = this.$route.query[URL_PARAM_COMPANY];
                    if (value) {
                        return Array.isArray(value) ? value : [value];
                    } else {
                        return [];
                    }
                },
                set: function (value) {
                    this.setQueryParam(URL_PARAM_COMPANY, value);
                    this.selectedPartners = value.map(id => this.localSelectedPartners?.find(p => String(p.id) === String(id)))
                        .filter(Boolean);
                },
            },
            selectedPartners: {
                get() {
                    return this.localSelectedPartners || [];
                },
                set(partners) {
                    this.localSelectedPartners = partners;

                    const partnerIds = partners.map(p => String(p.id));
                    setTimeout(() => this.setQueryParam(URL_PARAM_COMPANY, partnerIds), 300);
                },
            },
            showClearFilterButton: function () {
                const query = this.$route.query;

                return Boolean(
                    query[URL_PARAM_STATUS] ||
                        query[URL_PARAM_EDU_YEAR] ||
                        query[URL_PARAM_EDU_TERM] ||
                        query[URL_PARAM_HAS_FEEDBACK] ||
                        query[URL_PARAM_HAS_URFU_FEEDBACK] ||
                        query[URL_PARAM_HAS_PARTNER_FEEDBACK] ||
                        query[URL_PARAM_HAS_PROTECTION] ||
                        query[URL_PARAM_PROGRAM] ||
                        query[URL_PARAM_COMPANY]
                );
            },
        },
        methods: {
            getEduYearTitle: function (year) {
                return year + '/' + Number(year + 1);
            },
            setQueryParams(params){
                const queryParams = {...this.$route.query};

                Object.entries(params).forEach(([name, value]) => {
                    const isEmptyArray = Array.isArray(value) && value.length === 0;

                    if (
                        value === undefined ||
                        value === null ||
                        value === '' ||
                        isEmptyArray
                    ) {
                        delete queryParams[name];
                    } else {
                        queryParams[name] = value;
                    }
                });

                this.$router.push({
                    name: ROUTE_NAME_PROJECTS,
                    query: queryParams,
                });
            },
            setQueryParam: function (name, value) {
                this.setQueryParams({
                    [name]: value,
                })
            },
            handleOpenModal: function () {
                const vm = this;
                vm.$modals.open(ModalPrograms, {
                    programs: vm.programs,
                    selectedPrograms: vm.selectedPrograms,
                    updateSelectedPrograms: (programs) => {
                        vm.selectedPrograms = programs;
                    },
                });
            },
            handleOpenPartnersModal: function () {
                const vm = this;

                vm.$modals.open(ModalPartners, {
                    selectedPartners: vm.selectedPartners,
                    updateSelectedPartners: (partners) => {
                        vm.selectedPartners = partners;
                    },
                });
            },
            resetFilters: function () {
                this.localSelectedPrograms = [];
                this.localSelectedPartners = [];

                this.$router.push({
                    name: ROUTE_NAME_PROJECTS,
                    query: {},
                });
            },
        },
        created: async function () {
            const vm = this;
            try {
                const dto = await datasource.getPeriods();
                const periods = dto.periods;

                // выведем массив уникальных учебных годов
                vm.years = _.sortedUniq(_.sortBy(_.map(periods, x => x.year)));

                const queryParams = {...this.$route.query};

                this.$router.push({
                    name: ROUTE_NAME_PROJECTS,
                    query: queryParams,
                });
            }
            catch {
                toaster.error('Не удалось получить данные');
            }

            try {
                vm.programs = await datasource.getEducationalPrograms();
            }
            catch {
                toaster.error('Не удалось получить данные');
            }
        },
    
        components: {
            FilterGroup,
            CustomChoice,
        },
    }
</script>

<style lang="less" scoped>
    .filters {
        border: 0 none;
        margin: 0;
        padding: 32px 28px 32px 32px;

        ul > li {
            padding: 0;
            margin-top: 12px;

            &:first-child {
                margin-top: 0;
            }
        }

        label {
            font-weight: 400;
            font-size: 14px;
            line-height: 18px;
            color: #c4c4c4;
        }

        .filter-edu-year,
        .filter-program-search {
            margin-bottom: 18px;
        }

        .filter-program {
            max-height: 300px;
            overflow: hidden auto;
            scrollbar-width: thin;
            scrollbar-color: #c4c4c4 #222;

            @supports selector(::-webkit-scrollbar) {
                &::-webkit-scrollbar {
                    width: 6px;
                }

                &::-webkit-scrollbar-track {
                    background-color: #222;
                }

                &::-webkit-scrollbar-button {
                    display: none;
                }

                &::-webkit-scrollbar-thumb {
                    background-color: #c4c4c4;
                }
            }
        }
    }

    .select-button {
        margin-top: 20px;
        background-color: #ededed;
        padding: 10px 14px;
        height: calc(2.394rem + 2px);
        width: 95%;
        border-radius: 4px;
        font-size: 14px;
        display: flex;
        align-items: center;
        justify-content: center;
        gap: 8px;
    }

    .clear-filter-button {
        margin-top: 20px;
        background-color: #ededed;
        padding: 10px 14px;
        height: calc(2.394rem + 2px);
        width: 95%;
        border-radius: 4px;
        font-size: 14px;
        display: flex;
        align-items: center;
    }

    .clear-filter-button:hover {
        opacity: 0.8;
    }

    .clear-filter-button img {
        margin-bottom: 1px;
        margin-right: 5px;
        width: 10px;
        height: 16px;
    }
</style>