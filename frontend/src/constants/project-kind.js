const PROJECT_KIND_MONOPROGRAM = 'MONOPROGRAM';
const PROJECT_KIND_INTERPROGRAM = 'INTERPROGRAM';
const PROJECT_KIND_CORE = 'CORE';

const isMonoprogram = value => value === PROJECT_KIND_MONOPROGRAM;

const isInterprogram = value => value === PROJECT_KIND_INTERPROGRAM;

const isCore = value => value === PROJECT_KIND_CORE;

const getTitle = function (value) {
    if (isMonoprogram(value)) {
        return 'Монопрограммный';
    }
    if (isInterprogram(value)) {
        return 'Межпрограммный';
    }
    if (isCore(value)) {
        return 'Ядерный';
    }
    return null;
};

export default {
    isMonoprogram,
    isInterprogram,
    isCore,
    getTitle,
};

export {
    PROJECT_KIND_MONOPROGRAM,
    PROJECT_KIND_INTERPROGRAM,
    PROJECT_KIND_CORE,
};