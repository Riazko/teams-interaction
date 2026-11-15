import axiosInstance from './common/axios_instance';

export default {
    /**
     * Загрузить протокол экспертной комиссии
     */
    uploadSubgroupProtocol: async function (subgroupId, dto) {
        const response = await axiosInstance.put(`/v2/subgroups/${subgroupId}/protocol`, dto);
        return response.data;
    },
}