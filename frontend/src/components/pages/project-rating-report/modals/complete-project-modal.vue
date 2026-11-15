<template>
    <Modal size="lg" :containerStyle="{ padding: '16px 24px' }" :headerStyle="{ padding: '8px 0' }" :bodyStyle="{ padding: '10px 0' }">
        <template #header>Завершить проект</template>

        <template #default>
           <div class="complete-project-modal__tabs">
                <div class="form-check">
                    <input
                        id="tab1"
                        v-model="tab"
                        class="form-check-input"
                        :value="optionsTab[0]"
                        type="radio"
                        name="tab"
                        @change="handleRadioTab"
                    />
                    <label class="form-check-label" for="tab1">
                        Защита проекта проведена
                    </label>
                </div>

                <div class="form-check">
                    <input
                        id="tab2"
                        v-model="tab"
                        class="form-check-input"
                        :value="optionsTab[1]"
                        type="radio"
                        name="tab"
                        @change="handleRadioTab"
                    />
                    <label
                        class="form-check-label"
                        for="tab2"
                        v-tooltip="{
                            content: 'Команда не явилась на защиту проекта или не приступала к его реализации',
                            styles: 'modalCompleteProject',
                        }"
                    >
                        Защита проекта не проведена
                    </label>
                </div>
            </div>

            <div
                class="complete-project-modal__content"
                :class="{
                    'complete-project-modal__content--complete': tab === 'complete',
                    'complete-project-modal__content--uncomplete': tab === 'uncomplete',
                }"
            >
                <div v-if="tab === 'complete'">
                    <p class="complete-project-modal__score-hint">
                        Подтвердите автоматически рассчитанное значение СОЭК
                        <img
                            class="complete-project-modal__question"
                            src="@/assets/img/question-icon.svg"
                            alt="Подсказка"
                            v-tooltip:top="soekHint"
                        />
                        или скорректируйте в соответствии с протоколом
                    </p>
                    
                    <div class="complete-project-modal__score-row">
                        <label class="complete-project-modal__score-label">
                            Сводная оценка экспертной комиссии <span>*</span>
                        </label>
                       <GradeInput
                            v-model="grade"
                            class="complete-project-modal__score-input"
                            :class="{ 'complete-project-modal__score-input--error': hasGradeError }"
                            :placeholder="calculatedScorePlaceholder"
                            @input="hasGradeError = false"
                        />
                    </div>

                    <div class="complete-project-modal__external-scores">
                        <p class="complete-project-modal__score-label">
                            Оценки заказчика и экспертов из цифровых отзывов
                        </p>

                        <div class="complete-project-modal__external-score-list">
                            <div
                                v-for="feedback in externalFeedbacks"
                                :key="feedback.author.personName"
                                class="complete-project-modal__external-score-row"
                            >
                                <span>{{ feedback.author.role }}</span>
                                <span class="complete-project-modal__external-score-author">
                                    {{ formatFullname(feedback.author.personName) }}
                                    <span>(</span>
                                    <TwoLineTextTooltip
                                        class="complete-project-modal__organization-tooltip"
                                        :text="feedback.author.organization"
                                        :maxLength="24"
                                    />
                                    <span>)</span>
                                </span>

                                <a
                                    v-if="feedback.score !== null && feedback.score !== 0"
                                    class="complete-project-modal__external-score-link"
                                    :href="projectFeedbackUrl"
                                    target="_blank"
                                    rel="noopener noreferrer"
                                >
                                    {{ feedback.score }} баллов
                                </a>
                                <span v-else class="complete-project-modal__external-score-empty">
                                    не выставлена
                                </span>
                            </div>
                        </div>

                        <div class="complete-project-modal__divider"></div>
                    </div>

                </div>

                <div v-if="tab === 'complete'">
                    <p class="complete-project-modal__score-label">
                        Подтвержденный уровень сложности проекта <span>*</span>
                    </p>
                    <p style="font-size: 14px; color: #a9aaac; line-height: 20px; margin-top: 8px;">Укажите, если в протоколе зафиксировано изменение заявленного в паспорте уровня сложности</p>
                    <div style="display: flex; gap: 24px; margin-top: 8px;">
                        <div class="form-check">
                            <input class="form-check-input" v-model="level" @change="handleRadioLevel" :value="optionsLevel[0]" type="radio" name="level" id="A" />
                            <label class="form-check-label" for="A">А</label>
                        </div>
                        <div class="form-check">
                            <input class="form-check-input" v-model="level" @change="handleRadioLevel" :value="optionsLevel[1]" type="radio" name="level" id="B" />
                            <label class="form-check-label" for="B">B</label>
                        </div>
                        <div class="form-check">
                            <input class="form-check-input" v-model="level" @change="handleRadioLevel" :value="optionsLevel[2]" type="radio" name="level" id="C" />
                            <label class="form-check-label" for="C">C</label>
                        </div>
                    </div>
                </div>

                <div  v-if="tab === 'complete'" class="complete-project-modal__divider"></div>

                <div>
                    <p class="complete-project-modal__score-label">
                        Протокол экспертной комиссии <span>*</span>
                    </p>
                    <FileSerializer
                        v-if="fileNotSelected && (!hasProtocol || isProtocolDeleted)"
                        v-model:loading="fileUploading"
                        :max-size-mb="30"
                        @read="setFile"
                        @file-size-error="showFileSizeError"
                    >
                        <template #trigger="{ pick }">
                            <div @click="pick()" style="display: flex; align-items: center; justify-content: center; border-radius: 4px; border: 2px solid #e7e8e8; background-color: #e7e8e8; min-height: 74px; margin-top: 8px;">
                                <div style="display: flex; flex-direction: column; align-items: center;">
                                    <p style="font-size: 14px; font-weight: 500; color: #787c85;">Перетащите или нажмите, чтобы загрузить</p>
                                    <p style="font-size: 12px; font-weight: 400; color: #787c85;">(максимальный размер одного файла 30 МБ)</p>
                                </div>
                            </div>
                        </template>
                    </FileSerializer>

                    <ul v-if="fileSelected || hasProtocol && !isProtocolDeleted" class="report__upload-files">
                        <li class="report__upload-file">
                            <FileTypeIcon :filetype="file?.name" />
                            <p @click="downloadProtocol">Протокол</p>
                            <button @click="removeFile">
                                <img src="@/assets/img/close.svg" alt="Удалить" />
                            </button>
                        </li>
                    </ul>
                </div>
            </div>
        </template>

        <template #footer="{ close }">
            <button class="btn btn-secondary" @click="close()">Отмена</button> 
            <button :disabled="loadingMode || loadingExternalScores" @click="completeProject(close)" class="btn btn-primary">Завершить</button>
            <Loader :isLoading="loadingMode || loadingExternalScores">
                <span></span>
            </Loader>
        </template>
    </Modal>
</template>

<script>
import { mapStores } from 'pinia';

import { useResultStore } from '../project-result-store';
import datasource from '@/services/datasource';
import toaster from '@/services/toaster';
import { errorHandler } from '@/services/error_handler';
import fileValidation from '@/services/file_validation';
import { getInitials } from '@/services/format_text';

import Modal from '@/components/shared/modal.vue';
import FileSerializer from '@/components/shared/file-serializer.vue'
import GradeInput from '@/components/shared/grade_input.vue';
import Loader from '@/components/shared/loader.vue';
import FileTypeIcon from '@/components/shared/icons/file-type-icon.vue';
import TwoLineTextTooltip from '../../../shared/two-line-text-tooltip.vue';
import { ROUTE_NAME_PROJECT_ESTIMATES_FEEDBACK } from '@/routing/route_name';
import { PARAMETER_NAME_WORKSPACE_ID } from '@/routing/route_parameters';

const COMPLETE = 'complete';
const UNCOMPLETE = 'uncomplete';

export default {
    data: function () {
        return {
            optionsTab: [COMPLETE, UNCOMPLETE],
            tab: COMPLETE,
            grade: null,
            optionsLevel: ['A', 'B', 'C'],
            level: 'A',
            file: null,
            fileUploading: false,
            loadingMode: false,
            isProtocolDeleted: false,
            externalScores: null,
            loadingExternalScores: false,
            soekHint: 'Оценка рассчитана на основании полученных цифровых отзывов от заказчика и экспертов, привлеченных к реализации проекта',
            hasGradeError: false,
        };
    },
    computed: {
        ...mapStores(useResultStore),

        workspaceId: vm => vm.resultStore.workspaceId,
        resultsData: vm => vm.resultStore.resultsData,

        hasProtocol: vm => vm.externalScores?.hasProtocol ?? vm.resultsData?.hasProtocol,
        difficultyLevel: vm => vm.externalScores?.difficultyLevel ?? vm.resultsData?.difficultyLevel,
        expertsScore: vm => vm.externalScores?.expertsScore ?? vm.resultsData?.expertsScore,

        externalFeedbacks: vm => vm.externalScores?.feedbacks || [],
        averageScore: vm => vm.externalScores?.averageScore ?? null,
        calculatedScorePlaceholder: vm => (
                vm.averageScore === null 
                    ? 'Расчетная - нет'
                    :`Расчетная - ${vm.averageScore}`
        ),
        fileNotSelected: vm => vm.file === null,
        fileSelected: vm => !vm.fileNotSelected,
        projectFeedbackUrl: function () {
            return this.$router.resolve({
                name: ROUTE_NAME_PROJECT_ESTIMATES_FEEDBACK,
                params: {
                    [PARAMETER_NAME_WORKSPACE_ID]: this.workspaceId,
                },
            }).href;
        },
    },
    methods: {
        handleRadioTab(event) {
            this.tab = event.target.value;
        },
        handleRadioLevel(event) {
            this.level = event.target.value;
        },
        setFile(file) {
           const isAllowedFormatFile = fileValidation.getIsAllowedFormatFile(
                ['pdf', 'docx', 'jpeg', 'jpg', 'png', 'odt', 'doc'],
                file.name,
            );

            if (!isAllowedFormatFile) {
                toaster.error(
                    `Формат файла .${file.name.split('.').pop().toLowerCase()} не разрешен.`,
                );
                this.fileUploading = false;
                return;
            }

            this.file = file;
            this.isProtocolDeleted = false;
            this.fileUploading = false;
        },
        removeFile() {
            this.file = null;
            this.isProtocolDeleted = true;
        },
        completeProject: async function (close) {
            if (this.tab === COMPLETE && (this.grade === null || this.grade === '' || this.grade === 0)) {
                this.hasGradeError = true;
                toaster.error('Введите оценку СОЭК');
                return;
            }

            this.loadingMode = true;
            try {
                await datasource.closeExamSheet(this.workspaceId, {
                    hasNoDefence: this.tab !== COMPLETE,
                    score: this.tab === COMPLETE ? Number(this.grade) ?? null : null,
                    protocol: this.file,
                    difficultyLevel: this.tab === COMPLETE ? this.level : null,
                });
                toaster.success("Проект успешно завершен");
                await this.resultStore.load(this.workspaceId);
                close();
            }
            catch (e) {
                console.error(e);
                if (e.status === 413) {
                    toaster.error('Слишком большой файл');
                } else {
                    toaster.error(errorHandler(e, "Не удалось завершить проект"));
                }
            }
            finally {
                this.loadingMode = false;
            }
        },
        downloadProtocol: async function () {
            try {
                await datasource.downloadProjectInstanceProtocol(this.workspaceId);
            }
            catch (e) {
                console.error(e);
                toaster.error(errorHandler(e, "Не удалось скачать протокол"));
            }
        },
        loadExternalScores: async function () {
            this.loadingExternalScores = true;

            try {
                this.externalScores = await datasource.getExternalScores(this.workspaceId);
                this.level = this.difficultyLevel || 'A';
                this.grade = null;;
            } catch (e) {
                console.error(e);
                toaster.error(errorHandler(e, 'Не удалось получить данные для завершения проекта'));
            } finally {
                this.loadingExternalScores = false;
            }
        },
        showFileSizeError(maxSizeMb) {
            toaster.error(
                `Некорректный размер файла. Максимальный размер — ${maxSizeMb} МБ.`,
            );
        },
        formatFullname: function (fullname) {
            return fullname ? getInitials(fullname) : "";
        },
    },
    mounted: async function () {
        this.level = this.difficultyLevel || 'A';
        this.grade = null;

        await this.loadExternalScores();
    },
    components: {
        Modal,
        FileSerializer,
        GradeInput,
        Loader,
        FileTypeIcon,
        TwoLineTextTooltip,
    },
}
</script>

<style lang="less">
.modal-area {
    margin-top: 20px;
    height: 117px;
}

.complete-project-modal {
    &__tabs {
        display: flex;
        gap: 24px;
        margin-left: 16px;
    }

    &__tab {
        position: relative;
        margin-bottom: 0;

        &--active {
            &::before,
            &::after {
                position: absolute;
                z-index: 2;
                width: 0;
                height: 0;
                pointer-events: none;
                content: "";
            }

            // Внешняя граница уголка
            &::before {
                top: calc(100% + 14px);
                left: -1px;
                border-right: 9px solid transparent;
                border-bottom: 10px solid #e7e8e8;
                border-left: 9px solid transparent;
            }

            // Белая заливка уголка
            &::after {
                top: calc(100% + 16px);
                left: 0;
                border-right: 8px solid transparent;
                border-bottom: 8px solid #fff;
                border-left: 8px solid transparent;
            }
        }
    }

    &__content {
        position: relative;
        margin-top: 24px;
        padding: 16px;
        border: 1px solid #e7e8e8;
        border-radius: 4px;
        background: #fff;

        // Часть единого контура, изгибающая верхний border
        &::before {
            position: absolute;
            top: -7px;
            width: 12px;
            height: 12px;
            border-top: 1px solid #e7e8e8;
            border-left: 1px solid #e7e8e8;
            background: #fff;
            content: "";
            transform: rotate(45deg);
        }

        &--complete::before {
            left: 18px;
        }

        &--uncomplete::before {
            left: 254px;
        }
    }


    &__score-block {
        margin-bottom: 24px;
    }

    &__score-hint {
        margin-bottom: 16px;
        color: #45474b;
        font-size: 14px;
        font-weight: 500;
        line-height: 1.4;
    }

    &__question {
        width: 16px;
        height: 16px;
        margin: 0 4px;
        cursor: help;
        vertical-align: text-bottom;
    }

    &__score-row {
        display: flex;
        align-items: center;
        justify-content: space-between;
        gap: 24px;
    }

    &__score-label {
        margin: 0;
        color: #45474b;
        font-size: 12px;
        font-weight: 500;
        line-height: 1.4;

        span {
            color: #d9534f;
        }
    }

    &__score-input {
        width: 136px;
        height: 38px;
        flex: 0 0 136px;
        padding: 8px 12px;
        border: 1px solid #e7e8e8;
        border-radius: 4px;
        color: #45474b;

        &--error {
            border: 2px solid #d9534f !important;
        }
    }

    &__external-scores {
        margin-top: 16px;
    }

    &__external-score-list {
        display: flex;
        flex-direction: column;
        gap: 8px;
        margin-top: 8px;
    }

    &__external-score-row {
        display: grid;
        grid-template-columns: 72px minmax(0, 1fr) 120px;
        gap: 12px;
        align-items: start;
        color: #45474b;
        font-size: 12px;
        line-height: 1.4;
    }

    &__external-score-author {
        display: flex;
        min-width: 0;
        align-items: center;
        gap: 2px;
        white-space: nowrap;
    }

    &__organization-tooltip {
        width: fit-content;
        min-width: 0;
        flex: 0 1 auto;
    }

    &__external-score-link {
        padding: 0;
        border: 0;
        background: transparent;
        color: #1e70cd;
        font-size: 12px;
        font-weight: 500;
        line-height: 1.4;
        text-align: left;
        cursor: pointer;
    }

    &__external-score-empty {
        color: #787c85;
    }

    &__divider {
        height: 1px;
        margin: 16px 0;
        background: #d9d9d9;
    }
}
</style>