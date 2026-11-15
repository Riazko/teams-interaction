import PageNotFound   from '../components/pages/page-not-found/page-not-found.vue';
import ProjectsPage   from '../components/pages/projects/projects.vue';
import ProjectPage    from '../components/pages/project/project.vue';
import MeetingPage    from '../components/pages/meeting/meeting.vue';

import AdminPage      from '../components/pages/admin/admin.vue';
import AdminMonitoringPage      from '../components/pages/admin/admin-monitoring.vue';
import AdminSemestersPage      from '../components/pages/admin/admin-semesters.vue';
import AdminImpersonationPage      from '../components/pages/admin/admin-impersonation.vue';
import AdminUsersPage      from '../components/pages/admin/admin-users.vue';
import AdminFeaturesPage      from '../components/pages/admin/admin-features.vue';
import ProjectShowcase        from '../components/pages/project-showcase/project-showcase.vue';

import { ROUTE_NAME_PROJECTS } from './route_name';
import { PARAMETER_NAME_WORKSPACE_ID, PATTERN_GUID, PARAMETER_NAME_MEETING_ID } from './route_parameters';
import projectSubroutes from './routes_project';


export default [
    {
        path: '/admin',
        component: AdminPage,
        children: [
            {
                path: '',
                component: AdminMonitoringPage,
            },
            {
                path: 'semesters',
                component: AdminSemestersPage,
            },
            {
                path: 'impersonation',
                component: AdminImpersonationPage,
            },
            {
                path: 'users',
                component: AdminUsersPage,
            },
            {
                path: 'features',
                component: AdminFeaturesPage,
            },
        ],
    },
    {
        path: `/meetings/:${PARAMETER_NAME_MEETING_ID}`,
        component: MeetingPage,
        props: true,
    },
    {
        path: '/',
        name: ROUTE_NAME_PROJECTS,
        component: ProjectsPage,
    },
    {
        path: `/:${PARAMETER_NAME_WORKSPACE_ID}(${PATTERN_GUID})`,
        component: ProjectPage,
        props: true,
        children: projectSubroutes,
    },
    {
        path: `/showcase/:${PARAMETER_NAME_WORKSPACE_ID}(${PATTERN_GUID})`,
        name: 'project-showcase',
        component: ProjectShowcase,
        props: true,
    },
    {
        path: '/:pathMatch(.*)*',
        name: 'not-found',
        component: PageNotFound,
    },
];