import axiosInstance from './common/axios_instance';
import { URL_PART_TASKS } from './common/url_part';

export default {
    /**
     * Получение задачи по ее идентификатору
     * @param {Number} taskId Идентификатор задачи
     */
    getTask: async function (taskId) {
        const response = await axiosInstance.get(`/v2/${URL_PART_TASKS}/${taskId}`);
        return response.data;
    },

    /**
     * Изменить задачу
     * @param {Number} taskId Идентификатор задачи
     */
    updateTask: async function (taskId, dto) {
        const response = await axiosInstance.put(`/v2/${URL_PART_TASKS}/${taskId}`, dto);
        return response.data;
    },

    /**
     * Переместить задачу на канбан-доске
     * @param {Number} taskId Идентификатор задачи
     */
    moveTask: async function (taskId, dto) {
        const response = await axiosInstance.patch(`/v2/${URL_PART_TASKS}/${taskId}`, dto);
        return response.data;
    },

    /**
     * Удалить задачу
     * @param {Number} taskId Идентификатор задачи
     */
    deleteTask: async function (taskId) {
        const response = await axiosInstance.delete(`/v2/${URL_PART_TASKS}/${taskId}`);
        return response.data;
    },

    /**
     * Добавить файл к задаче
     * @param {Number} taskId Идентификатор задачи
     */
    createTaskAttachment: async function (taskId, dto) {
        const response = await axiosInstance.post(`/v2/${URL_PART_TASKS}/${taskId}/attachments`, dto);
        return response.data;
    },

    /**
     * Добавить комментарий к задаче
     * @param {Number} taskId Идентификатор задачи
     */
    createTaskComment: async function (taskId, dto) {
        const response = await axiosInstance.post(`/v2/${URL_PART_TASKS}/${taskId}/comments`, dto);
        return response.data;
    },
}