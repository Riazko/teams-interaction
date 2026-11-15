<template>
    <Card class="document-placeholder text-center mb-2" @click="$emit('click')">
        Нажмите, чтобы загрузить<br /><b class="document-placeholder-title">{{ documentTitle }}</b>
    </Card>
</template>

<script>
import Card from '../../shared/card.vue';

export default {
    props: {
        documentTitle: String,
    },
    emits: [
        'click',
    ],
    components: {
        Card,
    },
}
</script>

<style lang="less" scoped>
    .document-placeholder {
        background: rgb(236 236 236);
        font-size: 16px;
        border: 2px dashed rgb(216 216 216);
        transition: background-color 0.3s;
        cursor: pointer;

        &:hover {
            background: rgb(243 243 243 / 70%);
        }

        &-title {
            font-weight: bold;
        }
    }
</style>