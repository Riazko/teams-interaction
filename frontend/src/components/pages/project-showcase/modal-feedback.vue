<template>
    <Modal size="lg" :containerStyle="{ padding: '16px 24px' }" :headerStyle="{ padding: '8px 0' }" :bodyStyle="{ padding: '10px 0' }">
        <template #header>
            <h2 style="font-size: 14px; font-weight: 400; color: #a9aaac;">{{ who }}</h2>
            <p style="font-size: 14px; font-weight: 600; color: #45474b;">{{ personName }}</p>
        </template>

        <p>{{ feedback }}</p>

        <template #footer="{ close }">
            <button class="btn btn-secondary" @click="close()">ОК</button>
        </template>
    </Modal>
</template>

<script>
import Modal from '../../shared/modal.vue';

export default {
    props: {
        who: String,
        personName: String,
        feedback: String,
    },
    components: {
        Modal,
    },
}
</script>