<template>
    <div class="field-errors"><p class="field-error" v-for="(error, i) in errors" :key="i">{{ error }}</p></div>
</template>

<script>
export default {
    props: {
        errors: Array,
    },
}
</script>

<style lang="less" scoped>
    .field-errors {
        margin-top: 2px;

        .field-error {
            color: #d9534f;
            font-size: 12px;
            line-height: 14px;
        }
    }
</style>