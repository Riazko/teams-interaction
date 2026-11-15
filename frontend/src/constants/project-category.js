const PROJECT_CATEGORY_THEORETICAL = 'THEORETICAL';
const PROJECT_CATEGORY_APPLIED = 'APPLIED';

const isTheoretical = value => value === PROJECT_CATEGORY_THEORETICAL;
const isApplied = value => value === PROJECT_CATEGORY_APPLIED;

export default {
    isTheoretical,
    isApplied,

    getTitle: function (value) {
        if (isApplied(value)) {
            return 'Прикладной (практико-ориентированный)';
        }
        if (isTheoretical(value)) {
            return 'Исследовательский';
        }
        return null;
    },
};

export {
    PROJECT_CATEGORY_THEORETICAL,
    PROJECT_CATEGORY_APPLIED,
};