
import axiosInstance from './common/axios_instance';

export default {
    getCompanies: async function ({ search = '', page = 1, size = 15 } = {}) {
        const response = await axiosInstance.get('/v2/companies', {
            params: {
                search,
                page,
                size,
            },
        });

        return response.data;
    },
};