<template>
    <div>
        <p v-if="isExamSheetClosed" class="report__title-field" style="margin-bottom: 10px;">Внешний источник дополнительных материалов (ссылка)</p>

        <ul class="report__upload-files" :style="{marginTop: '0', gap: isExamSheetClosed ? '0px' : '16px'}">
            <li v-for="link in links" :key="link.id">
                <FinalResultsLinksItem :document="link" />
            </li>
        </ul>

        <div v-if="(links?.length < 5) && (isEditModeLink && canSaveDocument) || links?.length === 0" style="margin-top: 16px;">
            <div style="display: flex; align-items: center; gap: 16px;">
                <div style="flex: 1;">
                    <p class="report__title-field">Внешний источник дополнительных материалов (ссылка, если есть)</p>
                </div>

                <div style="flex: 1;">
                    <p class="report__title-field">Название ссылки</p>
                </div>
            </div>
            <div style="display: flex; gap: 16px;">
                <div style="height: 38px; position: relative; margin-top: 8px; flex: 1;">
                    <input v-model="textUrl" :disabled="!canSaveDocument" class="report__field field-link-url" placeholder="Введите ссылку" />
                </div>

                <div style="height: 38px; position: relative; margin-top: 8px; flex: 1;">
                    <input v-model="titleUrl" :disabled="!canSaveDocument" class="report__field field-link-title" placeholder="Введите название ссылки" />
                </div>
            </div>
        </div>

        <p style="margin-top: 8px;" v-if="links?.length === 0">-</p>

        <div v-if="showButtons" style="display: flex; align-items: center; gap: 8px;">
            <button :disabled="isEditModeLink || links?.length === 0" @click="setEditModeLink(true)" class="btn report__final-results-btn-link-add btn-add-link">
                <font-awesome-icon v-if="isEditModeLink || links?.length === 0" icon="plus" style="color: rgb(41 44 51 / 40%); margin-right: 4px;" />
                <font-awesome-icon v-else icon="plus" style="color: #4ca7ff; margin-right: 4px;" />
                Добавить ссылку
            </button>
            <button :disabled="(!isEditModeLink && !(links?.length === 0)) || (!textUrl && !titleUrl)" @click="attachUrl" class="btn report__final-results-btn-link-save btn-save-link">
                <font-awesome-icon v-if="!isEditModeLink && !(links?.length === 0)" icon="check" style="color: rgb(41 44 51 / 40%); margin-right: 4px;" />
                <font-awesome-icon v-else icon="check" style="color: #4fb7d1; margin-right: 4px;" />
                Сохранить
            </button>
        </div>
    </div>
</template>

<script>
import { mapStores } from 'pinia';
import toaster from '@/services/toaster';

import FinalResultsLinksItem from './final-results-links-item.vue';

import { useResultStore } from '../project-result-store';

const isURL = function (str) {
    try {
        new URL(str);
        return true;
    } catch {
        return false;
    }
};

export default {
    data() {
        return {
            textUrl: null,
            titleUrl: null,

            isEditModeLink: false,
        };
    },
    computed: {
        ...mapStores(useResultStore),

        links: vm => vm.resultStore.resultsData?.links ?? [],

        isExamSheetClosed: vm => vm.resultStore.resultsData?.isExamSheetClosed,
        canSaveDocument: vm => vm.resultStore.resultsData?.permissions?.canSaveDocuments,

        isResultFilesPublished: vm => vm.resultStore.resultsData.isResultFilesPublished,

        showButtons: vm => vm.canSaveDocument && !vm.isExamSheetClosed && (vm.links?.length < 5),
    },
    methods: {
        setEditModeLink(flag) {
            this.isEditModeLink = flag;
        },
        attachUrl: async function () {
            if (isURL(this.textUrl)) {
                const fileUrl = {
                    link: this.textUrl,
                    title: this.titleUrl,
                };
                await this.resultStore.createDocument(fileUrl, 'url');
                this.textUrl = '';
                this.titleUrl = '';
                this.isEditModeLink = false;
            } else {
                toaster.error('Текст не является ссылкой');
            }
        },
    },
    components: {
        FinalResultsLinksItem,
    },
}
</script>

<style scoped>
.field-link-title,
.field-link-url {
    border: 1px solid #e7e8e8;
 height: 100%;
}

.btn-add-link {
    margin-top: 16px;
 font-weight: 400;
 max-width: 184px;
 font-size: 13px;
 color: #4ca7ff;
 border: 1px solid #4ca7ff;
 padding: 3px 8px;
}

.btn-save-link {
    margin-top: 16px;
 font-weight: 400;
 max-width: 184px;
 font-size: 13px;
 color: #4fb7d1;
 border: 1px solid #4fb7d1;
 padding: 3px 8px;
}
</style>