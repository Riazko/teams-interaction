const TASK_STATE_ID_PLANNED = null;
const TASK_STATE_ID_IN_PROGRESS = 1;
const TASK_STATE_ID_ON_CHECKING = 2;
const TASK_STATE_ID_COMPLETED = 3;

const getTaskStateTitle = function (taskStateId) {
    if (taskStateId === null) {
        return 'Запланировано';
    } else if (taskStateId === 1) {
        return 'В работе';
    } else if (taskStateId === 2) {
        return 'На проверке';
    } else if (taskStateId === 3) {
        return 'Сделано';
    } else {
        return null;
    }
};

export {
    TASK_STATE_ID_PLANNED,
    TASK_STATE_ID_IN_PROGRESS,
    TASK_STATE_ID_ON_CHECKING,
    TASK_STATE_ID_COMPLETED,
    getTaskStateTitle,
};