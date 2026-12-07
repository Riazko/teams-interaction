<template>
    <tr>
        <td>
            <div class="d-flex justify-content-start align-items-center gap-2">
                <UserAvatar :user="student" />
                <span class="text-nowrap">{{ student.fullname }}</span>
            </div>
        </td>
        <td data-label="Группа">{{ student.groupName }}</td>
        <td data-label="Роль в команде">
            <select class="custom-select" :value="student.role" @input="changeRole(student, $event.target.value)" v-if="thematicGroup?.permissions.canChangeRole">
                <option :value="null">Не выбрано</option>
                <option v-if="student.role == STUDENT_ROLE_TEAM_LEADER || !teamLeaderRoleAssigned" :value="STUDENT_ROLE_TEAM_LEADER">{{ STUDENT_ROLE_TEAM_LEADER }}</option>
                <option v-if="student.role == STUDENT_ROLE_ADMINISTRATOR || !administratorRoleAssigned" :value="STUDENT_ROLE_ADMINISTRATOR">{{ STUDENT_ROLE_ADMINISTRATOR }}</option>
                <option :value="STUDENT_ROLE_DEFAULT">{{ STUDENT_ROLE_DEFAULT }}</option>
            </select>
            <span v-else>{{ student.role }}</span>
        </td>
        <td data-label="Компетентностная роль">
            <div class="competency-role-selector" ref="competencyRoleSelector" v-if="thematicGroup.permissions.canChangeCompetencyBasedRole">
                <input
                    class="custom-select competency-role-selector__input"
                    ref="competencyRoleInput"
                    v-model="competencyRoleSearch"
                    type="text"
                    placeholder="Введите роль для поиска"
                    autocomplete="off"
                    :aria-expanded="isCompetencyRoleDropdownOpen"
                    aria-haspopup="listbox"
                    v-tooltip:top="{
                        content: 'Введите роль для поиска. Для создания нажмите кнопку «Добавить роль».',
                        trigger: 'focus',
                    }"
                    @focus="handleCompetencyRoleFocus"
                    @input="handleCompetencyRoleInput"
                    @keydown.enter.prevent="selectFirstMatchingRole"
                    @keydown.esc.prevent="closeCompetencyRoleDropdown"
                />
                <font-awesome-icon class="competency-role-selector__arrow" icon="angle-down" />
                <Teleport to="body">
                    <div
                        class="competency-role-selector__dropdown"
                        ref="competencyRoleDropdown"
                        v-if="isCompetencyRoleDropdownOpen"
                        role="listbox"
                        :style="competencyRoleDropdownStyle"
                    >
                        <button
                            class="competency-role-selector__option"
                            type="button"
                            v-for="competencyBasedRole in filteredCompetencyBasedRoles"
                            :key="competencyBasedRole"
                            @mousedown.prevent="selectCompetencyRole(competencyBasedRole)"
                        >
                            {{ competencyBasedRole }}
                        </button>
                        <div class="competency-role-selector__empty" v-if="competencyRoleSearch.trim() && !filteredCompetencyBasedRoles.length">
                            <span>Ничего не найдено</span>
                        </div>
                        <button
                            class="competency-role-selector__add"
                            type="button"
                            :disabled="!canAddCompetencyRole"
                            @mousedown.prevent="addCompetencyRole"
                        >
                            Добавить роль <img src="../../../assets/img/plus-thin-icon.svg" alt="" />
                        </button>
                    </div>
                </Teleport>
            </div>
            <span v-else>{{ student.competencyBasedRole }}</span>
        </td>
        <td data-label="Email"><a :href="'mailto:' + student.contacts.email" v-if="student.contacts.email">{{ student.contacts.email }}</a></td>
        <td data-label="Телефон" class="text-nowrap">{{ student.contacts.phone }}</td>
        <td data-label="Роль в GitLab" v-if="hasGitLab">
            <select class="custom-select" :value="student.gitlabAccessLevelId" @input="changeGitLabAccessLevel(student, $event.target.value)" v-if="thematicGroup.permissions.canChangeCompetencyBasedRole">
                <option :value="20">Reporter</option>
                <option :value="30">Developer</option>
                <option :value="40">Maintainer</option>
            </select>
            <span v-else>{{ gitLabAccessLevels[student.gitlabAccessLevelId] }}</span>
        </td>
        <td data-label="Сертификат">
            <a v-if="certificateId && isCertificateVisible" :href="`${certificateHost}/certificate/${certificateId}`" class="team-certificate-link" target="_blank" v-tooltip:bottom="'Скачать'">
                <img src="../../../assets/img/download_sertificate.svg" alt="" />
            </a>
        </td>
    </tr>
    <tr v-if="(thematicGroup.curator === null) && (thematicGroup.students.length === 0)">
        <td :colspan="hasGitLab ? 7 : 6">Список участников пуст</td>
    </tr>
</template>

<script>
import { mapStores } from 'pinia';

import { useUserStore } from '../../../stores/user-store';
import { useWorkspaceStore } from '../../../stores/workspace-store';
import { STUDENT_ROLE_DEFAULT, STUDENT_ROLE_ADMINISTRATOR, STUDENT_ROLE_TEAM_LEADER } from '../../../constants/student-role';
import datasource from '../../../services/datasource';
import { certificateHost } from '../../../constants/config';
import UserAvatar from '../../shared/user-avatar.vue';

const gitLabAccessLevels = {
    0: 'NoAccess',
    5: 'Minimal',
    10: 'Guest',
    20: 'Reporter',
    30: 'Developer',
    40: 'Maintainer',
    50: 'Owner',
};

export default {
    props: {
        workspaceId: String,
        student: Object,
        teamLeaderRoleAssigned: Boolean,
        administratorRoleAssigned: Boolean,

        changeRole: Function,
        changeCompetencyRole: Function,
        changeGitLabAccessLevel: Function,

        hasGitLab: Boolean,

        thematicGroup: Object,
    },
    data: function () {
        return {
            loading: true,
            loadingFailed: false,
            customer: null,
            experts: [],
            gitLabGroupUrl: null,
            canCreateGitLab: false,
            canInviteExperts: false,
            STUDENT_ROLE_DEFAULT,
            STUDENT_ROLE_TEAM_LEADER,
            STUDENT_ROLE_ADMINISTRATOR,
            gitLabAccessLevels,
            isGitLabSyncInProgress: false,
            certificateHost: certificateHost,
            certificateId: null,
            competencyRoleSearch: this.student.competencyBasedRole || '',
            isCompetencyRoleDropdownOpen: false,
            isCompetencyRoleSaving: false,
            competencyRoleDropdownStyle: {},
        };
    },
    computed: {
        ...mapStores(useUserStore, useWorkspaceStore),
        isCertificateVisible: vm => vm.userStore.user.roles.isAdmin || vm.workspaceStore.roles.isCurator || vm.workspaceStore.roles.isProgramHead || (vm.student.userId === vm.userStore.user.id),
        filteredCompetencyBasedRoles: function () {
            const search = this.normalizeCompetencyRole(this.competencyRoleSearch);

            return this.thematicGroup.competencyBasedRoles.filter(role => this.normalizeCompetencyRole(role).includes(search));
        },
        canAddCompetencyRole: function () {
            const search = this.normalizeCompetencyRole(this.competencyRoleSearch);

            return !!search && !this.filteredCompetencyBasedRoles.length;
        },
    },
    watch: {
        'student.competencyBasedRole': function (role) {
            if (!this.isCompetencyRoleDropdownOpen) {
                this.competencyRoleSearch = role || '';
            }
        },
    },
    methods: {
        downloadCertificate: async function (id) {
            try {
                const payload = await datasource.downloadCertificate(id)
                this.certificateId = payload.id
            }
            catch {
                // console.error(e);
            }
        },
        normalizeCompetencyRole: function (role) {
            return (role || '').trim().toLocaleLowerCase();
        },
        handleCompetencyRoleFocus: function () {
            this.openCompetencyRoleDropdown();
            this.setCompetencyRoleTooltipEnabled(true, true);
        },
        handleCompetencyRoleInput: function () {
            const isSearchEmpty = !this.competencyRoleSearch.trim();

            this.openCompetencyRoleDropdown();
            this.setCompetencyRoleTooltipEnabled(isSearchEmpty, isSearchEmpty);
        },
        setCompetencyRoleTooltipEnabled: function (isEnabled, show = false) {
            const tooltip = this.$refs.competencyRoleInput?.$tippy;

            if (!tooltip) {
                return;
            }

            if (isEnabled) {
                tooltip.enable();

                if (show) {
                    tooltip.show();
                }

                return;
            }

            tooltip.hide();
            tooltip.disable();
        },
        openCompetencyRoleDropdown: function () {
            if (!this.isCompetencyRoleDropdownOpen) {
                window.addEventListener('scroll', this.updateCompetencyRoleDropdownPosition, true);
                window.addEventListener('resize', this.updateCompetencyRoleDropdownPosition);
            }

            this.updateCompetencyRoleDropdownPosition();
            this.isCompetencyRoleDropdownOpen = true;
        },
        hideCompetencyRoleDropdown: function () {
            window.removeEventListener('scroll', this.updateCompetencyRoleDropdownPosition, true);
            window.removeEventListener('resize', this.updateCompetencyRoleDropdownPosition);
            this.$refs.competencyRoleInput?.$tippy?.hide();
            this.$refs.competencyRoleInput?.$tippy?.enable();
            this.isCompetencyRoleDropdownOpen = false;
        },
        closeCompetencyRoleDropdown: function () {
            this.hideCompetencyRoleDropdown();
            this.competencyRoleSearch = this.student.competencyBasedRole || '';
        },
        updateCompetencyRoleDropdownPosition: function () {
            const selector = this.$refs.competencyRoleSelector;

            if (!selector) {
                return;
            }

            const bounds = selector.getBoundingClientRect();
            const width = Math.min(Math.max(bounds.width, 220), window.innerWidth - 16);
            const left = Math.max(8, Math.min(bounds.left, window.innerWidth - width - 8));
            const spaceBelow = window.innerHeight - bounds.bottom - 8;
            const showAbove = spaceBelow < 240 && bounds.top > spaceBelow;

            this.$refs.competencyRoleInput?.$tippy?.setProps({
                placement: showAbove ? 'bottom' : 'top',
            });

            this.competencyRoleDropdownStyle = {
                left: `${left}px`,
                width: `${width}px`,
                maxHeight: `${Math.max(0, Math.min(240, showAbove ? bounds.top - 8 : spaceBelow))}px`,
                ...(showAbove ? { bottom: `${window.innerHeight - bounds.top + 2}px` } : { top: `${bounds.bottom + 2}px` }),
            };
        },
        selectCompetencyRole: async function (competencyBasedRole) {
            if (this.isCompetencyRoleSaving || competencyBasedRole === this.student.competencyBasedRole) {
                this.closeCompetencyRoleDropdown();
                return;
            }

            this.isCompetencyRoleSaving = true;
            this.hideCompetencyRoleDropdown();
            await this.changeCompetencyRole(this.student, competencyBasedRole, this.thematicGroup);
            this.competencyRoleSearch = this.student.competencyBasedRole || '';
            this.isCompetencyRoleSaving = false;
        },
        selectFirstMatchingRole: function () {
            if (this.filteredCompetencyBasedRoles.length) {
                this.selectCompetencyRole(this.filteredCompetencyBasedRoles[0]);
            }
        },
        addCompetencyRole: async function () {
            if (!this.canAddCompetencyRole || this.isCompetencyRoleSaving) {
                return;
            }

            const competencyBasedRole = this.competencyRoleSearch.trim();

            this.isCompetencyRoleSaving = true;
            this.hideCompetencyRoleDropdown();
            await this.changeCompetencyRole(this.student, competencyBasedRole, this.thematicGroup, true);
            this.competencyRoleSearch = this.student.competencyBasedRole || '';
            this.isCompetencyRoleSaving = false;
        },
        handleDocumentClick: function (event) {
            if (this.isCompetencyRoleDropdownOpen
                && !this.$refs.competencyRoleSelector.contains(event.target)
                && !this.$refs.competencyRoleDropdown.contains(event.target)) {
                this.closeCompetencyRoleDropdown();
            }
        },
    },
    mounted() {
        this.downloadCertificate(this.student.studentId);
        document.addEventListener('click', this.handleDocumentClick);
    },
    beforeUnmount() {
        this.hideCompetencyRoleDropdown();
        document.removeEventListener('click', this.handleDocumentClick);
    },
    components: {
        UserAvatar,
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

.competency-role-selector {
    position: relative;

    &__input {
        width: 100%;
        padding-right: 2.25rem;
    }

    &__arrow {
        position: absolute;
        top: 50%;
        right: 0.75rem;
        pointer-events: none;
        transform: translateY(-50%);
    }

    &__dropdown {
        position: fixed;
        z-index: 1050;
        overflow-y: auto;
        border: 1px solid #e2e5e9;
        border-radius: 2px;
        background-color: #fff;
        box-shadow: 0 4px 12px rgb(0 0 0 / 12%);
    }

    &__option,
    &__add {
        display: block;
        width: 100%;
        padding: 8px 12px;
        border: 0;
        background: transparent;
        color: #4e5155;
        font: inherit;
        text-align: left;

        &:hover,
        &:focus {
            background-color: #f5f7fa;
            outline: none;
        }
    }

    &__option + &__option {
        border-top: 1px solid #e2e5e9;
    }

    &__empty {
        display: flex;
        flex-direction: column;
        color: #a9aaac;
    }

    &__empty span {
        padding: 8px 12px;
    }

    &__add {
        display: flex;
        align-items: center;
        gap: 8px;
        border-top: 1px solid #e2e5e9;
        color: #0d6efd;

        &:disabled {
            cursor: not-allowed;
            opacity: 0.5;
        }
    }
}
</style>
