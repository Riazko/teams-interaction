<template>
    <ProjectFeedbackAccordion
        :title="accordionTitle"
        :rootClass="'project-feedback-accordion--blue'"
        :headerClass="'project-feedback-accordion__header--blue'"
    >
        <Loader :isLoading="loading" :hasFailed="loadingFailed">
            <ProjectFeedbackStudentReviews
                v-if="isStudentView"
                :reviews="currentStudentFeedbacks"
            />

            <div v-else class="project-feedback-individual-results">
                <div
                    v-for="student in students"
                    :key="student.studentId"
                    class="project-feedback-individual-results__row"
                >
                    <div class="project-feedback-individual-results__student">
                        <div class="project-feedback-individual-results__name">
                            {{ student.personName || emptyValue }}
                        </div>
                        <div class="project-feedback-individual-results__group">
                            {{ student.groupName || emptyValue }}
                        </div>
                    </div>

                    <ProjectFeedbackStars
                        class="project-feedback-individual-results__rating"
                        :value="getAverageScore(student)"
                    />

                    <button
                        class="btn btn-primary project-feedback-individual-results__button"
                        :disabled="!hasFeedbacks(student)"
                        @click="openReviewsModal(student)"
                    >
                        <img
                            class="project-feedback-individual-results__button-icon"
                            :src="documentsIcon"
                            alt=""
                        />
                        Посмотреть отзывы
                    </button>
                </div>

                <div v-if="!students.length" class="project-feedback-individual-results__empty">
                    Нет данных
                </div>
            </div>
        </Loader>
    </ProjectFeedbackAccordion>
</template>

<script>
import { mapStores } from 'pinia';

import { useUserStore } from '@/stores/user-store';
import { useWorkspaceStore } from '@/stores/workspace-store';

import Loader from '@/components/shared/loader.vue';

import documentsIcon from '@/assets/img/documents-icon.svg';

import ProjectFeedbackAccordion from './project-feedback-accordion.vue';
import ProjectFeedbackStars from './project-feedback-stars.vue';
import ProjectFeedbackStudentReviews from './project-feedback-student-reviews.vue';
import ProjectFeedbackStudentReviewsModal from './project-feedback-student-reviews-modal.vue';

export default {
    name: 'ProjectFeedbackIndividualResults',
    props: {
       feedbacksAll: {
            type: Object,
            default: null,
        },
        loading: {
            type: Boolean,
            default: false,
        },
        loadingFailed: {
            type: Boolean,
            default: false,
        },
    },
    data: function () {
        return {
            emptyValue: '—',
            documentsIcon,
        };
    },
    computed: {
        ...mapStores(useUserStore, useWorkspaceStore),

        roles: vm => vm.workspaceStore.roles || {},
        isStudentView: vm => vm.roles.isStudent,
        accordionTitle: vm => vm.isStudentView ? 'Индивидуальные оценки' : 'Индивидуальные оценки участников команды',
        students: vm => vm.feedbacksAll?.thematicGroups?.main?.students || [],
        currentStudent: vm => {
            const user = vm.userStore.user || {};
            const currentFullName = user.person.fullname

            return vm.students.find(student => student.personName === currentFullName) || null;
        },
        currentStudentFeedbacks: vm => vm.currentStudent?.feedbacks || [],
    },
    methods: {
        hasFeedbacks: function (student) {
            return student.feedbacks.filter((feedback) => feedback?.feedback).length > 0;
        },
        openReviewsModal: function (student) {
            if (!this.hasFeedbacks(student)) {
                return;
            }

            this.$modals.open(ProjectFeedbackStudentReviewsModal, {
                studentName: student.personName || '',
                reviews: student.feedbacks,
            });
        },
        getAverageScore: function (student) {
            return student.averageScore;
        },
    },
    components: {
        Loader,
        ProjectFeedbackAccordion,
        ProjectFeedbackStars,
        ProjectFeedbackStudentReviews,
    },
};
</script>

<style lang="less" scoped>
.project-feedback-individual-results {
    &__row {
        display: grid;
        grid-template-columns: 200px 1fr 186px;
        gap: 16px;
        align-items: center;
        min-height: 72px;
        border-bottom: 1px solid #e7e8e8;

        &:last-child {
            border-bottom: 0;
        }
    }

    &__name {
        font-size: 14px;
        font-weight: 500;
        line-height: 140%;
    }

    &__student {
        min-width: 0;
    }

    &__group {
        margin-top: 4px;
        color: #45474b;
        font-size: 14px;
        font-weight: 400;
        line-height: 140%;
    }

    &__rating {
        min-width: 0;
    }

    &__button {
        display: inline-flex;
        align-items: center;
        justify-content: center;
        gap: 8px;
        min-height: 38px;
        white-space: nowrap;

        &:disabled {
            opacity: 0.35;
        }
    }

    &__button-icon {
        width: 16px;
        height: 16px;
    }

    &__empty {
        color: #787c85;
    }
}
</style>