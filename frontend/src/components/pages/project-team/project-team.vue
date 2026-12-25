<template>
    <div>
        <PageTitle title="Команда управления">
            <button class="btn btn-primary" @click="inviteExpert()" v-if="!(loading || loadingFailed) && canInviteExperts"><font-awesome-icon icon="plus" />Пригласить эксперта</button>
        </PageTitle>

        <Loader :isLoading="loading" :hasFailed="loadingFailed">
            <div class="card team-table mb-3">
                <Scrollable :horizontal="true">
                    <table>
                        <colgroup>
                            <col />
                            <col style="width: 24%;" />
                            <col style="width: 12%;" />
                            <col style="width: 12%;" />
                            <col style="width: 12%;" />
                            <col style="width: 12%;" v-if="hasGitLab" />
                        </colgroup>
                        <thead>
                            <tr>
                                <th>Имя</th>
                                <th>Роль</th>
                                <th>Организация</th>
                                <th>Email</th>
                                <th>Телефон</th>
                                <th v-if="hasGitLab">Роль в GitLab</th>
                            </tr>
                        </thead>
                        <tbody v-if="customer">
                            <tr>
                                <td>
                                    <div class="d-flex justify-content-start align-items-center gap-2">
                                        <UserAvatar :user="customer" />
                                        <span class="text-nowrap">{{ customer.fullname }}</span>
                                    </div>
                                </td>
                                <td data-label="Роль">Заказчик</td>
                                <td data-label="Организация">{{ customer.organization }}</td>
                                <td data-label="Email"><a :href="'mailto:' + customer.contacts.email" v-if="customer.contacts.email">{{ customer.contacts.email }}</a></td>
                                <td data-label="Телефон" class="text-nowrap">{{ customer.contacts.phone }}</td>
                                <td v-if="hasGitLab"></td>
                            </tr>
                        </tbody>
                        <tbody v-if="0 < experts.length">
                            <tr v-for="(expert, i) in experts" :key="i">
                                <td>
                                    <div class="d-flex justify-content-start align-items-center gap-2">
                                        <UserAvatar :user="expert" />
                                        <span class="text-nowrap">{{ expert.fullname }}</span>
                                    </div>
                                </td>
                                <td data-label="Роль">Эксперт</td>
                                <td data-label="Организация">{{ expert.organization }}</td>
                                <td data-label="Email"><a :href="'mailto:' + expert.contacts.email" v-if="expert.contacts.email">{{ expert.contacts.email }}</a></td>
                                <td data-label="Телефон" class="text-nowrap">{{ expert.contacts.phone }}</td>
                                <td v-if="hasGitLab"></td>
                            </tr>
                        </tbody>
                        <tbody v-for="(thematicGroup, i) in thematicGroups" :key="i">
                            <tr v-if="thematicGroup.curator !== null">
                                <td>
                                    <div class="d-flex justify-content-start align-items-center gap-2">
                                        <UserAvatar :user="thematicGroup.curator" />
                                        <span class="text-nowrap">{{ thematicGroup.curator.fullname }}</span>
                                    </div>
                                </td>
                                <td data-label="Роль">
                                    <template v-if="(1 < thematicGroups.length) && thematicGroup.isMain">Главный куратор</template>
                                    <template v-else>Куратор</template>
                                    <p class="text-body-secondary" v-if="1 < thematicGroups.length">{{ thematicGroup.program.code }} {{ thematicGroup.program.title }}</p>
                                </td>
                                <td></td>
                                <td data-label="Email"><a :href="'mailto:' + thematicGroup.curator.contacts.email" v-if="thematicGroup.curator.contacts.email">{{ thematicGroup.curator.contacts.email }}</a></td>
                                <td data-label="Телефон" class="text-nowrap">{{ thematicGroup.curator.contacts.phone }}</td>
                                <td data-label="Роль в GitLab" v-if="hasGitLab">{{ gitLabAccessLevels[thematicGroup.curator.gitlabAccessLevelId] }}</td>
                            </tr>
                        </tbody>
                    </table>
                </Scrollable>
            </div>
        </Loader>

        <PageTitle title="Команда проекта">
            <button class="btn btn-danger" @click="unlockTeam()" v-if="isTeamLocked && canUnlockTeam">
                <font-awesome-icon icon="lock-open" /> Разблокировать команду
            </button>

            <button class="btn btn-primary" :disabled="isGitLabSyncInProgress" @click="createGitLab()" v-if="!(loading || loadingFailed) && canCreateGitLab && !hasGitLab"><font-awesome-icon icon="plus" />Создать проект в GitLab</button>
        </PageTitle>

        <Loader :isLoading="loading" :hasFailed="loadingFailed">
            <Card class="gitlab-link mb-3" v-if="hasGitLab">
                <div class="d-flex justify-content-start align-items-center gap-3">
                    <img src="./gitlab-icon.svg" alt="GitLab" />
                    <a :href="gitLabGroupUrl" target="_blank">Перейти в проект <LinkArrow /></a>
                </div>
            </Card>

            <div v-for="(thematicGroup, i) in thematicGroups" :key="i">
                <h3 class="mb-3" v-if="1 < thematicGroups.length">{{ thematicGroup.program.title }}</h3>

                <div class="card team-table mb-3">
                    <Scrollable :horizontal="true">
                        <table>
                            <colgroup>
                                <col />
                                <col style="width: 12%;" />
                                <col style="width: 12%;" />
                                <col style="width: 12%;" />
                                <col style="width: 12%;" />
                                <col style="width: 12%;" />
                                <col style="width: 12%;" />
                                <col style="width: 12%;" v-if="hasGitLab" />
                            </colgroup>
                            <thead>
                                <tr>
                                    <th>Имя</th>
                                    <th>Группа</th>
                                    <th>Роль в команде</th>
                                    <th>Компетентностная роль</th>
                                    <th>Email</th>
                                    <th>Телефон</th>
                                    <th v-if="hasGitLab">Роль в GitLab</th>
                                    <th>Сертификат</th>
                                </tr>
                            </thead>
                            <tbody>
                                <StudentTeam
                                    v-for="student in thematicGroup.students"
                                    :key="student.id"
                                    :student="student"
                                    :thematicGroup="thematicGroup"
                                    :changeRole="changeRole"
                                    :teamLeaderRoleAssigned="teamLeaderRoleAssigned"
                                    :administratorRoleAssigned="administratorRoleAssigned"
                                    :changeCompetencyRole="changeCompetencyRole"
                                    :hasGitLab="hasGitLab"
                                />
                            </tbody>
                        </table>
                    </Scrollable>
                </div>
            </div>
        </Loader>
    </div>
</template>

<script>
import { mapStores } from 'pinia';

import { useUserStore } from '../../../stores/user-store';
import { STUDENT_ROLE_DEFAULT, STUDENT_ROLE_ADMINISTRATOR, STUDENT_ROLE_TEAM_LEADER } from '../../../constants/student-role';
import eventBus, { USER_PROFILE_CHANGED } from '../../../services/event-bus';
import datasource from '../../../services/datasource';
import toaster from '../../../services/toaster';
import Card from '../../shared/card.vue';
import Loader from '../../shared/loader.vue';
import Scrollable from '../../shared/scrollable.vue';
import PageTitle from '../../shared/page-title.vue';
import UserAvatar from '../../shared/user-avatar.vue';
import LinkArrow from '../../shared/link-arrow.vue';
import InviteExpertModal from './invite-expert-modal.vue';
import StudentTeam from './project-student-team.vue'

const gitLabAccessLevels = {
    0: 'NoAccess',
    5: 'Minimal',
    10: 'Guest',
    20: 'Reporter',
    30: 'Developer',
    40: 'Maintainer',
    50: 'Owner',
};

const ACCESS_LEVEL_DEVELOPER = 30;
const ACCESS_LEVEL_MAINTAINER = 40;

export default {
    props: {
        workspaceId: String,
    },
    data: function () {
        return {
            loading: true,
            loadingFailed: false,
            customer: null,
            experts: [],
            thematicGroups: [],
            gitLabGroupUrl: null,
            canCreateGitLab: false,
            canInviteExperts: false,
            isTeamLocked: false,
            canUnlockTeam: false,
            STUDENT_ROLE_DEFAULT,
            STUDENT_ROLE_TEAM_LEADER,
            STUDENT_ROLE_ADMINISTRATOR,
            gitLabAccessLevels,
            isGitLabSyncInProgress: false,
        };
    },
    computed: {
        ...mapStores(useUserStore),
        teamLeaderRoleAssigned: function () {
            return this.thematicGroups.some(tgroup => tgroup.students.some(student => student.role === STUDENT_ROLE_TEAM_LEADER));
        },
        administratorRoleAssigned: function () {
            return this.thematicGroups.some(tgroup => tgroup.students.some(student => student.role === STUDENT_ROLE_ADMINISTRATOR));
        },
        isAdmin: vm => !!(vm.userStore.user && vm.userStore.user.roles && vm.userStore.user.roles.isAdmin),
        hasGitLab: vm => vm.gitLabGroupUrl !== null,
    },
    methods: {
        load: async function () {
            const vm = this;
            vm.loading = true;
            try {
                const responseData = await datasource.getTeam(vm.workspaceId);

                vm.customer = responseData.customer;
                vm.experts = responseData.experts;
                vm.thematicGroups = responseData.thematicGroups;
                vm.gitLabGroupUrl = responseData.gitLabGroupUrl;
                vm.canCreateGitLab = responseData.canCreateGitLab;
                vm.canInviteExperts = responseData.canInviteExperts;
                vm.isTeamLocked = responseData.isTeamLocked;
                vm.canUnlockTeam = responseData.canUnlockTeam;
                vm.loadingFailed = false;
            }
            catch {
                vm.loadingFailed = true;
            }
            finally {
                vm.loading = false;
            };
        },
        changeRole: async function (student, newRole) {
            const vm = this;
            try {
                const responseData = await datasource.updateRoleForParticipant(student.id, newRole);
                const updatedRole = responseData.role;

                student.role = updatedRole;

                if (vm.hasGitLab) {
                    const accessLevel = (updatedRole === STUDENT_ROLE_TEAM_LEADER) ? ACCESS_LEVEL_MAINTAINER : ACCESS_LEVEL_DEVELOPER;
                    await vm.changeGitLabAccessLevel(student, accessLevel);
                }
                toaster.success('Сохранение выполнено');
            }
            catch {
                toaster.error('Сохранение не выполнено');
                vm.load();
            }
        },
        changeCompetencyRole: async function (student, competencyBasedRole, thematicGroup, isNewRole = false) {
            const vm = this;
            const newRole = competencyBasedRole || null;
            try {
                const responseData = await datasource.updateCompetencyBasedRoleForParticipant(student.id, newRole);
                const updatedRole = responseData.role;

                student.competencyBasedRole = updatedRole;

                if (isNewRole && updatedRole) {
                    thematicGroup.competencyBasedRoles.push(updatedRole);
                    toaster.success(`Компетентностная роль «${updatedRole}» добавлена`);
                }
                else {
                    toaster.success('Сохранение выполнено');
                }

                return updatedRole;
            }
            catch {
                toaster.error('Сохранение не выполнено');
                vm.load();
                return null;
            }
        },
        changeGitLabAccessLevel: async function (student, accessLevel) {
            const vm = this;
            try {
                await datasource.changeGitUserAccessLevel(vm.workspaceId, student.userId, accessLevel);
                toaster.success('Сохранение выполнено');
            }
            catch {
                toaster.error('Сохранение не выполнено');
            }
            finally {
                vm.load();
            }
        },
        createGitLab: async function () {
            const vm = this;
            vm.isGitLabSyncInProgress = true;
            let success = false;
            try {
                await datasource.createGitRepository(vm.workspaceId);
                success = true;
            }
            catch (e) {
                console.error(e);
                toaster.error('Не удалось создать проект в GitLab');
            }
            finally {
                vm.isGitLabSyncInProgress = false;
            }

            if (success) {
                toaster.success('Проект в GitLab создан');
                vm.load();
            }
        },
        inviteExpert: function () {
            this.$modals.open(InviteExpertModal, {
                workspaceId: this.workspaceId,
            });
        },
        unlockTeam: async function () {
            const vm = this;
            let success = false;
            try {
                await datasource.unlockTeam(vm.workspaceId);
                success = true;
            }
            catch (e) {
                console.error(e);
                toaster.error('Не удалось выполнить операцию');
            }

            if (success) {
                toaster.success('Команда проекта разблокирована');
                vm.load();
            }
        },
        onUserProfileChanged: async function (eventData) {
            const vm = this;
            try {
                vm.thematicGroups.forEach(thematicGroup => {
                    if (thematicGroup.curator?.userId === eventData.id) {
                        thematicGroup.curator.contacts.email = eventData.emailAddress;
                        thematicGroup.curator.contacts.phone = eventData.phoneNumber;
                    }
                    thematicGroup.students.forEach(student => {
                        if (student.userId === eventData.id) {
                            student.contacts.email = eventData.emailAddress;
                            student.contacts.phone = eventData.phoneNumber;
                        }
                    });
                })
            } catch (e) {
                console.error('Не удалось обновить отображаемые данные');
                console.error(e);
            }
        },
    },
    created: function () {
        eventBus.on(USER_PROFILE_CHANGED, this.onUserProfileChanged);
        this.load();
    },
    unmounted: function () {
        eventBus.off(USER_PROFILE_CHANGED, this.onUserProfileChanged);
    },
    watch: {
        projectId: function () {
            this.load();
        },
    },
    components: {
        Card,
        Loader,
        PageTitle,
        Scrollable,
        UserAvatar,
        LinkArrow,
        StudentTeam,
    },
}
</script>

<style lang="less" scoped>
table {
    th {
        border-top: none;
    }

    select:disabled {
        color: #4e5155;
        background: #fff;
        border: transparent;
    }
}

@import url("@/styles/rules.less");

@media @mobile-version {
    .team-table {
        :deep(.h-scroll) {
            overflow: visible;
        }

        table,
        tbody,
        :deep(tr) {
            display: block;
        }

        colgroup {
            display: none;
        }

        thead {
            position: absolute;
            width: 1px;
            height: 1px;
            overflow: hidden;
            clip-path: inset(50%);
        }

        :deep(tr) {
            padding: 12px;
            border-bottom: 1px solid #e8e8e8;
        }

        :deep(td) {
            display: block;
            padding: 4px 0;
            border: 0;
            overflow-wrap: anywhere;
        }

        :deep(td:empty) {
            display: none;
        }

        :deep(td[data-label]) {
            display: grid;
            grid-template-columns: minmax(0, 40%) minmax(0, 1fr);
            align-items: baseline;
            gap: 8px;
        }

        :deep(td[data-label]:empty) {
            display: none;
        }

        :deep(td[data-label]::before) {
            content: attr(data-label);
            font-weight: 600;
            color: #4e5155;
        }

        :deep(.text-nowrap) {
            white-space: normal !important;
        }

        :deep(input),
        :deep(select) {
            min-width: 0;
            max-width: 100%;
        }
    }
}

@media (min-width: 1201px) {
    .team-table :deep(.team-certificate-link) {
        margin-inline-start: 28px;
    }
}
</style>
