<template>
    <div class="scrollable" :class="{ 'v-scroll': vertical, 'h-scroll': horizontal }">
        <slot></slot>
    </div>
</template>

<script>
export default {
    props: {
        horizontal: {
            type: Boolean,
            required: false,
            default: false,
        },
        vertical: {
            type: Boolean,
            required: false,
            default: false,
        },
    },
}
</script>

<style lang="less" scoped>
.scrollable {
    height: 100%;
    width: 100%;
    overflow: hidden;
    scrollbar-width: thin;
    scrollbar-color: #d9d9d9 #fff;

    &::-webkit-scrollbar {
        width: 6px;
    }

    &::-webkit-scrollbar-track {
        background-color: #fff;
    }

    &::-webkit-scrollbar-button {
        display: none;
    }

    &::-webkit-scrollbar-thumb {
        background-color: #d9d9d9;
    }

    &.h-scroll {
        overflow-x: scroll;
    }

    &.v-scroll {
        overflow-y: scroll;
    }
}
</style>