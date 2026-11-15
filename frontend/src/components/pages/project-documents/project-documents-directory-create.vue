<template>
    <Modal size="md">
        <template #header>Создание новой папки</template>

        <div>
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
        instanceId: String,             // Если есть значение, то документ будет создан в корневой папке сайта экземпляра проекта.
        directoryId: String,            // Если есть значение, то документ будет создан в этой папке.
        isProjectResult: Boolean,       // Если true, то документ будет создан в папке с результатами проекта.
        isIterationResult: Boolean,     // Если true, то документ будет создан в папке с результатами итерации. В этом случае должен быть указан идентификатор итерации.
        isIterationAttachment: Boolean, // Если true, то документ будет создан в папке с приложениями итерации. В этом случае должен быть указан идентификатор итерации.
        iterationId: [String, Number],  // Идентификатор итерации. Должен быть задан при создании документов в папках итераций.
    },
    data: function () {
        return {
            saving: false,
            title: null,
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
            };

            let success = false;
            try {
                if (vm.instanceId) {
                    if (vm.isProjectResult) {
                        await datasource.createFolderInProjectResultFolder(vm.instanceId, dto);
                        success = true;
                    } else {
                        await datasource.createFolderOnRootLevel(vm.instanceId, dto);
                        success = true;
                    }
                } else if (vm.iterationId) {
                    if (vm.isIterationResult) {
                        await datasource.createFolderInIterationResultFolder(vm.iterationId, dto);
                        success = true;
                    } else if (vm.isIterationAttachment) {
                        await datasource.createFolderInIterationAttachmentFolder(vm.iterationId, dto);
                        success = true;
                    } else {
                        throw new Error('Invalid parameters')
                    }
                } else if (vm.directoryId) {
                    await datasource.createFolderInFolder(vm.directoryId, dto);
                    success = true;
                } else {
                    throw new Error('Invalid parameters')
                }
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