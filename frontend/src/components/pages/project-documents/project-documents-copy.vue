<template>
    <Modal>
        <template #header></template>

        <Loader :isLoading="loading" :hasFailed="loadingFailed">
            <div class="breadcrumbs">
                <span class="breadcrumbs-item" @click="selectedFolderId = null">Документы</span>
                <span class="breadcrumbs-divider text-body-secondary" v-if="0 < breadcrumbs.length">/</span>
                <template v-for="(breadcrumb, i) in breadcrumbs">
                    <template v-if="i < (breadcrumbs.length - 1)">
                        <span class="breadcrumbs-item" :key="breadcrumb.id" :title="breadcrumb.title" @click="selectedFolderId = breadcrumb.id">{{ truncateFolderTitle(breadcrumb.title) }}</span>
                        <span class="breadcrumbs-divider text-body-secondary" :key="breadcrumb.id">/</span>
                    </template>
                    <template v-else>
                        <span class="text-body-secondary" :key="breadcrumb.id" :title="breadcrumb.title">{{ truncateFolderTitle(breadcrumb.title) }}</span>
                    </template>
                </template>
            </div>
            <div class="folder-list-wrapper">
                <div class="folder-list">
                    <div class="folder-item" @click="selectedFolderId = parentFolderId" v-if="selectedFolderId !== null">
                        <font-awesome-icon icon="folder" class="folder-icon" />
                        <span class="folder-title">..</span>
                    </div>
                    <div class="folder-item" v-for="folder in displayedFolders" :key="folder.id" @click="selectedFolderId = folder.id">
                        <font-awesome-icon icon="folder" class="folder-icon" />
                        <span class="folder-title">{{ folder.title }}</span>
                    </div>
                </div>
            </div>
        </Loader>

        <template #footer="{ close }">
            <button class="btn btn-primary" :disabled="loading || loadingFailed">Скопировать сюда</button>
            <button class="btn btn-secondary" @click="close()">Отмена</button>
        </template>
    </Modal>
</template>

<script>
import _ from 'lodash';
import datasource from '../../../services/datasource';
import Loader from '../../shared/loader.vue';
import Modal from '../../shared/modal.vue';

let flatten = (children, getChildren, parentId = null) => Array.prototype.concat.apply(
    children.map(x => ({
        id: x.id,
        title: x.title,
        parentId: parentId,
    })), 
    children.map(x => flatten(getChildren(x) || [], getChildren, x.id))
);

export default {
    props: {
        instanceId: String,
    },
    data: function () {
        return {
            loading: true,
            loadingFailed: false,
            folders: [],
            selectedFolderId: null,
        };
    },
    computed: {
        plainFolders: vm => flatten(vm.folders, x => x.children),
        parentFolderId: function () {
            const vm = this;
            if (vm.selectedFolderId !== null) {
                const selectedFolder = _.find(vm.plainFolders, x => x.id === vm.selectedFolderId);
                if (!_.isUndefined(selectedFolder)) {
                    return selectedFolder.parentId;
                }
            }
            return null;
        },
        displayedFolders: vm => vm.plainFolders.filter(x => x.parentId === vm.selectedFolderId),
        breadcrumbs: function () {
            const vm = this;
            const breadcrumbs = [];
            let parentId = vm.selectedFolderId;

            while (parentId !== null) {
                const parentFolder = _.find(vm.plainFolders, x => x.id === parentId);

                parentId = _.isUndefined(parentFolder) ? null :parentFolder.parentId;

                breadcrumbs.splice(0, 0, {
                    id: parentFolder.id,
                    title: parentFolder.title,
                });
            }

            return breadcrumbs;
        },
    },
    methods: {
        load: async function () {
            const vm = this;
            vm.loading = true;

            try {
                vm.folders = await datasource.getDocumentFolders(vm.instanceId);
                vm.loadingFailed = false;
            }
            catch {
                vm.loadingFailed = true;
            }
            finally {
                vm.loading = false;
            }
        },
        truncateFolderTitle: function (title) {
            return _.truncate(title, {
                length: 24,
                separator: ' ',
                omission: '...',
            });
        },
    },
    created: function () {
        this.load();
    },
    watch: {
        instanceId: function () {
            this.load();
        },
    },
    components: {
        Loader,
        Modal,
    },
}
</script>

<style lang="less" scoped>
    .breadcrumbs {
        padding-bottom: 4px;

        &-item {
            cursor: pointer;
            color: #1e70cd;
            display: inline-block;

            &:hover {
                color: #3c8ae2;
            }
        }

        &-divider {
            display: inline-block;
            margin: 0 2px;
        }
    }

    .folder {
        &-list {
            display: flex;
            flex-direction: column;
            justify-content: flex-start;
            align-items: stretch;

            &-wrapper {
                padding: 2px;
                max-height: 600px;
                overflow: auto scroll;
            }
        }

        &-item {
            cursor: pointer;
            display: flex;
            flex-direction: row;
            justify-content: flex-start;
            align-items: flex-start;
            padding: 4px;

            &:hover {
                // background-color: ;
                outline: 2px solid #26b4ff;
            }
        }

        &-icon {
            margin-right: 16px;
            font-size: 40px;
            display: inline-block;
            vertical-align: middle;
            color: #facb23;
        }

        &-title {
            padding-top: 10px;
            color: #545155;
            display: inline-block;
            vertical-align: middle;
        }
    }
</style>