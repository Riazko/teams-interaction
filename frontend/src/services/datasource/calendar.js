import axiosInstance from './common/axios_instance';

import { URL_PART_EVENTS } from './common/url_part';

export default {
    createProtections: async function (dto) {
        const response = await axiosInstance.post('/v2/protections', dto);
        return response.data;
    },

    getEvent: async function (eventId) {
        const response = await axiosInstance.get(`/v2/${URL_PART_EVENTS}/${eventId}`);
        return response.data;
    },

    getProtection: async function (workspaceId) {
        const response = await axiosInstance.get(`/v2/workspaces/${workspaceId}/protection`);
        return response.data;
    },

    updateEvent: async function (eventId, updateEventDTO) {
        const response = await axiosInstance.put(`/v2/${URL_PART_EVENTS}/${eventId}`, updateEventDTO);
        return response.data;
    },

    deleteEvent: async function (eventId) {
        const response = await axiosInstance.delete(`/v2/${URL_PART_EVENTS}/${eventId}`);
        return response.data;
    },

    getEventWorkspace: async function (eventId) {
        const response = await axiosInstance.get(`/v2/${URL_PART_EVENTS}/${eventId}/workspace`);
        return response.data;
    },

    getMeetingDataForCreation: async function (workspaceId) {
        const response = await axiosInstance.get(`/v2/workspaces/${workspaceId}/pages/meetings/creation`);
        return response.data;
    },
};
