import axiosInstance from './common/axios_instance';
import { URL_PART_WORKSPACES, URL_PART_TASKS } from './common/url_part';

import ContentDisposition from 'content-disposition';
import FileSaver from 'file-saver';

export default {
    /**
     * Скачать приложение к проекту
     * @param {String} instanceId
     * @param {Number} attachmentId
     */
    downloadProjectAttachment: async function (instanceId, attachmentId) {
        const response = await axiosInstance.get(`/v2/${URL_PART_WORKSPACES}/${instanceId}/attachments/${attachmentId}/download`, {
            responseType: 'blob',
        });

        const disposition = ContentDisposition.parse(response.headers['content-disposition']);
        const filename = disposition.parameters.filename;
        FileSaver.saveAs(response.data, filename);
    },

    /**
     * Скачать приложение к задаче
     * @param {Number} id Идентификатор приложения к задаче
     */
    downloadTaskAttachment: async function (id) {
        const response = await axiosInstance.get(`/v2/task-attachments/${id}/download`, {
            responseType: 'blob',
        });

        const disposition = ContentDisposition.parse(response.headers['content-disposition']);
        const filename = disposition.parameters.filename;
        FileSaver.saveAs(response.data, filename);
    },

    /**
     * Скачать документ
     * @param {Number} id Идентификатор документа
     */
    downloadDocument: async function (id) {
        const response = await axiosInstance.get(`/v2/documents/${id}/download`, {
            responseType: 'blob',
        });

        const disposition = ContentDisposition.parse(response.headers['content-disposition']);
        const filename = disposition.parameters.filename;
        FileSaver.saveAs(response.data, filename);
    },

    /**
     * Скачать все задачи в формате XLSX
     * @param {String} instanceId Идентификатор сайта (экземпляра проекта)
     */
    downloadTaskList: async function (instanceId) {
        const response = await axiosInstance.get(`/v2/${URL_PART_WORKSPACES}/${instanceId}/${URL_PART_TASKS}/export`, {
            responseType: 'blob',
        });

        const disposition = ContentDisposition.parse(response.headers['content-disposition']);
        const filename = disposition.parameters.filename;
        FileSaver.saveAs(response.data, filename);
    },

    /**
     * Скачать протокол экспертной комиссии для подгруппы
     * @param {String} instanceId Идентификатор подгруппы
     */
    downloadSubgroupProtocol: async function (subgroupId) {
        const response = await axiosInstance.get(`/v2/subgroups/${subgroupId}/protocol`, {
            responseType: 'blob',
        });

        const disposition = ContentDisposition.parse(response.headers['content-disposition']);
        const filename = disposition.parameters.filename;
        FileSaver.saveAs(response.data, filename);
    },

    /**
     * Скачать протокол экспертной комиссии для экземпляра проекта
     * @param {String} instanceId Идентификатор экземпляра проекта
     */
    downloadProjectInstanceProtocol: async function (instanceId) {
        const response = await axiosInstance.get(`/v2/${URL_PART_WORKSPACES}/${instanceId}/protocol`, {
            responseType: 'blob',
        });

        const disposition = ContentDisposition.parse(response.headers['content-disposition']);
        const filename = disposition.parameters.filename;
        FileSaver.saveAs(response.data, filename);
    },

    /**
    * Получить протокол экспертной комиссии для экземпляра проекта
    * @param {String} instanceId Идентификатор экземпляра проекта
    */
    getProjectInstanceProtocol: async function (instanceId) {
        const toBase64 = blob => new Promise((resolve, reject) => {
            const reader = new FileReader();
            reader.onloadend = () => resolve(reader.result.split(',')[1]);
            reader.onerror = reject;
            reader.readAsDataURL(blob);
          });

        const response = await axiosInstance.get(`/v2/${URL_PART_WORKSPACES}/${instanceId}/protocol`, {
            responseType: 'blob',
        });
        const base64 = await toBase64(response.data)

        const file = {name: 'Протокол', base64: base64}

        return file


        
    },
}

