<template>
    <DebouncedInput v-if="!isExamSheetClosed" v-model="documentTitle" :disabled="!canSaveDocument || !document.isEditable" class="report__field field-document-name" placeholder="Введите название файла" />

    <div class="report__upload-file">
        <FileTypeIcon :filetype="document?.type" />

        <p @click="download()">{{ document.title }}</p>

        <button v-if="canSaveDocument && !isExamSheetClosed && document.isEditable" @click="remove()">
            <img src="@/assets/img/close.svg" alt="" />
        </button>
    </div>
</template>

<script>
import { mapStores } from 'pinia';

import DebouncedInput from '@/components/shared/forms/debounced-input.vue';
import FileTypeIcon from '@/components/shared/icons/file-type-icon.vue';

import { useResultStore } from '../project-result-store';

export default {
    props: {
        document: Object,
    },
    data() {
        return {
            tmpDocumentTitle: null,
        };
    },
    computed: {
        ...mapStores(useResultStore),

        isResultFilesPublished: vm => vm.resultStore.resultsData.isResultFilesPublished,

        isExamSheetClosed: vm => vm.resultStore.resultsData?.isExamSheetClosed,
        canSaveDocument: vm => vm.resultStore.resultsData?.permissions?.canSaveDocuments,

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
        download: async function () {
            await this.resultStore.downloadDocument(this.document.id);
        },
        remove: async function () {
            await this.resultStore.deleteDocument(this.document.id);
        },
    },
    components: {
        DebouncedInput,
        FileTypeIcon,
    },
}
</script>

<style scoped>
.field-document-name {
    border: 1px solid #e7e8e8;
}
</style>