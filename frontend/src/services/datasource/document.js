import axiosInstance from './common/axios_instance';

import { URL_PART_DOCUMENTS } from './common/url_part';

export default {

    getDocumentsInFolder: async function (directoryId) {
        const response = await axiosInstance.get(`/v2/${URL_PART_DOCUMENTS}/${directoryId}/children`);
        return response.data;
    },

    createFolderInFolder: async function (directoryId, dto) {
        const response = await axiosInstance.post(`/v2/${URL_PART_DOCUMENTS}/${directoryId}/folders`, dto);
        return response.data;
    },

    createLinkInFolder: async function (directoryId, dto) {
        const response = await axiosInstance.post(`/v2/${URL_PART_DOCUMENTS}/${directoryId}/links`, dto);
        return response.data;
    },

    createFileInFolder: async function (directoryId, dto) {
        const response = await axiosInstance.post(`/v2/${URL_PART_DOCUMENTS}/${directoryId}/files`, dto);
        return response.data;
    },

    updateDocument: async function (documentId, dto) {
        const response = await axiosInstance.put(`/v2/${URL_PART_DOCUMENTS}/${documentId}`, dto);
        return response.data;
    },

    deleteDocument: async function (documentId) {
        const response = await axiosInstance.delete(`/v2/${URL_PART_DOCUMENTS}/${documentId}`);
        return response.data;
    },
};