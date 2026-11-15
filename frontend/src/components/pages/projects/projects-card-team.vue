<template>
    <div class="project-team" :class="{ 'inactive': inactive }">
        <div class="curator" v-if="curator">
            <UserAvatar :user="mapUserData(curator)" :inactive="inactive" />
            <div class="curator-info">
                <span class="label">Куратор <span v-if="curator.isExternal">от партнера</span><span v-else>проекта</span></span><br /><span>{{ curator.fullname }}</span>
            </div>
        </div>
        <div class="curator" v-else>
            <UserAvatarLetters value="?" :inactive="inactive" />
            <div class="curator-info">
                <span class="no-curator">Куратор не назначен</span>
            </div>
        </div>
        <div class="students">
            <p class="students-total text-nowrap"><span class="label">Всего участников:</span> {{ members.length }}</p>
            <div class="students-list">
                <div class="leader" v-if="chiefMember">
                    <UserAvatar :user="mapUserData(chiefMember)" :inactive="inactive" :highlight="true" v-tooltip:top="chiefMember.fullname" />
                </div>
                <div class="leader" v-if="adminMember">
                    <UserAvatar :user="mapUserData(adminMember)" :inactive="inactive" :highlight="true" v-tooltip:top="adminMember.fullname" />
                </div>
                <div class="normal" :title="member.fullname" v-for="member in displayedRegularMembers" :key="member.id">
                    <UserAvatar :user="mapUserData(member)" :inactive="inactive" v-tooltip:top="member.fullname" />
                </div>
                <UserAvatarLetters :value="'+' + numberOfHiddenMembers" :inactive="inactive" v-if="0 < numberOfHiddenMembers" @click="openModal()" class="icon-more-members" />
            </div>
        </div>
    </div>
</template>

<script>
const MAX_NUMBER_OF_DISPLAYED_MEMBERS = 6;
import { STUDENT_ROLE_ADMINISTRATOR, STUDENT_ROLE_TEAM_LEADER } from '../../../constants/student-role';
import UserAvatar from '../../shared/user-avatar.vue';
import UserAvatarLetters from '../../shared/user-avatar-letters.vue';
import MembersListModal from './projects-card-team-modal.vue';

export default {
    props: {
        curator: [Object, null],
        members: Array,
        inactive: Boolean,
    },
    data: function () {
        return {
            MAX_NUMBER_OF_DISPLAYED_MEMBERS,
        };
    },
    computed: {
        chiefMember: vm => vm.members.find(member => member.role === STUDENT_ROLE_TEAM_LEADER),
        adminMember: vm => vm.members.find(member => member.role === STUDENT_ROLE_ADMINISTRATOR),
        isChiefExists: vm => !!vm.chiefMember,
        isAdminExists: vm => !!vm.adminMember,
        numberOfDisplayedMembers: vm => MAX_NUMBER_OF_DISPLAYED_MEMBERS - (MAX_NUMBER_OF_DISPLAYED_MEMBERS < vm.members.length ? 1 : 0),
        numberOfDisplayedRegularMembers: vm => vm.numberOfDisplayedMembers - (vm.isChiefExists ? 1 : 0) - (vm.isAdminExists ? 1 : 0),
        displayedRegularMembers: vm => vm.members.filter(member => (member.role !== STUDENT_ROLE_TEAM_LEADER) && (member.role !== STUDENT_ROLE_ADMINISTRATOR)).slice(0, vm.numberOfDisplayedRegularMembers),
        numberOfHiddenMembers: vm => vm.members.length - vm.numberOfDisplayedMembers,
    },
    methods: {
        openModal: function () {
            this.$modals.open(MembersListModal, {
                members: this.members,
            });
        },
        mapUserData: function (userData) {
            return {
                ...userData,
                photo: userData.avatarUrl,
            };
        },
    },
    components: {
        UserAvatar,
        UserAvatarLetters,
    },
}
</script>

<style lang="less" scoped>
    @import url("@/styles/rules.less");
    @color-grey: #ADAEB0;

    .label {
        color: @color-grey;
    }

    .project-team {
        display: flex;
        flex-direction: row;
        justify-content: space-between;
        align-items: flex-end;

        @media @mobile-version-phone {
            flex-direction: column;
            align-items: flex-start;
        }

        &.inactive {
            color: @color-grey;

            .students .students-list .leader {
                border: 0 none;
            }
        }
    }

    .curator {
        display: flex;
        justify-content: flex-start;
        align-items: center;
        font-size: 14px;
        line-height: 22px;
        //padding-right: 10px;
        //min-width: 160px;

        .curator-info {
            margin-left: 8px;

            .no-curator {
                color: @color-grey;
            }
        }

        .label {
            font-size: 12px;
            line-height: 16px;
        }
    }

    .students {
        display: flex;
        flex-direction: column;
        justify-content: flex-start;
        align-items: flex-start;
        flex-grow: 1;

        @media @mobile-version-phone {
            margin-top: 4px;
        }

        .students-total {
            font-size: 12px;
            line-height: 16px;
            margin-bottom: 4px;
            padding-left: 30px;
            margin-left: 30px;

            @media @mobile-version-phone {
                padding-left: 0;
                margin-left: 0;
            }
        }

        .students-list {
            display: flex;
            flex-direction: row;
            justify-content: flex-start;
            align-items: center;
            min-height: 38px;
            padding-left: 30px;
            margin-left: 30px;
            border-left: 1px solid #e9eaea;

            @media @mobile-version-phone {
                border-left: 0 none;
                padding-left: 0;
                margin-left: 0;
            }

            .leader {
                margin-right: 4px;
            }

            .leader + .normal {
                margin-left: 16px;
            }

            .normal {
                margin-right: 4px;

                &:last-child {
                    margin-right: 0;
                }
            }
        }
    }

    .icon-more-members {
        cursor: pointer;
    }
</style>