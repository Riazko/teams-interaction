<template>
    <Modal :stickyFooter=true size="lg">
        <template #header><span style="color: #45474b;">Оценка результатов команды</span></template>
        <div class="titleScore">Оценка результатов для Протокола защиты проекта:</div>
        
       <div class="score">{{ feedbackDataLocale?.score }} {{ formatWordScore }}</div>

       <div class="additionalScore">
            <p class="additionalScore-title">Дополнительная оценка навыков команды:</p>

            <p style="color: #787c85; margin-top: 8px;">Оцените в целом с точки зрения работодателя уровень подготовки команды</p>

            <p style="color: #a9aaac; margin-top: 4px;">
                1 - студенты не готовы к решению задач в заданной области, 5 - оценка 5+, высокий уровень, соответствует требованиям к молодым специалистам
                <img style="margin-left: 8px;" src="@/assets/img/question-icon.svg" alt="подсказка" v-tooltip="tooltipContent" />
            </p>

            <div style="margin-top: 12px;">
                <RatingStars 
                    v-model="feedbackDataLocale.stars"
                    :disabled="saving" 
                />
            </div>


            <div class="feedbackText-container">
                <p style="color: #45474b;">Отзыв по проекту</p>
                <textarea
                    class="textarea"
                    v-model="feedbackDataLocale.feedback"
                    placeholder="Оставьте расширенное мнение о результатах работы команды. При формировании отзыва Вы можете описать применимость результата, проявленные навыки участников и т.д. (отзыв может быть опубликован на витрине проектов"
                    >
                </textarea>
            </div>

            <div class="agreementContainer">
                <label class="custom-control custom-checkbox form-label d-flex gap-2">
                    <input type="checkbox" class="custom-control-input" v-model="feedbackDataLocale.allowToPublish" />
                    <span class="custom-control-label"></span>
                </label>
                <span style="color: #45474b;">Согласие на передачу введенной информации. Ваш отзыв может быть размещен на витринах лучших проектов.</span>
            </div>
       </div>

        <template #footer="{ close }">
            <button class="btn btn-secondary" @click="close()">Отмена</button>
            <button class="btn btn-primary" :disabled="saving" @click="() => handleSave(close)"><font-awesome-icon />Сохранить</button>
        </template>
    </Modal>
</template>

<script>

import { pluralize } from '@/services/format_text';
import Modal from '../../shared/modal.vue';
import toaster from '../../../services/toaster';
import RatingStars from '@/components/shared/rating-stars.vue';

export default {
    props: {
        saveFeedback: Function,
        feedbackData: Object
    },
    data: function () {
        return {
            formatWordScore: pluralize(this.feedbackData?.score, 'балл', 'балла', 'баллов'),
            hoverRating: 0,
            feedbackDataLocale: {...this.feedbackData},
            tooltipContent: `
                <div style="line-height: 140%;">
                    1 — студенты не готовы к решению задач в заданной области<br/>
                    2 — заметный недостаток базовых навыков<br/>
                    3 — есть база, не хватает профессиональных навыков<br/>
                    4 — прочная база, хороший уровень владения инструментами<br/>
                    5 — 5+ высокий уровень, соответствует требованиям к молодым специалистам
                </div>
                `
            };
    },
    methods: {
        handleSave: async function (close) {
            const vm = this;
            try {
                await this.saveFeedback(vm.feedbackDataLocale)
                close()
            } catch (error) {
                toaster.error(error.message)
            }
        },
        setRating(rating) {
            this.feedbackDataLocale.stars = rating;
        },
    },
    components: {
        Modal,
        RatingStars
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
            font-size: 16px;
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
            font-size: 16px;
        }
    }

    .rating-stars {
        display: flex;
        align-items: center;
        gap: 8px;
        margin-top: 12px;
    }

    .star {
        cursor: pointer;
        transition: all 0.2s ease;
        position: relative;
    }

    .star:hover {
        transform: scale(1.1);
    }

    .star-image {
        width: 39px;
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

        @media @mobile-version-phone {
            height: 136px;
        }
    }

    .agreementContainer {
        margin-top: 20px;
        display: flex;
    }
</style>