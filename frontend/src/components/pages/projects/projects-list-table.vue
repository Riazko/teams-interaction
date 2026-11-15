<template>
    <div class="projects-list-table">
        <div class="projects-list-table__scroll">
            <table>
                <thead>
                    <tr>
                        <th
                            v-if="selectionEnabled"
                            class="projects-list-table__checkbox-cell"
                        >
                            <input
                                type="checkbox"
                                :checked="allProjectsSelected"
                                :indeterminate.prop="isSelectionIndeterminate"
                                :disabled="selectableProjectIds.length === 0"
                                @change="selectAllProjects($event.target.checked)"
                            />
                        </th>
                        <th class="projects-list-table__number-cell">Номер проекта</th>
                        <th class="projects-list-table__title-cell">Название проекта</th>
                        <th>Команда</th>
                        <th>Заказчик</th>
                        <th>Куратор</th>
                        <th>Участники</th>
                        <th>Итерации</th>
                        <th>Кол-во участников</th>
                        <th>Статус</th>
                    </tr>
                </thead>
                <tbody>
                    <tr
                        v-for="project in projects"
                        :key="project.id"
                    >
                        <td
                            v-if="selectionEnabled"
                            class="projects-list-table__checkbox-cell"
                        >
                            <input
                                v-if="canSelectProject(project)"
                                type="checkbox"
                                :checked="isProjectSelected(project)"
                                @change="toggleProject(project, $event.target.checked)"
                            />
                        </td>
                        <td class="projects-list-table__number-cell">
                            <span>{{ getProjectNumber(project) }}</span>
                            <span
                                v-if="getProjectKindTitle(project)"
                                class="projects-list-table__project-kind"
                            >
                                {{ getProjectKindTitle(project) }}
                            </span>
                        </td>
                        <td class="projects-list-table__title-cell">
                            <router-link
                                :to="getProjectLink(project)"
                            >
                                <TwoLineTextTooltip
                                    class="projects-list-table__title-tooltip"
                                    :text="project.title || '—'"
                                />
                            </router-link>
                        </td>
                        <td>{{ getTeamTitle(project) }}</td>
                        <td>
                            <TwoLineTextTooltip :text="getCustomerTitle(project)" />
                        </td>
                        <td>{{ getCuratorTitle(project) }}</td>
                        <td>
                            <ProjectCalendarParticipantsPreview
                                :curator="getTeamLeader(project)"
                                :participants="getTeamParticipants(project)"
                                :open-modal-on-more-click="true"
                                :is-margin-after-curator="false"
                            />
                        </td>
                        <td class="projects-list-table__number-value">
                            <button
                                v-if="hasProjectIterations(project)"
                                class="projects-list-table__iterations-button"
                                type="button"
                                :aria-label="`Открыть итерации проекта ${getProjectNumber(project)}`"
                                @click="openProjectIterations(project)"
                            >
                                {{ formatValue(project.numberOfIterations) }}
                            </button>
                            <span v-else>{{ formatValue(project.numberOfIterations) }}</span>
                        </td>
                        <td class="projects-list-table__number-value-participants">{{ formatValue(project.numberOfStudents) }}</td>
                        <td>
                            <span
                                class="projects-list-table__status"
                                :class="{ 'projects-list-table__status--completed': !project.isActive }"
                            >
                                {{ project.isActive ? 'Активный' : 'Завершенный' }}
                            </span>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>

        <ProjectsListPagination
            class="projects-list-table__pagination"
            :count="projectsCount"
            :model-value="pageNum"
            :page-size="pageSize"
            @update:model-value="$emit('update:pageNum', $event)"
            @update:page-size="$emit('update:pageSize', $event)"
        />
    </div>
</template>

<script>
    import navigation from '../../../routing/navigation';
    import { getInitials } from '../../../services/format_text';
    import {
        STUDENT_ROLE_TEAM_LEADER,
    } from '../../../constants/student-role';

    import ProjectCalendarParticipantsPreview from '../project-calendar/project-calendar-participants-preview.vue';
    import TwoLineTextTooltip from '../../shared/two-line-text-tooltip.vue';
    import ProjectsListPagination from './projects-list-pagination.vue';
    import ProjectIterationsModal from './project-iterations-modal.vue';

    const PROJECT_KIND_TITLE = {
        CORE: 'ОП',
        INTERPROGRAM: 'МП',
    };

    export default {
        props: {
            projects: {
                type: Array,
                default: () => [],
            },
            selectionEnabled: {
                type: Boolean,
                default: true,
            },
            projectsCount: Number,
            pageNum: Number,
            pageSize: Number,
        },
        emits: ['selection-change', 'update:pageNum', 'update:pageSize'],
        data: function () {
            return {
                selectedProjectIds: [],
            };
        },
        computed: {
            onlyCustomer: vm => vm.$root?.user?.roles?.isCustomer && Object.values(vm.$root?.user?.roles).filter(item => item).length === 1,
            allProjectsSelected: function () {
                return this.selectableProjectIds.length > 0
                    && this.selectableProjectIds.every(id => this.selectedProjectIds.includes(id));
            },
            isSelectionIndeterminate: function () {
                return this.selectedProjectIds.length > 0 && !this.allProjectsSelected;
            },
            selectableProjectIds: vm => vm.projects
                .filter(project => vm.canSelectProject(project))
                .map(project => vm.getProjectId(project))
                .filter(id => id !== null),
        },
        methods: {
            canSelectProject: function (project) {
                return project.isActive === true
                    && project.permissions?.canCreateIterations === true;
            },
            getProjectId: function (project) {
                return project.id || project.projectInstanceId || null;
            },
            getProjectLink: function (project) {
                return this.onlyCustomer
                    ? `${this.getProjectId(project)}/feedback`
                    : navigation.getRouterLinkToAboutPage(this.getProjectId(project));
            },
            getProjectNumber: function (project) {
                return project.passportNumber || '—';
            },
            getProjectKindTitle: function (project) {
                return PROJECT_KIND_TITLE[project.projectKind] || '';
            },
            getTeamTitle: function (project) {
                const number = project.instanceNumber || project.projectInstanceNumber;

                return number ? `№ ${number}` : '—';
            },
            getCustomerTitle: function (project) {
                const name = project.customerPersonName || project.customerName;
                const organization = project.customerOrganizationName || project.customerOrgTitle;

                if (!name) {
                    return organization || '—';
                }

                return organization ? `${name} (${organization})` : name;
            },
            getCuratorTitle: function (project) {
                const name = project.mainCurator?.fullname
                    || project.mainCurator?.name
                    || project.curatorName;

                return name ? getInitials(name) : '—';
            },
            getTeamLeader: function (project) {
                const leader = (project.students || []).find(student =>
                    student.role === STUDENT_ROLE_TEAM_LEADER
                );

                return leader ? this.normalizeParticipant(leader) : null;
            },
            getTeamParticipants: function (project) {
                return (project.students || [])
                    .filter(student =>
                        student.role !== STUDENT_ROLE_TEAM_LEADER
                    )
                    .map(this.normalizeParticipant);
            },
            normalizeParticipant: function (student) {
                return {
                    ...student,
                    userId: student.userId || student.id,
                    fullname: student.fullname || student.name,
                    photo: student.photo || student.avatarUrl,
                };
            },
            formatValue: function (value) {
                return value ?? '—';
            },
            hasProjectIterations: function (project) {
                return Number(project.numberOfIterations) > 0;
            },
            openProjectIterations: function (project) {
                const instanceId = this.getProjectId(project);

                if (!this.hasProjectIterations(project) || instanceId === null) {
                    return;
                }

                this.$modals.open(ProjectIterationsModal, {
                    instanceId,
                });
            },
            isProjectSelected: function (project) {
                return this.selectedProjectIds.includes(this.getProjectId(project));
            },
            selectAllProjects: function (checked) {
                this.selectedProjectIds = checked ? [...this.selectableProjectIds] : [];
                this.emitSelectionChange();
            },
            toggleProject: function (project, checked) {
                const projectId = this.getProjectId(project);

                if (projectId === null || !this.canSelectProject(project)) {
                    return;
                }

                if (checked && !this.selectedProjectIds.includes(projectId)) {
                    this.selectedProjectIds = [...this.selectedProjectIds, projectId];
                } else if (!checked) {
                    this.selectedProjectIds = this.selectedProjectIds.filter(id => id !== projectId);
                }

                this.emitSelectionChange();
            },
            resetSelection: function () {
                this.selectedProjectIds = [];
                this.emitSelectionChange();
            },
            emitSelectionChange: function () {
                this.$emit('selection-change', [...this.selectedProjectIds]);
            },
        },
        watch: {
            projects: function () {
                this.resetSelection();
            },
            selectionEnabled: function (value) {
                if (!value) {
                    this.resetSelection();
                }
            },
        },
        components: {
            ProjectCalendarParticipantsPreview,
            TwoLineTextTooltip,
            ProjectsListPagination,
        },
    };
</script>

<style lang="less" scoped>
    .projects-list-table {
        position: relative;
        width: 100%;
        color: #45474b;

        table {
            width: 100%;
            min-width: 1360px;
            border-collapse: collapse;
        }

        th,
        td {
            height: 60px;
            padding: 0 12px;
            border-bottom: 1px solid #e9eaea;
            vertical-align: middle;
            font-size: 14px;
            line-height: 20px;
            text-align: left;
        }

        th {
            height: 64px;
            background-color: #fafafa;
            font-weight: 700;
        }

        &__scroll {
            overflow-x: auto;
            border: 1px solid #e9eaea;
            border-radius: 1px 1px 0 0;
            background-color: #fff;
        }

        tbody tr:last-child td {
            border-bottom: 0;
        }

        input[type="checkbox"] {
            position: relative;
            width: 18px;
            height: 18px;
            margin: 0;
            border: 1px solid #d9dde3;
            border-radius: 3px;
            appearance: none;
            background: #fff;
            cursor: pointer;
        }

        input[type="checkbox"]:checked {
            border-color: #4ca7ff;
            background: #4ca7ff;
        }

        input[type="checkbox"]:checked::after {
            content: "";
            position: absolute;
            left: 5px;
            top: 2px;
            width: 6px;
            height: 10px;
            border: solid #fff;
            border-width: 0 2px 2px 0;
            transform: rotate(45deg);
        }

        input[type="checkbox"]:indeterminate {
            border-color: #4ca7ff;
            background: #4ca7ff;
        }

        input[type="checkbox"]:indeterminate::after {
            content: "";
            position: absolute;
            left: 4px;
            top: 8px;
            width: 8px;
            height: 2px;
            background: #fff;
        }

        input[type="checkbox"]:disabled {
            border-color: #e1e3e6;
            background: #f4f5f6;
            cursor: default;
        }

        &__checkbox-cell {
            width: 42px;
            min-width: 42px;
        }

        &__number-cell {
            width: 170px;
            min-width: 170px;
            white-space: nowrap;
        }

        &__title-cell {
            width: 330px;
            min-width: 330px;
        }

        &__project-kind {
            color: #fb799e;

            &::before {
                content: "|";
                margin: 0 6px;
                color: #45474b;
            }
        }

        &__number-value {
            text-align: center;
        }

        &__status {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            min-height: 22px;
            padding: 4px 10px;
            border-radius: 20px;
            color: #1c5fc8;
            background-color: #d6e9ff;
            font-size: 12px;
            font-weight: 700;
            white-space: nowrap;

            &--completed {
                color: #fff;
                background-color: #787c85;
            }
        }

        &__iterations-button {
            padding: 0;
            border: 0;
            color: #0066d6;
            background: transparent;
            cursor: pointer;

            &:hover,
            &:focus-visible {
                text-decoration: underline;
            }
        }
    }

    .projects-list-table__title-tooltip {
        color: #0066d6;
        transition: color 0.2s ease;

        &:hover {
            color: #2684f5;
        }
    }

    .projects-list-pagination {
        position: sticky;
        bottom: 0;
        z-index: 5;
    }

    .projects-list-table__pagination.projects-list-pagination {
        border-top: 1px solid #e9eaea;
        margin-top: 16px;
    }
</style>
