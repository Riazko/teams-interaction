<template>
    <Modal size="md">
        <template #header>Редактирование документа</template>

        <div class="mb-3">
            <label class="form-label">Название документа</label>
            <input type="text" placeholder="Короткое название документа" v-model="dto.title" />
        </div>
        <div class="mb-3">
            <label class="form-label">Описание документа</label>
            <textarea placeholder="Что в этом документе" v-model="dto.description"></textarea>
        </div>
        <div class="mb-3" v-if="isLink">
            <label class="form-label">Адрес ссылки</label>
            <input type="text" placeholder="http://........" v-model="dto.link" />
        </div>

        <template #footer="{ close }">
            <button class="btn btn-secondary" @click="close()">Отмена</button>
            <button class="btn btn-primary" :disabled="saving || !isValid" @click="save(close)"><font-awesome-icon icon="save" /> Сохранить</button>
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
            dto: {
                title: this.document.title,
                description: this.document.description,
                link: this.document.link,
            },
            saving: false,
        };
    },
    computed: {
        isLink: vm => !!vm.document.link,
        isValid: vm => (vm.dto.title !== null) && (0 < vm.dto.title.length),
    },
    methods: {
        save: async function (close) {
            const vm = this;
            vm.saving = true;

            let success = false;
            try {
                await datasource.updateDocument(vm.document.id, vm.dto);
                success = true;
            }
            catch {
                toaster.error(MESSAGE_NOT_SAVED);
            }
            finally {
                vm.saving = false;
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
