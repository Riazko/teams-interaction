<template>
    <Modal size="md">
        <template #header>Создание нового документа</template>

        <div class="mb-3">
            <label class="form-label document-form-label">
                <input type="radio" class="document-form-radio" v-model="selectType" :value="DOCTYPE_FILE" />
                <div class="document-form-label-inline">Файл: {{ selectedFileName || 'не выбран' }}</div>
            </label>
            <div class="mb-1">
                <FileSerializer @read="attachFile">
                    <template #trigger="{ pick }">
                        <button class="btn btn-primary" @click="pick()"><font-awesome-icon icon="plus" />Загрузить</button>
                    </template>
                </FileSerializer>
            </div>
            <div class="mb-1" v-if="isFileTooBig">
                <Alert :type="ALERT_DANGER">Размер файла превышает максимальные {{ MAX_FILE_SIZE_MB }} МБ</Alert>
            </div>
            <div>
                <span class="help-block-green">Максимальный размер файла {{ MAX_FILE_SIZE_MB }} МБ</span>
            </div>
        </div>

        <hr class="document-form-hr" />

        <div class="mb-3">
            <label class="form-label document-form-label">
                <input type="radio" class="document-form-radio" v-model="selectType" :value="DOCTYPE_LINK" />
                <div class="document-form-label-inline">Вставить URL</div>
            </label>
            <div>
                <input type="text" v-model="document.link" placeholder="Ссылка" />
            </div>
        </div>

        <div class="mb-3" :class="{ 'has-error': !isValidTitle }">
            <label class="form-label">Название приложения</label>
            <input type="text" placeholder="Краткое название приложения" v-model="document.title" />
            <span class="help-block-red" v-show="!isValidTitle">Обязательное поле</span>
        </div>

        <div>
            <label class="form-label">Описание приложения</label>
            <textarea v-model="document.description" placeholder="Что в этом приложении"></textarea>
        </div>

        <template #footer="{ close }">
            <button class="btn btn-secondary" @click="close()">Отмена</button>
            <button class="btn btn-primary" :disabled="!isValid || saving" @click="save(close)"><font-awesome-icon icon="check" />Добавить</button>
        </template>
    </Modal>
</template>

<script>
import datasource from '../../../services/datasource';
import toaster from '../../../services/toaster';
import eventBus, { DOCUMENT_LIST_CHANGED_EVENT } from '../../../services/event-bus';
import { MESSAGE_SAVED, MESSAGE_NOT_SAVED } from '../../../constants/messages';

import Alert, { ALERT_DANGER } from '../../shared/alert.vue';
import FileSerializer from '../../shared/file-serializer.vue';
import Modal from '../../shared/modal.vue';

const DOCTYPE_FILE = 'file';
const DOCTYPE_LINK = 'link';

const MAX_FILE_SIZE_MB = 10;
const MAX_SERIALIZED_FILE_SIZE = MAX_FILE_SIZE_MB * 1024 * 1024 * 1.33;

export default {
    props: {
        instanceId: String,             // Если есть значение, то документ будет создан в корневой папке сайта экземпляра проекта.
        directoryId: String,            // Если есть значение, то документ будет создан в этой папке.
        isProjectResult: Boolean,       // Если true, то документ будет создан в папке с результатами проекта.
        isProjectReport: Boolean,       // Если true, то документ будет создан с типом "Отчет по проекту"
        isProjectPresentation: Boolean, // Если true, то документ будет создан с типом "Презентация проекта"
        isIterationResult: Boolean,     // Если true, то документ будет создан в папке с результатами итерации. В этом случае должен быть указан идентификатор итерации.
        isIterationAttachment: Boolean, // Если true, то документ будет создан в папке с приложениями итерации. В этом случае должен быть указан идентификатор итерации.
        iterationId: [String, Number],  // Идентификатор итерации. Должен быть задан при создании документов в папках итераций.
    },
    data: function () {
        return {
            DOCTYPE_FILE,
            DOCTYPE_LINK,
            MAX_FILE_SIZE_MB,
            ALERT_DANGER,
            saving: false,
            document: {
                title: null,
                description: null,
                file: null,
                link: null,
            },
            selectedFileName: null,
            selectType: DOCTYPE_FILE,
            selectLock: false,
        };
    },
    computed: {
        isValidTitle: vm => (vm.document.title !== null) && (0 < vm.document.title.length),
        isFileTooBig: vm => (vm.document.file !== null) && (MAX_SERIALIZED_FILE_SIZE < vm.document.file.base64.length),
        isDocTypeFile: vm => vm.selectType === DOCTYPE_FILE,
        isDocTypeLink: vm => vm.selectType === DOCTYPE_LINK,
        isValidFile: vm => vm.document.file !== null,
        isValidLink: vm => (vm.document.link !== null) && (0 < vm.document.link.length),
        isValid: vm => vm.isValidTitle && ((vm.isDocTypeFile && vm.isValidFile) || (vm.isDocTypeLink && vm.isValidLink)),
    },
    methods: {
        attachFile: function (file) {
            this.document.file = file;
            this.selectedFileName = file.name;

            if ((this.document.title === null) || (this.document.title.length === 0)) {
                this.document.title = file.name;
            }
        },
        save: async function (close) {
            const vm = this;
            vm.saving = true;

            const dto = {
                title: vm.document.title,
                description: vm.document.description,
            };

            if (vm.selectType === DOCTYPE_FILE) {
                dto.file = vm.document.file;
            } else if (vm.selectType === DOCTYPE_LINK) {
                dto.link = vm.document.link;
            }

            let success = false;
            try {
                if (vm.instanceId) {
                    if (vm.isProjectResult) {
                        if (vm.selectType === DOCTYPE_FILE) {
                            await datasource.createFileInProjectResultFolder(vm.instanceId, dto);
                        } else if (vm.selectType === DOCTYPE_LINK) {
                            await datasource.createLinkInProjectResultFolder(vm.instanceId, dto);
                        }
                        success = true;
                    } else if (vm.isProjectReport) {
                        await datasource.createProjectReport(vm.instanceId, dto);
                        success = true;
                    } else if (vm.isProjectPresentation) {
                        await datasource.createProjectPresentation(vm.instanceId, dto);
                        success = true;
                    } else {
                        if (vm.selectType === DOCTYPE_FILE) {
                            await datasource.createFileOnRootLevel(vm.instanceId, dto);
                        } else if (vm.selectType === DOCTYPE_LINK) {
                            await datasource.createLinkOnRootLevel(vm.instanceId, dto);
                        }
                        success = true;
                    }
                } else if (vm.iterationId) {
                    if (vm.isIterationResult) {
                        if (vm.selectType === DOCTYPE_FILE) {
                            await datasource.createFileInIterationResultFolder(vm.iterationId, dto);
                        } else if (vm.selectType === DOCTYPE_LINK) {
                            await datasource.createLinkInIterationResultFolder(vm.iterationId, dto);
                        }
                        success = true;
                    } else if (vm.isIterationAttachment) {
                        if (vm.selectType === DOCTYPE_FILE) {
                            await datasource.createFileInIterationAttachmentFolder(vm.iterationId, dto);
                        } else if (vm.selectType === DOCTYPE_LINK) {
                            await datasource.createLinkInIterationAttachmentFolder(vm.iterationId, dto);
                        }
                        success = true;
                    } else {
                        throw new Error('Invalid parameters')
                    }
                } else if (vm.directoryId) {
                    if (vm.selectType === DOCTYPE_FILE) {
                        await datasource.createFileInFolder(vm.directoryId, dto);
                    } else if (vm.selectType === DOCTYPE_LINK) {
                        await datasource.createLinkInFolder(vm.directoryId, dto);
                    }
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
    watch: {
        document: {
            handler: function () {
                if (!this.selectLock && this.selectType === DOCTYPE_FILE && this.document.link && !this.document.file) {
                    this.selectType = DOCTYPE_LINK;
                    this.selectLock = true;
                }
            },
            deep: true,
        },
    },
    components: {
        Alert,
        FileSerializer,
        Modal,
    },
}
</script>

<style lang="less" scoped>
    .button-width {
        width: 125px !important;
    }

    .document-form {
        &-label {
            margin-bottom: 12px;
            display: block;
            cursor: pointer;

            &-inline {
                display: inline-block;
                vertical-align: middle;
            }
        }

        &-radio {
            display: inline-block;
            vertical-align: middle;
            margin-top: -2px;
            margin-right: 10px;
        }

        &-hr {
            background: transparent;
            height: 0;
            margin: 20px 0;
            border: none;
            border-bottom: 1px solid #eee;
        }

        &-spinner {
            margin-right: 12px;
        }
    }

    .has-error input {
        border-color: red;
    }

    .help-block {
        &-red {
            color: red;
        }

        &-green {
            color: green;
        }
    }
</style>