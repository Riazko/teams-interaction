<template>
    <p class="report__title-field">Презентация <span>*</span></p>

    <DebouncedInput
        v-if="!isExamSheetClosed"
        v-model="documentTitle"
        :disabled="!canSaveDocument || isResultFilesPublished"
        :class="{
            'field-document-title--error':
                showValidationErrors && !document
        }"
        class="report__field field-document-title"
        placeholder="Введите название файла"
    />

    <div v-if="document" class="report__upload-files">
        <div class="report__upload-file">
            <FileTypeIcon :filetype="document?.type" />

            <a v-if="getIsAnyUrl(document?.url)" :href="document.url" target="_blank">{{ document.title }}</a>
            <p v-else @click="download()">{{ document.title }}</p>

            <button v-if="canRemove" @click="remove()">
                <img src="@/assets/img/close.svg" alt="" />
            </button>
        </div>
    </div>

    <div v-else>
        <FileSerializer ref="fileSerializerRef" v-if="canUpload" v-model:loading="isUploading" @read="upload" :accept="fileInputAccept">
            <template #trigger="{ pick }">
                <div class="containerFileUploader">
                    <button :disabled="isUploading" @click="pick()" class="btn btn-primary btn-upload">
                        <font-awesome-icon icon="plus" /> Загрузить файл
                    </button>
                    <div class="fileLoaderContainer">
                        <Spinner class="fileLoader" v-if="isUploading" />
                    </div>
                    
                </div>
            </template>
        </FileSerializer>
        <p v-else class="message-no-file">Файл презентации отсутствует</p>
    </div>
</template>

<script>
import { mapStores } from 'pinia';

import toaster from '@/services/toaster';
import fileValidation from '@/services/file_validation';
import DebouncedInput from '@/components/shared/forms/debounced-input.vue';
import FileSerializer from '@/components/shared/file-serializer.vue';
import FileTypeIcon from '@/components/shared/icons/file-type-icon.vue';
import Spinner from '@/components/shared/spinner.vue';

import { useResultStore } from '../project-result-store';

const ALLOWED_FILE_EXT = ['.pdf', '.ppt', '.pptx', '.odp', 'pdf', 'ppt', 'pptx', 'odp'];
const MAX_FILE_SIZE_IN_MB = 30;

const ALLOWED_FILE_EXT_MSG_ARG = (1 < ALLOWED_FILE_EXT) ? `${ALLOWED_FILE_EXT.slice(0, -1).join(', ')} или ${ALLOWED_FILE_EXT[ALLOWED_FILE_EXT.length - 1]}` : ALLOWED_FILE_EXT[0];
const WRONG_FILE_EXT_MSG = `Некорректный формат файла, вы можете приложить файлы формата ${ALLOWED_FILE_EXT_MSG_ARG}`;
const FILE_SIZE_IS_TOO_LARGE_MSG = `Некорректный размер файла, вы можете приложить файлы размером до ${MAX_FILE_SIZE_IN_MB}Мб`;

export default {
    data: function () {
        return {
            tmpDocumentTitle: null,
            isUploading: false,
            fileInputAccept: ALLOWED_FILE_EXT.join(','),
        };
    },
    computed: {
        ...mapStores(useResultStore),

        document: vm => vm.resultStore.resultsData?.presentation,
        isExamSheetClosed: vm => vm.resultStore.resultsData?.isExamSheetClosed,
        canSaveDocument: vm => vm.resultStore.resultsData?.permissions?.canSaveDocuments,
        isResultFilesPublished: vm => vm.resultStore.resultsData.isResultFilesPublished,

        canUpload: vm => !vm.isExamSheetClosed && vm.canSaveDocument && !vm.isResultFilesPublished,
        canRemove: vm => !vm.isExamSheetClosed && vm.canSaveDocument && !vm.isResultFilesPublished,

        showValidationErrors: vm =>
            vm.resultStore.showResultFilesValidationErrors,
        documentTitle: {
            get: vm => vm.tmpDocumentTitle ?? vm.document?.title,
            set: async function (newValue) {
                this.tmpDocumentTitle = newValue;

                if (this.document) {
                    await this.resultStore.updateDocument(this.document.id, {
                        title: newValue,
                    });
                }
            },
        },
    },
    methods: {
        getIconFile: function (type) {
            return require(`@/assets/img/${fileValidation.getIconNameExtention(type)}`);
        },
        getIsAnyUrl: function (url) {
            return !url.startsWith('/');
        },
        download: async function () {
            await this.resultStore.downloadDocument(this.document.id);
        },
        upload: async function (serializedFile) {
            if (!fileValidation.getIsAllowedFormatFile(ALLOWED_FILE_EXT, serializedFile.name)) {
                toaster.error(WRONG_FILE_EXT_MSG, { timeout: 1000 });
                this.$refs.fileSerializerRef.reset();
                this.isUploading = false;
                return;
            }

            if (!fileValidation.getIsAllowedSizeFile(serializedFile.base64, MAX_FILE_SIZE_IN_MB)) {
                toaster.error(FILE_SIZE_IS_TOO_LARGE_MSG, { timeout: 1000 });
                this.$refs.fileSerializerRef.reset();
                this.isUploading = false;
                return;
            }

            await this.resultStore.uploadPresentation({
                file: serializedFile,
                title: this.documentTitle || serializedFile.name,
            });
            this.$refs?.fileSerializerRef?.reset();
            this.isUploading = false;
        },
        remove: async function () {
            await this.resultStore.deleteDocument(this.document.id);
        },
    },
    components: {
        DebouncedInput,
        FileSerializer,
        FileTypeIcon,
        Spinner,
    },
}
</script>

<style scoped>
.field-document-title {
    border: 1px solid #e7e8e8;
    margin-top: 8px;
}

.field-document-title--error {
    border-color: #d9534f !important;
}

.message-no-file {
    margin-top: 8px;
    color: #292c3366;
    font-size: 14px;
}

.btn-upload {
    margin-top: 16px;
    font-size: 14px;
    font-weight: 400;
    height: 38px;
    border-radius: 4px;
}

.containerFileUploader {
    display: flex;
    gap: 8px;
    align-items: center;
}

.fileLoaderContainer {
    margin-top: 16px;
    display: flex;
    align-items: center;
}
</style>