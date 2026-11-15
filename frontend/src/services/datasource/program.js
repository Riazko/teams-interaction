import axiosInstance from './common/axios_instance';

/**
* Образовательная программа
* @typedef {Object} Program
* @property {Number} uuid
* @property {String} code
* @property {String} title
*/

export default {
    /**
     * Получить список образовательных программ
     * @returns {Promise<Program[]>}
     */
    getEducationalPrograms: async function () {
        const response = await axiosInstance.get('/v2/programs');
        return response.data;
    },
    getMyEducationalPrograms: async function () {
        const response = await axiosInstance.get('/v2/programs/my');
        return response.data;
    },
};