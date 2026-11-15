/* eslint-disable no-undef */
// все значение берутся из переменных окружения с помощью webpack.DefinePlugin

const keycloakUrl = KEYCKLOAK_URL;
const keycloakRealm = KEYCKLOAK_REALM;
const keycloakClientId = KEYCKLOAK_CLIENT_ID;

const lkpUrl = LKP_URL;

const certificateHost = CERTIFICATE_HOST;

const telegramBotName = TELEGRAM_BOT_NAME;

export {
    keycloakUrl,
    keycloakRealm,
    keycloakClientId,
    lkpUrl,
    certificateHost,
    telegramBotName,
}