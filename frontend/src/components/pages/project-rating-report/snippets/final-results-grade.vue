<template>
    <div class="report__upload-files" style="flex-direction: row; margin-top: 0; gap: 20px; margin-bottom: 16px;">
        <div style="flex: 0.7;">
            <p class="report__title-field">Протокол экспертной комиссии</p>
            <div v-if="resultsData?.hasProtocol" class="report__upload-file" style="margin-top: 8px;">
                <img src="@/assets/img/pdf.svg" alt="" />
                <p @click="downloadProtocol">Протокол комиссии</p>
            </div>
            <p v-else class="message-protocol-not-uploaded">Файл протокола отсутствует</p>
        </div>

        <div style="flex: 0.7;">
            <p class="report__title-field">Оценка СОЭК</p>
            <input :value="resultsData?.expertsScore" readonly class="report__field experts-grade" />
        </div>

        <div class="external-grade-column">
            <p class="report__title-field">Расчетная оценка Заказчиков и экспертов</p>

            <div class="external-grade-wrapper">
                <input
                    :value="resultsData?.averageExternalScore ?? 'Нет'"
                    disabled
                    class="report__field external-grade"
                />

                <button
                    type="button"
                    class="feedback-link-button"
                    @click="openProjectFeedback"
                >
                    <img src="@/assets/img/link.svg" alt="" />
                    <span>К отзывам</span>
                </button>
            </div>
        </div>

        <div style="flex: 1.2;">
            <p class="report__title-field">Подтвержденный уровень сложности проекта </p>
            <div class="difficulty-level-wrapper">
                <img src="@/assets/img/radio.svg" alt="" />
                <p style="line-height: 1px;">{{ resultsData?.difficultyLevel }}</p>
            </div>
        </div>
    </div>
</template>

<script>
import { mapStores } from 'pinia';

import { useResultStore } from '../project-result-store';
import { ROUTE_NAME_PROJECT_ESTIMATES_FEEDBACK } from '@/routing/route_name';
import { PARAMETER_NAME_WORKSPACE_ID } from '@/routing/route_parameters';

export default {
    computed: {
        ...mapStores(useResultStore),
        resultsData: vm => vm.resultStore.resultsData,
        workspaceId: vm => vm.resultStore.workspaceId,
    },
    methods: {
        downloadProtocol: async function () {
            await this.resultStore.downloadProtocol();
        },
        openProjectFeedback: function () {
            this.$router.push({
                name: ROUTE_NAME_PROJECT_ESTIMATES_FEEDBACK,
                params: {
                    [PARAMETER_NAME_WORKSPACE_ID]: this.workspaceId,
                },
            });
        },
    },
}
</script>

<style scoped>
.message-protocol-not-uploaded {
    margin-top: 8px;
 color: #292c3366;
 font-size: 14px;
}

.experts-grade {
    max-width: 95px;
    margin-top: 8px;
    border: 1px solid #e7e8e8;
    background: rgb(59 148 234 / 16%);
}

.external-grade-column {
    flex: 1.4;
}

.external-grade-wrapper {
    display: flex;
    align-items: center;
    gap: 8px;
    margin-top: 8px;
}

.external-grade {
    width: 116px;
    height: 38px;
}

.feedback-link-button {
    display: inline-flex;
    height: 38px;
    align-items: center;
    justify-content: center;
    gap: 6px;
    padding: 0 12px;
    border: 1px solid #4ca7ff;
    border-radius: 4px;
    background: #fff;
    color: #4ca7ff;
    white-space: nowrap;
}

.feedback-link-button img {
    width: 16px;
    height: 16px;
}

.feedback-link-button:hover {
    background: rgb(76 167 255 / 8%);
}

.difficulty-level-wrapper {
    margin-top: 8px;
 height: 38px;
 display: flex;
 align-items: center;
 gap: 11px;
}
</style>