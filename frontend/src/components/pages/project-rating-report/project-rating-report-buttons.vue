<template>
    <div class="report__buttons">
        <router-link class="project-title" :to="routerLinkToProjectSite" target="_blank">
            <button class="btn btn-primary report__button report__btn-preview-site" @click="$emit('save')">
                <img src="@/assets/img/eye.svg" alt="" />
                Предпросмотр визитки
            </button>
        </router-link>

        <button v-if="canSave" @click="$emit('save')" class="btn btn-primary report__button btn-save">
            Сохранить
        </button>

        <button v-if="canSendToCurator" @click="sendCardToCurator" class="btn btn-primary report__button report__btn-publishing">
            <font-awesome-icon icon="check" />
            Отправить визитку куратору
        </button>

        <button v-if="canPublish" @click="openPublicationProjectShowcaseModal" class="btn btn-primary report__button report__btn-publishing">
            <font-awesome-icon icon="check" />
            {{ isPublished ? 'Изменить публикацию' : 'Опубликовать' }}
        </button>

        <button v-if="canSendToProgramHead" @click="sendDataForApproval" class="btn btn-primary report__button report__btn-publishing" :style="isExamSheetClosed ? '' : 'opacity: 0.3'">
            <font-awesome-icon icon="check" />
            Отправить на согласование РОПу
        </button>

        <button v-if="canReOpenExamSheet" @click="reOpenExamSheet" class="btn btn-primary report__button">
            Отменить завершение проекта
        </button>
    </div>
</template>

<script>
import { mapStores } from 'pinia';

import { useUserStore } from '@/stores/user-store';
import { useWorkspaceStore } from '@/stores/workspace-store';
import { useResultStore } from './project-result-store';
import toaster from '@/services/toaster';
import CompleteProjectModal from './modals/complete-project-modal.vue';
import PublishShowcaseModal from './modals/publish-showcase-modal.vue';

export default {
    props: {
        formData: Object,
        sendApproval: Function,
    },
    emits: [
        'save',
    ],
    computed: {
        ...mapStores(useUserStore, useWorkspaceStore, useResultStore),

        workspaceId: vm => vm.resultStore.workspaceId,
        resultsData: vm => vm.resultStore.resultsData,

        isUserTheAdmin: vm => vm.userStore.user.roles.isAdmin,
        userRolesInProject: vm => vm.workspaceStore.roles,
        isUserTheMainProgramHead: vm => vm.userRolesInProject.isMainProgramHead,

        isPublished: vm => vm.resultsData?.status === 'published',
        isExamSheetClosed: vm => vm.resultsData?.isExamSheetClosed,

        canSave: vm => vm.resultsData?.permissions?.canSave,
        canSendToCurator: vm => (vm.userRolesInProject.isTeamAdminStudent || vm.userRolesInProject.isTeamLeaderStudent) && !vm.isExamSheetClosed,
        canSendToProgramHead: vm => vm.userRolesInProject?.isMainCurator && !vm.isUserTheAdmin && !vm.isUserTheMainProgramHead && vm.resultsData.status !== 'customer',
        canPublish: vm => vm.resultsData?.permissions?.canSendForApproval && (vm.isUserTheMainProgramHead || vm.isUserTheAdmin) && vm.isExamSheetClosed,
        canReOpenExamSheet: vm => vm.isUserTheAdmin && vm.isExamSheetClosed,

        routerLinkToProjectSite: function () {
            return {
                name: "project-showcase",
                params: {
                    workspaceId: this.workspaceId,
                },
                query: {
                    isRouteFromRatingReport: true,
                },
            };
        },
    },
    methods: {
        openModalCompleteProject: function () {
            this.$modals.open(CompleteProjectModal, {});
        },
        openPublicationProjectShowcaseModal: function () {
            this.$modals.open(PublishShowcaseModal, {
                sendApproval: this.sendApproval,
                showcases: this.resultsData?.showcases,
            });
        },
        sendCardToCurator() {
            const emptyFields = [];
            if (!this.resultsData.projectResult) {
                emptyFields.push('Полученный результат');
            }
            if (!this.resultsData.preview) {
                emptyFields.push('Обложка проекта');
            }
            if (!this.resultsData.teamFeedback) {
                emptyFields.push('Отзыв команды');
            }
            if (emptyFields.length > 0) {
                const message = `Пожалуйста, заполните следующие поля: ${emptyFields.join(', ')}.`;
                toaster.error(message);
            } else {
                this.$emit('save');
            }
        },
        sendDataForApproval() {
            if (!this.isExamSheetClosed) {
                toaster.error('К публикации на витринах проектов доступны только завершенные проекты');
                return;
            }
            this.sendApproval({});
        },
        async reOpenExamSheet() {
            await this.resultStore.reOpenExamSheet();
        },
    },
}
</script>

<style scoped>
.report__buttons {
    display: flex;
    gap: 6px;
    margin-top: 32px;
    width: 100%;
    z-index: 10;
}

.btn-save {
    padding: 20px !important;
}

.report__btn-preview-site {
    background-color: #2651c5 !important;
    border-color: #e7e8e8 !important;
    color: white !important;
    display: flex !important;
    align-items: center !important;
    gap: 10px !important;
}

.report__btn-publishing {
    background-color: #02bc77 !important;
    border-color: #02bc77 !important;
    color: white !important;
}

.report__button {
    border-radius: 4px;
    padding: 11px 16px !important;
    font-size: 14px !important;
}
</style>