<template>
    <Card class="mb-2 card-document">
        <template #header>
            <div class="document-row d-flex justify-content-between align-items-center">
                <div class="document-header">
                    <IconLink class="document-icon" v-if="isLink" />
                    <font-awesome-icon :icon="iconClass" class="document-icon" v-else />

                    <span class="document-title">{{ document.title }}</span>
                </div>
                <div class="document-actions d-flex justify-content-between gap-2">
                    <a class="btn btn-outline-success btn-xs" :href="document.link" target="_blank" v-if="document.link">Открыть</a>
                    <button class="btn btn-outline-success btn-xs" @click="download()" v-else>Скачать</button>

                    <button class="btn btn-outline-secondary btn-xs" @click.stop.prevent="openChangeModal()" v-if="!isTaskAttachment && document.canChange">Редактировать</button>
                    <button class="btn btn-outline-danger btn-xs" @click.stop.prevent="openDeleteModal()" v-if="!isTaskAttachment && document.canDelete">Удалить</button>
                </div>
            </div>
        </template>

        <ul class="list-unstyled">
            <li v-if="isLink"><span class="text-body-secondary">URL:</span> {{ document.link }}</li>

            <li v-if="kind"><span class="text-body-secondary">Тип:</span> {{ kind }}</li>

            <li v-if="document.description"><span class="text-body-secondary">Описание:</span> {{ document.description }}</li>

            <li><span class="text-body-secondary">Автор документа:</span> {{ document.author }}</li>
            <li><span class="text-body-secondary">Дата размещения:</span> {{ formatDate(document.createdAt) }}</li>
        </ul>
    </Card>
</template>

<script>
import datasource from '../../../services/datasource';
import dateutils, { DATE_FORMAT_SHORT, DATE_TIME_FORMAT_SHORT } from '../../../services/dateutils';
import toaster from '../../../services/toaster';
import { getFontAwesomeIconByFileName } from '../../../services/icons';

import Card from '../../shared/card.vue';
import IconLink from '../../shared/icons/icon-link.vue';
import ChangeDocumentModal from './project-documents-document-change.vue';
import DeleteDocumentModal from './project-documents-document-delete.vue';

export default {
    props: {
        document: Object,
        kind: String,
        isTaskAttachment: {
            type: Boolean,
            required: false,
            default: false,
        },
    },
    emits: [
        'click',
    ],
    data: function () {
        return {};
    },
    computed: {
        isLink: vm => !!vm.document.link,
        iconClass: vm => getFontAwesomeIconByFileName(vm.document.filename),
    },
    methods: {
        formatDate: function (value) {
            return dateutils.formatIsoDateTime(value, DATE_FORMAT_SHORT);
        },
        formatDateTime: function (value) {
            return dateutils.formatIsoDateTime(value, DATE_TIME_FORMAT_SHORT);
        },
        clickDocument: function (document) {
            if (document.is_dir && !document.edit) {
                this.$emit('click');
            }
        },
        download: async function () {
            const vm = this;
            try {
                if (vm.isTaskAttachment) {
                    await datasource.downloadTaskAttachment(vm.document.id);
                } else {
                    await datasource.downloadDocument(vm.document.id);
                }
            }
            catch (e) {
                console.error(e);
                toaster.error('Не удалось скачать файл');
            }
        },
        openChangeModal: function () {
            const vm = this;

            vm.$modals.open(ChangeDocumentModal, {
                document: vm.document,
            });
        },
        openDeleteModal: function () {
            this.$modals.open(DeleteDocumentModal, {
                document: this.document,
            });
        },
    },
    components: {
        Card,
        IconLink,
    },
}
</script>

<style lang="less" scoped>
    .card-document:hover {
        outline: 2px solid #26b4ff;
    }

    .document-icon {
        margin-right: 16px;
        font-size: 40px;

        @media (max-width: 580px) {
            font-size: 24px;
        }
        display: inline-block;
        vertical-align: middle;
    }

    @media (max-width: 580px) {
        .document-row {
            flex-wrap: wrap;
            gap: 8px;
        }

        .document-actions {
            flex-wrap: wrap;
        }

        .document-header {
            overflow-wrap: anywhere;
        }
    }
</style>