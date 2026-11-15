<template>
    <div class="project-feedback-student-reviews">
        <div
            v-for="(review, index) in reviews"
            :key="review.id || index"
            class="project-feedback-student-reviews__row"
        >
            <div class="project-feedback-student-reviews__author">
                <div class="project-feedback-student-reviews__author-name">{{ authorName(review) }}</div>
                <div>{{ authorRole(review) }}</div>
                <TwoLineTextTooltip
                    v-if="authorOrganization(review)"
                    :text="authorOrganization(review)"
                />
                <div v-else>{{ emptyValue }}</div>
            </div>

            <div class="project-feedback-student-reviews__content">
                <div class="project-feedback-student-reviews__top">
                    <ProjectFeedbackStars :value="review.stars" :compact="true" />
                    <span
                        v-if="employmentPotentialText(review)"
                        class="project-feedback-student-reviews__badge"
                        :class="employmentPotentialClass(review)"
                    >
                        {{ employmentPotentialText(review) }}
                    </span>
                </div>

                <div v-if="review.feedback" class="project-feedback-student-reviews__feedback">
                    <div class="project-feedback-student-reviews__caption">
                        Персональный отзыв для портфолио студента
                    </div>
                    <ProjectFeedbackExpandableText
                        :text="review.feedback"
                    />
                </div>
            </div>
        </div>

        <div v-if="!reviews.length" class="project-feedback-student-reviews__empty">
            Нет отзывов
        </div>
    </div>
</template>

<script>
import ProjectFeedbackStars from './project-feedback-stars.vue';
import TwoLineTextTooltip from '../../../shared/two-line-text-tooltip.vue';
import { getInitials } from '@/services/format_text';
import ProjectFeedbackExpandableText from './project-feedback-expandable-text.vue';

const EMPLOYMENT_POTENTIAL = {
    1: 'Уже работает у нас',
    2: 'Готовы рассмотреть для дальнейшего трудоустройства',
    3: 'Предложено дальнейшее взаимодействие',
    4: 'Не рекомендую к трудоустройству',
};

export default {
    name: 'ProjectFeedbackStudentReviews',
    props: {
        reviews: {
            type: Array,
            default: () => [],
        },
    },
    data: function () {
        return {
            emptyValue: '—',
        };
    },
    methods: {
        authorName: function (review) {
            return review.author?.personName ? getInitials(review.author.personName) : this.emptyValue;
        },
        authorRole: function (review) {
            return review.author?.role || this.emptyValue;
        },
        authorOrganization: function (review) {
            return review.author?.organization || '';
        },
        employmentPotentialText: function (review) {
            return review.employmentPotential || '';
        },
        employmentPotentialClass: function (review) {

            return {
                'project-feedback-student-reviews__badge--success': review.employmentPotential === EMPLOYMENT_POTENTIAL[1] || review.employmentPotential === EMPLOYMENT_POTENTIAL[2],
                'project-feedback-student-reviews__badge--neutral': review.employmentPotential === EMPLOYMENT_POTENTIAL[3],
                'project-feedback-student-reviews__badge--danger': review.employmentPotential === EMPLOYMENT_POTENTIAL[4],
            };
        },
    },
    components: {
        ProjectFeedbackStars,
        TwoLineTextTooltip,
        ProjectFeedbackExpandableText,
    },
};
</script>

<style lang="less" scoped>
.project-feedback-student-reviews {
    display: flex;
    flex-direction: column;
    gap: 8px;

    &__row {
        display: grid;
        grid-template-columns: 216px 1fr;
        gap: 8px;
    }

    &__author {
        overflow: hidden;
        padding: 12px;
        background: #f1f2f2;
        color: #45474b;
        font-size: 14px;
        line-height: 140%;
    }

    &__author-name {
        font-weight: 500;
    }

    &__content {
        padding: 8px 0 16px;
        color: #45474b;
        font-size: 14px;
        line-height: 140%;
    }

    &__top {
        display: flex;
        align-items: flex-start;
        justify-content: space-between;
        gap: 16px;
    }

    &__caption {
        margin: 10px 0 2px;
        color: #787c85;
    }

    &__badge {
        max-width: 420px;
        padding: 4px 8px;
        border-radius: 6px;
        font-size: 12px;
        font-weight: 600;
        line-height: 120%;
        text-align: right;

        &--success {
            background: #c7f0dd;
            color: #00a366;
        }

        &--neutral {
            background: #e7e8e8;
            color: #45474b;
        }

        &--danger {
            background: #ffe0e0;
            color: #d9534f;
        }
    }

    &__empty {
        color: #787c85;
    }
}
</style>