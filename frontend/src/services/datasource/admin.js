import axiosInstance from './common/axios_instance';

export default {
    /**
     * Получить список учебных периодов
     */
    getAdminEduPeriods: async function () {
        const response = await axiosInstance.get(`/v2/periods`);
        return response.data;
    },

    getEduPeriod: async function (eduYear, eduTerm) {
        const response = await axiosInstance.get(`/v2/periods/${eduYear}/${eduTerm}`);
        return response.data;
    },

    createEduPeriod: async function (dto) {
        const response = await axiosInstance.post(`/v2/periods`, {
            eduYear: Number.parseInt(dto.eduYear, 10),
            eduTerm: Number.parseInt(dto.eduTerm, 10),
        });
        return response.data;
    },

    setCurrentEduPeriod: async function (eduYear, eduTerm) {
        const response = await axiosInstance.put(`/v2/periods/current`, {
            eduYear: eduYear,
            eduTerm: eduTerm,
        });
        return response.data;
    },

    /**
     * Поиск пользователей
     */
    getUsers: async function (searchText, pageNum = 1, pageSize = 10) {
        const response = await axiosInstance.get(`/v2/admin/users`, {
            params: {
                search: searchText,
                page: pageNum,
                size: pageSize,
            },
        });
        return response.data;
    },

    /**
     * Получить разрешения для пользователя
     */
    getUserPermissions: async function (userId) {
        const response = await axiosInstance.get(`/v2/admin/users/${userId}/permissions`);
        return response.data;
    },

    /**
     * Назначить разрешения для пользователя
     */
    setUserPermissions: async function (userId, dto) {
        const response = await axiosInstance.put(`/v2/admin/users/${userId}/permissions`, dto);
        return response.data;
    },

    /**
     * Обновить ФИО пользователя
     */
    updateUserFullname: async function (userId) {
        const response = await axiosInstance.post(`/v2/admin/users/${userId}/update`);
        return response.data;
    },

    /**
     * Получить пользователей с включенной имперсонацией
     */
    getImpersonatedUsers: async function () {
        const response = await axiosInstance.get(`/v2/admin/users/impersonated`);
        return response.data;
    },

    /**
     * Изменить настройки имперсонации для пользователя
     */
    changeUserImpersonation: async function (userId, dto) {
        const response = await axiosInstance.put(`/v2/admin/users/${userId}/impersonation`, dto);
        return response.data;
    },

    deleteUserImpersonation: async function (userId) {
        const response = await axiosInstance.delete(`/v2/admin/users/${userId}/impersonation`);
        return response.data;
    },

    throwError: async function (message) {
        const response = await axiosInstance.post(`/v2/admin/errors`, {
            params: {
                message,
            },
        });
        return response.data;
    },

    /**
     * Получить фиче-флаги
     */
    getFeatureFlags: async function () {
        const response = await axiosInstance.get(`/v2/admin/features`);
        return response.data;
    },

    /**
     * Получить фиче-флаги
     */
    setFeatureFlag: async function (featureCode, enabled) {
        const response = await axiosInstance.patch(`/v2/admin/features/${featureCode}`, {
            enabled: enabled,
        });
        return response.data;
    },
}