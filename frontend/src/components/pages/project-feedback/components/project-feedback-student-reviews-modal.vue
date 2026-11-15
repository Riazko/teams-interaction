<template>
    <Modal
        size="lg"
        :containerStyle="{ width: '900px', maxWidth: 'calc(100vw - 48px)' }"
    >
        <template #header>
            <span class="project-feedback-student-reviews-modal__title">
                Отзывы о студенте: {{ studentName }}
            </span>
        </template>

        <ProjectFeedbackStudentReviews :reviews="reviews" />

        <template #footer="{ close }">
            <button class="btn btn-secondary" @click="close()">Отмена</button>
        </template>
    </Modal>
</template>

<script>
import Modal from '@/components/shared/modal.vue';

import ProjectFeedbackStudentReviews from './project-feedback-student-reviews.vue';

export default {
    name: 'ProjectFeedbackStudentReviewsModal',
    props: {
        studentName: {
            type: String,
            default: '',
        },
        reviews: {
            type: Array,
            default: () => [],
        },
    },
    components: {
        Modal,
        ProjectFeedbackStudentReviews,
    },
};
</script>

<style lang="less" scoped>
.project-feedback-student-reviews-modal__title {
    color: #45474b;
}
</style>