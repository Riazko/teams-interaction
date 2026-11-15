<template>
    <Modal size="lg" :containerStyle="{ padding: '16px 24px' }" :headerStyle="{ padding: '8px 0' }">
        <template #header>{{ this.headerText }}</template>
        <div class="main-content">
            <div class="cropper-container">
                <vue-cropper
                    ref="cropper"
                    :src="imageUrl ?? 'data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iMTYwMCIgaGVpZ2h0PSI5MDAiIHZpZXdCb3g9IjAgMCAxIDEiIHhtbG5zPSJodHRwOi8vd3d3LnczLm9yZy8yMDAwL3N2ZyI+PC9zdmc+'"
                    :aspect-ratio="16/9"
                    view-mode="0"
                    :background="false"
                    autoCrop
                    autoCropArea="1"
                    :movable="true"
                    :zoomable="true"
                    :key="imageUrl"
                    :zoom-on-wheel="false"
                    @ready="onCropperReady"
                    class="cropper"
                />
            </div>
            <div class="controls-container">
                <FileSerializer v-model:loading="isLoading" @read="changeImgUrl" :accept="'.png,.jpg,.jpeg'">
                    <template #trigger="{ pick }">
                        <div class="containerFileUploader">
                            <button @click="pick()" class="button-upload btn btn-outline-info"><font-awesome-icon icon="plus" />Загрузить фото</button>
                            <Loader :isLoading="isLoading" />
                        </div>
                    </template>
                </FileSerializer>
                <div style="display: flex; gap: 10px; margin-top: 20px;">
                    <span class="span-scale">Масштабирование:</span>
                    <input type="range" class="form-range scale-photo-range" :min="minZoom" :max="maxZoom" :step="step" id="scale-photo-range" v-model="zoomLevel" @input="applyZoom" />
                </div>
            </div>
        </div>

        <template #footer="{ close }">
            <button class="btn btn-secondary" @click="close()">Отмена</button>
            <button class="btn btn-primary" :disabled="!imageUrl" @click="cropAndSave(close)">Сохранить</button>
        </template>
    </Modal>
</template>

<script>

import Modal from '@/components/shared/modal.vue';
import VueCropper from "vue-cropperjs";
import "cropperjs/dist/cropper.css";
import noPhoto from '@/assets/img/no-photo.jpg';
import FileSerializer from '@/components/shared/file-serializer.vue'
import toaster from '@/services/toaster';
import Loader from '@/components/shared/loader.vue'
import fileValidation from '@/services/file_validation';


export default {
    props: {
        attachImage: Function,
        headerText: String,
    },
    data() {
        return {
            noPhoto,
            imageUrl: null,
            zoomLevel: 2,
            minZoom: 0.1,
            maxZoom: 3,
            step: 0.1,
            fileName: '',
            fileType: '',
            isLoading: false,
        };
    },
    methods: {
        changeImgUrl(file) {
            const isAllowedFormatFile = fileValidation.getIsAllowedFormatFile(['jpeg', 'png', 'jpg'], file.name)
            const isAllowedSizeFile = fileValidation.getIsAllowedSizeFile(file.base64, 5)
            if(isAllowedFormatFile && isAllowedSizeFile) {
                this.fileType = file.name.split('.').pop()
                this.imageUrl = `data:image/${this.fileType};base64,${file.base64}`
                this.fileName = file.name
            }
            else{
                if (!isAllowedFormatFile && !isAllowedSizeFile) toaster.error("Некорректный размер и формат файла. В поле можно вставить файлы форматов jpeg, jpg, png размером до 5Мб.")
                else if(!isAllowedFormatFile) toaster.error("Некорректный формат файла. В поле можно вставить файлы форматов jpeg, jpg, png.")
                else if(!isAllowedSizeFile) toaster.error("Некорректный размер файла. В поле можно вставить файлы размером до 5Мб.")
            }
            this.isLoading = false;
        },
        applyZoom() {
            this.$refs.cropper.zoomTo(this.zoomLevel);
        },
        onCropperReady() {
            const data = this.$refs.cropper.getImageData();
            const zoom = data.width / data.naturalWidth;
            this.zoomLevel = zoom;
        },
        cropAndSave(close) {
            if (!this.imageUrl) {
                toaster.error('Не было загружено изображение');
                return;
            }
            const croppedCanvas = this.$refs.cropper.getCroppedCanvas()
            if (!croppedCanvas) {
                return;
            }

            const dataURL = croppedCanvas.toDataURL(`image/jpeg`);

            const base64Data = dataURL.split(',')[1];

            const file = {
                name: this.fileName,
                base64: base64Data,
            };

            this.attachImage(file);

            if (close) {
                close();
            }
        },
    },
    components: {
        Modal,
        VueCropper,
        FileSerializer,
        Loader,
    },
}
</script>

<style scoped>
.main-content {
    display: flex;
    gap: 20px;
    margin-top: 10px;
    margin-bottom: 10px;
}

.cropper {
    width: 340px;
    height: 200px;
}

.controls-container {
    margin-left: 8%;
    width: 100%;
}

.button-upload {
    font-size: 13px;
    color: #4ca7ff;
    border: 1px solid #4ca7ff;
    padding: 2px 8px;
    border-radius: 4px;
}

.button-upload:hover {
    background: #4ca7ff;
}

.span-scale {
    color: #45474b;
    line-height: 19.6px;
    font-size: 14px;
}

.containerFileUploader {
    display: flex;
    column-gap: 16px;
}

/* стилизуем ползунок */
.scale-photo-range::-webkit-slider-runnable-track {
    background: #3b94ea47;
}

.scale-photo-range::-webkit-slider-thumb {
    background: #4ca7ff;
    width: 14px;
    height: 14px;
}

/* для firefox */
.scale-photo-range::-moz-range-thumb {
    background: #4ca7ff;
    width: 14px;
    height: 14px;
}

.scale-photo-range::-moz-range-track {
    background: #3b94ea47;
}
</style>
<style>
.cropper-modal {
    background-color: #dedede !important;
}
</style>