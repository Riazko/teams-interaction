<template>
    <Card class="rules">
        <h4 class="text-warning mb-3">Уважаемый эксперт!</h4>
        <p class="m-0 p-0">В этом разделе вы можете видеть как участники команды оценивают друг друга по мере реализации проекта, чтобы понять вклад каждого участника в итоговый результат.</p>
    </Card>
</template>

<script>
    import Card from '../../shared/card.vue';

    export default {
        components: {
            Card,
        },
    }
</script>

<style lang="less" scoped>
    .rules {
        border: 1px solid #ff6442;

        ul {
            list-style-type: disc;
            list-style-position: inside;
        }
    }
</style>