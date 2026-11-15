<template>
    <Modal size="xl">
        <template #header>Подключение чат-бота «Помощник по проектному обучению»</template>

        <TGBotConnect v-if="isModeConnect" @changemode="setModeInfo()" />
        <TGBotInfo v-if="isModeInfo" @changemode="setModeConnect()" />

        <template #footer>
            <div class="footer-content" v-if="isModeConnect">
                <p class="help-text"><span class="asterisk"></span> Ссылка и QR код действуют в течение 5 минут, для получения новой ссылки откройте это окно повторно</p>
                <button class="btn-about-tgbot" @click="setModeInfo()">Информация о возможностях текущей версии бота</button>
            </div>
            <button class="btn-connect" @click="setModeConnect()" v-if="isModeInfo">Назад к подключению</button>
        </template>
    </Modal>
</template>

<script>
import Modal from '../shared/modal.vue';
import TGBotConnect from './page-header-tgbot-modal-connect.vue';
import TGBotInfo from './page-header-tgbot-modal-info.vue';

const MODE_CONNECT = 'connect';
const MODE_INFO = 'info';

export default {
    data: function () {
        return {
            mode: MODE_CONNECT,
        };
    },
    computed: {
        isModeConnect: vm => vm.mode === MODE_CONNECT,
        isModeInfo: vm => vm.mode === MODE_INFO,
    },
    methods: {
        setModeConnect: function () {
            this.mode = MODE_CONNECT;
        },
        setModeInfo: function () {
            this.mode = MODE_INFO;
        },
    },
    components: {
        Modal,
        TGBotConnect,
        TGBotInfo,
    },
}
</script>

<style lang="less" scoped>
    .footer-content {
        display: grid;
        grid-template-columns: 1fr 1fr;
        place-items: stretch stretch;
    }

    .asterisk {
        color: #cc4240;

        &::before {
            content: "*";
        }
    }

    .help-text {
        font-size: 11px;
        line-height: 18px;
        padding-right: 10px;
    }

    .btn-about-tgbot {
        display: inline-block;
        padding: 11px 16px;
        color: #4f5155;
        font-size: 14px;
        line-height: 16px;
        text-align: center;
        text-decoration: none;
        vertical-align: middle;
        cursor: pointer;
        user-select: none;
        user-select: none;
        user-select: none;
        border: 1px solid #e8e8e8;
        border-radius: 4px;
        background-color: #fff;
        transition: color 0.15s ease-in-out, background-color 0.15s ease-in-out, border-color 0.15s ease-in-out, box-shadow 0.15s ease-in-out;

        &:hover {
            color: #fff;
            background-color: #4ca7ff;
            border-color: #4ca7ff;
        }
    }

    .btn-connect {
        display: inline-block;
        padding: 11px 16px;
        color: #4ca7ff;
        font-size: 14px;
        line-height: 16px;
        text-align: center;
        text-decoration: none;
        vertical-align: middle;
        cursor: pointer;
        user-select: none;
        user-select: none;
        user-select: none;
        border: 1px solid #4ca7ff;
        border-radius: 4px;
        background-color: #fff;
        transition: color 0.15s ease-in-out, background-color 0.15s ease-in-out, border-color 0.15s ease-in-out, box-shadow 0.15s ease-in-out;

        &:hover {
            color: #fff;
            background-color: #4ca7ff;
            border-color: #4ca7ff;
        }
    }
</style>