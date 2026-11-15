import _ from 'lodash';

const isInArray = function (array, value) {
    return array.indexOf(value) !== -1;
};

/**
 * Получить класс значка из пакета FontAwesome для заданного имени файла
 * @param {String} filename 
 */
const getFontAwesomeIconByFileName = function (filename) {
    if (_.isString(filename)) {
        const fileExt = _.lowerCase(_.last(_.split(filename, '.')));

        if (isInArray(['doc', 'docx'], fileExt)) {
            return 'file-word';
        }

        if (isInArray(['xls', 'xlsx'], fileExt)) {
            return 'file-excel';
        }
        
        if (fileExt === 'pdf') {
            return 'file-pdf';
        }
        
        if (isInArray(['jpg', 'jpeg', 'png', 'gif', 'bmp', 'svg'], fileExt)) {
            return 'file-image';
        }
    }

    return 'file';
};

export {
    getFontAwesomeIconByFileName,
};