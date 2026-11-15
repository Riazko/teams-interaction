import { useToast } from 'vue-toastification';

const toaster = useToast({
    timeout: 5000,
});

export default {
    /**
     * @param {String} message Сообщение
     */
    info: function (message) {
        toaster.info(message);
    },

    /**
     * @param {String} message Сообщение
     */
    success: function (message) {
        toaster.success(message);
    },

    /**
     * @param {String} message Сообщение
     */
    warning: function (message) {
        toaster.warning(message);
    },

    /**
     * @param {String} message Сообщение
     */
    error: function (message) {
        toaster.error(message);
    },
}
