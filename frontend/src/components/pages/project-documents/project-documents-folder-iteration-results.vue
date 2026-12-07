<template>
    <div>
        <PageTitle class="document-page-title" title="Документы" :pinControls="true">
            <button class="btn btn-danger" @click="unPublishDocuments()" v-if="published && canUnPublish">
                <font-awesome-icon icon="lock-open" /> Отменить публикацию
            </button>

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
            <router-link :to="toUpperLevel" class="level-up"><font-awesome-icon icon="long-arrow-alt-left" class="level-up-icon" /> Результаты итерации</router-link>
        </div>

        <Alert :type="ALERT_WARNING" v-if="published && published.comment">
            <template v-if="published.publisherRole">({{ published.publisherRole }}) </template>{{ published.publisherName }}: {{ published.comment }}
        </Alert>

        <Loader :isLoading="loading" :hasFailed="loadingFailed">
            <div class="document-list" v-if="isNotEmpty">
                <Folder v-for="item in directories" :directory="item" :key="item.id" :workspaceId="workspaceId" />
                <Document v-for="item in documents" :document="item" :key="item.id" />
            </div>
            <Alert class="mt-4" :type="ALERT_PRIMARY" v-else>Эта папка пуста</Alert>
        </Loader>
        <IterationComments :iterationId="iterationId" />
    </div>
</template>

<script>
import datasource from '../../../services/datasource';
import navigation from '../../../routing/navigation';
import eventBus, { DOCUMENT_LIST_CHANGED_EVENT, ITERATION_RESULT_PUBLISHED } from '../../../services/event-bus';
import toaster from '../../../services/toaster';

import PageTitle from '../../shared/page-title.vue';
import Alert, { ALERT_PRIMARY, ALERT_WARNING } from '../../shared/alert.vue';
import Loader from '../../shared/loader.vue';
import Document from './project-documents-document.vue';
import Folder from './project-documents-directory.vue';
import IterationComments from './project-documents-iteration-results-comments.vue';

import CreateDocumentModal from './project-documents-document-create.vue';
import CreateDirectoryModal from './project-documents-directory-create.vue';
import PublishIterationModal from './project-documents-publish-iteration.vue';

export default {
    props: {
        workspaceId: String,
        iterationId: [String, Number],
    },
    data: function () {
        return {
            loading: true,
            loadingFailed: false,
            ALERT_PRIMARY,
            ALERT_WARNING,
            published: null,
            directories: [],
            documents: [],
            comments: [],
            canCreate: false,
            canPublish: false,
            canUnPublish: false,
        };
    },
    computed: {
        isNotEmpty: vm => (0 < vm.directories.length) || (0 < vm.documents.length),
        toUpperLevel: vm => navigation.getRouterLinkToDocumentsPage(vm.workspaceId),
    },
    methods: {
        load: async function () {
            const vm = this;
            vm.loading = true;
            try {
                const dto = await datasource.getIterationDocumentsResults(vm.iterationId);

                vm.canCreate = dto.canCreate || false;
                vm.canPublish = dto.canPublish || false;
                vm.canUnPublish = dto.canUnPublish || false;
                vm.published = dto.published;
                vm.directories = dto.content.directories;
                vm.documents = dto.content.documents;

                vm.loadingFailed = false;
            }
            catch {
                vm.loadingFailed = true;
            }
            finally {
                vm.loading = false;
            }
        },
        createDirectory: function () {
            const vm = this;

            vm.$modals.open(CreateDirectoryModal, {
                isIterationResult: true,
                iterationId: vm.iterationId,
            });
        },
        createDocument: function () {
            const vm = this;

            vm.$modals.open(CreateDocumentModal, {
                isIterationResult: true,
                iterationId: vm.iterationId,
            });
        },
        publishDocuments: function () {
            const vm = this;

            vm.$modals.open(PublishIterationModal, {
                iterationId: vm.iterationId,
            });
        },
        unPublishDocuments: async function () {
            await datasource.unPublishIterationResultDocuments(this.iterationId);

            toaster.success("Публикация результатов отменена");

            await this.load();
        },
    },
    created: function () {
        eventBus.on(DOCUMENT_LIST_CHANGED_EVENT, this.load);
        eventBus.on(ITERATION_RESULT_PUBLISHED, this.load);

        this.load();
    },
    unmounted: function () {
        eventBus.off(DOCUMENT_LIST_CHANGED_EVENT, this.load);
        eventBus.off(ITERATION_RESULT_PUBLISHED, this.load);
    },
    watch: {
        workspaceId: function () {
            this.load();
        },
    },
    components: {
        PageTitle,
        Alert,
        Loader,
        Folder,
        Document,
        IterationComments,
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