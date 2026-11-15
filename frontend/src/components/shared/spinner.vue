<template>
    <div class="spinner-border"></div>
</template>

<style lang="less" scoped>
    // Взято здесь
    // https://github.com/twbs/bootstrap/blob/main/scss/_spinners.scss

    .spinner-border {
        border: 0.25em solid currentcolor;
        border-right-color: transparent;
        display: inline-block;
        width: 2rem;
        height: 2rem;
        vertical-align: -0.125em;
        border-radius: 50%;
        animation: 0.75s linear infinite spinner-border;
    }

    @keyframes spinner-border {
        to {
            transform: rotate(360deg);
        }
    }
</style>