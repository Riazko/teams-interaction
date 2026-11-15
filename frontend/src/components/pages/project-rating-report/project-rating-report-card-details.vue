<template>
    <div style="margin-top: 16px;">
        <h2 style="font-size: 20px; font-weight: 500; margin-bottom: 16px;">Данные для «визитки» проекта</h2>
        <Card>
            <div v-if="userRolesInProject.isProgramHead" class="report__card">
                <p style="font-weight: 500;">
                    Считаете, что содержание проекта и достигнутый командой результат могут быть примером успешной практики в Проектном обучении,
                    отметьте проект в качестве кандидата на публикацию  на витрине «лучших проектов», опубликуйте его на витрине
                </p>
            </div>
            <div v-else-if="userRolesInProject.isCurator" class="report__card">
                <p style="font-weight: 500;">
                    Считаете, что содержание проекта и достигнутый командой результат могут быть примером успешной практики в Проектном обучении,
                    отметьте проект в качестве кандидата на публикацию на витрине «лучших проектов», отправьте визитку на согласование РОП
                </p>
            </div>
            <div v-else-if="userRolesInProject.isStudent" class="report__card">
                <p style="font-weight: 500;">
                    Гордитесь результатами проекта, хотите обогатить свое портфолио? Заявите о себе, претендуйте на размещения вашего проекта на портале УрФУ.
                </p>
            </div>

            <div class="report__card">
                <div class="report__card-item" style="flex-direction: row; align-items: center;">
                    <div class="form-check">
                        <input
                            type="checkbox"
                            id="flexCheckDefault"
                            class="form-check-input"
                            :disabled="!resultsData?.permissions?.canChangeIsCandidateForPublishing"
                            :checked="resultsData.isCandidateForPublishing"
                            @change="setIsCandidateForPublishing"
                        />
                        <label style="font-size: 14px;" class="form-check-label" for="flexCheckDefault">
                            {{ isStudent ? 'Претендовать на витрину лучших проектов' : 'Кандидат на витрину лучших проектов' }}
                        </label>
                    </div>
                </div>
                <div v-if="isCurator || isROP || isAdditionalCurator || isAdditionalROP || isZP" class="report__card-item">
                    <p class="report__title-field">Название проекта <span>*</span></p>
                    <p style="font-size: 14px; color: #292c3366;">Если считаете, что название проекта из паспорта, не полностью отражает его содержание, можете отредактировать его для “визитки проекта”.</p>
                    <input
                        v-model="resultsData.projectTitle"
                        :disabled="!canSave"
                        class="report__field"
                        style="border: 1px solid #e7e8e8;"
                        placeholder="Если считаете, что название проекта из паспорта, не полностью отражает его содержание, можете отредактировать его для “визитки проекта”."
                    />
                </div>
                <div v-if="isCurator || isROP || isAdditionalCurator || isAdditionalROP || isZP" class="report__card-item">
                    <p class="report__title-field">Цель <span>*</span></p>
                    <p style="font-size: 14px; color: #292c3366;">Если считаете, что цель проекта из паспорта не полностью отражает его содержание или не проходит ограничение по количеству символов откорректируйте ее для “визитки проекта”</p>
                    <CKEditor
                        v-model="resultsData.projectGoal"
                        :disabled="!canSave"
                        :placeholder="'Введите цель проекта'"
                        :styles="{ height: '162px' }"
                    />
                </div>

                <div class="report__card-item">
                    <p class="report__title-field">Полученный результат <span>*</span></p>
                    <div style="position: relative; overflow: hidden;">
                        <CKEditor
                            v-model="resultsData.projectResult"
                            :disabled="!canSave"
                            :styles="{ height: '162px' }"
                        />
                        <p v-if="!resultsData.projectResult" class="custom-placeholder">
                            Кратко опишите, какой результат был получен командой. При описании результата стоит упомянуть:<br />
                            - насколько фактический результат соответствует требованиям заказчика;<br />
                            - какие инструменты/ методы/ технологии использовала команда;<br />
                            - в чем практическая/научная значимость результата для Заказчика/отрасли/региона/социума;<br />
                            - в каком варианте получен результат (документация/прототип/макет/статья и т.д.) и планируется ли продолжение
                        </p>
                    </div>
                </div>

                <div class="report__card-item" style="gap: 0;">
                    <p style="font-size: 14px; font-weight: 400;">
                        Загрузите в качестве обложки проекта оригинальную фотографию или изображение, которое лучше
                        всего иллюстрирует полученный результат проекта. Дополнительно загрузите изображения графиков,
                        диаграмм или иных графических объектов, чтобы проиллюстрировать процесс и результат.
                        <span style="font-weight: 500;">Использование заимствованной графики не допускается без ссылки на правообладателя.</span>
                    </p>
                </div>

                <div class="report__card-item" style="flex-direction: row;">
                    <div style="flex: 1;">
                        <p class="report__title-field">Обложка проекта (JPEG, PNG до 5 мб) <span>*</span></p>
                        <p v-if="((isCurator || isAdditionalCurator) && (isSubjectСustomerApproval || isPublished || isPublicationProhibited)) && !preview" style="margin-top: 8px;">-</p>
                        <button v-if="!preview && canSave" @click="openModalImageCropper('preview')" class="btn btn-primary report__button" style="margin-top: 16px;">
                            <font-awesome-icon icon="plus" /> Загрузить обложку
                        </button>
                        <div style="display: flex; flex-direction: column; gap: 11px;" v-if="preview">
                            <FileSerializer style="margin-top: 16px;" @read="attachPreview" ref="fileSerializer1">
                                <template #trigger="{ pick }">
                                    <img @click="canSave ? pick() : ''" :src="previewSRC" class="report__card-item-img" style="cursor: pointer;" alt="Обложка проекта" />
                                </template>
                            </FileSerializer>
                            <button v-if="preview && canSave" @click="removePreview" class="report__card-btn-delete">Удалить</button>
                        </div>
                    </div>

                    <div style="flex: 1;">
                        <p class="report__title-field">Дополнительные иллюстрации к результату (до 4-ех изображений, JPEG/PNG) </p>
                        <p v-if="((isCurator || isAdditionalCurator) && (isSubjectСustomerApproval || isPublished || isPublicationProhibited)) && images?.length === 0" style="margin-top: 8px;">-</p>
                        <div style="display: flex; gap: 16px;">
                            <ul v-if="images?.length" class="report__upload-files" style="gap: 16px; flex-direction: row;">
                                <li v-for="(image, index) in images" :key="index" style="display: flex; flex-direction: column;">
                                    <Loader :isLoading="!image.imageSRC"/>
                                    <img v-if="image.imageSRC" @click="canSave ? pick() : ''" :src="image.imageSRC" class="report__card-item-img" alt="Доп. иллюстрация" />
                                    <div>
                                        <button v-if="image && canSave" @click="removeImage(image.id)" class="report__card-btn-delete" style="margin-top: 10px;">Удалить</button>
                                    </div>
                                </li>
                            </ul>
                            <div>
                                <button v-if="canSave && images?.length <= 3" @click="openModalImageCropper('image')" class="btn btn-primary report__btn-upload report__button" style="margin-top: 16px;">
                                    <font-awesome-icon icon="plus" /> Загрузить файлы
                                </button>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="report__card-item">
                    <p class="report__title-field">Отзыв команды <span>*</span></p>
                    <textarea
                        v-model="resultsData.teamFeedback"
                        :disabled="!canSave"
                        class="report__area"
                        style="min-height: 126px;"
                        placeholder="Кратко опишите свое впечатление от реализации и итогов проекта, в том числе:
- что помогло команде завершить проект и достичь результат;
- с какими сложностями столкнулась команда;
- какие ошибки совершила команда при реализации проекта и какие сделала выводы."
                    ></textarea>
                </div>

                <div v-if="isZP || isROP || isAdditionalROP || isCurator || isAdditionalCurator" class="report__card-item">
                    <p class="report__title-field">Отзыв куратора <span>*</span></p>
                    <textarea
                        v-model="resultsData.curatorFeedback"
                        :disabled="!canSave"
                        class="report__area"
                        style="min-height: 126px;"
                        placeholder="Кратко опишите свое впечатление от реализации и итогов проекта, их важности и применимости в реальных отраслях экономике,о команде проекта"
                    ></textarea>
                </div>

                <div v-if="isZP" class="report__card-item">
                    <p class="report__title-field">Отзыв Зав. ПО</p>
                    <textarea
                        v-model="resultsData.adminFeedback"
                        :disabled="!canSave" class="report__area"
                        style="min-height: 126px;"
                        placeholder="Кратко опишите ваше мнение о важности и применимости результатов проекта, об опыте полученном студентами при его реализации, взаимодействии с партнером в рамках данного проекта"
                    ></textarea>
                </div>

                <div v-if="isZP || isROP || isAdditionalROP" class="report__card-item">
                    <p class="report__title-field">Отзыв РОП</p>
                    <textarea
                        v-model="resultsData.programHeadFeedback"
                        :disabled="!canSave"
                        class="report__area"
                        style="min-height: 126px;"
                        placeholder="Кратко опишите ваше мнение о важности и применимости результатов проекта, об опыте полученном студентами при его реализации, взаимодействии с партнером в рамках данного проекта."
                    ></textarea>
                </div>

                <ul v-if="!isStudent" class="report__card-item" style="row-gap: 16px;">
                    <li v-for="(expert, index) in resultsData?.industryExperts" :key="expert.id" style="display: flex; flex-direction: column; gap: 8px;">
                        <p v-if="index === 0" style="font-size: 14px; font-weight: 600;">Отраслевой эксперт</p>
                        <p v-if="index === 0" style="font-size: 14px; color: #292c3366;">
                            Если в проекте участвовал отраслевой эксперт, не зарегистрированный в Личном кабинете партнера,
                            и он готов оставить отзыв, добавьте текст отзыва, ФИО, организацию и должность данного эксперта,
                            они будут размещены на “визитке” проекта
                        </p>
                        <IndustryExpert :expert="expert" />
                    </li>
                </ul>

                <LocalIndustryExperts v-if="!isStudent && resultsData?.permissions?.canSave" />
            </div>
        </Card>
    </div>
</template>

<script>
import { mapStores } from 'pinia';

import { useUserStore } from '../../../stores/user-store';
import { useWorkspaceStore } from '../../../stores/workspace-store';
import { useResultStore } from './project-result-store';
import fileValidation from '@/services/file_validation';
import toaster from '@/services/toaster';

import Card from '@/components/shared/card.vue';
import FileSerializer from '../../shared/file-serializer.vue'
import CKEditor from '../../shared/ckeditor.vue'
import Loader from '../../shared/loader.vue';

import modalImageCropper from '@/components/pages/project-rating-report/modals/image-cropper-modal.vue';
import IndustryExpert from './project-rating-report-industry-expert.vue'
import LocalIndustryExperts from './project-rating-report-local-industry-experts.vue'

export default {
    computed: {
        ...mapStores(useUserStore, useWorkspaceStore, useResultStore),

        isZP: vm => vm.userStore.user && vm.userStore.user.roles && vm.userStore.user.roles.isAdmin,

        userRolesInProject: vm => vm.workspaceStore.roles,

        isROP: vm => vm.userRolesInProject.isMainProgramHead,
        isAdditionalROP: vm => vm.userRolesInProject.isProgramHead && !vm.userRolesInProject.isMainProgramHead,
        isAdditionalCurator: vm => vm.userRolesInProject.isCurator && !vm.userRolesInProject.isMainCurator,
        isCurator: vm => vm.userRolesInProject.isMainCurator,
        isStudent: vm => vm.userRolesInProject.isStudent,

        isSubjectСustomerApproval: vm => vm.resultsData?.approvedByProgramHead,
        isSubjectToApprovalROP: vm => vm.resultsData?.approvedByCurator && !vm.resultsData?.approvedByProgramHead,
        isPublished: vm => vm.resultsData?.customer?.publish,
        isPublicationProhibited: vm => vm.resultsData?.customer?.publish === false,
        isExamSheetClosed: vm => vm.resultsData?.isExamSheetClosed,

        canSaveDocument: vm => vm.resultsData?.permissions?.canSaveDocuments,
        canSave: vm => vm.resultsData?.permissions?.canSave,

        resultsData: vm => vm.resultStore.resultsData,
        preview: vm => vm.resultsData?.preview,
        images: vm => vm.resultsData?.images,
        previewSRC: vm => vm.resultStore.previewSRC,
    },
    methods: {
        setIsCandidateForPublishing(event) {
            const newValue = event.target.checked;

            this.resultsData.isCandidateForPublishing = newValue;
            this.resultStore.isCandidateForPublishingChanged = true;
        },

        // preview
        async attachPreview(serializedFile) {
            const isAllowedFormatFile = fileValidation.getIsAllowedFormatFile(['jpeg', 'png', 'jpg'], serializedFile.name);
            const isAllowedSizeFile = fileValidation.getIsAllowedSizeFile(serializedFile.base64, 5);

            if (isAllowedFormatFile && isAllowedSizeFile) {
                await this.resultStore.uploadPreviewImage({
                    file: serializedFile,
                });
            } else if (!isAllowedFormatFile && !isAllowedSizeFile) {
                toaster.error("Некорректный размер и формат файла. В поле обложка проекта можно вставить файлы форматов jpeg, jpg, png размером до 5Мб.");
            } else if (!isAllowedFormatFile) {
                toaster.error("Некорректный формат файла. В поле обложка проекта можно вставить файлы форматов jpeg, jpg, png.");
            } else if (!isAllowedSizeFile) {
                toaster.error("Некорректный размер файла. В поле обложка проекта можно вставить файлы размером до 5Мб.");
            }
        },
        async removePreview() {
            await this.resultStore.deletePreviewImage();
        },
        async attachImage(serializedFile) {
            const isAllowedFormatFile = fileValidation.getIsAllowedFormatFile(['jpeg', 'png', 'jpg'], serializedFile.name)

            if (isAllowedFormatFile) {
                await this.resultStore.createImage({
                    file: serializedFile,
                });
            } else {
                toaster.error(`Недопустимый формат файла. Возможные форматы: .jpeg, .png .jpg`)
            }
        },
        async removeImage(id) {
            await this.resultStore.deleteImage(id);
        },
        openModalImageCropper(type) {
            this.$modals.open(modalImageCropper, {
                attachImage: type==='preview' ? this.attachPreview : this.attachImage,
                headerText: type==='preview' ? 'Загрузить фотографию для обложки' : 'Загрузить дополнительную иллюстрацию',
            })
        },
    },
    components: {
        Card,
        FileSerializer,
        IndustryExpert,
        LocalIndustryExperts,
        CKEditor,
        Loader
    },
}
</script>

<style>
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

.report__card-item-img {
    width: 140px;
    height: 85px;
}

.report__card-btn-delete {
    width: 70px;
    color: #d9534f;
    border: 1px solid #d9534f;
    padding: 3px 8px;
    border-radius: 5px;
    font-size: 13px;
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
}

.report__field:disabled {
    background-color: #f1f2f2;
    border: 1px solid #e7e8e8;
    border-radius: 4px;
}

.report__field::placeholder {
    color: #45474b;
}

.form-check-label {
    margin-top: 4px;
}

.form-check {
    display: flex !important;
    align-items: center !important;
    gap: 12px;
}

.form-check input {
    width: 18px;
    height: 18px;
    padding: 0 !important;
}

.form-check input:checked {
    background-color: #4ca7ff !important;
    border: none;
}

.form-check input:focus {
    box-shadow: none;
}

.custom-placeholder {
    position: absolute;
    top: 55px;
    left: 10px;
    right: 15px;
    color: rgb(41 44 51 / 40%);
    font-size: 14px;
    pointer-events: none;
}

/* Отраслевой эксперт */

.industry-expert {
    display: flex;
    flex-direction: column;
    gap: 8px;
}

.industry-expert__title {
    font-size: 14px;
    font-weight: 600;
}

.industry-expert__help {
    font-size: 14px;
    color: #292c3366;
}

.industry-expert__item {
    border: 1px solid #e9eaea;
    border-radius: 6px;
    padding: 16px;
    gap: 8px;
    display: flex;
    flex-direction: column;
}

.industry-expert__field-title {
    font-size: 12px;
    font-weight: 500;
}

.industry-expert__field {
    border: 1px solid #e7e8e8;
}

.industry-expert__row-fields {
    display: flex;
    gap: 16px;
}

.industry-expert__row-field {
    flex: 1;
    display: flex;
    flex-direction: column;
    gap: 8px;
}

.industry-expert__field-area {
    min-height: 126px;
}
</style>

<style scoped>
.containerFileUploader {
    display: flex;
    column-gap: 16px;
}

.fileLoader {
    margin-top: 20px;
}
</style>
