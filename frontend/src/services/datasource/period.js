import axiosInstance from './common/axios_instance';

/**
* Отчетный период
* @typedef {Object} Period
* @property {Number} year
* @property {Number} term
*/

/**
* Все отчетные периоды
* @typedef {Object} Periods
* @property {Period[]} periods Все периоды
* @property {Period} current Текущий период
*/


export default {
    /**
     * Получить периоды (семестры)
     * @returns {Promise<Periods>}
     */
    getPeriods: async function () {
        const response = await axiosInstance.get('/v2/filters/periods');
        return response.data;
    },
};