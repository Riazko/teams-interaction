<template>
    <section class="pull-right page-right-column">
        <PageHeader :searching="searchEnabled" />
        <main class="content-main">
            <slot></slot>
        </main>
        <PageFooter />
    </section>
</template>

<script>
import PageHeader from './page-header.vue';
import PageFooter from './page-footer.vue';

export default {
    props: {
        searchEnabled: {
            type: Boolean,
            default: false,
        }
    },
    components: {
        PageHeader,
        PageFooter,
    }
}
</script>

<style lang="less" scoped>
    @import '@/styles/rules.less';

    .page-right-column {
        width: calc(100% - 250px);

        @media @mobile-version {
            width: 100% !important;
        }

        .content-main {
            padding: 38px 32px 24px 32px;
        }
    }
</style>