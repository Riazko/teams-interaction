<template>
    <div>
        <p class="report__title-field">Дополнительные материалы</p>

        <p v-if="attachments?.length === 0" style="color: #292c3366; font-size: 14px;">
            Дополнительные материалы отсутствуют
        </p>

        <p v-if="canCreate" class="report__card-hint">
            Вы можете загрузить дополнительные материалы, вставить ссылку на макеты, прототипы, объекты, которые будут полезны куратору, заказчику и экспертам проекта при его оценивании.
            Добавьте ссылки на информационное освещение проекта (при наличии).
        </p>

        <ul v-if="attachments" class="report__upload-files" style="margin-top: 0; gap: 15px;">
            <li v-for="attachment in attachments" :key="attachment.id" style="display: flex; flex-direction: column; gap: 16px;">
                <FinalResultsAttachmentsItem :document="attachment" />
            </li>
        </ul>

        <template v-if="canCreate">
            <input v-model="documentTitle" class="report__field new-document-title" placeholder="Введите название файла" />

            <FileSerializer ref="fileSerializerRef" v-model:loading="isUploading" @read="upload">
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
        </template>
    </div>
</template>

<script>
import { mapStores } from 'pinia';

import FileSerializer from '@/components/shared/file-serializer.vue';
import Spinner from '@/components/shared/spinner.vue';
import fileValidation from '@/services/file_validation';
import toaster from '@/services/toaster';

import FinalResultsAttachmentsItem from './final-results-attachments-item.vue';

import { useResultStore } from '../project-result-store';

const INVALID_FILE_EXT = ["mp4", "m4v", "avi", "mov", "mkv", "wmv", "webm", "flv", "mpg", "mpeg", "mpeg4", "avchd", "f4v", "swf", "3gp", "3g2", "ogv", "vob", "m2ts", "mts", "ts", "asf"];
const MAX_FILE_SIZE_IN_MB = 30;
const FILE_SIZE_IS_TOO_LARGE_MSG = `Некорректный размер файла, вы можете приложить файлы размером до ${MAX_FILE_SIZE_IN_MB}Мб`;

export default {
    computed: {
        ...mapStores(useResultStore),

        attachments: vm => vm.resultStore.resultsData?.attachments ?? [],

        isExamSheetClosed: vm => vm.resultStore.resultsData?.isExamSheetClosed,
        canSaveDocument: vm => vm.resultStore.resultsData?.permissions?.canSaveDocuments,

        isResultFilesPublished: vm => vm.resultStore.resultsData.isResultFilesPublished,

        canCreate: vm => vm.canSaveDocument && !vm.isExamSheetClosed,
    },
    data: function () {
        return {
            documentTitle: null,
            isUploading: false,
        };
    },
    methods: {
        upload: async function (serializedFile) {
            const fileAdditional = {
                file: serializedFile,
                title: this.documentTitle || serializedFile.name,
            };

            if (fileValidation.getAnUnauthorizedFormatFile(INVALID_FILE_EXT, serializedFile.name)) {
                toaster.error('Недопустимый формат файла', { timeout: 1000 });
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

            await this.resultStore.createDocument(fileAdditional, 'attach');
            this.$refs?.fileSerializerRef?.reset();
            this.isUploading = false;
            this.documentTitle = null;
        },
    },
    components: {
        FileSerializer,
        Spinner,
        FinalResultsAttachmentsItem,
    },
}
</script>

<style scoped>
.btn-upload {
    margin-top: 16px;
 font-size: 14px;
 font-weight: 400;
 height: 38px;
 border-radius: 4px;
}

.new-document-title {
    border: 1px solid #e7e8e8;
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