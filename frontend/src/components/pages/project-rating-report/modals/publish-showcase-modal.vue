<template>
    <Modal size="lg" :containerStyle="{ padding: '16px 24px' }" :headerStyle="{ padding: '8px 0' }" :bodyStyle="{ padding: '10px 0' }">
        <template #header>Опубликовать</template>

        <div>
            <p style="font-size: 16px; font-weight: 500; color: #1e70cd;">Размещение проекта требует согласования Заказчика.</p>
        </div>

        <p style="margin-top: 16px;">
            Заказчик получит уведомление и должен принять решение в течение 5 рабочих дней.
            Вы получите уведомление о его решении, при его согласии проект будет автоматически опубликован на витрине.
            Свяжитесь с Заказчиком для ускорения процесса согласования, его побуждения для написания отзыва по проекту.
        </p>

        <div class="report__card-item" style="gap: 0; margin-top: 26px; margin-bottom: 26px;">
            <div class="form-check">
                <input v-model="forStudentsShowcase" class="form-check-input" type="checkbox" id="forStudentsShowcase" />
                <label class="form-check-label showcase-type-label" for="forStudentsShowcase">Витрина проектов для студентов</label>
            </div>
            <div class="form-check">
                <input v-model="educationalProgramShowcase" class="form-check-input" type="checkbox" id="educationalProgramShowcase" />
                <label class="form-check-label showcase-type-label" for="educationalProgramShowcase">Лучшие проекты ОП</label>
            </div>

            <div v-if="isUserTheAdmin" class="form-check">
                <input v-model="digitalChairShowcase" class="form-check-input" type="checkbox" id="digitalChairShowcase" />
                <label class="form-check-label showcase-type-label" for="digitalChairShowcase">Лучшие проекты ЦК</label>
            </div>
            <div v-if="isUserTheAdmin" class="form-check">
                <input v-model="univercityShowcase" class="form-check-input" type="checkbox" id="univercityShowcase" />
                <label class="form-check-label showcase-type-label" for="univercityShowcase">Лучшие проекты УрФУ</label>
            </div>
            <div v-if="isUserTheAdmin" class="form-check">
                <input v-model="examplesShowcase" class="form-check-input" type="checkbox" id="examplesShowcase" />
                <label class="form-check-label showcase-type-label" for="examplesShowcase">Примеры лучших проектов</label>
            </div>
        </div>

        <template v-if="!isUserTheAdmin && (digitalChairShowcase || univercityShowcase || examplesShowcase)">
            <div>
                <p style="font-size: 16px; font-weight: 500;">Проект уже опубликован на витринах: </p>
            </div>

            <div class="report__card-item" style="gap: 0; margin-top: 26px; margin-bottom: 26px;">
                <div v-if="digitalChairShowcase" class="form-check">
                    <input :checked="true" disabled class="form-check-input" type="checkbox" />
                    <label class="form-check-label showcase-type-label">Лучшие проекты ЦК</label>
                </div>
                <div v-if="univercityShowcase" class="form-check">
                    <input :checked="true" disabled class="form-check-input" type="checkbox" />
                    <label class="form-check-label showcase-type-label">Лучшие проекты УрФУ</label>
                </div>
                <div v-if="examplesShowcase" class="form-check">
                    <input :checked="true" disabled class="form-check-input" type="checkbox" />
                    <label class="form-check-label showcase-type-label">Примеры лучших проектов</label>
                </div>
            </div>
        </template>

        <template #footer="{ close }">
            <button class="btn btn-secondary" @click="close()">Отмена</button>
            <button @click="send(close)" class="btn btn-primary">Опубликовать</button>
        </template>
    </Modal>
</template>

<script>
import { mapStores } from 'pinia';

import { useWorkspaceStore } from '@/stores/workspace-store';
import { useUserStore } from '@/stores/user-store';
import { useResultStore } from '../project-result-store';
import datasource from '@/services/datasource';
import toaster from '@/services/toaster';
import { errorHandler } from '@/services/error_handler';

import Modal from '@/components/shared/modal.vue';

export default {
    props: {
        sendApproval: Function,
    },
    data: function () {
        return {
            forStudentsShowcase: false,
            educationalProgramShowcase: false,
            digitalChairShowcase: false,
            univercityShowcase: false,
            examplesShowcase: false,
        };
    },
    computed: {
        ...mapStores(useUserStore, useWorkspaceStore, useResultStore),

        workspaceId: vm => vm.resultStore.workspaceId,

        isUserTheAdmin: vm => vm.userStore.isAdmin,
        isStudent: vm => vm.userStore.user.roles.isStudent,
        isROP:     vm => vm.userStore.user.roles.isProgramHead,
    },
    methods: {
        send: async function (close) {
            const vm = this;

            if (!vm.isUserTheAdmin && !vm.isROP) {
                toaster.error('У вас не достаточно прав на публикацию сайта на витринах лучших проектов');
                return;
            }

            let flags = {};

            if (vm.isUserTheAdmin) {
                flags = {
                    forStudentsShowcase: vm.forStudentsShowcase,
                    educationalProgramShowcase: vm.educationalProgramShowcase,
                    digitalChairShowcase: vm.digitalChairShowcase,
                    univercityShowcase: vm.univercityShowcase,
                    examplesShowcase: vm.examplesShowcase,
                };
            } else if (vm.isROP) {
                flags = {
                    forStudentsShowcase: vm.forStudentsShowcase,
                    educationalProgramShowcase: vm.educationalProgramShowcase,
                };
            }

            try {
                await vm.resultStore.save('publish', !vm.isStudent);
                await datasource.sendApproval(vm.workspaceId, flags);
                toaster.success("Данные успешно опубликованы");
                await vm.resultStore.load(vm.workspaceId);

                if (close) {
                    close();
                }
            }
            catch (e) {
                console.error(e);
                toaster.error(errorHandler(e, 'Не удалось опубликовать данные'));
            }
        },
    },
    mounted() {
        this.forStudentsShowcase = this.resultStore?.resultsData?.showcases?.forStudentsShowcase;
        this.educationalProgramShowcase = this.resultStore?.resultsData?.showcases?.educationalProgramShowcase;
        this.digitalChairShowcase = this.resultStore?.resultsData?.showcases?.digitalChairShowcase;
        this.univercityShowcase = this.resultStore?.resultsData?.showcases?.univercityShowcase;
        this.examplesShowcase = this.resultStore?.resultsData?.showcases?.examplesShowcase;
    },
    components: {
        Modal,
    },
}
</script>

<style scoped>
.showcase-type-label {
    font-size: 14px;
}
</style>

<style>
.modal-area {
    margin-top: 20px;
    height: 117px;
}
</style>