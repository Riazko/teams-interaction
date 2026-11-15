<template>
    <Card class="h-100" :class="cssClass">
        <div v-if="hasScore">
            <p class="fw-bold mb-3">Оценка от куратора</p>
            <p>{{ value }} баллов</p>
        </div>
        <div class="h-100 d-flex justify-content-center align-items-center" v-else>
            <p class="m-0 p-0">Нет оценки от куратора</p>
        </div>
    </Card>
</template>

<script>
import Card from '../../shared/card.vue';

export default {
    props: {
        value: [Number, null],
    },
    computed: {
        hasScore: vm => vm.value !== null,
        cssClass: vm => vm.hasScore ? 'has-score' : 'no-score',
    },
    components: {
        Card,
    },
}
</script>

<style lang="less" scoped>
    @import url("@/styles/colors.less");

    @color-active: @color-success;
    @color-inactive: @color-secondary;

    .has-score {
        border: 1px solid @color-active;
        background-color: @color-active;
        color: #fff;
        font-size: 20px;
        line-height: 22px;
    }

    .no-score {
        background-color: @color-inactive;
        border: 1px solid @color-inactive;
        color: #fff;
        font-size: 20px;
        line-height: 22px;
    }
</style>