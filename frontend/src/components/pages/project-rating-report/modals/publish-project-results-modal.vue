<template>
    <Modal size="lg">
        <template #header>Публикация итогов проекта</template>
        <p>Вы отправляете итоги проекта заказчику проекта. У вас есть возможность оставить сопроводительный комментарий.</p>
        <p v-if="isStudent || isCurator" style="font-size: 14px; color: #292c3366; margin-top: 5px; font-weight: 500;">Внимание! Изменение презентации и отчета невозможно после публикации Заказчику. Вы уверены?</p>

        <textarea :value="comment" @input="setComment" class="report__area modal-area" placeholder="Напишите"></textarea>

        <template #footer="{ close }">
            <button class="btn btn-secondary" @click="close()">Отмена</button>
            <button class="btn btn-primary" @click="sendPublishResultDocuments(close)"><font-awesome-icon icon="check" />Опубликовать</button>
        </template>
    </Modal>
</template>

<script>
import { mapStores } from 'pinia';

import { useWorkspaceStore } from '../../../../stores/workspace-store';
import Modal from '../../../shared/modal.vue';

export default {
    props: {
        publishResultDocuments: Function,
    },
    data: function () {
        return {
            comment: '',
        };
    },
    computed: {
        ...mapStores(useWorkspaceStore),
        isStudent: vm => vm.workspaceStore.roles.isStudent,
        isCurator: vm => vm.workspaceStore.roles.isCurator,
    },
    methods: {
        setComment(event) {
            this.comment = event.target.value
        },
        sendPublishResultDocuments(close) {
            this.publishResultDocuments({comment: this.comment}, close)
        },
    },
    components: {
        Modal,
    },
}
</script>

<style>
    .modal-area {
        margin-top: 20px;
        height: 117px;
    }
</style>