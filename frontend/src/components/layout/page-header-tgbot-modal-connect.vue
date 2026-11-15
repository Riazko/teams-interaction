<template>
    <Loader :isLoading="loading" :hasFailed="loadingFailed">
        <p class="announce text-body-secondary mb-3">
            Предлагаем Вам подключиться к чат-боту <strong>«Помощник по проектному обучению»</strong> в мессенджере <strong>Telegram</strong>.
            Чат-бот оповестит о ключевых событиях проекта, требующих вашего внимания, а также предоставит справку по работе в сервисе и ключевым этапам реализации студенческого проекта.
        </p>
        <p class="connection-method-header">Варианты подключения<span class="asterisk"></span>:</p>
        <div class="connection-methods">
            <div class="by-link">
                <a :href="botUrl" target="_blank" class="tg-link">{{ botUrl }}</a>
            </div>
            <div class="by-qrcode">
                <p class="qrcode-hint">Сканируйте QR-код через приложение вашего смартфона</p>
                <QRCode :value="botUrl" />
            </div>
        </div>
    </Loader>
</template>

<script>
import datasource from '../../services/datasource';
import toaster from '../../services/toaster';
import { telegramBotName } from '../../constants/config';
import Loader from '../shared/loader.vue';
import QRCode from '../shared/qrcode.vue';

export default {
    emits: [
        'changemode',
    ],
    data: function () {
        return {
            botName: telegramBotName,
            loading: false,
            loadingFailed: false,
            telegramAuthToken: null,
        };
    },
    computed: {
        botUrl: vm => `https://t.me/${vm.botName}?start=${vm.telegramAuthToken}`,
    },
    methods: {
        showInfo: function () {
            this.$emit('changemode');
        },
    },
    created: async function () {
        const vm = this;
        vm.loading = true;
        try {
            const responseData = await datasource.getUserBotSecret();
            vm.telegramAuthToken = responseData.token;
            vm.loadingFailed = false;
        }
        catch {
            vm.loadingFailed = true;
            toaster.error('Не удалось сгенерировать код авторизации');
        }
        finally {
            vm.loading = false;
        }
    },
    components: {
        Loader,
        QRCode,
    },
}
</script>

<style lang="less" scoped>
    .asterisk {
        color: #cc4240;

        &::before {
            content: "*";
        }
    }

    .announce {
        // color: #9B9DA1;
        font-size: 16px;
        // line-height: 22px;
        // font-weight: 400;
        // margin-bottom: 13px;
        strong {
            color: #45474b;
        }
    }

    .connection-method-header {
        font-size: 16px;
        color: #45474b;
    }

    .connection-methods {
        display: grid;
        grid-template-columns: 1fr 1fr;
        place-items: stretch stretch;

        .by-link {
            display: flex;
            justify-content: center;
            align-items: center;
        }

        .by-qrcode {
            display: flex;
            justify-content: center;
            align-items: center;
            flex-direction: column;
            background: #f4f4f4;
            padding: 27px;
        }
    }

    .tg-link {
        color: #4ca7ff;
        font-size: 22px;
        line-height: 26px;

        // &:after {
        //     content: '🡕';
        //     vertical-align: 50%;
        //     font-size: smaller;
        //     margin-left: 5px;
        //     font-family: 'FreeSans', sans-serif;
        // }
    }

    .qrcode-hint {
        font-size: 16px;
        line-height: 19px;
        color: #45474b;
        margin-bottom: 20px;
    }
</style>