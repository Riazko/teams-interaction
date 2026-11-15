<template>
    <div class="dropdown" :class="{ show: isActive }" @click="isActive = !isActive" ref="dropdown">
        <div class="user-menu d-flex flex-row justify-content-end align-items-center gap-2" v-if="userFullname !== null">
            <span class="user-name">{{ userFullname }}</span>
            <UserAvatar :user="apiUser" v-if="apiUser !== null" />
            <UserAvatar :user="jwtUser" v-else-if="jwtUser !== null" />
        </div>
        <div class="dropdown-menu" v-if="userFullname !== null">
            <a href="javascript:void(0)" class="dropdown-item" @click="editProfile()" v-if="apiUser !== null">
                <span class="icon-wrapper"><font-awesome-icon icon="cog" /></span>Настройки профиля
            </a>
            <div class="dropdown-divider" v-if="apiUser !== null">
            </div>
            <a href="javascript:void(0)" class="dropdown-item" @click="logout()">
                <span class="icon-wrapper exit-icon"><font-awesome-icon icon="sign-out-alt" /></span>Выход
            </a>
        </div>
    </div>
</template>

<script>
import { mapStores } from 'pinia';

import { useUserStore } from '../../stores/user-store';

import UserAvatar from '../shared/user-avatar.vue';
import UserprofileModal from './page-header-user-menu-modal.vue';

export default {
    data: function () {
        return {
            isActive: false,
        };
    },
    computed: {
        ...mapStores(useUserStore),
        jwtUserFullname: vm => vm.$root.jwtPersonName,
        jwtUser: function () {
            if (this.jwtUserFullname === null) {
                return null;
            }
            return {
                fullname: this.jwtUserFullname,
                photo: null,
            };
        },
        apiUser: vm => vm.userStore.user ? vm.userStore.user.person : null,
        userFullname: vm => vm.apiUser ? vm.apiUser.fullname : vm.jwtUserFullname,
    },
    methods: {
        documentClick: function (e) {
            let el = this.$refs.dropdown;
            if (el !== e.target && !el.contains(e.target)) {
                this.isActive = false;
            }
        },
        editProfile: function () {
            this.$modals.open(UserprofileModal);
        },
        logout: function () {
            this.$root.logout();
        },
    },
    mounted: function () {
        document.addEventListener('click', this.documentClick);
    },
    unmounted: function () {
        document.removeEventListener('click', this.documentClick);
    },
    components: {
        UserAvatar,
    },
}
</script>

<style lang="less" scoped>
    @import url("@/styles/rules.less");

    .dropdown {
        position: relative;
        user-select: none;
        user-select: none;
        user-select: none;
        user-select: none;

        &:hover {
            .user-name,
            .user-menu::after {
                color: #4e5155;
            }
        }

        &.show {
            .user-name,
            .user-menu::after {
                color: #4e5155;
            }

            .dropdown-menu {
                display: block;
            }
        }

        * {
            color: #a3a4a6;
        }
    }

    .user-menu {
        cursor: pointer;

        &::after {
            margin-top: -0.28em;
            vertical-align: 0.357em;
            content: "";
            width: 0.42em;
            height: 0.42em;
            border: 1px solid;
            border-top: 0;
            border-left: 0;
            transform: rotate(45deg);
            float: right;

            @media @mobile-version {
                display: none;
            }
        }

        .user-name {
            max-width: 210px;
            white-space: nowrap;
            overflow: hidden;
            text-overflow: ellipsis;

            @media @mobile-version {
                display: none;
            }
        }
    }

    .dropdown-menu {
        box-shadow: 0 1px 6px rgb(0 0 0 / 9%);
        position: absolute;
        top: 115%;
        right: 0;
        z-index: 1000;
        float: left;
        min-width: 10rem;
        padding: 4px 0;
        color: #4e5155;
        text-align: left;
        list-style: none;
        background-color: #fff;
        background-clip: padding-box;
        border: 1px solid rgb(24 28 33 / 5%);
        border-radius: 0.25rem;
        display: none;

        .dropdown-item {
            display: block;
            width: 100%;
            padding: 8px 18px;
            clear: both;
            color: #4e5155;
            text-align: inherit;
            white-space: nowrap;
            background-color: transparent;
            border: 0;

            &:hover {
                color: #4e5155;
                text-decoration: none;
                background-color: rgb(24 28 33 / 3%);
            }

            &:not(.disabled):active {
                background-color: #26b4ff;
                color: #fff;
            }
        }

        .dropdown-divider {
            height: 0;
            margin: 4px 0;
            overflow: hidden;
            border-top: 1px solid rgb(24 28 33 / 5%);
        }
    }

    .icon-wrapper {
        display: inline-block;
        width: 22px;
        vertical-align: middle;

        svg * {
            color: #e8e8e9;
        }
    }

    .exit-icon svg * {
        color: #d9534f;
    }
</style>