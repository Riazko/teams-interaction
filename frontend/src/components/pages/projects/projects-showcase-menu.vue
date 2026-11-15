<template>
    <div class="filters">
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
                    :disabled="filterEduTerm"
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
            title="Обр. программа"
            :isExpanded="0 < filterProgram.length"
            v-if="isAdmin || isROP || isAuditor"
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
            v-if="isAdmin || isROP || isAuditor"
            class="select-button"
            @click="handleOpenModal"
        >
            <img
                src="@/assets/img/plus-icon.svg"
                alt=""
            />Выбрать
        </button>

        <FilterGroup
            title="СОЭК"
            :collapsable="true"
            :isExpanded="false"
            v-if="isROP || isAdmin || isAuditor"
        >
            <ul class="list-unstyled">
                <li>
                    <CustomChoice
                        v-model="filterExpertsScore"
                        type="checkbox"
                        option-value="60-79"
                    >
                        от 60 до 79 баллов
                    </CustomChoice>
                </li>
                <li>
                    <CustomChoice
                        v-model="filterExpertsScore"
                        type="checkbox"
                        option-value="80-100"
                    >
                        от 80 баллов
                    </CustomChoice>
                </li>
                <li>
                    <CustomChoice
                        v-model="filterExpertsScore"
                        type="checkbox"
                        option-value="0-100"
                    >
                        Все
                    </CustomChoice>
                </li>
            </ul>
        </FilterGroup>

        <FilterGroup
            v-if="isROP || isAdmin || isAuditor"
            title="Статус публикации"
            :collapsable="true"
        >
            <ul class="list-unstyled filter-edu-term">
                <li>
                    <CustomChoice
                        v-model="filterStatus"
                        type="radio"
                        option-value="all"
                    >
                        Все
                    </CustomChoice>
                </li>
                <li>
                    <CustomChoice
                        v-model="filterStatus"
                        type="radio"
                        option-value="draft"
                    >
                        Черновик
                    </CustomChoice>
                </li>
                <li>
                    <CustomChoice
                        v-model="filterStatus"
                        type="radio"
                        option-value="published"
                    >
                        Опубликовано
                    </CustomChoice>
                </li>
                <li>
                    <CustomChoice
                        v-model="filterStatus"
                        type="radio"
                        option-value="forbidden"
                    >
                        Публикация запрещена
                    </CustomChoice>
                </li>
                <li>
                    <CustomChoice
                        v-model="filterStatus"
                        type="radio"
                        option-value="customer"
                    >
                        На согласовании Заказчика
                    </CustomChoice>
                </li>
                <li>
                    <CustomChoice
                        v-model="filterStatus"
                        type="radio"
                        option-value="rop"
                    >
                        На согласовании РОПа
                    </CustomChoice>
                </li>
                <li>
                    <CustomChoice
                        v-model="filterStatus"
                        type="radio"
                        option-value="candidate"
                    >
                        Кандидат на витрину
                    </CustomChoice>
                </li>
            </ul>
        </FilterGroup>

        <FilterGroup
            title="По категории проекта"
            :collapsable="true"
            :isExpanded="false"
            v-if="isROP || isAdmin || isAuditor"
        >
            <ul class="list-unstyled">
                <li>
                    <CustomChoice
                        v-model="filterCategoryProject"
                        type="checkbox"
                        option-value="Социальный"
                    >
                        Социальный
                    </CustomChoice>
                </li>
                <li>
                    <CustomChoice
                        v-model="filterCategoryProject"
                        type="checkbox"
                        option-value="Цифровой"
                    >
                        Цифровой
                    </CustomChoice>
                </li>
                <li>
                    <CustomChoice
                        v-model="filterCategoryProject"
                        type="checkbox"
                        option-value="УМНОЦ"
                    >
                        УМНОЦ
                    </CustomChoice>
                </li>
                <li>
                    <CustomChoice
                        v-model="filterCategoryProject"
                        type="checkbox"
                        option-value="ESG"
                    >
                        ESG
                    </CustomChoice>
                </li>
            </ul>
        </FilterGroup>

        <FilterGroup
            title="Уровень сложности"
            :collapsable="true"
            v-if="isROP || isAdmin || isAuditor"
        >
            <select
                class="custom-select"
                v-model="filterDifficultyLevel"
            >
                <option :value="null">Все варианты</option>
                <option value="A">A</option>
                <option value="B">B</option>
                <option value="C">C</option>
            </select>
        </FilterGroup>

        <FilterGroup
            title="Эксперт/внешний куратор"
            :collapsable="true"
            :isExpanded="false"
            v-if="isROP || isAdmin || isAuditor"
        >
            <ul class="list-unstyled">
                <li>
                    <CustomChoice
                        v-model="filterExpert"
                        type="checkbox"
                        :option-value="true"
                    >
                        Эксперт
                    </CustomChoice>
                </li>
                <li>
                    <CustomChoice
                        v-model="filterCurator"
                        type="checkbox"
                        :option-value="true"
                    >
                        Внешний куратор
                    </CustomChoice>
                </li>
            </ul>
        </FilterGroup>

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
        URL_PARAM_STATUS, URL_PARAM_EDU_YEAR, URL_PARAM_SEMESTER,
        URL_PARAM_NUMBER_OF_ITERATIONS, URL_PARAM_NUMBER_OF_STUDENTS,
        URL_PARAM_PROGRAM, URL_PARAM_PROGRAM_ID,
        URL_PARAM_CATEGORY,
        URL_PARAM_CURATOR,
        URL_PARAM_EXPERT,
        URL_PARAM_EXPERTS_SCORE,
        URL_PARAM_DIFFICULTY_LEVEL,
        URL_PARAM_CUSTOMER,
    } from '../../../services/project_filter';
    import { ROUTE_NAME_PROJECTS } from '../../../routing/route_name';

    import datasource from '../../../services/datasource';
    import projectStatus from '../../../constants/project-status';
    import semester from '../../../constants/semester';
    import toaster from '../../../services/toaster';
    import FilterGroup from './projects-menu-filter-group.vue';
    import debounce from 'lodash/debounce';
    import ModalPrograms from './modal-programs.vue';
    import CustomChoice from '@/components/shared/forms/custom-choice.vue';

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
                filteredPrograms: [],
                program_id: '',
                searchCustomer: this.$route.query[URL_PARAM_CUSTOMER],
                searchProgram: '',
                defaultProgram: [],
                localSelectedPrograms: [],
            };
        },
        computed: {
            ...mapStores(useUserStore),
            userRoles: vm => vm.userStore.user.roles,
            isAdmin: vm => vm.userRoles.isAdmin,
            isROP: vm => vm.userRoles.isProgramHead,
            isStudent: vm=> vm.userRoles.isStudent,
            isCurator: vm => vm.userRoles.isCurator,
            isAuditor: vm => vm.userRoles.isAuditor,
            showClearFilterButton: vm => vm.$route.query.category || vm.$route.query.has_experts || 
                vm.$route.query.external_curator || vm.$route.query.experts_score || vm.$route.query.difficulty_level || 
                vm.$route.query.customer_org || vm.$route.query.status || vm.searchProgram || vm.$route.query.year ||
                vm.$route.query.semester || (vm.$route.query.program && !vm.compareArrays(vm.defaultProgram, vm.$route.query.program)),

            filterStatus: {
                get: vm => vm.$route.query[URL_PARAM_STATUS],
                set: function (value) {
                    this.setQueryParam(URL_PARAM_STATUS, value);
                    localStorage.setItem('filter-showcase-status', value)
                },
            },
            filterEduYear: {
                get: vm => vm.$route.query[URL_PARAM_EDU_YEAR] || null,
                set: function (value) {
                    this.setQueryParam(URL_PARAM_EDU_YEAR, value);
                },
            },
            filterDifficultyLevel: {
                get: vm => vm.$route.query[URL_PARAM_DIFFICULTY_LEVEL] || null,
                set: function (value) {
                    this.setQueryParam(URL_PARAM_DIFFICULTY_LEVEL, value);
                },
            },
            filterEduTerm: {
                get: vm => vm.$route.query[URL_PARAM_SEMESTER] || null,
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
            filterCategoryProject: {
                get: function () {
                    var value = this.$route.query[URL_PARAM_CATEGORY];
                    if (value) {
                        return Array.isArray(value) ? value : [value];
                    } else {
                        return [];
                    }
                },
                set: function (value) {
                    this.setQueryParam(URL_PARAM_CATEGORY, value);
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
            filterCurator: {
                get: vm => vm.$route.query[URL_PARAM_CURATOR] || false,
                set: function (value) {
                    this.setQueryParam(URL_PARAM_CURATOR, value);
                },
            },
            filterExpert: {
                get: vm => vm.$route.query[URL_PARAM_EXPERT] || false,
                set: function (value) {
                    this.setQueryParam(URL_PARAM_EXPERT, value);
                },
            },
            filterExpertsScore: {
                get: vm => {
                    var value = vm.$route.query[URL_PARAM_EXPERTS_SCORE];
                    if (value) {
                        return Array.isArray(value) ? value : [value];
                    } else {
                        return [];
                    }
                },
                set: function (value) {
                    this.setQueryParam(URL_PARAM_EXPERTS_SCORE, value);
                },
            },
            filterProgram: {
                get: vm => {
                    var value = vm.$route.query[URL_PARAM_PROGRAM];
                    if (value) {
                        return Array.isArray(value) ? value : [value];
                    } else {
                        return [];
                    }
                },
                set: function (value) {
                    this.setQueryParam(URL_PARAM_PROGRAM, value);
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
                },
            },
            filterProgramId: {
                get: vm => vm.$route.query[URL_PARAM_PROGRAM_ID],
                set: function (value) {
                    this.setQueryParam(URL_PARAM_PROGRAM_ID, value);
                    localStorage.setItem('filter-showcase-program-id', value)
                },
            },
        },
        methods: {
            resetFilters: function() {
                const queryParams = {...this.$route.query}
                const filterToKeep = ['program']
                Object.keys(queryParams).forEach((key) => {
                    if(!filterToKeep.includes(key)) {
                        delete queryParams[key]
                    }
                });

                this.localSelectedPrograms = [];
                this.filterProgram = [];
            
                if(this.isAdmin) {
                    delete queryParams['program']
                }else{
                    queryParams[URL_PARAM_PROGRAM] = ''; 
                }

                this.searchCustomer = ''
                this.searchProgram = ''
                this.handleProgramSearch('')

                this.$router.push({
                    name: ROUTE_NAME_PROJECTS,
                    query: queryParams,
                })
            },
            getEduYearTitle: function (year) {
                return year + '/' + Number(year + 1);
            },
            setQueryParam: function (name, value) {
                const queryParams = { ...this.$route.query };
                if (value) {
                    queryParams[name] = value;
                } else {
                    delete queryParams[name];
                }

                this.$router.push({
                    name: ROUTE_NAME_PROJECTS,
                    query: queryParams,
                });
            },
            handleProgramSearch(name) {
                this.filteredPrograms = this.programs.filter(program =>
                    program.title.toLowerCase().includes(name.toLowerCase()) || program.code.toLowerCase().includes(name.toLowerCase())
                );
            },
            handleCustomerSearch: debounce(function(name) {
                this.setQueryParam(URL_PARAM_CUSTOMER, name);
            }, 500),
            compareArrays: function(arr1, arr2) {
                if (arr1.length !== arr2.length) return false;

                const sortedArr1 = [...arr1].sort()
                const sortedArr2 = [...arr2].sort()

                return sortedArr1.every((value, index) => value.toString() === sortedArr2[index].toString())
            },
            handleOpenModal: function () {
                const vm = this;
                vm.$modals.open(ModalPrograms, {
                    programs: vm.programs,
                    selectedPrograms: [...vm.selectedPrograms],
                    updateSelectedPrograms: (programs) => {
                        vm.selectedPrograms = programs;
                    },
                });
            },
        },
        created: async function () {
            const vm = this;
            try {
                const responseData = await datasource.getPeriods();

                // выведем массив уникальных учебных годов
                vm.years = _.sortedUniq(_.sortBy(_.map(responseData.periods, x => x.year)));

                const queryParams = { ...this.$route.query };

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
                this.filteredPrograms = this.programs

                const queryParams = { ...this.$route.query };
                const defaultProgram = await datasource.getMyEducationalPrograms();
                this.defaultProgram = defaultProgram.filter(id => vm.programs.some(program => program.id === id))

                if(!queryParams[URL_PARAM_PROGRAM] && !vm.isAdmin) {
                    this.setQueryParam(URL_PARAM_PROGRAM, this.defaultProgram);
                }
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

        input[type="radio"] {
            margin: 0 8px 0 0;
        }
    }

    .filter-edu-year,
    .filter-program-search {
        margin-bottom: 18px;
    }

    .filter-program {
        margin-top: 20px;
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
}

.disabled {
    opacity: 0.6;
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
</style>