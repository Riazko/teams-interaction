<template>
    <div class="filters">
        <FilterGroup title="Состояние проекта" :collapsable="false">
            <ul class="list-unstyled">
                <li><label class="custom-radio-button"><input type="radio" v-model="filterStatus" :value="projectStatusActive" /><span class="label-text">Активный</span></label></li>
                <li><label class="custom-radio-button"><input type="radio" v-model="filterStatus" :value="projectStatusClosed" /><span class="label-text">Завершенный</span></label></li>
                <li><label class="custom-radio-button"><input type="radio" v-model="filterStatus" :value="projectStatusAny" /><span class="label-text">Все</span></label></li>
            </ul>
        </FilterGroup>

        <FilterGroup title="Учебный год и семестр" :collapsable="false">
            <select class="custom-select filter-edu-year" v-model="filterEduYear">
                <option :value="null" disabled>Фильтр по году</option>
                <option v-for="year in years" :key="year" :value="year">{{ getEduYearTitle(year) }}</option>
            </select>
            <ul class="list-unstyled filter-edu-term">
                <li><label class="custom-radio-button"><input type="radio" v-model="filterEduTerm" :value="semesterAutumn" /><span class="label-text">Осенний</span></label></li>
                <li><label class="custom-radio-button"><input type="radio" v-model="filterEduTerm" :value="semesterSpring" /><span class="label-text">Весенний</span></label></li>
            </ul>
        </FilterGroup>

        <FilterGroup title="Количество итераций" :isExpanded="0 < filterNumberOfIterations.length" v-if="isAdmin || isCurator || isROP || isAuditor">
            <ul class="list-unstyled">
                <li><label class="custom-checkbox"><input type="checkbox" v-model="filterNumberOfIterations" value="0" /><span class="label-text">0</span></label></li>
                <li><label class="custom-checkbox"><input type="checkbox" v-model="filterNumberOfIterations" value="1" /><span class="label-text">1</span></label></li>
                <li><label class="custom-checkbox"><input type="checkbox" v-model="filterNumberOfIterations" value="2" /><span class="label-text">2</span></label></li>
                <li><label class="custom-checkbox"><input type="checkbox" v-model="filterNumberOfIterations" value="3-and-more" /><span class="label-text">3 и более</span></label></li>
            </ul>
        </FilterGroup>

        <FilterGroup title="Количество участников" :isExpanded="0 < filterNumberOfStudents.length" v-if="isAdmin || isCurator || isROP || isAuditor">
            <ul class="list-unstyled">
                <li><label class="custom-checkbox"><input type="checkbox" v-model="filterNumberOfStudents" value="1" /><span class="label-text">1</span></label></li>
                <li><label class="custom-checkbox"><input type="checkbox" v-model="filterNumberOfStudents" value="2" /><span class="label-text">2</span></label></li>
                <li><label class="custom-checkbox"><input type="checkbox" v-model="filterNumberOfStudents" value="3-7" /><span class="label-text">3-7</span></label></li>
                <li><label class="custom-checkbox"><input type="checkbox" v-model="filterNumberOfStudents" value="8-and-more" /><span class="label-text">более 7</span></label></li>
            </ul>
        </FilterGroup>

        <FilterGroup title="Куратор" :isExpanded="filterWithoutCurator || filterExternalCurator || filterIAmACurator" v-if="isAdmin || isROP || isAuditor">
            <ul class="list-unstyled">
                <li><label class="custom-checkbox"><input type="checkbox" v-model="filterWithoutCurator" /><span class="label-text">Без куратора</span></label></li>
                <li><label class="custom-checkbox"><input type="checkbox" v-model="filterExternalCurator" /><span class="label-text">Внешний куратор</span></label></li>
                <li><label class="custom-checkbox"><input type="checkbox" v-model="filterIAmACurator" /><span class="label-text">Мои проекты</span></label></li>
            </ul>
        </FilterGroup>

        <FilterGroup title="Обр. программа" :isExpanded="0 < filterProgram.length" v-if="isAdmin || isROP || isAuditor">
            <ul v-if="selectedPrograms.length > 0" class="list-unstyled filter-program">
                <li v-for="program in selectedPrograms" :key="program.id">
                    <label class="custom-checkbox"><input type="checkbox" v-model="filterProgram" :value="program.id" />
                        <span class="label-text">{{ program.code }}<br />{{ program.title }}</span>
                    </label>
                </li>
            </ul>
        </FilterGroup>

        <button v-if="isAdmin || isROP || isAuditor" class="select-button" @click="handleOpenModal">
            <img src="@/assets/img/plus-icon.svg" alt="" />Выбрать
        </button>

        <button class="clear-filter-button" @click="resetFilters" v-if="showClearFilterButton">
            <img src="@/assets/img/close.svg" alt="" />Очистить фильтры
        </button>
    </div>
</template>

<script>
import _ from 'lodash';
import { mapStores } from 'pinia';

import { useUserStore } from '../../../stores/user-store';
import {
    URL_PARAM_STATUS, URL_PARAM_EDU_YEAR, URL_PARAM_SEMESTER,
    URL_PARAM_NUMBER_OF_ITERATIONS, URL_PARAM_NUMBER_OF_STUDENTS,
    URL_PARAM_WITHOUT_CURATOR, URL_PARAM_EXTERNAL_CURATOR, URL_PARAM_I_AM_A_CURATOR,
    URL_PARAM_PROGRAM,
} from '../../../services/project_filter';
import { ROUTE_NAME_PROJECTS } from '../../../routing/route_name';
import datasource from '../../../services/datasource';
import projectStatus from '../../../constants/project-status';
import semester from '../../../constants/semester';
import toaster from '../../../services/toaster';
import FilterGroup from './projects-menu-filter-group.vue';
import ModalPrograms from './modal-programs.vue';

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
            defaultProjectStatus: projectStatus.active,
            defaultEduYear: null,
            defaultEduTerm: null,
        };
    },
    computed: {
        ...mapStores(useUserStore),
        userRoles: vm => vm.userStore.user.roles,
        isAdmin: vm => vm.userStore.isAdmin,
        isROP: vm => vm.userRoles.isProgramHead,
        isAuditor: vm => vm.userRoles.isAuditor,
        isCurator: vm => !!(vm.userStore.user && vm.userStore.user.roles && vm.userStore.user.roles.isCurator),

        filterStatus: {
            get: vm => vm.$route.query[URL_PARAM_STATUS],
            set: function (value) {
                this.setQueryParam(URL_PARAM_STATUS, value);
            },
        },
        filterEduYear: {
            get: vm => parseInt(vm.$route.query[URL_PARAM_EDU_YEAR]),
            set: function (value) {
                this.setQueryParam(URL_PARAM_EDU_YEAR, value);
            },
        },
        filterEduTerm: {
            get: vm => parseInt(vm.$route.query[URL_PARAM_SEMESTER]),
            set: function (value) {
                this.setQueryParam(URL_PARAM_SEMESTER, value);
            },
        },
        filterNumberOfIterations: {
            get: function () {
                var value = this.$route.query[URL_PARAM_NUMBER_OF_ITERATIONS];
                if (value) {
                    return Array.isArray(value) ? value : [value];
                } else {
                    return [];
                }
            },
            set: function (value) {
                this.setQueryParam(URL_PARAM_NUMBER_OF_ITERATIONS, value);
            },
        },
        filterNumberOfStudents: {
            get: function () {
                var value = this.$route.query[URL_PARAM_NUMBER_OF_STUDENTS];
                if (value) {
                    return Array.isArray(value) ? value : [value];
                } else {
                    return [];
                }
            },
            set: function (value) {
                this.setQueryParam(URL_PARAM_NUMBER_OF_STUDENTS, value);
            },
        },
        filterWithoutCurator: {
            get: vm => vm.$route.query[URL_PARAM_WITHOUT_CURATOR] || false,
            set: function (value) {
                this.setQueryParam(URL_PARAM_WITHOUT_CURATOR, value);
            },
        },
        filterExternalCurator: {
            get: vm => vm.$route.query[URL_PARAM_EXTERNAL_CURATOR] || false,
            set: function (value) {
                this.setQueryParam(URL_PARAM_EXTERNAL_CURATOR, value);
            },
        },
        filterIAmACurator: {
            get: vm => vm.$route.query[URL_PARAM_I_AM_A_CURATOR] || false,
            set: function (value) {
                this.setQueryParam(URL_PARAM_I_AM_A_CURATOR, value);
            },
        },
        filterProgram: {
            get: function () {
                var value = this.$route.query[URL_PARAM_PROGRAM];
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
                setTimeout(() => this.setQueryParam(URL_PARAM_PROGRAM, programIds), 300);
            }
        },
        showClearFilterButton: function () {
            const query = this.$route.query;

            return Boolean(
                query[URL_PARAM_NUMBER_OF_ITERATIONS] ||
                query[URL_PARAM_NUMBER_OF_STUDENTS] ||
                query[URL_PARAM_WITHOUT_CURATOR] ||
                query[URL_PARAM_EXTERNAL_CURATOR] ||
                query[URL_PARAM_I_AM_A_CURATOR] ||
                query[URL_PARAM_PROGRAM] ||
                query[URL_PARAM_STATUS] !== this.defaultProjectStatus ||
                Number(query[URL_PARAM_EDU_YEAR]) !== this.defaultEduYear ||
                Number(query[URL_PARAM_SEMESTER]) !== this.defaultEduTerm
            );
        },
    },
    methods: {
        getEduYearTitle: function (year) {
            return year + "/" + Number(year + 1);
        },
        setQueryParam: function (name, value) {
            const queryParams = {...this.$route.query};

            const isEmptyArray = Array.isArray(value) && value.length === 0;

            if (
                value === undefined ||
                value === null ||
                value === false ||
                value === '' ||
                isEmptyArray
            ) {
                delete queryParams[name];
            } else {
                queryParams[name] = value;
            }

            this.$router.push({
                name: ROUTE_NAME_PROJECTS,
                query: queryParams,
            });
        },
        handleOpenModal: function () {
            const vm = this;
            vm.$modals.open(ModalPrograms, {
                programs: vm.programs,
                selectedPrograms: vm.selectedPrograms,
                updateSelectedPrograms: (programs) => {
                    vm.selectedPrograms = programs;
                }
            });
        },
        resetFilters: function () {
            this.localSelectedPrograms = [];

            this.$router.push({
                name: ROUTE_NAME_PROJECTS,
                query: {
                    [URL_PARAM_STATUS]: this.defaultProjectStatus,
                    [URL_PARAM_EDU_YEAR]: this.defaultEduYear,
                    [URL_PARAM_SEMESTER]: this.defaultEduTerm,
                },
            });
        },
    },
    created: async function () {
        const vm = this;
        try {
            const dto = await datasource.getPeriods();
            const periods = dto.periods;
            const current = dto.current;

            this.defaultEduYear = current.year;
            this.defaultEduTerm = current.term;

            // выведем массив уникальных учебных годов
            vm.years = _.sortedUniq(_.sortBy(_.map(periods, x => x.year)));

            const queryParams = {...this.$route.query};

            // если в адресной строке не задан фильтр по статусу проекта, то задаем по умолчанию значение "активный"
            if (!queryParams[URL_PARAM_STATUS]) {
                queryParams[URL_PARAM_STATUS] = projectStatus.active;
            }

            // если в адресной строке не задан фильтр по учебному году, то задаем полученное из API значение по умолчанию
            if (!queryParams[URL_PARAM_EDU_YEAR]) {
                queryParams[URL_PARAM_EDU_YEAR] = current.year;
            }

            // если в адресной строке не задан фильтр по семестру, то задаем полученное из API значение по умолчанию
            if (!queryParams[URL_PARAM_SEMESTER]) {
                queryParams[URL_PARAM_SEMESTER] = current.term;
            }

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

            // input[type="radio"] {
            //     margin: 0 8px 0 0;
            // }
        }

        .filter-edu-year,
        .filter-program-search {
            margin-bottom: 18px;
        }

        .filter-program {
            max-height: 155px;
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

        .custom-radio-button {
            input[type="radio"] {
                position: absolute;
                z-index: -1;
                opacity: 0;
            }

            input[type="radio"] ~ .label-text::before {
                border-radius: 50%;
            }

            input[type="radio"]:checked ~ .label-text::before {
                border-color: #4ca7ff;
                background-color: #4ca7ff;
                background-image: url("data:image/svg+xml;charset=utf8,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 6 6'%3E%3Ccircle cx='3' cy='3' r='3' style='fill:%23fff'/%3E%3C/svg%3E");
                background-size: 35%;
            }
        }

        .custom-checkbox {
            input[type="checkbox"] {
                position: absolute;
                z-index: -1;
                opacity: 0;
            }

            input[type="checkbox"] ~ .label-text::before {
                border-radius: 0.25rem;
            }

            input[type="checkbox"]:checked ~ .label-text::before {
                border-color: #4ca7ff;
                background-color: #4ca7ff;
                background-image: url("data:image/svg+xml;charset=utf8,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 9.5 7.5'%3E%3Cpolyline points='0.75 4.35 4.18 6.75 8.75 0.75' style='fill:none;stroke:%23fff;stroke-linecap:round;stroke-linejoin:round;stroke-width:1.5px'/%3E%3C/svg%3E");
                background-size: 65%;
            }
        }

        .custom-radio-button,
        .custom-checkbox {
            .label-text::before {
                content: "";
                vertical-align: top;
                // border: 1px solid rgba(24,28,33,0.1);
                display: inline-block;
                width: 18px;
                height: 18px;
                pointer-events: none;
                user-select: none;
                user-select: none;
                user-select: none;
                user-select: none;
                background-color: #fff;
                background-position: center center;
                background-repeat: no-repeat;
                transition: all 0.2s;
                margin-right: 0.5rem;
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