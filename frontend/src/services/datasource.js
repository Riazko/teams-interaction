import { BASE_URL } from './datasource/common/axios_instance';

import periodApi from './datasource/period';
import programApi from './datasource/program';
import projectApi from './datasource/project';
import estimateApi from './datasource/estimate';
import widgetApi from './datasource/widgets';
import workspaceApi from './datasource/workspace';
import calendarApi from './datasource/calendar';
import discussionApi from './datasource/discussion';
import participantApi from './datasource/participant';
import iterationApi from './datasource/iteration';
import taskApi from './datasource/task';
import documentApi from './datasource/document';
import downloadApi from './datasource/download';
import maintenanceApi from './datasource/maintenance';
import userApi from './datasource/user';
import subgroupApi from './datasource/subgroup';
import adminApi from './datasource/admin';
import expertsApi from './datasource/experts';
import companyApi from './datasource/company';

import { NotFoundError, ForbiddenError, ValidationError } from './datasource/common/errors';

export default {
    baseUrl: BASE_URL,

    getPeriods: periodApi.getPeriods,
    getEducationalPrograms: programApi.getEducationalPrograms,
    getMyEducationalPrograms: programApi.getMyEducationalPrograms,

    getProjectsStatistics: projectApi.getProjectsStatistics,

    estimateCurator: estimateApi.estimateCurator,
    estimateStudent: estimateApi.estimateStudent,

    // api v2
    getWorkspaceCatalogue: workspaceApi.getWorkspaceCatalogue,
    getNumberOfWorkspaces: workspaceApi.getNumberOfWorkspaces,
    getUserRoleStat: workspaceApi.getUserRoleStat,

    getBriefInfo: workspaceApi.getBriefInfo,

    closeGrading: workspaceApi.closeGrading,
    openGrading: workspaceApi.openGrading,
    completeProject: workspaceApi.completeProject,
    uncompleteProject: workspaceApi.uncompleteProject,
    publishResultDocuments: workspaceApi.publishResultDocuments,
    unpublishResultDocuments: workspaceApi.unpublishResultDocuments,
    createGitRepository: workspaceApi.createGitRepository,
    changeGitUserAccessLevel: workspaceApi.changeGitUserAccessLevel,

    getProgressWidget: widgetApi.getProgressWidget,
    getTeamWidget: widgetApi.getTeamWidget,
    getDocumentsWidget: widgetApi.getDocumentsWidget,
    getCalendarWidget: widgetApi.getCalendarWidget,

    getProjectDetails: workspaceApi.getProjectDetails,
    getProjectFeedbacksAll: workspaceApi.getProjectFeedbacksAll,
    getExternalScores: workspaceApi.getExternalScores,
    downloadProjectAttachment: downloadApi.downloadProjectAttachment,
    getCompanies: companyApi.getCompanies,

    getIterations: workspaceApi.getIterations,
    getIteration: iterationApi.getIteration,
    createIteration: workspaceApi.createIteration,
    createIterations: iterationApi.createIterations,
    updateIteration: iterationApi.updateIteration,
    deleteIteration: iterationApi.deleteIteration,
    getIterationCustomerComments: iterationApi.getIterationCustomerComments,
    publishIterationResultDocuments: iterationApi.publishIterationResultDocuments,
    unPublishIterationResultDocuments: iterationApi.unPublishIterationResultDocuments,

    getIterationTasks: iterationApi.getIterationTasks,
    getIterationTaskAttachments: iterationApi.getIterationTaskAttachments,
    getTask: taskApi.getTask,
    createTask: iterationApi.createTask,
    updateTask: taskApi.updateTask,
    deleteTask: taskApi.deleteTask,
    moveTask: taskApi.moveTask,
    createTaskAttachment: taskApi.createTaskAttachment,
    createTaskComment: taskApi.createTaskComment,
    downloadTaskAttachment: downloadApi.downloadTaskAttachment,
    downloadTaskList: downloadApi.downloadTaskList,

    getDocumentFolders: workspaceApi.getDocumentFolders,
    getDocumentsOnRootLevel: workspaceApi.getDocumentsOnRootLevel,
    getDocumentsInFolder: documentApi.getDocumentsInFolder,
    getDocumentsInProjectResultFolder: workspaceApi.getDocumentsInProjectResultFolder,
    createFolderOnRootLevel: workspaceApi.createFolderOnRootLevel,
    createLinkOnRootLevel: workspaceApi.createLinkOnRootLevel,
    createFileOnRootLevel: workspaceApi.createFileOnRootLevel,
    createFolderInFolder: documentApi.createFolderInFolder,
    createLinkInFolder: documentApi.createLinkInFolder,
    createFileInFolder: documentApi.createFileInFolder,
    createFolderInProjectResultFolder: workspaceApi.createFolderInProjectResultFolder,
    createLinkInProjectResultFolder: workspaceApi.createLinkInProjectResultFolder,
    createFileInProjectResultFolder: workspaceApi.createFileInProjectResultFolder,
    createFolderInIterationResultFolder: iterationApi.createFolderInIterationResultFolder,
    createLinkInIterationResultFolder: iterationApi.createLinkInIterationResultFolder,
    createFileInIterationResultFolder: iterationApi.createFileInIterationResultFolder,
    createFolderInIterationAttachmentFolder: iterationApi.createFolderInIterationAttachmentFolder,
    createLinkInIterationAttachmentFolder: iterationApi.createLinkInIterationAttachmentFolder,
    createFileInIterationAttachmentFolder: iterationApi.createFileInIterationAttachmentFolder,
    createProjectReport: workspaceApi.createProjectReport,
    createProjectPresentation: workspaceApi.createProjectPresentation,
    
    getIterationDocumentsResults: iterationApi.getIterationDocumentsResults,
    getIterationDocumentsAttachments: iterationApi.getIterationDocumentsAttachments,
    updateDocument: documentApi.updateDocument,
    deleteDocument: documentApi.deleteDocument,
    downloadDocument: downloadApi.downloadDocument,

    getTeam: workspaceApi.getTeam,
    getStudents: workspaceApi.getStudents,
    unlockTeam: workspaceApi.unlockTeam,
    updateRoleForParticipant: participantApi.updateRoleForParticipant,
    updateCompetencyBasedRoleForParticipant: participantApi.updateCompetencyBasedRoleForParticipant,

    getEvents: workspaceApi.getEvents,
    getEvent: calendarApi.getEvent,
    getMeetingDataForCreation: calendarApi.getMeetingDataForCreation,
    getProtection: calendarApi.getProtection,
    getProtections: workspaceApi.getProtections,
    getFeedbackProtection: workspaceApi.getFeedbackProtection,
    getFeedbackStudent: workspaceApi.getFeedbackStudent,
    getProtectionDataForExpert: workspaceApi.getProtectionDataForExpert,
    createEvent: workspaceApi.createEvent,
    createProtection: workspaceApi.createProtection,
    createProtections: calendarApi.createProtections,
    updateEvent: calendarApi.updateEvent,
    updateFeedbackProtection: workspaceApi.updateFeedbackProtection,
    updateFeedbackStudent: workspaceApi.updateFeedbackStudent,
    deleteEvent: calendarApi.deleteEvent,
    getSchedule: workspaceApi.getSchedule,
    getEventWorkspace: calendarApi.getEventWorkspace,

    getDiscussionMessages: workspaceApi.getDiscussionMessages,
    createDiscussionMessage: workspaceApi.createDiscussionMessage,
    deleteDiscussionMessage: discussionApi.deleteDiscussionMessage,

    getTimeline: workspaceApi.getTimeline,

    syncProjects: maintenanceApi.syncProjects,
    syncTeams: maintenanceApi.syncTeams,
    indexCatalogue: maintenanceApi.indexCatalogue,
    runDailyJob: maintenanceApi.runDailyJob,

    getEstimations: estimateApi.getEstimations,
    getResult: workspaceApi.getResult,
    getStudentRetakedScore: workspaceApi.getStudentRetakedScore,
    setStudentRetakedScore: workspaceApi.setStudentRetakedScore,
    getExpertsScoreOld: workspaceApi.getExpertsScoreOld,
    setExpertsScoreOld: workspaceApi.setExpertsScoreOld,
    getExpertsScoreNew: workspaceApi.getExpertsScoreNew,
    setExpertsScoreNew: workspaceApi.setExpertsScoreNew,
    getGradingDetails: workspaceApi.getGradingDetails,
    saveOverriddenGrades: iterationApi.saveOverriddenGrades,

    downloadSubgroupProtocol: downloadApi.downloadSubgroupProtocol,
    downloadProjectInstanceProtocol: downloadApi.downloadProjectInstanceProtocol,
    getProjectInstanceProtocol: downloadApi.getProjectInstanceProtocol,
    uploadSubgroupProtocol: subgroupApi.uploadSubgroupProtocol,
    uploadProjectInstanceProtocol: workspaceApi.uploadProjectInstanceProtocol,

    getUserProfile: userApi.getUserProfile,
    updateUserProfile: userApi.updateUserProfile,
    getUserBotSecret: userApi.getUserBotSecret,
    getUserIsAdmin: userApi.getUserIsAdmin,
    closeAdvert: userApi.closeAdvert,

    getAdminEduPeriods: adminApi.getAdminEduPeriods,
    getEduPeriod: adminApi.getEduPeriod,
    createEduPeriod: adminApi.createEduPeriod,
    setCurrentEduPeriod: adminApi.setCurrentEduPeriod,
    getUsers: adminApi.getUsers,
    getUserPermissions: adminApi.getUserPermissions,
    setUserPermissions: adminApi.setUserPermissions,
    getImpersonatedUsers: adminApi.getImpersonatedUsers,
    changeUserImpersonation: adminApi.changeUserImpersonation,
    deleteUserImpersonation: adminApi.deleteUserImpersonation,
    updateUserFullname: adminApi.updateUserFullname,
    getFeatureFlags: adminApi.getFeatureFlags,
    setFeatureFlag: adminApi.setFeatureFlag,

    getExperts: expertsApi.getExperts,
    getExpertsCompetences: expertsApi.getExpertsCompetences,
    getExpertsPrograms: expertsApi.getExpertsPrograms,
    inviteExperts: workspaceApi.inviteExperts,

    downloadCertificate: workspaceApi.downloadCertificate,

    getProjectResult: workspaceApi.getProjectResult,
    updateProjectResult: workspaceApi.updateProjectResult,
    getProjectFile: workspaceApi.getProjectFile,
    uploadProjectResultReview: workspaceApi.uploadProjectResultReview,
    deleteProjectResultReview: workspaceApi.deleteProjectResultReview,
    uploadProjectResultImage: workspaceApi.uploadProjectResultImage,
    deleteProjectResultImage: workspaceApi.deleteProjectResultImage,
    uploadProjectResultAttachment: workspaceApi.uploadProjectResultAttachment,
    deleteProjectResultAttachment: workspaceApi.deleteProjectResultAttachment,
    deleteProjectPresentation: workspaceApi.deleteProjectPresentation,
    deleteDocumentInProjectResultFolder: workspaceApi.deleteDocumentInProjectResultFolder,
    getPreview: workspaceApi.getPreview,
    closeExamSheet: workspaceApi.closeExamSheet,
    createIndustryExpert: workspaceApi.createIndustryExpert,
    editIndustryExpert: workspaceApi.editIndustryExpert,
    deleteIndustryExpert: workspaceApi.deleteIndustryExpert,
    sendApproval: workspaceApi.sendApproval,
    publicateCardForShowcase: workspaceApi.publicateCardForShowcase,
    getShowcaseCatalogue: workspaceApi.getShowcaseCatalogue,
    getShowcaseCard: workspaceApi.getShowcaseCard,
    getShowcaseTypes: workspaceApi.getShowcaseTypes,

    throwError: adminApi.throwError,
};

export {
    ForbiddenError,
    NotFoundError,
    ValidationError,
};
