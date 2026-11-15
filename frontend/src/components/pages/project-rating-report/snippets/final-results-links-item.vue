<template>
    <div v-if="!isExamSheetClosed" style="display: flex; align-items: center; gap: 16px;">
        <div style="flex: 1;">
            <p class="report__title-field">Внешний источник дополнительных материалов (ссылка, если есть)</p>
        </div>

        <div style="flex: 1; display: flex; align-items: flex-start; justify-content: space-between;">
            <p class="report__title-field">Название ссылки</p>

            <button v-if="canSaveDocument && !isExamSheetClosed && document?.isEditable" @click="remove">
                <img src="@/assets/img/close.svg" alt="" />
            </button>
        </div>
    </div>

    <div style="display: flex; gap: 16px; margin-top: 8px;">
        <div :style="{ height: isExamSheetClosed ? '24px' : '38px', position: 'relative', flex: '1' }">
            <DebouncedInput v-if="!isExamSheetClosed" :disabled="!canSaveDocument || !document?.isEditable" v-model="documentUrl" class="report__field field-link-title" placeholder="Введите ссылку" />
            <a v-else :href="documentUrl">{{ documentTitle ? documentTitle : documentUrl }}</a>
        </div>

        <div v-if="!isExamSheetClosed" style="height: 38px; position: relative; flex: 1;">
            <DebouncedInput :disabled="!canSaveDocument || isExamSheetClosed || !document?.isEditable" v-model="documentTitle" class="report__field field-link-url" placeholder="Введите название ссылки" />
        </div>
    </div>
</template>

<script>
import { mapStores } from 'pinia';

import DebouncedInput from '@/components/shared/forms/debounced-input.vue';

import { useResultStore } from '../project-result-store';

export default {
    props: {
        document: Object,
    },
    data() {
        return {
            tmpDocumentUrl: null,
            tmpDocumentTitle: null,
        };
    },
    computed: {
        ...mapStores(useResultStore),

        isExamSheetClosed: vm => vm.resultStore.resultsData?.isExamSheetClosed,
        canSaveDocument: vm => vm.resultStore.resultsData?.permissions?.canSaveDocuments,

        isResultFilesPublished: vm => vm.resultStore.resultsData.isResultFilesPublished,

        documentUrl: {
            get: vm => vm.tmpDocumentUrl ?? vm.document?.url,
            set: async function (newValue) {
                this.tmpDocumentUrl = newValue;
                await this.update();
            },
        },
        documentTitle: {
            get: vm => vm.tmpDocumentTitle ?? vm.document?.title,
            set: async function (newValue) {
                this.tmpDocumentTitle = newValue;
                await this.update();
            },
        },
    },
    methods: {
        update: async function () {
            await this.resultStore.updateDocument(this.document.id, {
                link: this.documentUrl,
                title: this.documentTitle,
            }, 'url');
        },
        remove: async function () {
            await this.resultStore.deleteDocument(this.document.id);
        },
    },
    components: {
        DebouncedInput,
    },
}
</script>

<style scoped>
.field-link-title,
.field-link-url {
    border: 1px solid #e7e8e8;
 height: 100%;
}
</style>