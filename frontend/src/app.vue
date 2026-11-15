<template>
    <div>
        <router-view />
        <ModalsContainer />
    </div>
</template>

<script>
import { mapStores } from 'pinia';
import { ModalsContainer } from 'vue-final-modal';

import { useUserStore } from './stores/user-store';

export default {
    data: function () {
        return {
            isMobileMenuOpen: false,
        };
    },
    methods: {
        openMobileMenu: function () {
            document.body.classList.add("stop-scroll");
            this.isMobileMenuOpen = true;
        },
        closeMobileMenu: function () {
            document.body.classList.remove("stop-scroll");
            this.isMobileMenuOpen = false;
        },
        logout: function () {
            this.$keycloak.logout();
        },
    },
    computed: {
        ...mapStores(useUserStore),
        jwtPersonName: vm => {
            try {
                return vm.$keycloak.idTokenParsed.user.person.title;
            }
            catch {
                return null;
            }
        },
        user: vm => vm.userStore.user,
    },
    created: function () {
        this.userStore.load();
    },
    components: {
        ModalsContainer,
    },
}
</script>