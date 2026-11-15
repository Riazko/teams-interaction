import axiosInstance from './common/axios_instance';
import { URL_PART_PROJECTS } from './common/url_part';

export default {
    getProjectsStatistics: async function (queryParams) {
        const response = await axiosInstance.get(`/${URL_PART_PROJECTS}/stat/`, {
            params: queryParams,
        });
        return response.data;
    },
};