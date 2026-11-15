import axiosInstance from './common/axios_instance';

/**
 * Данные об одной итерации виджета
 * @typedef {Object} IterationsWidgetIterationDTO
 * @property {Number} id
 * @property {String} title
 */

/**
 * Данные для виджета итераций
 * @typedef {Object} IterationsWidgetDTO
 * @property {IterationsWidgetIterationDTO[]} iterations
 */


/**
 * Данные об одной итерации виджета документов
 * @typedef {Object} DocumentsWidgetIterationDTO
 * @property {Number} total
 * @property {Number} published
 */

/**
 * Данные для виджета документов
 * @typedef {Object} DocumentsWidgetDTO
 * @property {DocumentsWidgetIterationDTO[]} iterations
 */

export default {
    /**
     * Получить список образовательных программ
     * @returns {Promise<IterationsWidgetDTO>}
     */
    getProgressWidget: async function (instanceId) {
        const response = await axiosInstance.get(`v2/workspaces/${instanceId}/widgets/progress`);
        return response.data;
    },

    getTeamWidget: async function (instanceId) {
        const response = await axiosInstance.get(`v2/workspaces/${instanceId}/widgets/team`);
        return response.data;
    },

    getDocumentsWidget: async function (instanceId) {
        const response = await axiosInstance.get(`v2/workspaces/${instanceId}/widgets/documents`);
        return response.data;
    },

    getCalendarWidget: async function (instanceId) {
        const response = await axiosInstance.get(`v2/workspaces/${instanceId}/widgets/calendar`);
        return response.data;
    },
};