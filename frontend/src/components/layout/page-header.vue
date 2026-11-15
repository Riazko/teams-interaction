<template>
    <header class="d-flex flex-row justify-content-between align-items-center">
        <div class="flex-grow-1">
            <Searching v-if="searching" />
        </div>
        <div class="d-flex flex-row justify-content-end align-items-center">
            <LKPLink class="me-2" v-if="isExternalUser || isExpert" />
            <TGBot v-if="showTelegramLink" />
            <Manuals v-if="!isNotShowManuals" />
            <UserMenu />
        </div>
    </header>
</template>

<script>
import { mapStores } from 'pinia';

import { useUserStore } from '../../stores/user-store';

import LKPLink from './page-header-lkp-link.vue';
import Manuals from './page-header-manuals.vue';
import TGBot from './page-header-tgbot.vue';
import UserMenu from './page-header-user-menu.vue';
import Searching from './page-header-searching.vue';

export default {
    props: {
        searching: {
            type: Boolean,
            default: false,
        },
    },
    computed: {
        ...mapStores(useUserStore),
        user: vm => vm.userStore.user,
        isRolesDefined: vm => !!(vm.user && vm.user.roles),
        isExternalUser: vm => vm.isRolesDefined && vm.user.roles.isExternal,
        isExpert: vm => vm.user.roles.isExpert,
        isNotShowManuals: vm => (vm.isExpert || vm.isCustomer) && !vm.user.roles.isCurator && !vm.user.roles.isMainCurator,
        showTelegramLink: vm => vm.isRolesDefined && (vm.user.roles.isAdmin || vm.user.roles.isCurator || vm.user.roles.isStudent || vm.user.roles.isProgramHead),
    },
    components: {
        LKPLink,
        Manuals,
        Searching,
        TGBot,
        UserMenu,
    },
}
</script>