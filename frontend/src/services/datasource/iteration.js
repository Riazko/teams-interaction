import axiosInstance from './common/axios_instance';
import { URL_PART_ITERATIONS, URL_PART_TASKS, URL_PART_DOCUMENTS } from './common/url_part';

export default {
    createIterations: async function (dto) {
        const response = await axiosInstance.post(`/v2/${URL_PART_ITERATIONS}`, dto);
        return response.data;
    },

    /**
     * Получение данных итерации по ее идентификатору
     * @param {Number} id Идентификатор итерации
     */
    getIteration: async function (id) {
        const response = await axiosInstance.get(`/v2/${URL_PART_ITERATIONS}/${id}`);
        return response.data;
    },

    /**
     * Изменить итерацию
     * @param {Number} id Идентификатор итерации
     * @param {Object} dto Данные
     */
    updateIteration: async function (id, dto) {
        const response = await axiosInstance.put(`/v2/${URL_PART_ITERATIONS}/${id}`, dto);
        return response.data;
    },

    /**
     * Удалить итерацию
     * @param {Number} id Идентификатор итерации
     */
    deleteIteration: async function (id) {
        const response = await axiosInstance.delete(`/v2/${URL_PART_ITERATIONS}/${id}`);
        return response.data;
    },

    /**
     * Получить задачи в заданной итерации проекта
     * @param {Number} id Идентификатор итерации
     */
    getIterationTasks: async function (id) {
        const response = await axiosInstance.get(`/v2/${URL_PART_ITERATIONS}/${id}/${URL_PART_TASKS}`);
        return response.data;
    },

    /**
     * Создать задачу в заданной итерации проекта
     * @param {Number} id Идентификатор итерации
     * @param {Object} dto Данные
     */
    createTask: async function (id, dto) {
        const response = await axiosInstance.post(`/v2/${URL_PART_ITERATIONS}/${id}/${URL_PART_TASKS}`, dto);
        return response.data;
    },

    /**
     * Получить комментарии от заказчика
     * @param {Number} id Идентификатор итерации
     */
    getIterationCustomerComments: async function (id) {
        const response = await axiosInstance.get(`/v2/${URL_PART_ITERATIONS}/${id}/customer-comments`);
        return response.data;
    },

    /**
     * Опубликовать документы результатов итерации
     * @param {Number} id Идентификатор итерации
     * @param {Object} dto Данные
     */
    publishIterationResultDocuments: async function (id, dto) {
        const response = await axiosInstance.post(`/v2/${URL_PART_ITERATIONS}/${id}/${URL_PART_DOCUMENTS}/results/publish`, dto);
        return response.data;
    },

    /**
     * Отменить публикацию документов результатов итерации
     * @param {Number} id Идентификатор итерации
     * @param {Object} dto Данные
     */
    unPublishIterationResultDocuments: async function (id) {
        const response = await axiosInstance.post(`/v2/${URL_PART_ITERATIONS}/${id}/${URL_PART_DOCUMENTS}/results/unpublish`, {});
        return response.data;
    },

    /**
     * Получить документы с результатами итерации
     * @param {Number} id Идентификатор итерации
     */
    getIterationDocumentsResults: async function (id) {
        const response = await axiosInstance.get(`/v2/${URL_PART_ITERATIONS}/${id}/${URL_PART_DOCUMENTS}/results`);
        return response.data;
    },

    /**
     * Получить документы с приложениями к итерации
     * @param {Number} id Идентификатор итерации
     */
    getIterationDocumentsAttachments: async function (id) {
        const response = await axiosInstance.get(`/v2/${URL_PART_ITERATIONS}/${id}/${URL_PART_DOCUMENTS}/attachments`);
        return response.data;
    },

    /**
     * Получить документы с приложениями к итерации
     * @param {Number} id Идентификатор итерации
     */
    getIterationTaskAttachments: async function (id) {
        const response = await axiosInstance.get(`/v2/${URL_PART_ITERATIONS}/${id}/${URL_PART_TASKS}/attachments`);
        return response.data;
    },

    /**
     * Создать документ в папке с итогами итерации
     */

    createFolderInIterationResultFolder: async function (id, dto) {
        const response = await axiosInstance.post(`/v2/${URL_PART_ITERATIONS}/${id}/${URL_PART_DOCUMENTS}/results/folders`, dto);
        return response.data;
    },
    createLinkInIterationResultFolder: async function (id, dto) {
        const response = await axiosInstance.post(`/v2/${URL_PART_ITERATIONS}/${id}/${URL_PART_DOCUMENTS}/results/links`, dto);
        return response.data;
    },
    createFileInIterationResultFolder: async function (id, dto) {
        const response = await axiosInstance.post(`/v2/${URL_PART_ITERATIONS}/${id}/${URL_PART_DOCUMENTS}/results/files`, dto);
        return response.data;
    },

    /**
     * Создать документ в папке с приложениями итерации
     */

    createFolderInIterationAttachmentFolder: async function (id, dto) {
        const response = await axiosInstance.post(`/v2/${URL_PART_ITERATIONS}/${id}/${URL_PART_DOCUMENTS}/attachments/folders`, dto);
        return response.data;
    },
    createLinkInIterationAttachmentFolder: async function (id, dto) {
        const response = await axiosInstance.post(`/v2/${URL_PART_ITERATIONS}/${id}/${URL_PART_DOCUMENTS}/attachments/links`, dto);
        return response.data;
    },
    createFileInIterationAttachmentFolder: async function (id, dto) {
        const response = await axiosInstance.post(`/v2/${URL_PART_ITERATIONS}/${id}/${URL_PART_DOCUMENTS}/attachments/files`, dto);
        return response.data;
    },

    /**
     * Редактировать оценки от студентов другим студентам в заданной итерации
     */
    saveOverriddenGrades: async function (iterationId, dto) {
        const response = await axiosInstance.put(`/v2/${URL_PART_ITERATIONS}/${iterationId}/grades`, dto);
        return response.data;
    },
};
