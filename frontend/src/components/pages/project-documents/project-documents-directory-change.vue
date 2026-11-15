<template>
    <Modal size="md">
        <template #header>Переименование папки</template>

        <div class="mb-3">
            <label class="form-label">Название папки</label>
            <input type="text" placeholder="Название папки" v-model="title" />
        </div>

        <template #footer="{ close }">
            <button class="btn btn-secondary" @click="close()">Отмена</button>
            <button class="btn btn-primary" :disabled="!isValid || saving" @click="save(close)"><font-awesome-icon icon="save" />Сохранить</button>
        </template>
    </Modal>
</template>

<script>
import datasource from '../../../services/datasource';
import toaster from '../../../services/toaster';
import eventBus, { DOCUMENT_LIST_CHANGED_EVENT } from '../../../services/event-bus';
import { MESSAGE_SAVED, MESSAGE_NOT_SAVED } from '../../../constants/messages';
import Modal from '../../shared/modal.vue';

export default {
    props: {
        document: Object,
    },
    data: function () {
        return {
            saving: false,
            title: this.document.title,
        };
    },
    computed: {
        isValid: vm => (vm.title !== null) && (0 < vm.title.length),
    },
    methods: {
        save: async function (close) {
            const vm = this;
            vm.saving = true;

            const dto = {
                title: vm.title,
                isDirectory: true,
            };

            let success = false;
            try {
                await datasource.updateDocument(vm.document.id, dto);
                success = true;
            }
            catch {
                toaster.error(MESSAGE_NOT_SAVED);
            }
            finally {
                this.saving = false;
            }

            if (success) {
                toaster.success(MESSAGE_SAVED);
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