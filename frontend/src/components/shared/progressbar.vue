<template>
    <div class="progress">
        <div class="progress-bar" :class="backgroungClass" role="progressbar" :style="{ width: value + '%' }" :aria-valuenow="value" aria-valuemin="0" aria-valuemax="100"></div>
    </div>
</template>

<script>
export default {
    props: {
        value: {
            type: Number,
            required: false,
            default: 0,
        },
        type: String,
    },
    computed: {
        backgroungClass: function () {
            if (this.type == 'success') return 'bg-success';
            if (this.type == 'danger') return 'bg-danger';
            if (this.type == 'warning') return 'bg-warning';
            if (this.type == 'info') return 'bg-info';
            return null;
        },
    },
}
</script>

<style lang="less" scoped>
    .progress {
        display: flex;
        height: 16px;
        overflow: hidden;
        line-height: 0;
        background-color: #e6eef8;
        border-radius: 8px;
    }

    .progress-bar {
        display: flex;
        flex-direction: column;
        justify-content: center;
        overflow: hidden;
        color: #85ccf3;
        text-align: center;
        white-space: nowrap;
        background-color: #85ccf3;

        &.bg-success {
            background-color: #4ab88d !important;
        }

        &.bg-danger {
            background-color: #d9534f !important;
        }
    }
</style>