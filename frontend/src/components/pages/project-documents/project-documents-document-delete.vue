<template>
    <Modal size="md">
        <template #header>Удаление {{ isDirectory ? 'папки' : 'документа' }}</template>

        <div class="mb-3">
            <font-awesome-icon icon="folder" class="document__icon_folder document__icon" v-if="isDirectory" />
            <font-awesome-icon :icon="iconClass" class="document__icon" v-else />
            <span>{{ document.title }}</span>
        </div>
        <p>Вы действительно хотите удалить {{ isDirectory ? 'эту папку' : 'этот документ' }}?</p>

        <template #footer="{ close }">
            <button class="btn btn-secondary" @click="close()">Отмена</button>
            <button class="btn btn-danger" @click="remove(close)"><font-awesome-icon icon="trash" />Удалить</button>
        </template>
    </Modal>
</template>

<script>
import datasource from '../../../services/datasource';
import toaster from '../../../services/toaster';
import eventBus, { DOCUMENT_LIST_CHANGED_EVENT } from '../../../services/event-bus';
import { getFontAwesomeIconByFileName } from '../../../services/icons';
import { MESSAGE_DELETED, MESSAGE_NOT_DELETED } from '../../../constants/messages';
import Modal from '../../shared/modal.vue';

export default {
    props: {
        document: Object,
        isDirectory: {
            type: Boolean,
            required: false,
            default: false,
        },
    },
    computed: {
        isLink: vm => !!vm.document.link,
        iconClass: vm => getFontAwesomeIconByFileName(vm.document.filename),
    },
    methods: {
        remove: async function (close) {
            const vm = this;
            vm.saving = true;

            let success = false;
            try {
                await datasource.deleteDocument(vm.document.id);
                success = true;
            }
            catch {
                toaster.error(MESSAGE_NOT_DELETED);
            }
            finally {
                vm.saving = false;
            }

            if (success) {
                toaster.success(MESSAGE_DELETED);
                eventBus.emit(DOCUMENT_LIST_CHANGED_EVENT);

                if (close) {
                    close();
                }
            }
        },
    },
    components: {
        Modal,
    },
}
</script>

<style scoped>
    .document__icon {
        margin-right: 16px;
        font-size: 40px;
        display: inline-block;
        vertical-align: middle;
    }

    .document__icon_folder {
        color: #facb23;
    }
</style>