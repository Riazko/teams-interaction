import axiosInstance from './common/axios_instance';

export default {
    /**
     * Получить профиль пользователя
     */
    getUserProfile: async function () {
        const response = await axiosInstance.get('/v2/user');
        return response.data;
    },

    /**
     * Обновить профиль пользователя
     */
    updateUserProfile: async function (dto) {
        const response = await axiosInstance.put('/v2/user', dto);
        return response.data;
    },

    /**
     * Получить код для подключения телеграм-бота
     */
    getUserBotSecret: async function () {
        const response = await axiosInstance.get('/v2/user/tg-token');
        return response.data;
    },

    /**
     * Закрыть уведомление
     */
    closeAdvert: async function () {
        const response = await axiosInstance.post('/v2/user/advert/close', {});
        return response.data;
    },

    /**
     * Проверить, является ли текущий пользователь администратором
     */
    getUserIsAdmin: async function () {
        try {
            const response = await axiosInstance.get('/v2/user/is-admin');
            return !!response.data.isAdmin;
        }
        catch {
            return false;
        }
    },
};