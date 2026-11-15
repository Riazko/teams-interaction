<template>
    <div class="help">
        <button class="help-close" title="Закрыть" @click="close()">&times;</button>
        <div class="help-images">
            <img class="help-image" src="./help.png" alt="" />
            <img class="help-arrow" src="./arrow.svg" alt="" />
        </div>
        <div class="help-text">
            <p class="help-text-title">Здравствуйте!</p>
            <p class="help-text-content">Здесь мы разместили специально для вас короткие видео с полезными советами.</p>
        </div>
    </div>
</template>

<script>
export default {
    emits: [
        'close',
    ],
    methods: {
        close: function () {
            this.$emit('close');
        },
    },
}
</script>

<style lang="less" scoped>
    .help {
        width: 429px;
        background-color: #4ca7ff;
        border: 1px solid #f7f7f7;
        border-radius: 6px;
        top: 0;
        right: 0;
        z-index: 2;
        padding: 30px;

        &-close {
            position: absolute;
            top: 8px;
            right: 10px;
            border: none;
            background: inherit;
            color: #3475b4;
            font-size: 22px;
            cursor: pointer;
        }

        &-images {
            display: flex;
            justify-content: flex-start;
            align-items: flex-start;
        }

        &-image {
            border-radius: 6px;
        }

        &-arrow {
            margin-left: 20px;
        }

        &-text {
            color: #fff;
            font-size: 14px;
            line-height: 16px;

            &-title {
                font-weight: bold;
                margin-top: 15px;
            }

            &-content {
                margin-top: 15px;
            }
        }
    }
</style>