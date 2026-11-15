<template>
    <Loader :isLoading="telegramAuthTokenLoading" :hasFailed="telegramAuthTokenLoadingFailed">
        <p>Для подключения Вам необходимо перейти по ссылке <a :href="botUrl" target="_blank">{{ botUrl }}</a></p>
        <QRCode :value="botUrl" />
    </Loader>
</template>

<script>
import datasource from '../../services/datasource';
import toaster from '../../services/toaster';
import { telegramBotName } from '../../constants/config';
import Loader from '../shared/loader.vue';
import QRCode from '../shared/qrcode.vue';

export default {
    data: function () {
        return {
            botName: telegramBotName,
            telegramAuthTokenLoading: false,
            telegramAuthTokenLoadingFailed: false,
            telegramAuthToken: null,
        };
    },
    computed: {
        botUrl: vm => `https://t.me/${vm.botName}?start=${vm.telegramAuthToken}`,
    },
    created: async function () {
        const vm = this;
        vm.telegramAuthTokenLoading = true;
        try {
            const responseData = await datasource.getTelegramBotCode();
            vm.telegramAuthToken = responseData.token;
            vm.telegramAuthTokenLoadingFailed = false;
        }
        catch {
            vm.telegramAuthTokenLoadingFailed = true;
            toaster.error('Не удалось сгенерировать код авторизации');
        }
        finally {
            vm.telegramAuthTokenLoading = false;
        }
    },
    components: {
        Loader,
        QRCode,
    },
}
</script>

<style lang="less" scoped>
    .telegram-token {
        border: 1px solid rgb(24 28 33 / 6%);
        border-radius: 0.25rem;
        font-weight: bold;
        font-size: 16px;
        padding: 10px;
        text-align: center;
        letter-spacing: 2px;
    }

    .connect-to-telegram-steps {
        list-style-type: decimal;
        list-style-position: inside;
    }
</style>