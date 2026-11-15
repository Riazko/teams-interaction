<template>
    <Modal :stickyFooter=true size="lg">
        <template #header><span style="color: #45474b;">Оценка результатов команды</span></template>
        <div class="titleScore">Оценка результатов для Протокола защиты проекта:</div>
        
       <div class="score">{{ feedbackData?.score }} {{ formatWordScore }}</div>

       <div class="additionalScore">
            <p class="additionalScore-title">Дополнительная оценка навыков команды:</p>

            <p style="color: #787c85; margin-top: 8px;">Оцените в целом с точки зрения работодателя уровень подготовки команды</p>

            <div class="rating-stars">
                <div 
                    v-for="index in 5" 
                    :key="index"
                    class="star"
                    :class="{ 
                        'active': index <= feedbackData?.stars || 0,
                    }"
                    >
                    <img 
                        v-if="(index <= feedbackData?.stars || 0)"
                        src='@/assets/img/filledStar-icon.svg'
                        alt="star"
                        class="star-image"
                    />
                    <img 
                        v-else
                        src='@/assets/img/star-icon.svg'
                        alt="star"
                        class="star-image"
                    />
                </div>
            </div>

            <p style="margin-top: 4px;">{{ translateScore[feedbackData?.stars] }}</p>

            <div class="feedbackText-container">
                <p style="color: #787c85;">Отзыв по проекту</p>
                <p style="margin-top: 4px; color: #45474b;">{{ feedbackData?.feedback }}</p>
            </div>
       </div>

        <template #footer="{ close }">
            <button class="btn btn-secondary" @click="close()">Отмена</button>
            <button class="btn btn-primary" v-if="canEdit" :disabled="saving" @click="() => handleClickEdit(close)"><font-awesome-icon />Редактировать</button>
        </template>
    </Modal>
</template>

<script>

import { pluralize } from '@/services/format_text';
import Modal from '../../shared/modal.vue';

export default {
    props: {
        openCreateFeedbackModal: Function,
        feedbackData: Object,
        canEdit: Boolean
    },
    data: function () {
        return {
            formatWordScore: pluralize(this.feedbackData?.score, 'балл', 'балла', 'баллов'),
            hoverRating: 0,
            translateScore: {
                1: 'Студенты не готовы к решению задач в заданной области',
                2: 'Заметный недостаток базовых навыков',
                3: 'Есть база, не хватает профессиональных навыков ',
                4: '5 прочная база, хороший уровень владения инструментами',
                5: '5+ высокий уровень, соответствует требованиям к молодым специалистам',
            }
        };
    },
    methods: {
        handleClickEdit: function(close) {
            close()
            this.openCreateFeedbackModal()
        }
    },
    components: {
        Modal,
    },
}
</script>

<style lang="less" scoped>
    @import url("@/styles/rules.less");

    .modal {
        color: #45474b;
    }

    .titleScore {
        color: #45474b;
        font-size: 16px;

        @media @mobile-version-phone {
            font-size: 14px;
        }
    }

    .score {
        color: #3b94ea;
        font-size: 23px;
        font-weight: 700;
        margin-top: 4px;
    }

    .additionalScore {
        margin-top: 16px;
    }

    .additionalScore-title {
        color: #45474b;
        font-size: 16px;

        @media @mobile-version-phone {
            font-size: 14px;
        }
    }

    .rating-stars {
        display: flex;
        align-items: center;
        gap: 8px;
        margin-top: 8px;
    }

    .star {
        transition: all 0.2s ease;
        position: relative;
    }

    .star-image {
        width: 24px;
    }

    .feedbackText-container {
        margin-top: 8px;
    }

    .textarea {
        margin-top: 8px;
        height: 96px;
        padding: 8px 12px;
        resize: none;
        border-radius: 4px;
        border: 1px solid #e7e8e8;
    }

    .agreementContainer {
        margin-top: 20px;
        display: flex;
    }
</style>