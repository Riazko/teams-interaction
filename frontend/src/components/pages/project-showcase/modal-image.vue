<template>
    <Modal size="xl">
        <template #header>{{ imgData.title }}</template>
        <img :src="imgData.img" alt="" class="modal-image" />
    </Modal>
</template>

<script>

import Modal from '../../shared/modal.vue';

export default {
    props: {
        imgData: Object,
    },
    components: {
        Modal,
    },
}
</script>

<style scoped>
.modal-image {
    width: 100%;
    height: 100%;
}
</style>