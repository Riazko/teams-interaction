<template>
    <span class="project-feedback-stars">
        <span class="project-feedback-stars__icons" :class="{ 'project-feedback-stars__icons--compact': compact }">
            <img
                v-for="star in displayedStars"
                :key="star"
                class="project-feedback-stars__icon"
                :src="star <= normalizedValue ? filledStarIcon : starIcon"
                alt=""
            />
        </span>

        <span v-if="compact" class="project-feedback-stars__value">{{ normalizedValue }}</span>
        <span v-if="showLabel && ratingLabel" class="project-feedback-stars__label">({{ ratingLabel }})</span>
    </span>
</template>

<script>
import filledStarIcon from '@/assets/img/filledStar-icon.svg';
import starIcon from '@/assets/img/star-icon.svg';

const RATING_LABELS = {
    1: 'Не принимал участие',
    2: 'Участие посредственное',
    3: 'Эпизодически принимал участие',
    4: 'Активно выполнял задачи',
    5: 'Выдающийся вклад в результат',
};

export default {
    name: 'ProjectFeedbackStars',
    props: {
        value: {
            type: [Number, String],
            default: 0,
        },
        compact: {
            type: Boolean,
            default: false,
        },
        showLabel: {
            type: Boolean,
            default: true,
        },
    },
    data: function () {
        return {
            filledStarIcon,
            starIcon,
        };
    },
    computed: {
        normalizedValue: vm => Math.max(0, Math.min(5, Number(vm.value) || 0)),
        displayedStars: vm => vm.compact ? [1] : [1, 2, 3, 4, 5],
        ratingLabel: vm => RATING_LABELS[vm.normalizedValue] || '',
    },
};
</script>

<style lang="less" scoped>
.project-feedback-stars {
    display: inline-flex;
    align-items: center;
    gap: 8px;
    color: #45474b;
    font-size: 14px;
    line-height: 140%;

    &__icons {
        display: inline-flex;
        align-items: center;
        gap: 12px;

        &--compact {
            gap: 0;
        }
    }

    &__icon {
        width: 20px;
        height: 20px;
        flex: 0 0 auto;
    }

    &__value {
        margin-left: -4px;
    }

    &__label {
        color: #45474b;
    }
}
</style>