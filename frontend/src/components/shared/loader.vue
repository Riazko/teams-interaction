<template>
    <div>
        <div class="spinner-container" v-if="isLoading">
            <Spinner />
        </div>

        <Alert type="danger" v-else-if="hasFailed">
            Не удалось получить данные
        </Alert>

        <slot v-else></slot>
    </div>
</template>

<script>
import Alert from './alert.vue';
import Spinner from './spinner.vue';

export default {
    props: {
        isLoading: {
            type: Boolean,
            required: true,
        },
        hasFailed: {
            type: Boolean,
            required: false,
            default: false,
        },
    },
    components: {
        Alert,
        Spinner,
    },
}
</script>

<style lang="less" scoped>
    .spinner-container {
        display: flex;
        justify-content: center;
        align-items: center;
    }
</style>