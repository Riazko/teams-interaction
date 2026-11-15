<template>
    <div class="lkp-link"><a :href="lkpUrl + '/ptraining/services/learning/#'">В сервис Проектное обучение<LinkArrow /></a></div>
</template>

<script>
import { lkpUrl } from '../../constants/config';

import LinkArrow from '../shared/link-arrow.vue';

export default {
    data: function () {
        return {
            lkpUrl: new URL(lkpUrl).origin,
        };
    },
    components: {
        LinkArrow,
    },
}
</script>

<style lang="less" scoped>
    @import url("@/styles/rules.less");

    .lkp-link,
    .lkp-link a {
        overflow-wrap: none;
        font-weight: 500;
        font-size: 12px;
        line-height: 16px;
        margin-left: 4px;
        color: #292c33;
        text-decoration: none;

        @media @mobile-version {
            color: #fff;
        }
    }
</style>