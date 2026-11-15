<template>
    <div class="arrow"></div>
</template>

<style scoped lang="less">
    .arrow {
        display: inline-block;
        position: relative;
        border: none;
        width: 8px;
        height: 8px;
        margin-left: 6px;

        &::before {
            content: "";
            position: absolute;
            top: 2px;
            right: -3px;
            transform: rotate(45deg);
            border-top: none;
            border-right: none;
            border-bottom: none;
            border-left: 1px solid #1e70cd;
            width: 8px;
            height: 8px;
        }

        &::after {
            content: "";
            position: absolute;
            right: 0;
            top: 0;
            border-top: 1px solid #1e70cd;
            border-right: 1px solid #1e70cd;
            border-bottom: none;
            border-left: none;
            width: 4px;
            height: 4px;
        }
    }
</style>