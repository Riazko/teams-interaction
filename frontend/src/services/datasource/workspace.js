import qs from 'qs';
import axiosInstance from './common/axios_instance';
import { axiosCertificateInstance } from './common/axios_instance';

import { URL_PART_WORKSPACES, URL_PART_ITERATIONS, URL_PART_EVENTS, URL_PART_DISCUSSION_MESSAGES, URL_PART_TEAM, URL_PART_DOCUMENTS } from './common/url_part';
import { customParamsSerializer } from '../paramsSerialize';

/**
 * Итерация для списка выбора
 * @typedef {Object} IterationListItem
 * @property {Number} id
 * @property {String} title
 */

/**
* Описание события в календаре
* @typedef {Object} CalendarEvent
* @property {String} id
* @property {String} title
* @property {Date} beginning
* @property {Date} ending
*/

/**
 * Разрешения пользователя
 * @typedef {Object} UserPermissions
 * @property {Boolean} CanCreateMessage Разрешено создавать сообщения в обсуждениях
 * @property {Boolean} CanDeleteAnyMessage Разрешено удалять любые сообщения в обсуждениях
 * @property {Boolean} CanDeleteOwnMessage Разрешено удалять собственные сообщения в обсуждениях
 * @property {Boolean} CanCreateEvent Разрешено создавать события в календаре
 * @property {Boolean} CanChangeAnyEvent Разрешено изменять любые события в календаре
 * @property {Boolean} CanChangeOwnEvent Разрешено изменять собственные события в календаре
 * @property {Boolean} CanDeleteAnyEvent Разрешено удалять любые события в календаре
 * @property {Boolean} CanDeleteOwnEvent Разрешено удалять собственные события в календаре
 * @property {Boolean} CanChangeStudentRoles Разрешено изменять роли студентов в проекте
 */

export default {
    /**
     * Получить каталог карточек сайтов
     * @param {Object} queryParams Фильтры и пагинация
     */
    getWorkspaceCatalogue: async function (queryParams) {
        const response = await axiosInstance.get('/v2/catalog', {
            params: queryParams,
        });
        return response.data;
    },
    getShowcaseCatalogue: async function (queryParams) {
        const response = await axiosInstance.get('/v2/showcase', {
            params: queryParams,
            paramsSerializer: customParamsSerializer,
        });
        return response.data;
    },
    getShowcaseTypes: async function () {
        const response = await axiosInstance.get('/v2/showcase/types');
        return response.data;
    },

    getShowcaseCard: async function (id) {
        const response = await axiosInstance.get(`/showcase/${id}`);
        return response.data;
    },

    // https://teamproject-tst.dit.urfu.ru/api/showcase/a202c7be-1804-425a-8064-d7effd4ee4af

    getNumberOfWorkspaces: async function (year, term) {
        const response = await axiosInstance.get('/v2/catalog/total', {
            params: {
                year: year,
                semester: term,
            },
        });
        return response.data;
    },

    getUserRoleStat: async function (queryParams) {
        const response = await axiosInstance.get('/v2/catalog/user-roles/count', {
            params: queryParams,
        });
        return response.data;
    },

    /**
     * Получить минимальную информацию о сайте экземпляра проекта
     * @param {String} instanceId 
     */
    getBriefInfo: async function (instanceId) {
        const response = await axiosInstance.get(`/v2/${URL_PART_WORKSPACES}/${instanceId}`);
        return response.data;
    },

    /**
     * Получить описание паспорта проекта по заданному идентификатору экземпляра проекта
     * @param {String} instanceId
     */
    getProjectDetails: async function (instanceId) {
        const response = await axiosInstance.get(`/v2/${URL_PART_WORKSPACES}/${instanceId}/details`);
        return response.data;
    },

    getProjectFeedbacksAll: async function (instanceId) {
        const response = await axiosInstance.get(`/v2/workspaces/${instanceId}/feedbacks/all`);
        return response.data;
    },

    getExternalScores: async function (instanceId) {
        const response = await axiosInstance.get(`/v2/${URL_PART_WORKSPACES}/${instanceId}/scores/external`);
        return response.data;
    },

    /**
     * Получить список итераций экземпляра проекта
     * @param {String} instanceId 
     * @returns {Promise<IterationListItem[]>}
     */
    getIterations: async function (instanceId) {
        const response = await axiosInstance.get(`/v2/${URL_PART_WORKSPACES}/${instanceId}/${URL_PART_ITERATIONS}`);
        return response.data;
    },

    /**
     * Получить результаты проекта
     * @param {String} instanceId 
     */
    getProjectResult: async function (instanceId) {
        const response = await axiosInstance.get(`/v2/${URL_PART_WORKSPACES}/${instanceId}/project-result`);
        return response.data;
    },

    /**
     * Получить отдельный файл
     * @param {String} instanceId 
     */
    getProjectFile: async function (instanceId) {
        const response = await axiosInstance.get(`/v2/project-result/${instanceId}`);
        return response.data;
    },

    /**
     * Изменить результаты проекта
     * @param {String} instanceId
     * @param {JSON} form
     */
    updateProjectResult: async function (instanceId, form) {
        const response = await axiosInstance.put(`/v2/${URL_PART_WORKSPACES}/${instanceId}/project-result`, form);
        return response.data;
    },

    /**
    * Изменить превью проекта
    * @param {String} instanceId
    * @param {JSON} form
    */
    uploadProjectResultReview: async function (instanceId, form) {
        const response = await axiosInstance.put(`/v2/${URL_PART_WORKSPACES}/${instanceId}/project-result/preview`, form);
        return response.data;
    },

    /**
    * Удалить превью проекта
    * @param {String} instanceId
    */
    deleteProjectResultReview: async function (instanceId) {
        const response = await axiosInstance.delete(`/v2/${URL_PART_WORKSPACES}/${instanceId}/project-result/preview`);
        return response.data;
    },

    /**
    * Изменить картинки проекта
    * @param {String} instanceId
    * @param {JSON} image
    */
    uploadProjectResultImage: async function (instanceId, image) {
        const response = await axiosInstance.post(`/v2/${URL_PART_WORKSPACES}/${instanceId}/project-result/images`, image);
        return response.data;
    },

    /**
    * Удалить картинки проекта
    * @param {String} instanceId
    * @param {String} imageId
    */
    deleteProjectResultImage: async function (instanceId, imageId) {
        const response = await axiosInstance.delete(`/v2/${URL_PART_WORKSPACES}/${instanceId}/project-result/images/${imageId}`);
        return response.data;
    },

    /**
    * Изменить дополнительные файлы проекта
    * @param {String} instanceId
    * @param {JSON} form
    */
    uploadProjectResultAttachment: async function (instanceId, form) {
        const response = await axiosInstance.post(`/v2/${URL_PART_WORKSPACES}/${instanceId}/project-result/attachments`, form);
        return response.data;
    },

    /**
    * Удалить дополнительные файлы проекта
    * @param {String} instanceId
    * @param {JSON} form
    */
    deleteProjectResultAttachment: async function (instanceId, attachmentId) {
        const response = await axiosInstance.delete(`/v2/${URL_PART_WORKSPACES}/${instanceId}/project-result/attachments/${attachmentId}`);
        return response.data;
    },

    /**
     * Создать новую итерацию
     * @param {String} instanceId 
     * @param {Object} createIterationDTO 
     */
    createIteration: async function (instanceId, createIterationDTO) {
        const response = await axiosInstance.post(`/v2/${URL_PART_WORKSPACES}/${instanceId}/${URL_PART_ITERATIONS}`, createIterationDTO);
        return response.data;
    },

    /**
     * Получить запланированные события
     * @returns {Promise<CalendarEvent[]>}
     */
    getEvents: async function (instanceId) {
        const response = await axiosInstance.get(`/v2/project-instances/${instanceId}/pages/meetings`);
        return response.data;
    },

    /**
     * Создать новое событие в календаре
     * @param {String} instanceId 
     * @param {Object} createEventDTO 
     */
    createEvent: async function (instanceId, createEventDTO) {
        const response = await axiosInstance.post(`/v2/${URL_PART_WORKSPACES}/${instanceId}/${URL_PART_EVENTS}`, createEventDTO);
        return response.data;
    },

    createProtection: async function (instanceId, createProtectionDTO) {
        const response = await axiosInstance.put(`/v2/${URL_PART_WORKSPACES}/${instanceId}/protection`, createProtectionDTO);
        return response.data;
    },

    getProtectionDataForExpert: async function (instanceId) {
        const response = await axiosInstance.get(`/v2/${URL_PART_WORKSPACES}/${instanceId}/protection/summary`);
        return response.data;
    },

    getFeedbackProtection: async function (instanceId) {
        const response = await axiosInstance.get(`/v2/workspaces/${instanceId}/protection/feedback`);
        return response.data;
    },

     getFeedbackStudent: async function (instanceId, studentId) {
        const response = await axiosInstance.get(`/v2/workspaces/${instanceId}/protection/feedback/${studentId}`);
        return response.data;
    },

    getProtections: async function (queryParams) {
        const response = await axiosInstance.get('/v2/protections', {
            params: queryParams,
            paramsSerializer: customParamsSerializer,
        });
        return response.data;
    },

    updateFeedbackProtection: async function (instanceId, updateFeedbackDTO) {
        const response = await axiosInstance.put(`/v2/workspaces/${instanceId}/protection/feedback`, updateFeedbackDTO);
        return response.data;
    },

    updateFeedbackStudent: async function (instanceId, studentId, updateFeedbackDTO) {
        const response = await axiosInstance.patch(`/v2/workspaces/${instanceId}/protection/feedback/${studentId}`, updateFeedbackDTO);
        return response.data;
    },

    getSchedule: async function (instanceId, date, userIds) {
        const response = await axiosInstance.get(`/v2/${URL_PART_WORKSPACES}/${instanceId}/schedule/${date}`, {
            params: {
                user: userIds,
            },
            paramsSerializer: function (params) {
                return qs.stringify(params, {
                    arrayFormat: 'repeat',
                });
            },
        });
        return response.data;
    },

    /**
     * Получить все сообщения из обсуждений
     * @param {String} instanceId
     */
    getDiscussionMessages: async function (instanceId) {
        const response = await axiosInstance.get(`/v2/${URL_PART_WORKSPACES}/${instanceId}/${URL_PART_DISCUSSION_MESSAGES}`);
        return response.data;
    },

    /**
     * Создать новое сообщение в обсуждениях
     * @param {String} instanceId 
     * @param {Object} createDiscussionMessageDTO 
     */
    createDiscussionMessage: async function (instanceId, createDiscussionMessageDTO) {
        const response = await axiosInstance.post(`/v2/${URL_PART_WORKSPACES}/${instanceId}/${URL_PART_DISCUSSION_MESSAGES}`, createDiscussionMessageDTO);
        return response.data;
    },

    /**
     * Получить данные для формирования страницы "Команда"
     */
    getTeam: async function (instanceId) {
        const response = await axiosInstance.get(`/v2/${URL_PART_WORKSPACES}/${instanceId}/${URL_PART_TEAM}`);
        return response.data;
    },

    /**
     * Получить список студентов, которых пользователь может назначить исполнителем задачи
     */
    getStudents: async function (instanceId) {
        const response = await axiosInstance.get(`/v2/${URL_PART_WORKSPACES}/${instanceId}/students`);
        return response.data;
    },

    /**
     * Получить дерево папок
     */
    getDocumentFolders: async function (instanceId) {
        const response = await axiosInstance.get(`/v2/${URL_PART_WORKSPACES}/${instanceId}/folders`);
        return response.data;
    },

    /**
     * Получить содержимое корневой папки документов
     */
    getDocumentsOnRootLevel: async function (instanceId) {
        const response = await axiosInstance.get(`/v2/${URL_PART_WORKSPACES}/${instanceId}/${URL_PART_DOCUMENTS}`);
        return response.data;
    },

    /**
     * Получить содержимое папки с результатами проекта
     */
    getDocumentsInProjectResultFolder: async function (instanceId) {
        const response = await axiosInstance.get(`/v2/${URL_PART_WORKSPACES}/${instanceId}/${URL_PART_DOCUMENTS}/results`);
        return response.data;
    },

    /**
     * Создать документ в корневой папке
     */

    createFolderOnRootLevel: async function (instanceId, dto) {
        const response = await axiosInstance.post(`/v2/${URL_PART_WORKSPACES}/${instanceId}/${URL_PART_DOCUMENTS}/folders`, dto);
        return response.data;
    },
    createLinkOnRootLevel: async function (instanceId, dto) {
        const response = await axiosInstance.post(`/v2/${URL_PART_WORKSPACES}/${instanceId}/${URL_PART_DOCUMENTS}/links`, dto);
        return response.data;
    },
    createFileOnRootLevel: async function (instanceId, dto) {
        const response = await axiosInstance.post(`/v2/${URL_PART_WORKSPACES}/${instanceId}/${URL_PART_DOCUMENTS}/files`, dto);
        return response.data;
    },

    /**
     * Создать документ в папке с результатами проекта
     */

    createFolderInProjectResultFolder: async function (instanceId, dto) {
        const response = await axiosInstance.post(`/v2/${URL_PART_WORKSPACES}/${instanceId}/${URL_PART_DOCUMENTS}/results/folders`, dto);
        return response.data;
    },
    createLinkInProjectResultFolder: async function (instanceId, dto) {
        const response = await axiosInstance.post(`/v2/${URL_PART_WORKSPACES}/${instanceId}/${URL_PART_DOCUMENTS}/results/links`, dto);
        return response.data;
    },
    createFileInProjectResultFolder: async function (instanceId, dto) {
        const response = await axiosInstance.post(`/v2/${URL_PART_WORKSPACES}/${instanceId}/${URL_PART_DOCUMENTS}/results/files`, dto);
        return response.data;
    },

    deleteDocumentInProjectResultFolder: async function (instanceId, fileId) {
        const response = await axiosInstance.delete(`/v2/${URL_PART_WORKSPACES}/${instanceId}/${URL_PART_DOCUMENTS}/results/${fileId}`);
        return response.data;
    },

    /**
     * Создать документ - отчет по проекту
     */
    createProjectReport: async function (instanceId, dto) {
        const response = await axiosInstance.put(`/v2/${URL_PART_WORKSPACES}/${instanceId}/${URL_PART_DOCUMENTS}/results/report`, dto);
        return response.data;
    },

    /**
    * Получить превью проекта
    * @param {Number} id Идентификатор документа
    */
    getPreview: async function (id) {
        const response = await axiosInstance.get(`/v2/documents/${id}/download`, {
            responseType: 'blob',
        });

        return URL.createObjectURL(response.data)
    },

    /**
     * Создать документ - презентацию проекта
     */
    createProjectPresentation: async function (instanceId, dto) {
        const response = await axiosInstance.put(`/v2/${URL_PART_WORKSPACES}/${instanceId}/${URL_PART_DOCUMENTS}/results/presentation`, dto);
        return response.data;
    },

    /**
     * Создать документ - презентацию проекта
     */
    deleteProjectPresentation: async function (instanceId, presentationId) {
        const response = await axiosInstance.delete(`/v2/${URL_PART_WORKSPACES}/${instanceId}/${URL_PART_DOCUMENTS}/results/presentation/${presentationId}`);
        return response.data;
    },

    /**
    * Закрыть проект
    */
    closeExamSheet: async function (instanceId, form) {
        const response = await axiosInstance.post(`/v2/${URL_PART_WORKSPACES}/${instanceId}/close-exam-sheet`, form);
        return response.data;
    },

    /**
    * Создать отраслевого эксперта
    */
    createIndustryExpert: async function (instanceId, form) {
        const response = await axiosInstance.post(`/v2/${URL_PART_WORKSPACES}/${instanceId}/project-result/industry-experts`, form);
        return response.data;
    },

    /**
    * Изменить отраслевого эксперта
    */
    editIndustryExpert: async function (instanceId, expertId, form) {
        const response = await axiosInstance.put(`/v2/${URL_PART_WORKSPACES}/${instanceId}/project-result/industry-experts/${expertId}`, form);
        return response.data;
    },

    /**
    * Удалить отраслевого эксперта
    */
    deleteIndustryExpert: async function (instanceId, expertId) {
        const response = await axiosInstance.delete(`/v2/${URL_PART_WORKSPACES}/${instanceId}/project-result/industry-experts/${expertId}`);
        return response.data;
    },

    /**
     * Опубликовать документы с результатами проекта
     */
    publishResultDocuments: async function (instanceId, dto) {
        const response = await axiosInstance.post(`/v2/${URL_PART_WORKSPACES}/${instanceId}/${URL_PART_DOCUMENTS}/results/publish`, dto);
        return response.data;
    },

    /**
     * Отменить публикацию документов с результатами проекта
     */
    unpublishResultDocuments: async function (instanceId) {
        const response = await axiosInstance.post(`/v2/${URL_PART_WORKSPACES}/${instanceId}/${URL_PART_DOCUMENTS}/results/unpublish`);
        return response.data;
    },

    /**
     * Отправка на согласование для публикации (куратор/РОП/админ)
     */
    sendApproval: async function (instanceId, flags) {
        const response = await axiosInstance.post(`/v2/${URL_PART_WORKSPACES}/${instanceId}/project-result/publish`, flags);
        return response.data;
    },

    /**
     * Скачать сертификат
     */
    downloadCertificate: async function (studentId) {
        const response = await axiosCertificateInstance.get(`/student/${studentId}`);
        return response.data;
    },

    /**
     * Получить данные для формирования страницы "Лента событий"
     */
    getTimeline: async function (instanceId) {
        const response = await axiosInstance.get(`/v2/${URL_PART_WORKSPACES}/${instanceId}/timeline`);
        return response.data;
    },

    /**
     * Получить данные для формирования страницы "Результаты проекта"
     */
    getResult: async function (instanceId) {
        const response = await axiosInstance.get(`/v2/${URL_PART_WORKSPACES}/${instanceId}/result`);
        return response.data;
    },

    /**
     * Публикация визитки на витринах
     */
    publicateCardForShowcase: async function (instanceId, flags) {
        const response = await axiosInstance.post(`/v2/${URL_PART_WORKSPACES}/${instanceId}/project-result/publish`, flags);
        return response.data;
    },

    /**
     * Получить оценку за пересдачу для заданного студента
     */
    getStudentRetakedScore: async function (instanceId, studentId) {
        const response = await axiosInstance.get(`/v2/${URL_PART_WORKSPACES}/${instanceId}/students/${studentId}/scores/retaked`);
        return response.data;
    },

    /**
     * Поставить оценку за пересдачу для заданного студента
     */
    setStudentRetakedScore: async function (instanceId, studentId, dto) {
        const response = await axiosInstance.put(`/v2/${URL_PART_WORKSPACES}/${instanceId}/students/${studentId}/scores/retaked`, dto);
        return response.data;
    },

    /**
     * Получить оценку СОЭК (по подгруппам)
     */
    getExpertsScoreOld: async function (instanceId) {
        const response = await axiosInstance.get(`/v2/${URL_PART_WORKSPACES}/${instanceId}/experts-score/old`);
        return response.data;
    },

    /**
     * Поставить оценку СОЭК (по подгруппам)
     */
    setExpertsScoreOld: async function (instanceId, dto) {
        const response = await axiosInstance.put(`/v2/${URL_PART_WORKSPACES}/${instanceId}/experts-score/old`, dto);
        return response.data;
    },

    /**
     * Получить оценку СОЭК (по экземпляру проекта)
     */
    getExpertsScoreNew: async function (instanceId) {
        const response = await axiosInstance.get(`/v2/${URL_PART_WORKSPACES}/${instanceId}/experts-score/new`);
        return response.data;
    },

    /**
     * Поставить оценку СОЭК (по экземпляру проекта)
     */
    setExpertsScoreNew: async function (instanceId, dto) {
        const response = await axiosInstance.put(`/v2/${URL_PART_WORKSPACES}/${instanceId}/experts-score/new`, dto);
        return response.data;
    },

    /**
     * Загрузить протокол экспертной комиссии
     */
    uploadProjectInstanceProtocol: async function (instanceId, dto) {
        const response = await axiosInstance.put(`/v2/${URL_PART_WORKSPACES}/${instanceId}/protocol`, dto);
        return response.data;
    },

    /**
     * Досрочно завершить период оценивания
     */
    closeGrading: async function (instanceId) {
        const response = await axiosInstance.patch(`/v2/${URL_PART_WORKSPACES}/${instanceId}/close-grading`, {});
        return response.data;
    },

    /**
     * Отменить Досрочно завершить период оценивания
     */
    openGrading: async function (instanceId) {
        const response = await axiosInstance.patch(`/v2/${URL_PART_WORKSPACES}/${instanceId}/open-grading`, {});
        return response.data;
    },

    /**
     * Отметить проект как "завершенный"
     */
    completeProject: async function (instanceId) {
        const response = await axiosInstance.patch(`/v2/${URL_PART_WORKSPACES}/${instanceId}/complete`, {});
        return response.data;
    },

    /**
     * Отменить "завершенность" проекта
     */
    uncompleteProject: async function (instanceId) {
        const response = await axiosInstance.patch(`/v2/${URL_PART_WORKSPACES}/${instanceId}/reopen-exam-sheet`, {});
        return response.data;
    },

    /**
     * Получить детализацию оценок
     */
    getGradingDetails: async function (instanceId) {
        const response = await axiosInstance.get(`/v2/${URL_PART_WORKSPACES}/${instanceId}/scores/details`);
        return response.data;
    },

    /**
     * Создать в GitLab группу пользователей и репозиторий
     */
    createGitRepository: async function (instanceId) {
        const response = await axiosInstance.post(`/v2/${URL_PART_WORKSPACES}/${instanceId}/git/create`, {});
        return response.data;
    },

    changeGitUserAccessLevel: async function (instanceId, userId, accessLevelId) {
        const response = await axiosInstance.put(`/v2/${URL_PART_WORKSPACES}/${instanceId}/users/${userId}/git/role`, {
            accessLevelId,
        });
        return response.data;
    },

    inviteExperts: async function (instanceId, userIds) {
        const response = await axiosInstance.post(`/v2/${URL_PART_WORKSPACES}/${instanceId}/experts`, userIds);
        return response.data;
    },

    /**
     * Отменить блокировку команды проекта от изменений
     */
    unlockTeam: async function (instanceId) {
        const response = await axiosInstance.post(`/v2/${URL_PART_WORKSPACES}/${instanceId}/team/unlock`, {});
        return response.data;
    },
};
