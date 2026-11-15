import { defineStore } from 'pinia';
import { ref } from 'vue';

import datasource from '@/services/datasource';
import toaster from '@/services/toaster';
import { errorHandler } from '@/services/error_handler';

import { hasNonEmptyStringProperty, hasNonEmptyValue, checkUndefinedForObject } from '@/services/check';

export const useResultStore = defineStore('result', () => {

    const workspaceId = ref(null);
    const resultsData = ref({});
    const formData = ref({});
    const previewSRC = ref(null);
    const iterationsNotInProgress = ref(false);

    const localIndustryExperts = ref([{
        fullname: '',
        organizationName: '',
        position: '',
        feedback: '',
    }]);

    const isCandidateForPublishing = ref(null);
    const isCandidateForPublishingChanged = ref(false);

    const changedExperts = ref([]);

    const isLoading = ref(false);
    const showResultFilesValidationErrors = ref(false);

    async function load(id, isUpdateFiles = false) {
        workspaceId.value = id;

        if (!isUpdateFiles) {
            isLoading.value = true;
            showResultFilesValidationErrors.value = false;
        }

        try {
            const payload = await datasource.getProjectResult(workspaceId.value);

            if (isUpdateFiles) {
                resultsData.value.preview = payload?.preview;
                resultsData.value.presentation = payload?.presentation;
                resultsData.value.report = payload?.report;
                resultsData.value.images = payload?.images;
                resultsData.value.attachments = payload?.attachments;
                resultsData.value.links = payload?.links;
                resultsData.value.industryExperts = payload?.industryExperts;
            } else {
                resultsData.value = payload;
            }

            resultsData.value.curatorFeedback = payload?.curator?.feedback; // для формы
            iterationsNotInProgress.value = payload.isIterationsCompleted;

            if (payload?.preview?.id) {
                try {
                    previewSRC.value = await datasource.getPreview(payload?.preview?.id);
                }
                catch (e) {
                    console.error(e);
                    toaster.error('Не удалось загрузить превью');
                }
            }

            if (payload?.images) {
                await Promise.all(resultsData.value.images.map(async (image) => {
                    try {
                        image.imageSRC = await datasource.getPreview(image.id);
                    }
                    catch (e) {
                        console.error(e);
                        toaster.error('Не удалось загрузить дополнительные изображения');
                    }
                }));
            }

            if (payload?.industryExperts.length > 0 && !hasNonEmptyStringProperty(localIndustryExperts.value[localIndustryExperts.value.length - 1])) {
                localIndustryExperts.value = [];
            }
        }
        catch (e) {
            console.error(e);
            toaster.error('Не удалось загрузить данные');

        }
        finally {
            isLoading.value = false;
        }
    }

    async function save(typeOperation, saveExperts = false) {
        const candidateChanged = isCandidateForPublishingChanged.value;
        const candidateValue = resultsData.value.isCandidateForPublishing;

        try {
            const payload = {
                projectTitle: resultsData.value.projectTitle,
                projectGoal: resultsData.value.projectGoal,
                projectResult: resultsData.value.projectResult,
                teamFeedback: resultsData.value.teamFeedback,
                curatorFeedback: resultsData.value.curatorFeedback,
                programHeadFeedback: resultsData.value.programHeadFeedback,
                adminFeedback: resultsData.value.adminFeedback,
                isCandidateForPublishing: resultsData.value.isCandidateForPublishing,
            };

            await datasource.updateProjectResult(workspaceId.value, payload);

            if (saveExperts) {
                if (changedExperts.value.length > 0) {
                    await Promise.all(changedExperts.value.map(async (expert) => {
                        await updateIndustryExpert(expert.id, {
                            fullname: expert.fullname,
                            organizationName: expert.organizationName,
                            position: expert.position,
                            feedback: expert.feedback,
                        });
                    }));
                }

                if (localIndustryExperts.value.length > 0 && hasNonEmptyValue(localIndustryExperts.value[0])) {
                    await Promise.all(localIndustryExperts.value.map(async (expert) => {
                        if (!checkUndefinedForObject(expert)) {
                            await createIndustryExpert(expert);
                        } else {
                            toaster.success('Данные успешно обновлены');
                        }
                    }));
                }
                else if (typeOperation !== 'publish' ) {
                    toaster.success('Данные успешно обновлены');
                }

                changedExperts.value = [];
            }

            await load(workspaceId.value);

            if (candidateChanged) {
                resultsData.value.isCandidateForPublishing = candidateValue;

                if (!saveExperts) {
                    resultsData.value.recommendedByStudents = candidateValue;
                }

                isCandidateForPublishingChanged.value = false;
            }
        }
        catch (e) {
            console.error(e);
            toaster.error(errorHandler(e, 'Не удалось обновить данные'));
        }
    }

    function validateRequiredResultFiles() {
        showResultFilesValidationErrors.value = true;

        return Boolean(
            resultsData.value?.presentation &&
            resultsData.value?.report
        );
    }

    /**
    * Сериализованный файл
    * @typedef {Object} SerializedFileDTO
    * @property {String} name Имя файла (с расширением)
    * @property {String} base64 Сериализованное алгоритмом Base64 тело файла
    */

    /**
    * Создать документ
    * @typedef {Object} CreateDocumentDTO
    * @property {SerializedFileDTO} file Сериализованный файл
    * @property {String} title Отображаемое название документа
    */

    /**
     * Загрузить на сервер презентацию проекта
     * @param {CreateDocumentDTO} dto
     */
    async function uploadPresentation(dto) {
        try {
            await datasource.createProjectPresentation(workspaceId.value, dto);
            toaster.success("Презентация успешно загружена");
            await load(workspaceId.value, true);
        }
        catch (e) {
            console.error(e);
            if(e.status === 413) toaster.error('Файл слишком большой')
            else toaster.error(errorHandler(e, "Не удалось загрузить презентацию"));
        }
    }

    /**
     * Загрузить на сервер отчет по проекту
     * @param {CreateDocumentDTO} dto
     */
    async function uploadReport(dto) {
        try {
            await datasource.createProjectReport(workspaceId.value, dto);
            toaster.success("Отчет успешно загружен");
            await load(workspaceId.value, true);
        }
        catch (e) {
            console.error(e);
            if(e.status === 413) toaster.error('Файл слишком большой')
            else toaster.error(errorHandler(e, "Не удалось загрузить отчет"));
        }
    }

    /**
     * Загрузить на сервер превью для визитки проекта
     * @param {CreateDocumentDTO} dto
     */
    async function uploadPreviewImage(dto) {
        try {
            await datasource.uploadProjectResultReview(workspaceId.value, dto);
            toaster.success("Превью успешно загружено");
            await load(workspaceId.value, true);
        }
        catch (e) {
            console.error(e);
            toaster.error(errorHandler(e, "Не удалось изменить превью"));
        }
    }

    /**
     * Удалить превью для визитки проекта
     */
    async function deletePreviewImage() {
        try {
            await datasource.deleteProjectResultReview(workspaceId.value);
            toaster.success("Превью успешно удалено");
            await load(workspaceId.value, true);
        }
        catch (e) {
            console.error(e);
            toaster.error(errorHandler(e, "Не удалось удалить превью"));
        }
    }

    async function createDocument(file, type='default') {
        try {
            if (type === 'default') {
                await datasource.createFileInProjectResultFolder(workspaceId.value, file);
                toaster.success("Файл успешно загружен");
            }
            if (type === 'url') {
                await datasource.createLinkInProjectResultFolder(workspaceId.value, file);
                toaster.success("Ссылка успешна загружена");
            }
            if (type === 'attach') {
                await datasource.createFileInProjectResultFolder(workspaceId.value, file);
                toaster.success("Дополнительный файл успешно загружен");
            }
            await load(workspaceId.value, true);
        }
        catch (e) {
            console.error(e);
            if(e.status === 413) toaster.error('Файл слишком большой')
            else toaster.error(errorHandler(e, "Не удалось загрузить файл"));
        }
    }

    async function updateDocument(documentId, dto, type='default') {
        try {
            await datasource.updateDocument(documentId, dto);

            if (type === 'default') {
                toaster.success("Файл успешно изменен");
            } else if (type === 'url') {
                toaster.success("Ссылка успешна изменена");
            } else if (type === 'attach') {
                toaster.success("Дополнительный файл успешно изменен");
            }

            await load(workspaceId.value, true);
        }
        catch (e) {
            const fileName = type ==='default' ? 'файл' : (type === 'url' ? 'ссылку' : 'дополнительный файл');
            console.error(e);
            toaster.error(errorHandler(e, `Не удалось изменить ${fileName}`));
        }
    }

    /**
     * Удалить документ с заданным ID
     * @param {String} documentId Идентификатор документа
     */
    async function deleteDocument(documentId) {
        try {
            await datasource.deleteDocument(documentId);
            toaster.success("Файл успешно удален");
            await load(workspaceId.value, true);
        }
        catch (e) {
            console.error(e);
            toaster.error(errorHandler(e, "Не удалось удалить файл"));
        }
    };

    async function createImage(image) {
        try {
            await datasource.uploadProjectResultImage(workspaceId.value, image);
            toaster.success("Изображение успешно загружено");
            await load(workspaceId.value, true);
        }
        catch (e) {
            console.error(e);
            toaster.error(errorHandler(e, "Не удалось загрузить изображение"));
        }
    }

    async function deleteImage(imageId) {
        try {
            await datasource.deleteProjectResultImage(workspaceId.value, imageId);
            toaster.success("Изображение успешно удалено");
            await load(workspaceId.value, true);
        }
        catch (e) {
            console.error(e);
            toaster.error(errorHandler(e, "Не удалось удалить изображение"));
        }
    }

    function setLocalIndustryExperts(newExperts) {
        localIndustryExperts.value = newExperts;
    }

    function addLocalIndustryExpert() {
        localIndustryExperts.value = [
            ...this.localIndustryExperts,
            {
                fullname: '',
                organizationName: '',
                position: '',
                feedback: '',
            },
        ];
    }

    function setChangedExperts(experts) {
        changedExperts.value = experts;
    }

    async function createIndustryExpert(form) {
        try {
            await datasource.createIndustryExpert(workspaceId.value, form);
            localIndustryExperts.value = [];
            toaster.success("Данные успешно изменены");
            await load(workspaceId.value, true);
        }
        catch (e) {
            console.error(e);
            toaster.error(errorHandler(e, 'Не удалось создать отраслевого эксперта'));
        }
    }

    async function updateIndustryExpert(expertId, form) {
        try {
            await datasource.editIndustryExpert(workspaceId.value, expertId, form);
            toaster.success("Отраслевой эксперт успешно изменен");
            await load(workspaceId.value, true);
        }
        catch (e) {
            console.error(e);
            toaster.error(errorHandler(e, 'Не удалось изменить отраслевого эксперта'));
        }
    }

    async function deleteIndustryExpert(expertId) {
        try {
            await datasource.deleteIndustryExpert(workspaceId.value, expertId);
            toaster.success("Отраслевой эксперт успешно удален");
            await load(workspaceId.value, true);
        }
        catch (e) {
            console.error(e);
            toaster.error(errorHandler(e, 'Не удалось удалить отраслевого эксперта'));
        }
    }

    async function downloadDocument (docId) {
        try {
            await datasource.downloadDocument(docId);
        }
        catch (e) {
            console.error(e);
            toaster.error('Не удалось скачать документ');
        }
    }

    async function downloadProtocol () {
        try {
            await datasource.downloadProjectInstanceProtocol(workspaceId.value);
        }
        catch {
            toaster.error("Не удалось скачать протокол");
        }
    }

    /**
     * Отменить закрытие ведомости по проекту
     */
    async function reOpenExamSheet() {
        try {
            await datasource.uncompleteProject(workspaceId.value);
            toaster.success("Завершение проекта успешно отменено");
            await load(workspaceId.value);
        }
        catch (e) {
            console.error(e);
            toaster.error(errorHandler(e, 'Не удалось отменить завершение проекта'));
        }
    }

    function updateId(id) {
        workspaceId.value = id
    }

    return {
        workspaceId, isLoading,
        showResultFilesValidationErrors,
        validateRequiredResultFiles,
        iterationsNotInProgress,
        resultsData, formData, previewSRC,
        localIndustryExperts, setLocalIndustryExperts, addLocalIndustryExpert,
        changedExperts, setChangedExperts,
        load, save,
        isCandidateForPublishing, isCandidateForPublishingChanged,
        uploadPresentation, uploadReport,
        uploadPreviewImage, deletePreviewImage,
        createImage, deleteImage,
        createDocument, updateDocument, deleteDocument, downloadDocument,
        createIndustryExpert, updateIndustryExpert, deleteIndustryExpert,
        downloadProtocol,
        reOpenExamSheet,
        updateId
    };
})
