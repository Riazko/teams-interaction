<template>
    <div>
        <PageTitle class="document-page-title" title="Документы" :pinControls="true">
            <button class="btn btn-primary" @click="createDirectory()" v-if="canCreate">
                <font-awesome-icon icon="folder-plus" /> Создать папку
            </button>

            <button class="btn btn-primary" @click="createDocument()" v-if="canCreate">
                <font-awesome-icon icon="plus" /> Добавить документ
            </button>

            <button class="btn btn-success" @click="publishDocuments()" v-if="canPublish">
                <font-awesome-icon icon="cloud-upload-alt" /> {{ published !== null ? 'Довыгрузить' : 'Опубликовать' }}
            </button>
        </PageTitle>

        <div class="mb-3">
            <router-link :to="routerLinkToDocumentsPage" class="level-up"><font-awesome-icon icon="long-arrow-alt-left" class="level-up-icon" /> Итоги проекта</router-link>
        </div>

        <Alert :type="ALERT_WARNING" v-if="published && published.comment">
            <template v-if="published.publisherRole">({{ published.publisherRole }}) </template>{{ published.publisherName }}: {{ published.comment }}
        </Alert>

        <Loader :isLoading="loading" :hasFailed="loadingFailed">
            <div class="document-list">
                <Placeholder documentTitle="отчет проекта" @click="uploadReport()" v-if="reportId === null" />
                <Placeholder documentTitle="презентацию проекта" @click="uploadPresentation()" v-if="presentationId === null" />

                <Folder v-for="directory in directories" :key="directory.id" :directory="directory" :workspaceId="workspaceId" />
                <Document v-for="document in documents" :key="document.id" :document="document" :kind="getDocumentKind(document.id)" />
            </div>
        </Loader>
    </div>
</template>

<script>
import datasource from '../../../services/datasource';
import navigation from '../../../routing/navigation';
import eventBus, { DOCUMENT_LIST_CHANGED_EVENT, PROJECT_RESULT_PUBLISHED } from '../../../services/event-bus';

import Alert, { ALERT_WARNING } from '../../shared/alert.vue';
import PageTitle from '../../shared/page-title.vue';
import Loader from '../../shared/loader.vue';
import Document from './project-documents-document.vue';
import Folder from './project-documents-directory.vue';
import Placeholder from './project-documents-placeholder.vue';

import CreateDocumentModal from './project-documents-document-create.vue';
import CreateDirectoryModal from './project-documents-directory-create.vue';
import PublishResultsModal from './project-documents-publish-results.vue';

export default {
    props: {
        workspaceId: String,
    },
    data: function () {
        return {
            loading: true,
            loadingFailed: false,
            ALERT_WARNING,
            published: null,
            reportId: null,
            presentationId: null,
            directories: [],
            documents: [],
            canCreate: false,
            canPublish: false,
        };
    },
    computed: {
        instanceId: vm => vm.workspaceId,
        routerLinkToDocumentsPage: vm => navigation.getRouterLinkToDocumentsPage(vm.workspaceId),
    },
    methods: {
        load: async function () {
            const vm = this;
            vm.loading = true;
            try {
                const dto = await datasource.getDocumentsInProjectResultFolder(vm.instanceId);
                vm.loadingFailed = false;

                vm.canCreate = dto.canCreate || false;
                vm.canPublish = dto.canPublish || false;
                vm.published = dto.published;
                vm.reportId = dto.reportId;
                vm.presentationId = dto.presentationId;
                vm.directories = dto.content.directories;
                vm.documents = dto.content.documents;
            }
            catch {
                vm.loadingFailed = true;
            }
            finally {
                vm.loading = false;
            }
        },
        getDocumentKind: function (documentId) {
            if (documentId === this.reportId) {
                return 'Отчет';
            }
            if (documentId === this.presentationId) {
                return 'Презентация';
            }
            return null;
        },
        createDirectory: function () {
            const vm = this;

            vm.$modals.open(CreateDirectoryModal, {
                isProjectResult: true,
                instanceId: vm.instanceId,
            });
        },
        createDocument: function () {
            const vm = this;

            vm.$modals.open(CreateDocumentModal, {
                isProjectResult: true,
                instanceId: vm.instanceId,
            });
        },
        uploadReport: function () {
            const vm = this;

            vm.$modals.open(CreateDocumentModal, {
                isProjectReport: true,
                instanceId: vm.instanceId,
            });
        },
        uploadPresentation: function () {
            const vm = this;

            vm.$modals.open(CreateDocumentModal, {
                isProjectPresentation: true,
                instanceId: vm.instanceId,
            });
        },
        publishDocuments: function () {
            const vm = this;

            vm.$modals.open(PublishResultsModal, {
                instanceId: vm.instanceId,
            });
        },
    },
    created: function () {
        eventBus.on(DOCUMENT_LIST_CHANGED_EVENT, this.load);
        eventBus.on(PROJECT_RESULT_PUBLISHED, this.load);

        this.load();
    },
    unmounted: function () {
        eventBus.off(DOCUMENT_LIST_CHANGED_EVENT, this.load);
        eventBus.off(PROJECT_RESULT_PUBLISHED, this.load);
    },
    watch: {
        workspaceId: function () {
            this.load();
        },
    },
    components: {
        Alert,
        PageTitle,
        Loader,
        Placeholder,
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

    .level-up {
        font-size: 14px;
        margin: 20px 0;
        font-weight: bold;
        cursor: pointer;

        &:hover {
            color: #000;
        }

        &-icon {
            margin-right: 8px;
        }
    }
</style>