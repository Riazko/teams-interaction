<template>
    <div class="report__final-results">
        <Card>
            <div class="report__card files" id="report-files-id">
                <div v-if="isStudent || isCurator || isROP || isZP" style="display: flex; gap: 8px; align-items: center;">
                    <Qrcode :value="`${isProduction ? 'https://teamproject.urfu.ru' : 'https://dev4.urfu.ru'}/#/${workspaceId}/feedback`"/>
                    <p style="font-weight: 500;">
                        Разместите QR-код в своей итоговой презентации, чтобы члены комиссии смогли сканировать его для перехода к инструментам оценки вашего проекта<br/>
                        <a :href="`${isProduction ? 'https://teamproject.urfu.ru' : 'https://dev4.urfu.ru'}/#/${workspaceId}/feedback`">{{ isProduction ? 'https://teamproject.urfu.ru' : 'https://dev4.urfu.ru' + '/#/' + workspaceId + '/feedback' }}</a>
                    </p>
                </div>
                <div class="report__card-item" style="gap: 0;">
                    <p v-if="(isStudent || isCurator || isAdditionalCurator) && !isROP && !isAdditionalROP && !isZP && !isExamSheetClosed" class="report__card-hint">
                        Загрузите итоговую презентацию и отчет по проекту.
                        Загруженный документ будет опубликован Заказчику и Экспертам проекта.
                        Без загрузки этих документов импорт баллов в БРС <span>невозможен.</span>
                    </p>
                    <FinalResultsGrade v-if="(isZP || isROP || isCurator || isAdditionalCurator || isAdditionalROP) && isExamSheetClosed" />
                    <FinalResultsPresentation />
                </div>

                <FinalResultsReport class="report__card-item" style="gap: 0;" />
                <div class="report__card-item" style="border-top: 1px dashed #adaeb0;"></div>
                <FinalResultsAttachments class="report__card-item" />
                <FinalResultsLinks class="report__card-item" style="gap: 0;" />

                <div class="report__card-item" style="gap: 0;">
                    <FinalResultsButtons
                        :publishResultDocuments="publishResultDocuments"
                        :unpublishResultDocuments="unpublishResultDocuments"
                    />
                </div>
            </div>
        </Card>
    </div>
</template>

<script>
import { mapStores } from 'pinia';

import { useUserStore } from '@/stores/user-store';
import { useWorkspaceStore } from '@/stores/workspace-store';
import { useResultStore } from './project-result-store';

import Card from '../../shared/card.vue';

import FinalResultsGrade from './snippets/final-results-grade.vue';
import FinalResultsPresentation from './snippets/final-results-presentation.vue';
import FinalResultsReport from './snippets/final-results-report.vue';
import FinalResultsAttachments from './snippets/final-results-attachments.vue';
import FinalResultsLinks from './snippets/final-results-links.vue';
import FinalResultsButtons from './snippets/final-results-buttons.vue';
import Qrcode from '@/components/shared/qrcode.vue';

export default {
    props: {
        publishResultDocuments: Function,
        unpublishResultDocuments: Function,
        workspaceId: String
    },
     data: function () {
        return {
            isProduction: process.env.NODE_ENV === 'production'
        }
    },
    computed: {
        ...mapStores(useUserStore, useWorkspaceStore, useResultStore),

        isLoading: vm => vm.resultStore.isLoading,
        isExamSheetClosed: vm => vm.resultStore.resultsData?.isExamSheetClosed,

        // after refactoring (2025.05.16)
        isZP: vm => vm.userStore.user && vm.userStore.user.roles && vm.userStore.user.roles.isAdmin,
        userRolesInProject: vm => vm.workspaceStore.roles,
        projectRoles: vm => vm.userRolesInProject,

        isROP: vm => vm.userRolesInProject.isMainProgramHead,
        isAdditionalROP: vm => vm.userRolesInProject.isProgramHead && !vm.userRolesInProject.isMainProgramHead,
        isAdditionalCurator: vm => vm.userRolesInProject.isCurator && !vm.userRolesInProject.isMainCurator,
        isCurator: vm => vm.userRolesInProject.isMainCurator,
        isStudent: vm => vm.userRolesInProject.isStudent,
        isTeamAdminStudent: vm => vm.userRolesInProject?.isTeamAdminStudent,
        isTeamLeaderStudent: vm => vm.userRolesInProject?.isTeamLeaderStudent,
    },
    components: {
        Card,
        FinalResultsGrade,
        FinalResultsPresentation,
        FinalResultsReport,
        FinalResultsAttachments,
        FinalResultsLinks,
        FinalResultsButtons,
        Qrcode
    },
}
</script>

<style>
.report__final-results {
    margin-top: 16px;
    display: flex;
    flex-direction: column;

    /* gap: 16px */
}

.report__card-hint {
    font-weight: 400;
    font-size: 14px;
    margin-bottom: 16px;
}

.report__card-hint span {
    font-weight: 800;
}

.report__drag-and-drop {
    width: 100%;
    height: 74px;
    background-color: #292c331c;
    border-radius: 4px;
    border: 2px dashed #292c331c;
    display: flex;
    align-items: center;
    justify-content: center;
    cursor: pointer;
    transition: background-color 0.1s ease-in-out;
}

.report__drag-and-drop:hover {
    background-color: #292c3310;
}

.report__drag-and-drop div {
    display: flex;
    flex-direction: column;
    align-items: center;
    gap: 8px;
}

.report__drag-and-drop div h4 {
    font-size: 14px;
    font-weight: 500;
    color: #787c85;
}

.report__drag-and-drop div p {
    font-size: 12px;
    font-weight: 400;
    color: #787c85;
}

#report-files-id {
    row-gap: 24px;
}

.report__area {
    min-height: 162px;
    padding: 8px 12px;
}

/* Upload Files */

.report__upload-files {
    margin-top: 16px;
    display: flex;
    flex-direction: column;
    gap: 8px;
}

.report__upload-file {
    display: flex;
    align-items: center;
    gap: 8px;
}

.report__upload-file p {
    color: #1e70cd;
    font-size: 14px;
    font-weight: 400;
    cursor: pointer;
}

.report__final-results-btn-link-save:disabled {
    color: rgb(41 44 51 / 40%) !important;
    border: 1px solid rgb(41 44 51 / 40%) !important;
}

.report__final-results-btn-link-add:disabled {
    color: rgb(41 44 51 / 40%) !important;
    border: 1px solid rgb(41 44 51 / 40%) !important;
}

.report__report-buttons {
    display: flex;
    gap: 6px;
    position: sticky;
    bottom: 25px;
    width: 100%;
    z-index: 10;
}

.btn-save {
    padding: 20px !important;
}

/* Сброс стилей списка */

ul,
ol {
    list-style-type: none;
    padding-left: 0 !important;
}

ul li,
ol li {
    margin-bottom: 0;
    padding-left: 0;
}

ul ul,
ul ol,
ol ol,
ol ul {
    margin-top: 0;
}

ul ul:last-child,
ul ol:last-child,
ol ul:last-child,
ol ol:last-child {
    margin-bottom: 0;
}

/* Сброс стилей кнопки */

button {
    appearance: none;
    background: none;
    border: none;
    padding: 0;
    margin: 0;
}

</style>

<style scoped>
.containerFileUploader {
    display: flex;
    column-gap: 16px;
}

.fileLoader {
    margin-top: 16px;
}
</style>
