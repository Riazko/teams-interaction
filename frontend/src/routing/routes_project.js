import ProjectAboutPage                            from '../components/pages/project-about/project-about.vue';

import ProjectTasksPage                            from '../components/pages/project-tasks/project-tasks.vue';
import ProjectTaskPage                             from '../components/pages/project-task/project-task.vue';
import ProjectTeamPage                             from '../components/pages/project-team/project-team.vue';
import ProjectTimelinePage                         from '../components/pages/project-timeline/project-timeline.vue';
import ProjectDocumentsFolderRootPage              from '../components/pages/project-documents/project-documents-folder-root.vue';
import ProjectDocumentsFolderChildPage             from '../components/pages/project-documents/project-documents-folder-child.vue';
import ProjectDocumentsFolderResults               from '../components/pages/project-documents/project-documents-folder-results.vue';
import ProjectDocumentsFolderIterationResults      from '../components/pages/project-documents/project-documents-folder-iteration-results.vue';
import ProjectDocumentsFolderIterationAttachments  from '../components/pages/project-documents/project-documents-folder-iteration-attachments.vue';
import ProjectCalendarPage                         from '../components/pages/project-calendar/project-calendar.vue';
import ProjectCalendarMeetingPage                  from '../components/pages/project-calendar/project-calendar-meeting.vue';
import ProjectCalendarCreateMeetingPage            from '../components/pages/project-calendar/project-calendar-create-meeting.vue';
import ProjectCalendarChangeMeetingPage            from '../components/pages/project-calendar/project-calendar-change-meeting.vue';
import ProjectDiscussionPage                       from '../components/pages/project-discussion/project-discussion.vue';
import ProjectRatingEstimatePage                   from '../components/pages/project-rating-estimate/project-rating-estimate.vue';
import ProjectRatingReportPage                     from '../components/pages/project-rating-report/project-rating-report.vue'
import ProjectRatingResultPage                     from '../components/pages/project-rating-result/project-rating-result.vue';
import ProjectRatingDetailsPage                    from '../components/pages/project-rating-details/project_rating_details.vue';
import ProjectFeedbackPage                         from '../components/pages/project-feedback/project-feedback.vue';
import FeedbackForm                                from '@/components/pages/project-calendar/feedback-form.vue';

import { PARAMETER_NAME_TASK_ID, PARAMETER_NAME_DIRECTORY_ID, PARAMETER_NAME_MEETING_ID, PARAMETER_NAME_ITERATION_ID } from './route_parameters';

import {
    ROUTE_NAME_PROJECT_INFO,
    ROUTE_NAME_PROJECT_TASKS,
    ROUTE_NAME_PROJECT_TASK,
    ROUTE_NAME_PROJECT_TEAM,
    ROUTE_NAME_PROJECT_EVENTS,
    ROUTE_NAME_PROJECT_DOCUMENTS,
    ROUTE_NAME_PROJECT_DOCUMENTS_RESULTS,
    ROUTE_NAME_PROJECT_DOCUMENTS_ITERATION_RESULTS,
    ROUTE_NAME_PROJECT_DOCUMENTS_ITERATION_ATTACHMENTS,
    ROUTE_NAME_PROJECT_DOCUMENTS_IN_FOLDER,
    ROUTE_NAME_PROJECT_CALENDAR,
    ROUTE_NAME_PROJECT_CALENDAR_MEETING,
    ROUTE_NAME_CREATE_MEETING,
    ROUTE_NAME_CHANGE_MEETING,
    ROUTE_NAME_PROJECT_DISCUSSION,
    ROUTE_NAME_PROJECT_ESTIMATES_ESTIMATE,
    ROUTE_NAME_PROJECT_ESTIMATES_RESULT,
    ROUTE_NAME_PROJECT_ESTIMATES_DETAILS,
    ROUTE_NAME_PROJECT_ESTIMATES_REPORT,
    ROUTE_NAME_PROJECT_ESTIMATES_FEEDBACK,
    ROUTE_NAME_FEEDBACK,
} from './route_name';


export default [
    {
        path: 'about',
        name: ROUTE_NAME_PROJECT_INFO,
        component: ProjectAboutPage,
        props: true,
    },
    {
        path: 'tasks',
        name: ROUTE_NAME_PROJECT_TASKS,
        component: ProjectTasksPage,
        props: true,
        children: [
            {
                path: `:${PARAMETER_NAME_TASK_ID}`,
                name: ROUTE_NAME_PROJECT_TASK,
                component: ProjectTaskPage,
                props: true,
            },
        ],
    },
    {
        path: 'team',
        name: ROUTE_NAME_PROJECT_TEAM,
        component: ProjectTeamPage,
        props: true,
    },
    {
        path: 'events',
        name: ROUTE_NAME_PROJECT_EVENTS,
        component: ProjectTimelinePage,
        props: true,
    },
    {
        path: 'documents',
        name: ROUTE_NAME_PROJECT_DOCUMENTS,
        component: ProjectDocumentsFolderRootPage,
        props: true,
    },
    {
        path: 'documents/results',
        name: ROUTE_NAME_PROJECT_DOCUMENTS_RESULTS,
        component: ProjectDocumentsFolderResults,
        props: true,
    },
    {
        path: `documents/iteration/:${PARAMETER_NAME_ITERATION_ID}/results`,
        name: ROUTE_NAME_PROJECT_DOCUMENTS_ITERATION_RESULTS,
        component: ProjectDocumentsFolderIterationResults,
        props: true,
    },
    {
        path: `documents/iteration/:${PARAMETER_NAME_ITERATION_ID}/attachments`,
        name: ROUTE_NAME_PROJECT_DOCUMENTS_ITERATION_ATTACHMENTS,
        component: ProjectDocumentsFolderIterationAttachments,
        props: true,
    },
    {
        path: `documents/:${PARAMETER_NAME_DIRECTORY_ID}`,
        name: ROUTE_NAME_PROJECT_DOCUMENTS_IN_FOLDER,
        component: ProjectDocumentsFolderChildPage,
        props: true,
    },
    {
        path: 'calendar',
        name: ROUTE_NAME_PROJECT_CALENDAR,
        component: ProjectCalendarPage,
        props: true,
    },
    {
        path: `meetings/create`,
        name: ROUTE_NAME_CREATE_MEETING,
        component: ProjectCalendarCreateMeetingPage,
        props: true,
    },
    {
        path: `meetings/:${PARAMETER_NAME_MEETING_ID}`,
        name: ROUTE_NAME_PROJECT_CALENDAR_MEETING,
        component: ProjectCalendarMeetingPage,
        props: true,
    },
    {
        path: `meetings/:${PARAMETER_NAME_MEETING_ID}/change`,
        name: ROUTE_NAME_CHANGE_MEETING,
        component: ProjectCalendarChangeMeetingPage,
        props: true,
    },
    {
        path: `feedback`,
        name: ROUTE_NAME_FEEDBACK,
        component: FeedbackForm,
        props: true,
    },
    {
        path: 'discussion',
        name: ROUTE_NAME_PROJECT_DISCUSSION,
        component: ProjectDiscussionPage,
        props: true,
    },
    {
        path: 'rating/estimate',
        name: ROUTE_NAME_PROJECT_ESTIMATES_ESTIMATE,
        component: ProjectRatingEstimatePage,
        props: true,
    },
    {
        path: 'rating/report',
        name: ROUTE_NAME_PROJECT_ESTIMATES_REPORT,
        component: ProjectRatingReportPage,
        props: true,
    },
    {
        path: 'rating/result',
        name: ROUTE_NAME_PROJECT_ESTIMATES_RESULT,
        component: ProjectRatingResultPage,
        props: true,
    },
    {
        path: 'rating/details',
        name: ROUTE_NAME_PROJECT_ESTIMATES_DETAILS,
        component: ProjectRatingDetailsPage,
        props: true,
    },
    {
        path: 'rating/feedback',
        name: ROUTE_NAME_PROJECT_ESTIMATES_FEEDBACK,
        component: ProjectFeedbackPage,
        props: true,
    },
];