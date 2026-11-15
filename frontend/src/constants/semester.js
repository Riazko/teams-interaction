const EDU_TERM_AUTUMN = 1;
const EDU_TERM_SPRING = 2;

const getTitle = function (value) {
    if (value === EDU_TERM_AUTUMN) {
        return 'Осенний';
    }
    if (value === EDU_TERM_SPRING) {
        return 'Весенний';
    }
    return null;
}

export default {
    /** осенний */
    autumn: 1,

    /** весенний */
    spring: 2,

    getTitle,
};

export {
    EDU_TERM_AUTUMN,
    EDU_TERM_SPRING,
};