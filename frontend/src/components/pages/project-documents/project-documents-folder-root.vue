<template>
    <div>
        <PageTitle class="document-page-title" title="Документы" :pinControls="true">
            <!-- <button class="btn btn-primary" :disabled="!canCreate" @click="copyDocuments()">
                <font-awesome-icon icon="copy" /> Скопировать файлы
            </button> -->

            <button class="btn btn-primary" @click="createDirectory()" v-if="canCreate">
                <font-awesome-icon icon="folder-plus" /> Создать папку
            </button>

            <button class="btn btn-primary" @click="createDocument()" v-if="canCreate">
                <font-awesome-icon icon="plus" /> Добавить документ
            </button>
        </PageTitle>

        <Loader :isLoading="loading" :hasFailed="loadingFailed">
            <div class="document-list">
                <!-- папка с результатами проекта -->
                <router-link :to="routerLinkToReportPage" v-if="!isExpert || isCurator">
                    <Card class="card-directory mb-2">
                        <div class="d-flex justify-content-between align-items-center">
                            <div class="document-header">
                                <font-awesome-icon icon="folder" class="document-icon document-icon-total me-3" />
                                <IconSync class="document-sync" />
                                <span class="document-title">Итоги проекта</span>
                            </div>
                        </div>
                    </Card>
                </router-link>

                <!-- Папки для итераций -->
                <template v-for="iteration in iterations" :key="iteration.id">
                    <!-- Результаты итерации -->
                    <router-link :to="getRouterLinkToIterationResultDocumentsPage(iteration.id)">
                        <Card class="card-directory mb-2">
                            <div class="d-flex justify-content-between align-items-center">
                                <div class="document-header">
                                    <font-awesome-icon icon="folder" class="document-icon document-icon-result me-3" />
                                    <IconSync class="document-sync" />
                                    <span class="document-title">Результаты итерации &laquo;{{ iteration.title }}&raquo;</span>
                                </div>
                            </div>
                        </Card>
                    </router-link>

                    <!-- Приложения к итерации -->
                    <router-link :to="getRouterLinkToIterationAttachmentDocumentsPage(iteration.id)">
                        <Card class="card-directory mb-2">
                            <div class="d-flex justify-content-between align-items-center">
                                <div class="document-header">
                                    <font-awesome-icon icon="folder" class="document-icon document-icon-work me-3" />
                                    <span class="document-title">Приложения итерации &laquo;{{ iteration.title }}&raquo;</span>
                                </div>
                            </div>
                        </Card>
                    </router-link>
                </template>

                <!-- Пользовательские папки и документы (файлы/ссылки) -->
                <Folder v-for="directory in directories" :key="directory.id" :directory="directory" :workspaceId="workspaceId" />
                <Document v-for="document in documents" :key="document.id" :document="document" />
            </div>
        </Loader>
    </div>
</template>

<script>
import datasource from '../../../services/datasource';
import navigation from '../../../routing/navigation';
import eventBus, { DOCUMENT_LIST_CHANGED_EVENT } from '../../../services/event-bus';
import { mapStores } from 'pinia';
import { useUserStore } from '@/stores/user-store';

import Card from '../../shared/card.vue';
import PageTitle from '../../shared/page-title.vue';
import Loader from '../../shared/loader.vue';
import IconSync from '../../shared/icons/icon-sync.vue';
import Document from './project-documents-document.vue';
import Folder from './project-documents-directory.vue';

import CreateDocumentModal from './project-documents-document-create.vue';
import CreateDirectoryModal from './project-documents-directory-create.vue';
import CopyDocumentsModal from './project-documents-copy.vue';

export default {
    props: {
        workspaceId: String,
    },
    data: function () {
        return {
            loading: true,
            loadingFailed: false,
            canCreate: false,
            reportId: null,
            presentationId: null,
            iterations: [],
            directories: [],
            documents: [],
        };
    },
    computed: {
        ...mapStores(useUserStore),
        instanceId: vm => vm.workspaceId,
        routerLinkToDocumentsPage: vm => navigation.getRouterLinkToDocumentsPage(vm.workspaceId),
        routerLinkToProjectResultDocumentsPage: vm => navigation.getRouterLinkToProjectResultDocumentsPage(vm.workspaceId),
        routerLinkToReportPage: vm => navigation.getRouterLinkToEstimationReportPage(vm.workspace),
        isCurator: vm => vm.userStore.user.roles.isCurator,
        isExpert: vm => vm.userStore.user.roles.isExpert,
    },
    methods: {
        load: async function () {
            const vm = this;
            vm.loading = true;
            let directoryInfo = null;
            try {
                [
                    vm.iterations,
                    directoryInfo,
                ] = await Promise.all([
                    datasource.getIterations(vm.instanceId),
                    datasource.getDocumentsOnRootLevel(vm.instanceId),
                ]);
                vm.loadingFailed = false;
            }
            catch {
                vm.loadingFailed = true;
            }
            finally {
                vm.loading = false;
            }

            vm.canCreate = directoryInfo.canCreate || false;

            vm.directories = directoryInfo.content.directories;
            vm.documents = directoryInfo.content.documents;
        },
        getRouterLinkToIterationResultDocumentsPage: function (iterationId) {
            return navigation.getRouterLinkToIterationResultDocumentsPage(this.workspaceId, iterationId);
        },
        getRouterLinkToIterationAttachmentDocumentsPage: function (iterationId) {
            return navigation.getRouterLinkToIterationAttachmentDocumentsPage(this.workspaceId, iterationId);
        },
        createDirectory: function () {
            const vm = this;

            vm.$modals.open(CreateDirectoryModal, {
                instanceId: vm.instanceId,
            });
        },
        createDocument: function () {
            const vm = this;

            vm.$modals.open(CreateDocumentModal, {
                instanceId: vm.instanceId,
            });
        },
        copyDocuments: function () {
            const vm = this; // Копирование документов

            vm.$modals.open(CopyDocumentsModal, {
                instanceId: vm.instanceId,
            });
        },
    },
    created: function () {
        this.load();
        eventBus.on(DOCUMENT_LIST_CHANGED_EVENT, this.load);
    },
    unmounted: function () {
        eventBus.off(DOCUMENT_LIST_CHANGED_EVENT, this.load);
    },
    watch: {
        workspaceId: function () {
            this.load();
        },
    },
    components: {
        Card,
        PageTitle,
        Loader,
        IconSync,
        Folder,
        Document,
    },
}
</script>

<style lang="less" scoped>
    .document-list {
        display: flex;
        flex-direction: column;
        justify-content: flex-start;
        align-items: stretch;
    }

    .card-directory:hover {
        outline: 2px solid #26b4ff;
    }

    .document-header {
        cursor: pointer;
        display: inline-block;
        position: relative;
    }

    .document-icon {
        font-size: 40px;

        @media (max-width: 580px) {
            font-size: 24px;
        }
        display: inline-block;
        vertical-align: middle;

        &-total {
            color: #4ab88d;
        }

        &-result {
            color: #059ecb;
        }

        &-work {
            color: #f99b45;
        }
    }

    .document-title {
        color: #545155;
        display: inline-block;
        vertical-align: middle;
    }

    .document-sync {
        position: absolute;
        left: 11px;
        top: 16px;

        @media (max-width: 580px) {
            width: 12px;
            left: 6px;
            top: 10px;
        }
    }
</style>