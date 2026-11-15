<template>
    <span v-if="hasValue" class="project-feedback-skill-rating">
        <img
            class="project-feedback-skill-rating__star"
            :src="filledStarIcon"
            alt=""
        />
        <span>{{ value }}</span>
        <img
            class="project-feedback-skill-rating__help"
            :src="questionIcon"
            alt="Подсказка"
            v-tooltip:right="tooltipText"
        />
    </span>
    <span v-else>{{ emptyValue }}</span>
</template>

<script>
import filledStarIcon from '@/assets/img/filledStar-icon.svg';
import starIcon from '@/assets/img/star-icon.svg';
import questionIcon from '@/assets/img/question-icon.svg';

const TOOLTIPS = {
    1: '1 низкий уровень, требуется существенное развитие навыков команды',
    2: '2 базовый уровень, частично соответствует ожиданиям к командной работе',
    3: '3 средний уровень, в целом соответствует ожиданиям к командной работе',
    4: '4 хороший уровень, соответствует большинству требований к молодым специалистам',
    5: '5+ высокий уровень, соответствует требованиям к молодым специалистам',
};

export default {
    name: 'ProjectFeedbackSkillRating',
    props: {
        value: {
            type: [Number, String],
            default: null,
        },
        emptyValue: {
            type: String,
            default: '—',
        },
    },
    data: function () {
        return {
            filledStarIcon,
            starIcon,
            questionIcon,
        };
    },
    computed: {
        hasValue: vm => vm.value !== null && vm.value !== undefined && vm.value !== '',
        tooltipText: vm => TOOLTIPS[Number(vm.value)] || 'Оценка навыков команды',
    },
};
</script>

<style lang="less" scoped>
.project-feedback-skill-rating {
    display: inline-flex;
    align-items: center;
    gap: 6px;
    color: #45474b;
    font-size: 14px;
    line-height: 140%;

    &__star {
        width: 18px;
        height: 18px;
    }

    &__help {
        width: 16px;
        height: 16px;
        cursor: help;
    }
}
</style>