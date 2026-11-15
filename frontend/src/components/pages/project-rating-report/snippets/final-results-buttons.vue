<template>
    <div class="report__report-buttons">
        <button
            v-if="canCloseExamSheet"
            @click="openModalCompleteProject"
            class="btn btn-primary report__button"
        >
            <font-awesome-icon icon="lock" />
            Завершить проект
        </button>

        <button
            v-if="canSend"
            @click="openModalPublicationProjectResults"
            class="btn btn-primary report__button btn-publish"
        >
            <font-awesome-icon icon="check" />
            {{ userRolesInProject?.isStudent ? 'Опубликовать результаты заказчику' : 'Отправить Заказчику' }} 
        </button>

        <button
            v-if="canUnpublish"
            @click="unpublishResultDocuments()"
            class="btn btn-primary report__button"
        >
            <font-awesome-icon icon="lock-open" />
            Разблокировать итоговые результаты
        </button>
    </div>
</template>

<script>
    import { mapStores } from 'pinia';

    import { useUserStore } from '@/stores/user-store';
    import { useWorkspaceStore } from '@/stores/workspace-store';
    import { useResultStore } from '../project-result-store';
    import CompleteProjectModal from '../modals/complete-project-modal.vue';
    import PublishProjectResultsModal from '../modals/publish-project-results-modal.vue';
    import toaster from '@/services/toaster';

    export default {
        props: {
            publishResultDocuments: Function,
            unpublishResultDocuments: Function,
        },
        computed: {
            ...mapStores(useUserStore, useWorkspaceStore, useResultStore),

            isZP: vm => vm.userStore.user && vm.userStore.user.roles && vm.userStore.user.roles.isAdmin,
            userRolesInProject: vm => vm.workspaceStore.roles,

            isExamSheetClosed: vm => vm.resultStore.resultsData?.isExamSheetClosed,
            isResultFilesPublished: vm => vm.resultStore.resultsData?.isResultFilesPublished,
            iterationsNotInProgress: vm => vm.resultStore.iterationsNotInProgress,

            canCloseExamSheet: vm => (vm.isZP || (vm.userRolesInProject?.isMainCurator && vm.iterationsNotInProgress)) && !vm.isExamSheetClosed,
            canUnpublish: vm => vm.isZP && !vm.isExamSheetClosed,
            canSend: vm => (vm.isZP || vm.userRolesInProject?.isMainCurator || vm.userRolesInProject?.isTeamAdminStudent || vm.userRolesInProject?.isTeamLeaderStudent) && !vm.isExamSheetClosed,
        },
        methods: {
            openModalPublicationProjectResults: function () {
                if (!this.resultStore.validateRequiredResultFiles()) {
                    const hasPresentation = Boolean(
                        this.resultStore.resultsData?.presentation
                    );
                    const hasReport = Boolean(
                        this.resultStore.resultsData?.report
                    );

                    if (!hasPresentation && !hasReport) {
                        toaster.error('Загрузите итоговую презентацию и отчет');
                    } else if (!hasPresentation) {
                        toaster.error('Загрузите итоговую презентацию');
                    } else if (!hasReport) {
                        toaster.error('Загрузите отчет');
                    }

                    return;
                }

                this.$modals.open(PublishProjectResultsModal, {
                    publishResultDocuments: this.publishResultDocuments,
                });
            },
            openModalCompleteProject: function () {
                this.$modals.open(CompleteProjectModal, {});
            },
            downloadProtocol: async function () {
                await this.resultStore.downloadProtocol();
            },
        },
    }
</script>

<style scoped>
.report__report-buttons {
    display: flex;
    gap: 6px;
    position: sticky;
    bottom: 25px;
    width: 100%;
    z-index: 10;
}

.btn-publish {
    background-color: #02bc77;
    border-color: #02bc77;
    color: white;
}
</style>
