<template>
    <div>
        <PageTitle class="document-page-title" title="Документы" :pinControls="true">
            <button class="btn btn-primary" @click="createDirectory()" v-if="canCreate">
                <font-awesome-icon icon="folder-plus" /> Создать папку
            </button>

            <button class="btn btn-primary" @click="createDocument()" v-if="canCreate">
                <font-awesome-icon icon="plus" /> Добавить документ
            </button>
        </PageTitle>

        <div class="mb-3">
            <router-link :to="toUpperLevel" class="level-up"><font-awesome-icon icon="long-arrow-alt-left" class="level-up-icon" /> Приложения к итерации</router-link>
        </div>

        <Loader :isLoading="loading" :hasFailed="loadingFailed">
            <div class="document-list" v-if="isNotEmpty">
                <Folder v-for="item in directories" :directory="item" :key="item.id" :workspaceId="workspaceId" />
                <Document v-for="item in documents" :document="item" :key="item.id" />
                <Document v-for="item in taskAttachments" :document="item" :key="item.id" :isTaskAttachment="true" />
            </div>
            <Alert class="mt-4" :type="ALERT_PRIMARY" v-else>Эта папка пуста</Alert>
        </Loader>
    </div>
</template>

<script>
import datasource from '../../../services/datasource';
import navigation from '../../../routing/navigation';
import eventBus, { DOCUMENT_LIST_CHANGED_EVENT } from '../../../services/event-bus';

import PageTitle from '../../shared/page-title.vue';
import Alert, { ALERT_PRIMARY } from '../../shared/alert.vue';
import Loader from '../../shared/loader.vue';
import Document from './project-documents-document.vue';
import Folder from './project-documents-directory.vue';

import CreateDocumentModal from './project-documents-document-create.vue';
import CreateDirectoryModal from './project-documents-directory-create.vue';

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
            canCreate: false,
            directories: [],
            documents: [],
            taskAttachments: [],
        };
    },
    computed: {
        isNotEmpty: vm => (0 < vm.directories.length) || (0 < vm.documents.length) || (0 < vm.taskAttachments.length),
        toUpperLevel: vm => navigation.getRouterLinkToDocumentsPage(vm.workspaceId),
    },
    methods: {
        load: async function () {
            const vm = this;
            vm.loading = true;
            try {
                const [
                    dto,
                    att,
                ] = await Promise.all([
                    datasource.getIterationDocumentsAttachments(vm.iterationId),
                    datasource.getIterationTaskAttachments(vm.iterationId),
                ]);
                //const dto = await datasource.getIterationDocumentsAttachments(vm.iterationId);

                vm.canCreate = dto.canCreate || false;
                vm.directories = dto.content.directories;
                vm.documents = dto.content.documents;

                vm.taskAttachments = att;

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
                isIterationAttachment: true,
                iterationId: vm.iterationId,
            });
        },
        createDocument: function () {
            const vm = this;

            vm.$modals.open(CreateDocumentModal, {
                isIterationAttachment: true,
                iterationId: vm.iterationId,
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
        PageTitle,
        Alert,
        Loader,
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