import axiosInstance from './common/axios_instance';

export default {
    syncProjects: async function (eduYear, eduTerm) {
        const response = await axiosInstance.post(`/v2/update/projects/${eduYear}/${eduTerm}`);
        return response.data;
    },

    syncTeams: async function (eduYear, eduTerm) {
        const response = await axiosInstance.post(`/v2/update/subgroups/${eduYear}/${eduTerm}`);
        return response.data;
    },

    indexCatalogue: async function () {
        const response = await axiosInstance.post(`/v2/update/index`);
        return response.data;
    },

    runDailyJob: async function () {
        const response = await axiosInstance.post(`/v2/admin/jobs/daily/run`);
        return response.data;
    },
};