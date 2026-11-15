<template>
    <nav class="pull-left page-left-column" v-bind:class="{ 'mobile-menu-opened': isMobileMenuOpen }">
        <header class="nav-header clearfix">
            <PageLogo />
            <button class="mobile-menu-close pull-right" v-if="isMobileMenuOpen" v-on:click="closeMobileMenu()"><font-awesome-icon icon="times" /></button>
        </header>
        <section class="left-column-content">
            <slot></slot>
        </section>
    </nav>
</template>

<script>
import PageLogo from './page-logo.vue';

export default {
    computed: {
        isMobileMenuOpen: function () {
            return this.$root.isMobileMenuOpen;
        }
    },
    methods: {
        closeMobileMenu: function () {
            this.$root.closeMobileMenu();
        },
    },
    components: {
        PageLogo,
    }
}
</script>

<style lang="less" scoped>
    @import '@/styles/rules.less';

    .page-left-column {
        width: 250px;
        height: 100vh;
        max-height: 100vh;
        background-color: #2e323a;
        position: fixed;
        right: unset;

        @media @mobile-version {
            right: 100%;
            transition: right 200ms ease-in-out;
            width: 100% !important;
            z-index: 1000;

            &.mobile-menu-opened {
                right: 0;
                overflow-y: auto;
            }
        }

        .nav-header {
            height: 66px;
            margin: 0;
            padding: 18px 32px;
            border-bottom: 1px solid rgba(255, 255, 255, 0.06);
        }
        .left-column-content {
            margin: 0;
            padding: 0;
            border: 0px none;
            height: calc(100vh - 66px);
            overflow-y: auto;
            scrollbar-width: thin;

            &::-webkit-scrollbar {
                width: 6px;
            }
            &::-webkit-scrollbar-track {
                background-color: #2e323a;
            }
            &::-webkit-scrollbar-button {
                display: none;
            }
            &::-webkit-scrollbar-thumb {
                background-color: #C4C4C4;
            }
        }
    }
    .mobile-menu-close {
        height: 40px;
        width: 40px;
        border: none;
        background: transparent;
        margin-top: -5px;
        color: #838790;
        font-size: 20px;
        line-height: 36px;
        padding: 0;
    }
</style>