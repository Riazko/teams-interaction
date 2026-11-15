import axiosInstance from './common/axios_instance';

export default {
    getExperts: async function (queryParams) {
        const response = await axiosInstance.get(`/v2/proxy/experts`, {
            params: queryParams,
        });
        return response.data;
    },
    getExpertsCompetences: async function (queryParams) {
        const response = await axiosInstance.get(`/v2/proxy/competences`, {
            params: {
                ...queryParams,
                digital: false,
            },
        });
        return response.data;
    },
    getExpertsPrograms: async function (queryParams) {
        const response = await axiosInstance.get(`/v2/proxy/programs`, {
            params: queryParams,
        });
        return response.data;
    },
};