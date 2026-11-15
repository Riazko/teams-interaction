<template>
    <h2 class="projects-sticky-actions">
        <slot></slot>
    </h2>
</template>

<style lang="less" scoped>
.projects-sticky-actions {
    position: sticky;
    top: 0;
    z-index: 6;
    margin-bottom: 16px;
    border-bottom: 1px solid #e8e8e8;
    background-color: #fff;
    box-shadow: 0 4px 12px rgb(24 28 33 / 6%);
}
</style>
