<template>
    <div class="user-avatar-letters" :class="cssClass">{{ value }}</div>
</template>

<script>
const random = (min, max) => Math.floor(Math.random() * (max - min + 1)) + min;

export default {
    props: {
        value: String,
        inactive: {
            type: Boolean,
            default: false,
            required: false,
        },
    },
    data: function () {
        return {
            colorNum: 0,
        };
    },
    computed: {
        colorNumStr: vm => (vm.colorNum < 10) ? `0${vm.colorNum}` : vm.colorNum.toString(),
        cssClass: vm => vm.inactive ? 'inactive' : `color${vm.colorNumStr}`,
    },
    created: function () {
        this.colorNum = random(1, 11);
    },
}
</script>

<style lang="less" scoped>
    .user-avatar-letters {
        display: flex;
        justify-content: center;
        align-items: center;
        color: #fff;
        font-size: 13px;
        width: 30px;
        height: 30px;
        border-radius: 50%;
        overflow: hidden;

        &.color01 {
            background-color: #057dcd;
        }

        &.color02 {
            background-color: #4ca7ff;
        }

        &.color03 {
            background-color: #2173a5;
        }

        &.color04 {
            background-color: #2356bb;
        }

        &.color05 {
            background-color: #36a297;
        }

        &.color06 {
            background-color: #398287;
        }

        &.color07 {
            background-color: #467be3;
        }

        &.color08 {
            background-color: #f38e36;
        }

        &.color09 {
            background-color: #dc682b;
        }

        &.color10 {
            background-color: #d95980;
        }

        &.color11 {
            background-color: #d9534f;
        }

        &.inactive {
            background-color: #adaeb0 !important;
        }
    }
</style>