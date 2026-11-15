import {
    PARAMETER_NAME_WORKSPACE_ID,
    PARAMETER_NAME_ITERATION_ID,
    PARAMETER_NAME_TASK_ID,
    PARAMETER_NAME_MEETING_ID,
    PARAMETER_NAME_DIRECTORY_ID,
} from './route_parameters';

import {
    ROUTE_NAME_PROJECTS,
    ROUTE_NAME_PROJECT_INFO,
    ROUTE_NAME_PROJECT_SHOWCASE,
    ROUTE_NAME_PROJECT_TASKS,
    ROUTE_NAME_PROJECT_TASK,
    ROUTE_NAME_PROJECT_TEAM,
    ROUTE_NAME_PROJECT_EVENTS,
    ROUTE_NAME_PROJECT_DOCUMENTS,
    ROUTE_NAME_PROJECT_DOCUMENTS_IN_FOLDER,
    ROUTE_NAME_PROJECT_DOCUMENTS_RESULTS,
    ROUTE_NAME_PROJECT_DOCUMENTS_ITERATION_RESULTS,
    ROUTE_NAME_PROJECT_DOCUMENTS_ITERATION_ATTACHMENTS,
    ROUTE_NAME_PROJECT_CALENDAR,
    ROUTE_NAME_PROJECT_CALENDAR_MEETING,
    ROUTE_NAME_CHANGE_MEETING,
    ROUTE_NAME_PROJECT_DISCUSSION,
    ROUTE_NAME_PROJECT_ESTIMATES_ESTIMATE,
    ROUTE_NAME_PROJECT_ESTIMATES_RESULT,
    ROUTE_NAME_PROJECT_ESTIMATES_DETAILS,
    ROUTE_NAME_CREATE_MEETING,
    ROUTE_NAME_PROJECT_ESTIMATES_REPORT,
    ROUTE_NAME_PROJECT_ESTIMATES_FEEDBACK,
} from './route_name';


const getWorkspaceIdParams = function (workspaceId) {
    const params = {};
    params[PARAMETER_NAME_WORKSPACE_ID] = workspaceId;
    return params;
};

const getRouterLinkToWorkspacePageByRouteName = function (routeName, workspaceId) {
    return {
        name: routeName,
        params: getWorkspaceIdParams(workspaceId),
    };
};

/**
 * Получить данные для формирования ссылки на каталог проектов
 * @returns {Object} Объект с именем маршрута и его параметрами
 */
const getRouterLinkToCatalogue = function () {
    return {
        name: ROUTE_NAME_PROJECTS,
    };
};

/**
 * Получить данные для формирования ссылки на страницу "О проекте" заданного рабочего пространства
 * @param {String} workspaceId Идентификатор рабочего пространства
 * @returns {Object} Объект с именем маршрута и его параметрами
 */
const getRouterLinkToAboutPage = (workspaceId) => getRouterLinkToWorkspacePageByRouteName(ROUTE_NAME_PROJECT_INFO, workspaceId);

/**
 * Получить данные для формирования ссылки на страницу "Визитка проекта" заданного рабочего пространства
 * @param {String} workspaceId Идентификатор рабочего пространства
 * @returns {Object} Объект с именем маршрута и его параметрами
 */
const getRouterLinkToShowcasePage = function (workspaceId) {
    return {
        name: ROUTE_NAME_PROJECT_SHOWCASE,
        params: getWorkspaceIdParams(workspaceId),
    };
};

/**
 * Получить данные для формирования ссылки на страницу "Задачи" заданного рабочего пространства
 * @param {String} workspaceId Идентификатор рабочего пространства
 * @returns {Object} Объект с именем маршрута и его параметрами
 */
const getRouterLinkToTasksPage = (workspaceId) => getRouterLinkToWorkspacePageByRouteName(ROUTE_NAME_PROJECT_TASKS, workspaceId);

/**
 * Получить данные для формирования ссылки на страницу "Команда" заданного рабочего пространства
 * @param {String} workspaceId Идентификатор рабочего пространства
 * @returns {Object} Объект с именем маршрута и его параметрами
 */
const getRouterLinkToTeamPage = (workspaceId) => getRouterLinkToWorkspacePageByRouteName(ROUTE_NAME_PROJECT_TEAM, workspaceId);

/**
 * Получить данные для формирования ссылки на страницу "Лента событий" заданного рабочего пространства
 * @param {String} workspaceId Идентификатор рабочего пространства
 * @returns {Object} Объект с именем маршрута и его параметрами
 */
const getRouterLinkToTimelinePage = (workspaceId) => getRouterLinkToWorkspacePageByRouteName(ROUTE_NAME_PROJECT_EVENTS, workspaceId);

/**
 * Получить данные для формирования ссылки на страницу "Документы" заданного рабочего пространства
 * @param {String} workspaceId Идентификатор рабочего пространства
 * @returns {Object} Объект с именем маршрута и его параметрами
 */
const getRouterLinkToDocumentsPage = (workspaceId) => getRouterLinkToWorkspacePageByRouteName(ROUTE_NAME_PROJECT_DOCUMENTS, workspaceId);

/**
 * Получить данные для формирования ссылки на страницу с содержимым папки "Результаты проекта"
 * @param {String} workspaceId Идентификатор рабочего пространства
 * @returns {Object} Объект с именем маршрута и его параметрами
 */
const getRouterLinkToProjectResultDocumentsPage = (workspaceId) => getRouterLinkToWorkspacePageByRouteName(ROUTE_NAME_PROJECT_DOCUMENTS_RESULTS, workspaceId);

/**
 * Получить данные для формирования ссылки на страницу "Календарь" заданного рабочего пространства
 * @param {String} workspaceId Идентификатор рабочего пространства
 * @returns {Object} Объект с именем маршрута и его параметрами
 */
const getRouterLinkToCalendarPage = (workspaceId) => getRouterLinkToWorkspacePageByRouteName(ROUTE_NAME_PROJECT_CALENDAR, workspaceId);

/**
 * Получить данные для формирования ссылки на страницу "Создать новую встречу" заданного рабочего пространства
 * @param {String} workspaceId Идентификатор рабочего пространства
 * @returns {Object} Объект с именем маршрута и его параметрами
 */
const getRouterLinkToCreateMeetingPage = (workspaceId) => getRouterLinkToWorkspacePageByRouteName(ROUTE_NAME_CREATE_MEETING, workspaceId);

/**
 * Получить данные для формирования ссылки на страницу "Обсуждения" заданного рабочего пространства
 * @param {String} workspaceId Идентификатор рабочего пространства
 * @returns {Object} Объект с именем маршрута и его параметрами
 */
const getRouterLinkToDiscussionsPage = (workspaceId) => getRouterLinkToWorkspacePageByRouteName(ROUTE_NAME_PROJECT_DISCUSSION, workspaceId);

/**
 * Получить данные для формирования ссылки на страницу "Оценки по итерациям" заданного рабочего пространства
 * @param {String} workspaceId Идентификатор рабочего пространства
 * @returns {Object} Объект с именем маршрута и его параметрами
 */
const getRouterLinkToEstimationPage = (workspaceId) => getRouterLinkToWorkspacePageByRouteName(ROUTE_NAME_PROJECT_ESTIMATES_ESTIMATE, workspaceId);

/**
 * Получить данные для формирования ссылки на страницу "Результаты проекта" заданного рабочего пространства
 * @param {String} workspaceId Идентификатор рабочего пространства
 * @returns {Object} Объект с именем маршрута и его параметрами
 */
const getRouterLinkToResultsPage = (workspaceId) => getRouterLinkToWorkspacePageByRouteName(ROUTE_NAME_PROJECT_ESTIMATES_RESULT, workspaceId);

/**
 * Получить данные для формирования ссылки на страницу "Детализация (оценок по итерациям)" заданного рабочего пространства
 * @param {String} workspaceId Идентификатор рабочего пространства
 * @returns {Object} Объект с именем маршрута и его параметрами
 */
const getRouterLinkToEstimationDetailsPage = (workspaceId) => getRouterLinkToWorkspacePageByRouteName(ROUTE_NAME_PROJECT_ESTIMATES_DETAILS, workspaceId);

/**
 * Получить данные для формирования ссылки на страницу "Детализация (оценок по итерациям)" заданного рабочего пространства
 * @param {String} workspaceId Идентификатор рабочего пространства
 * @returns {Object} Объект с именем маршрута и его параметрами
 */
const getRouterLinkToEstimationReportPage = (workspaceId) => getRouterLinkToWorkspacePageByRouteName(ROUTE_NAME_PROJECT_ESTIMATES_REPORT, workspaceId);

/**
 * Получить данные для формирования ссылки на страницу заданной задачи заданного рабочего пространства
 * @param {String} workspaceId Идентификатор рабочего пространства
 * @param {String} taskId Идентификатор задачи
 * @returns {Object} Объект с именем маршрута и его параметрами
 */
const getRouterLinkToTaskPage = (workspaceId, taskId) => {
    const params = {};

    params[PARAMETER_NAME_WORKSPACE_ID] = workspaceId;
    params[PARAMETER_NAME_TASK_ID] = taskId;

    return {
        name: ROUTE_NAME_PROJECT_TASK,
        params: params,
    };
};

const getRouterLinkToCalendarMeetingPage = (workspaceId, meetingId) => {
    const params = {};

    params[PARAMETER_NAME_WORKSPACE_ID] = workspaceId;
    params[PARAMETER_NAME_MEETING_ID] = meetingId;

    return {
        name: ROUTE_NAME_PROJECT_CALENDAR_MEETING,
        params: params,
    };
};

const getRouterLinkToChangeMeetingPage = (workspaceId, meetingId) => {
    const params = {};

    params[PARAMETER_NAME_WORKSPACE_ID] = workspaceId;
    params[PARAMETER_NAME_MEETING_ID] = meetingId;

    return {
        name: ROUTE_NAME_CHANGE_MEETING,
        params: params,
    };
};

/**
 * Получить данные для формирования ссылки на страницу с содержимым заданной папки с документами
 * @param {String} workspaceId Идентификатор рабочего пространства
 * @param {String} directoryId Идентификатор папки
 * @returns {Object} Объект с именем маршрута и его параметрами
 */
const getRouterLinkToDocumentsInFolderPage = (workspaceId, directoryId) => {
    const params = {};

    params[PARAMETER_NAME_WORKSPACE_ID] = workspaceId;
    params[PARAMETER_NAME_DIRECTORY_ID] = directoryId;

    return {
        name: ROUTE_NAME_PROJECT_DOCUMENTS_IN_FOLDER,
        params: params,
    };
};

/**
 * Получить данные для формирования ссылки на страницу с содержимым папки "Результаты итерации"
 * @param {String} workspaceId Идентификатор рабочего пространства
 * @param {String} iterationId Идентификатор итерации
 * @returns {Object} Объект с именем маршрута и его параметрами
 */
const getRouterLinkToIterationResultDocumentsPage = (workspaceId, iterationId) => {
    const params = {};

    params[PARAMETER_NAME_WORKSPACE_ID] = workspaceId;
    params[PARAMETER_NAME_ITERATION_ID] = iterationId;

    return {
        name: ROUTE_NAME_PROJECT_DOCUMENTS_ITERATION_RESULTS,
        params: params,
    };
};

/**
 * Получить данные для формирования ссылки на страницу с содержимым папки "Приложения к итерации"
 * @param {String} workspaceId Идентификатор рабочего пространства
 * @param {String} iterationId Идентификатор итерации
 * @returns {Object} Объект с именем маршрута и его параметрами
 */
const getRouterLinkToIterationAttachmentDocumentsPage = (workspaceId, iterationId) => {
    const params = {};

    params[PARAMETER_NAME_WORKSPACE_ID] = workspaceId;
    params[PARAMETER_NAME_ITERATION_ID] = iterationId;

    return {
        name: ROUTE_NAME_PROJECT_DOCUMENTS_ITERATION_ATTACHMENTS,
        params: params,
    };
};

const getRouterLinkToProjectFeedbackPage = (workspaceId) =>
    getRouterLinkToWorkspacePageByRouteName(ROUTE_NAME_PROJECT_ESTIMATES_FEEDBACK, workspaceId);


export default {
    getRouterLinkToCatalogue,
    getRouterLinkToAboutPage,
    getRouterLinkToShowcasePage,
    getRouterLinkToTasksPage,
    getRouterLinkToTaskPage,
    getRouterLinkToTeamPage,
    getRouterLinkToTimelinePage,
    getRouterLinkToDocumentsPage,
    getRouterLinkToDocumentsInFolderPage,
    getRouterLinkToProjectResultDocumentsPage,
    getRouterLinkToIterationResultDocumentsPage,
    getRouterLinkToIterationAttachmentDocumentsPage,
    getRouterLinkToCalendarPage,
    getRouterLinkToCalendarMeetingPage,
    getRouterLinkToCreateMeetingPage,
    getRouterLinkToChangeMeetingPage,
    getRouterLinkToDiscussionsPage,
    getRouterLinkToEstimationPage,
    getRouterLinkToEstimationReportPage,
    getRouterLinkToResultsPage,
    getRouterLinkToEstimationDetailsPage,
    getRouterLinkToProjectFeedbackPage
};