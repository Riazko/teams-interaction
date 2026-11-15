import axiosInstance from './common/axios_instance';
import { URL_PART_ITERATIONS } from './common/url_part';

/**
* Оценка
* @typedef {Object} GradeDTO
* @property {Number} score   Оценка (0-100)
* @property {String} comment Комментарий к оценке
*/

export default {
    /**
     * Оценить куратора
     * @param {number} iterationId Идентификатор итерации
     * @param {GradeDTO} grade     Сохраняемые данные (сама оценка и комментарий)
     */
    estimateCurator: async function (iterationId, grade) {
        const url = `/v2/${URL_PART_ITERATIONS}/${iterationId}/grades/curator`;
        const response = await axiosInstance.put(url, {
            score:   grade.score,
            comment: grade.comment,
        });
        return response.data;
    },

    /**
     * Оценить студента
     * @param {number} projectId   Идентификатор проекта
     * @param {number} iterationId Идентификатор итерации
     * @param {number} memberId    Идентификатор студента
     * @param {GradeDTO} grade     Сохраняемые данные (сама оценка и комментарий)
     */
    estimateStudent: async function (iterationId, studentId, grade) {
        const url = `/v2/${URL_PART_ITERATIONS}/${iterationId}/grades/students/${studentId}`;
        const response = await axiosInstance.put(url, {
            score:   grade.score,
            comment: grade.comment,
        });
        return response.data;
    },

    getEstimations: async function (iterationId) {
        const response = await axiosInstance.get(`/v2/${URL_PART_ITERATIONS}/${iterationId}/scores`);
        return response.data;
    },
};