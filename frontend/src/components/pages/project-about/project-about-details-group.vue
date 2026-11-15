<template>
    <div class="card">
        <div class="properties">
            <div class="property" v-if="value.shortTitle">
                <div class="property-title text-body-secondary">Краткое название:</div>
                <div class="property-value">{{ value.shortTitle }}</div>
            </div>
            <div class="property" v-if="value.titleForDiploma">
                <div class="property-title text-body-secondary">Название для диплома:</div>
                <div class="property-value">{{ value.titleForDiploma }}</div>
            </div>
            <div class="property" v-if="value.level">
                <div class="property-title text-body-secondary">Уровень сложности:</div>
                <div class="property-value">{{ value.level }}</div>
            </div>
            <div class="property" v-if="value.category">
                <div class="property-title text-body-secondary">Тип проводимых работ:</div>
                <div class="property-value">{{ getCategoryTitle(value.category) }}</div>
            </div>
            <div class="property" v-if="value.description">
                <div class="property-title text-body-secondary">Описание:</div>
                <div class="property-value" v-html="value.description"></div>
            </div>
            <div class="property" v-if="value.goal">
                <div class="property-title text-body-secondary">Цель:</div>
                <div class="property-value" v-html="value.goal"></div>
            </div>
            <div class="property" v-if="value.result">
                <div class="property-title text-body-secondary">Требуемый результат:</div>
                <div class="property-value" v-html="value.result"></div>
            </div>
            <div class="property" v-if="value.criteria">
                <div class="property-title text-body-secondary">Критерии оценки:</div>
                <div class="property-value" v-html="value.criteria"></div>
            </div>
            <div class="property" v-if="value.competences">
                <div class="property-title text-body-secondary">Список формируемых компетенций:</div>
                <div class="property-value" v-html="value.competences"></div>
            </div>
            <div class="property" v-if="value.experts">
                <div class="property-title text-body-secondary">Эксперты:</div>
                <div class="property-value" v-html="value.experts"></div>
            </div>
            <div class="property" v-if="value.program.programHead">
                <div class="property-title text-body-secondary">Руководитель образовательной программы:</div>
                <div class="property-value">{{ value.program.programHead.fullname }}<template v-if="value.program.programHead.email"><br />{{ value.program.programHead.email }}</template></div>
            </div>
        </div>
    </div>
</template>

<script>
import projectCategory from '../../../constants/project-category';

export default {
    props: {
        value: Object,
    },
    methods: {
        getCategoryTitle: function (value) {
            return projectCategory.getTitle(value);
        },
    },
}
</script>

<style lang="less" scoped>
    @import url("@/styles/rules.less");

    .property {
        border-bottom: 1px solid #e9eaea;
        display: grid;
        grid-template-columns: 240px auto;
        padding: 12px 24px;

        @media @mobile-version {
            grid-template-columns: 120px auto;
            padding: 6px 12px;
        }

        &-title {
            grid-column: 1;
            padding: 0 24px 0 0;
        }

        &-value {
            color: #45474b;
            grid-column: 2;
            padding: 0 24px 0 0;
        }
    }
</style>