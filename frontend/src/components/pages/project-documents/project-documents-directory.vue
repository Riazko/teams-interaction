<template>
    <router-link :to="routerLinkToFolderContentPage">
        <Card class="mb-2 card-directory">
            <div class="document-row d-flex justify-content-between align-items-center">
                <div class="document-header">
                    <font-awesome-icon icon="folder" class="document-icon document-icon-folder me-3" />
                    <span class="document-title">{{ directory.title }}</span>
                </div>
                <div class="document-actions d-flex justify-content-between gap-2">
                    <button v-if="directory?.canChange" class="btn btn-outline-secondary btn-xs" @click.stop.prevent="openChangeModal()">Переименовать</button>
                    <button v-if="directory?.canDelete" class="btn btn-outline-danger btn-xs" @click.stop.prevent="openDeleteModal()">Удалить</button>
                </div>
            </div>
        </Card>
    </router-link>
</template>

<script>
import navigation from '../../../routing/navigation';

import Card from '../../shared/card.vue';
import ChangeDirectoryModal from './project-documents-directory-change.vue';
import DeleteDocumentModal from './project-documents-document-delete.vue';

export default {
    props: {
        workspaceId: String,
        directory: Object,
    },
    computed: {
        routerLinkToFolderContentPage: vm => navigation.getRouterLinkToDocumentsInFolderPage(vm.workspaceId, vm.directory.id),
    },
    methods: {
        openChangeModal: function () {
            this.$modals.open(ChangeDirectoryModal, {
                document: this.directory,
            });
        },
        openDeleteModal: function () {
            this.$modals.open(DeleteDocumentModal, {
                document: this.directory,
                isDirectory: true,
            });
        },
    },
    components: {
        Card,
    },
}
</script>

<style lang="less" scoped>
    .card-directory:hover {
        outline: 2px solid #26b4ff;
    }

    .document-icon {
        // margin-right: 16px;
        font-size: 40px;

        @media (max-width: 580px) {
            font-size: 24px;
        }
        display: inline-block;
        vertical-align: middle;
    }

    .document-icon-folder {
        color: #facb23;
    }

    .document-title {
        color: #545155;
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