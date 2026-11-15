<template>
    <Modal>
        <template #header>Профиль пользователя</template>

        <Loader :isLoading="loading" :hasFailed="loadingFailed">
            <div class="mb-2">
                <label class="form-label">Фамилия, имя, отчество</label>
                <input type="text" :value="user.person.fullname" readonly />
            </div>

            <div class="mb-2">
                <label class="form-label">Email</label>
                <input type="text" v-model="user.contacts.email" />
            </div>

            <div class="mb-2">
                <label class="form-label">Телефон</label>
                <input type="text" v-model="user.contacts.phone" />
            </div>

            <div class="mb-2">
                <label class="form-label">Фото</label>
                <img class="avatar mb-1" :src="currentUserPhotoUrl" alt="photo" v-if="currentUserPhotoUrl" />
            </div>

            <div class="d-flex flex-row justify-content-start align-items-stretch gap-2">
                <FileSerializer accept="image/*" @change="showImage" @read="attachPhoto">
                    <template #trigger="{ pick }">
                        <button class="btn btn-primary" @click="pick()"><font-awesome-icon icon="plus" />Загрузить</button>
                    </template>
                </FileSerializer>
                <button class="btn btn-secondary" @click="setPreviousPhoto()" v-if="isPhotoChanged || isPhotoDeleted">Отмена</button>
                <button class="btn btn-danger" @click="removePhoto()" v-if="initialUserPhotoUrl && !(isPhotoChanged || isPhotoDeleted)">Удалить</button>
            </div>
        </Loader>

        <template #footer="{ close }">
            <button class="btn btn-secondary" @click="close()">Отмена</button>
            <button class="btn btn-primary" :disabled="saving" @click="save(close)"><font-awesome-icon icon="save" />Сохранить</button>
        </template>
    </Modal>
</template>

<script>
import datasource from '../../services/datasource';
import toaster from '../../services/toaster';
import eventBus, { USER_PROFILE_CHANGED } from '../../services/event-bus';

import FileSerializer from '../shared/file-serializer.vue';
import Loader from '../shared/loader.vue';
import Modal from '../shared/modal.vue';

const randomizeUrl = function (url) {
    return (url !== null) ? `${url}?${Math.random()}` : null;
}

export default {
    data: function () {
        return {
            loading: true,
            loadingFailed: false,
            saving: false,
            user: {
                person: {
                    fullname: null,
                },
                contacts: {
                    email: null,
                    phone: null,
                },
            },
            currentUserPhotoUrl: null, // текущее отображаемое фото
            initialUserPhotoUrl: null, // исходное фото
            isPhotoChanged: false,
            isPhotoDeleted: false,
        };
    },
    methods: {
        showImage: function (image) {
            this.currentUserPhotoUrl = image;
        },
        attachPhoto: function (photo) {
            this.user.person.photo = photo;

            this.isPhotoChanged = true;
            this.isPhotoDeleted = false;
        },
        setPreviousPhoto: function () {
            delete this.user.person.photo;

            this.currentUserPhotoUrl = randomizeUrl(this.initialUserPhotoUrl);

            this.isPhotoChanged = false;
            this.isPhotoDeleted = false;
        },
        removePhoto: function () {
            delete this.user.person.photo;

            this.currentUserPhotoUrl = null;

            this.isPhotoChanged = false;
            this.isPhotoDeleted = true;
        },
        load: async function () {
            const vm = this;
            vm.loading = true;

            try {
                vm.user = await datasource.getUserProfile();

                vm.initialUserPhotoUrl = vm.user.person.photo;
                vm.currentUserPhotoUrl = randomizeUrl(vm.user.person.photo);

                delete vm.user.person.photo;

                vm.loadingFailed = false;
            }
            catch (e) {
                vm.loadingFailed = true;

                console.error(e);
            }
            finally {
                vm.loading = false;
            }
        },
        save: async function (close) {
            const vm = this;
            let success = false;
            let eventData = null;
            vm.saving = true;
            try {
                const dto = {
                    email: vm.user.contacts.email,
                    phone: vm.user.contacts.phone,
                };

                if (vm.isPhotoDeleted) {
                    dto.deletePhoto = true;
                } else if (vm.isPhotoChanged) {
                    dto.photo = vm.user.person.photo;
                }

                const responseData = await datasource.updateUserProfile(dto);

                eventData = {
                    id: responseData.id,
                    avatarUrl: responseData.person.photo,
                    emailAddress: responseData.contacts.email,
                    phoneNumber: responseData.contacts.phone,
                };
                success = true;
            }
            catch (e) {
                if (e.response.data && e.response.data.errors) {
                    const messages = [];
                    if (e.response.data.errors.email) {
                        e.response.data.errors.email.forEach(message => messages.push(message));
                    }
                    if (e.response.data.errors.phone) {
                        e.response.data.errors.phone.forEach(message => messages.push(message));
                    }
                    toaster.error(messages.join('\n'));
                } else {
                    toaster.error('Не удалось сохранить');
                }
            }
            finally {
                vm.saving = false;
            }

            if (success) {
                toaster.success('Сохранение выполнено');
                eventBus.emit(USER_PROFILE_CHANGED, eventData);

                if (close) {
                    close();
                }
            }
        },
    },
    created: function () {
        this.load();
    },
    components: {
        FileSerializer,
        Loader,
        Modal,
    },
}
</script>

<style scoped>
    .avatar {
        display: block;
        width: 215px;
    }
</style>