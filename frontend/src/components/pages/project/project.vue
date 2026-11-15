<template>
    <PageLayout>
        <template #menu>
            <ProjectMenu :workspaceId="workspaceId" :notShowResults="notShowResults" :showGrading="permissions.canGrade" :showGradingDetails="permissions.canViewGradingDetails" />
        </template>
        <template #head>
            <PageHeader :searching="false" />
        </template>
        <template #main>
            <Loader :isLoading="loading" :hasFailed="loadingFailed">
                <div v-if="siteExists">
                    <ProjectBreadcrumbs v-if="project">
                        <ProjectFullTitle :project="project" />
                    </ProjectBreadcrumbs>

                    <router-view />
                </div>

                <div v-else>
                    <ProjectBreadcrumbs>Сайт не найден</ProjectBreadcrumbs>
                    <ProjectNotFound />
                </div>
            </Loader>
            <PageFooter />
        </template>
    </PageLayout>
</template>

<script>
import { mapStores } from 'pinia';
import { useWorkspaceStore } from '../../../stores/workspace-store';

import eventBus, { PROJECT_STATE_CHANGED } from '../../../services/event-bus';
import toaster from '@/services/toaster';
import navigation from '../../../routing/navigation';
import Loader from '../../shared/loader.vue';

import PageLayout from '../../layout/page-layout.vue';
import PageHeader from '../../layout/page-header.vue';
import PageFooter from '../../layout/page-footer.vue';
import ProjectFullTitle from '../../shared/project-full-title.vue';

import ProjectBreadcrumbs from './project-breadcrumbs.vue';
import ProjectMenu from './project-menu.vue';
import ProjectNotFound from './project-not-found.vue';

export default {
    props: {
        workspaceId: String,
    },
    computed: {
        ...mapStores(useWorkspaceStore),
        permissions: vm => vm.workspaceStore.permissions,
        roles: vm => vm.workspaceStore.roles,
        project: vm => vm.workspaceStore.project,
        httpResponseCode: vm => vm.workspaceStore.httpResponseCode,

        loading: vm => !vm.workspaceStore.isReady,
        loadingFailed: vm => vm.workspaceStore.isReady && !((vm.workspaceStore.httpResponseCode === 200) || (vm.workspaceStore.httpResponseCode === 404)),
        siteExists: vm => vm.workspaceStore.isReady && (vm.workspaceStore.httpResponseCode !== 404),
        notShowResults: vm => vm.roles.isExpert && !vm.roles.isCurator && !vm.roles.isMainCurator
    },
    methods: {
        load: async function () {
            const vm = this;
            await vm.workspaceStore.load(vm.workspaceId);

            if (vm.workspaceStore.httpResponseCode === 403) {
                toaster.error('Выполняется возврат к списку проектов', 'Доступ запрещен!');

                vm.$router.push(navigation.getRouterLinkToCatalogue());
            }
        },
    },
    mounted: function () {
        eventBus.on(PROJECT_STATE_CHANGED, this.load);

        this.load();
    },
    unmounted: function () {
        eventBus.off(PROJECT_STATE_CHANGED, this.load);
    },
    watch: {
        workspaceId: function () {
            this.load();
        },
    },
    components: {
        Loader,
        PageLayout,
        PageHeader,
        PageFooter,
        ProjectFullTitle,
        ProjectBreadcrumbs,
        ProjectMenu,
        ProjectNotFound,
    },
}
</script>