<template>
    <a class="tgbot" href="javascript:void(0)" @click="openModal()">
        <img src="@/assets/img/tg.svg" alt="TG" v-tooltip:bottom="'Помощник по проектному обучению'" />
        <span class="">чат-бот &laquo;Помощник&raquo;</span>
    </a>
</template>

<script>
import TGBotConnectModal from './page-header-tgbot-modal.vue';

export default {
    methods: {
        openModal: function () {
            this.$modals.open(TGBotConnectModal);
        },
    },
}
</script>

<style lang="less" scoped>
    @import url("@/styles/rules.less");

    .tgbot {
        display: flex;
        flex-direction: row;
        justify-content: center;
        align-items: center;
        color: #2aabee;
        font-size: 13px;
        line-height: 16px;

        img {
            margin: 0 8px;
        }

        span {
            @media @mobile-version-phone {
                display: none;
            }
        }

        &:hover {
            color: #2aabee;
        }
    }
</style>