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

        <Loader :isLoading="loading" :hasFailed="loadingFailed">
            <div class="mb-3" v-if="directory">
                <router-link :to="toUpperLevel" class="level-up"><font-awesome-icon icon="long-arrow-alt-left" class="level-up-icon" /> {{ directory.title }}</router-link>
            </div>

            <div class="document-list" v-if="isNotEmpty">
                <Folder v-for="item in directories" :directory="item" :key="item.id" :workspaceId="workspaceId" />
                <Document v-for="item in documents" :document="item" :key="item.id" />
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
import Loader from '../../shared/loader.vue';
import Document from './project-documents-document.vue';
import Folder from './project-documents-directory.vue';
import Alert, { ALERT_PRIMARY } from '../../shared/alert.vue';

import CreateDocumentModal from './project-documents-document-create.vue';
import CreateDirectoryModal from './project-documents-directory-create.vue';

export default {
    props: {
        workspaceId: String,
        directoryId: String,
    },
    data: function () {
        return {
            loading: true,
            loadingFailed: false,
            ALERT_PRIMARY,
            canCreate: false,
            directory: null,
            directories: [],
            documents: [],
        };
    },
    computed: {
        isNotEmpty: vm => (0 < vm.directories.length) || (0 < vm.documents.length),
        toUpperLevel: function () {
            const vm = this;

            if (vm.directory.parentId === null) {
                // переход в корень виртуальной файловой системы
                return navigation.getRouterLinkToDocumentsPage(vm.workspaceId);
            } else {
                // переход в заданную папку
                return navigation.getRouterLinkToDocumentsInFolderPage(vm.workspaceId, vm.directory.parentId);
            }
        },
    },
    methods: {
        load: async function () {
            const vm = this;
            vm.loading = true;
            try {
                const dto = await datasource.getDocumentsInFolder(vm.directoryId);

                vm.canCreate = dto.canCreate || false;
                vm.directory = dto.directory;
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
                directoryId: vm.directoryId,
            });
        },
        createDocument: function () {
            const vm = this;

            vm.$modals.open(CreateDocumentModal, {
                directoryId: vm.directoryId,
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
        directoryId: function () {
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