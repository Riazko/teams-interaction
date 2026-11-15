import moment from 'moment';

/**
 * Функции для работы с датой и временем
 */

const DATE_FORMAT_ISO = 'YYYY-MM-DD';
const DATE_FORMAT_LONG = 'DD MMMM YYYY';
const DATE_FORMAT_SHORT = 'DD.MM.YYYY';
const TIME_FORMAT_LONG = 'HH:mm:ss';
const TIME_FORMAT_SHORT = 'HH:mm';
const DATE_TIME_FORMAT_SHORT = 'DD.MM.YYYY HH:mm';

export default {
    /**
     * Преобразование строкового представления даты и времени в объект Date
     * @param {String} value 
     * @param {String} format 
     * @returns {Date|null}
     */
    parse: function (value, format) {
        const m = moment(value, format)
        return m.isValid() ? m.toDate() : null;
    },

    /**
     * Преобразование даты и времени, в стоковое представление в соответствии с заданным форматом
     * @param {Date} value Значение
     * @param {String} format Формат
     * @returns {String} Отформатированные дата и время
     */
    format: function (value, format) {
        if (value) {
            moment.locale('ru');
            return moment(value).format(format);
        } else {
            return '';
        }
    },

    /**
     * Преобразование строки, содержащей дату и время в формате ISO 8601, в стоковое представление даты и времени в соответствии с заданным форматом
     * @param {String} value Значение в формате ISO 8601
     * @param {String} format Формат
     * @returns {String} Отформатированные дата и время
     */
    formatIsoDateTime: function (value, format) {
        if (value) {
            moment.locale('ru');
            return moment(String(value), moment.ISO_8601).format(format);
        } else {
            return '';
        }
    },
}

export {
    DATE_FORMAT_ISO,
    DATE_FORMAT_LONG,
    DATE_FORMAT_SHORT,
    TIME_FORMAT_LONG,
    TIME_FORMAT_SHORT,
    DATE_TIME_FORMAT_SHORT,
}