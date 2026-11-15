<template>
    <PageTitle title="Итоговые результаты" />
    <RecommendationMessage v-if="!isLoading" />

    <FinalResults
        :workspaceId="workspaceId"
        :publishResultDocuments="publishResultDocuments"
        :unpublishResultDocuments="unpublishResultDocuments"
    />
    <CardDetails />
    <Buttons :sendApproval="sendApproval" @save="save" />
</template>

<script>
import {mapStores} from 'pinia';

import {useUserStore} from '@/stores/user-store';
import {useWorkspaceStore} from '@/stores/workspace-store';
import {useResultStore} from './project-result-store';
import datasource from '@/services/datasource';
import toaster from '@/services/toaster';
import {errorHandler} from '@/services/error_handler';

import PageTitle from '../../shared/page-title.vue';

import RecommendationMessage from './snippets/recommendation-message.vue';
import FinalResults from './project-rating-report-additional-final-results.vue';
import CardDetails from './project-rating-report-card-details.vue';
import Buttons from './project-rating-report-buttons.vue';

export default {
    props: {
        workspaceId: String,
    },
    computed: {
        ...mapStores(useUserStore, useWorkspaceStore, useResultStore),
        canSave: (vm) => vm.resultStore.resultsData?.permissions?.canSave,

        isStudent: (vm) => vm.workspaceStore.roles.isStudent,
        isLoading: (vm) => vm.resultStore.isLoading,
    },
    methods: {
        load: function () {
            return this.resultStore.load(this.workspaceId);
        },
        save: async function (typeOperation) {
            if (!this.canSave) return;

            await this.resultStore.save(typeOperation, !this.isStudent);
        },
        publishResultDocuments: async function (dto, close) {
            try {
                await this.save('publish');
                await datasource.publishResultDocuments(this.workspaceId, dto);

                if (this.isStudent) {
                    toaster.success('Итоги проекта опубликованы и отправлены куратору и заказчику');
                } else {
                    toaster.success('Итоги проекта успешно опубликованы');
                }

                close();
                await this.load();
            } catch (e) {
                console.error(e);
                toaster.error(errorHandler(e, 'Не удалось опубликовать итоги проекта'));
            }
        },
        unpublishResultDocuments: async function () {
            try {
                await datasource.unpublishResultDocuments(this.workspaceId);
                toaster.success('Итоговые результаты разблокированы');
                await this.load();
            } catch (e) {
                console.error(e);
                toaster.error(errorHandler(e, 'Не удалось разблокировать итоговые результаты'));
            }
        },
        sendApproval: async function (flags, close = false) {
            try {
                await this.save('publish');
                await datasource.sendApproval(this.workspaceId, flags);
                toaster.success('Данные успешно опубликованы');
                await this.load();
                if (close) close();
            } catch (e) {
                console.error(e);
                toaster.error(errorHandler(e, 'Не удалось опубликовать данные'));
            }
        },
    },
    components: {
        PageTitle,
        Buttons,
        RecommendationMessage,
        FinalResults,
        CardDetails,
    },
    mounted: function () {
        this.load();
    },
};
</script>

<style>
.report__recomended {
    padding: 1rem;
    background-color: #00a36633;
    border-radius: 4px;
    border: 1px solid #02bc77;
}

.report__recomended p {
    color: #45474b;
    font-weight: 500;
}

.report__card {
    display: flex;
    flex-direction: column;
    row-gap: 16px;
}

.report__btn-upload {
    max-width: 180px;
    font-size: 14px !important;
}

.report__card-item {
    display: flex;
    flex-direction: column;
    gap: 8px;
}

.report__title-field {
    font-size: 12px;
    font-weight: 500;
}

.report__title-field span {
    color: #d9534f;
}

.report__field {
    height: 38px;
    width: 100%;
    padding: 9px 12px;
    border-radius: 4px;
    border: 1px solid #e7e8e8;
}

.report__field::placeholder {
    color: #292c3366;
    font-size: 14px;
    font-weight: 400;
}

.report__field:disabled {
    background-color: #f1f2f2;
    border: 1px solid #e7e8e8;
    color: #45474b;
    border-radius: 4px;
}

.report__area:disabled {
    background-color: #f1f2f2;
    border: 1px solid #e7e8e8;
    color: #45474b;
    border-radius: 4px;
}

.report__subtitle {
    font-size: 20px;
    font-weight: 500;
}
</style>
