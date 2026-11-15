<template>
    <Card class="rules">
        <h4 class="text-warning mb-3">Уважаемые студенты и кураторы, напоминаем!</h4>
        <ul class="m-0 p-0">
            <li>Взаимная оценка студента, не проставившего оценки за итерацию хотя бы одному члену команды, обнуляется по завершению периода оценивания.</li>
            <li>За итерацию у такого студента останется только оценка куратора.</li>
            <li>Оценивание итерации завершается в дату окончания следующей итерации. У последней итерации - <span class="text-warning">срок окончания +3 дня</span> к дате окончания.</li>
            <li>Итоговая оценка, передаваемая в БРС, округляется до целого.</li>
        </ul>
    </Card>
</template>

<script>
import Card from './card.vue';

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