<template>
    <Modal :stickyFooter=true size="lg">
        <template #header><span style="color: #45474b;">Отзыв о студенте</span></template>
        <Loader :isLoading="loading">
            
            <div class="d-flex justify-content-between align-items-center">
                <div>
                    <p style="color: #45474b; font-weight: 500;">{{getInitialsMethod(student?.name) }}</p>
                    <p style="color: #787c85; margin-top: 2px;">Группа: {{ student?.groupName }}</p>
                </div>
                <div style="display: flex; flex-direction: column; align-items: end;">
                    <RatingStars 
                        v-model="student.stars"
                        :disabled="true"
                        :size="'small'"
                    />
                    <p style="color: #787c85;">{{ translateScore[student.stars] }}</p>
                </div>
            </div>

            <div style="margin-top: 20px;">
                <p style="color: #45474b; font-weight: 500;">Потенциал трудоустройства в вашу организацию</p>
                <ul style="margin-top: 8px; display: flex; flex-direction: column; gap: 12px;">
                    <li class="radio-container">
                        <label class="custom-radio-button">
                            <input type="radio" v-model="feedback.employmentPotential" :value="1" />
                            <span class="label-text"></span>
                        </label>
                            <span>Уже работает у нас</span>
                    </li>
                    <li class="radio-container">
                        <label class="custom-radio-button">
                            <input type="radio" v-model="feedback.employmentPotential" :value="2" />
                            <span class="label-text"></span>
                        </label>
                        <span>Готовы рассмотреть для дальнейшего трудоустройства</span>
                    </li>
                    <li class="radio-container">
                        <label class="custom-radio-button">
                            <input type="radio" v-model="feedback.employmentPotential" :value="3" />
                            <span class="label-text"></span>
                        </label>
                        <span>Предложено дальнейшее взаимодействие</span>
                    </li>
                    <li class="radio-container">
                        <label class="custom-radio-button">
                            <input type="radio" v-model="feedback.employmentPotential" :value="4" />
                            <span class="label-text"></span>
                        </label>
                        <span>Не рекомендую к трудоустройству</span>
                    </li>
                </ul>
            </div>

            <div style="margin-top: 20px;">
                <p style="color: #45474b; font-weight: 500;">Персональный отзыв для портфолио студента </p>
                <p style="color: #a9aaac; margin-top: 4px;">Поощрите лучших студентов личным отзывом для портфолио</p>

                <textarea
                    class="textarea"
                    v-model="feedback.feedback"
                    placeholder="Опишите выдающийся результат студента, его сильные стороны, навыки"
                >
                </textarea>
            </div>
        </Loader>
        <template #footer="{ close }">
            <button class="btn btn-secondary" @click="close()">Отмена</button>
            <button class="btn btn-primary" :disabled="saving" @click="() => handleSave(close)"><font-awesome-icon />Сохранить</button>
        </template>
    </Modal>
</template>

<script>

import Modal from '../../shared/modal.vue';
import toaster from '../../../services/toaster';
import RatingStars from '@/components/shared/rating-stars.vue';
import Loader from '@/components/shared/loader.vue';
import datasource from '@/services/datasource';
import { getInitials } from '@/services/format_text';

export default {
    props: {
        saveStudentFeedback: Function,
        student: Object,
        instanceId: String
    },
    data: function () {
        return {
           loading: false,
           feedback: {},
           translateScore: {
            1: 'Не принимал участие',
            2: 'Участие посредственное',
            3: 'Эпизодически принимал участие',
            4: 'Активно выполнял задачи',
            5: 'Выдающийся вклад в результат',
           }
        };
    },
    methods: {
        handleSave: async function (close) {
            const vm = this;
            try {
                await this.saveStudentFeedback(vm.student?.id, vm.feedback)
                close()
            } catch (error) {
                toaster.error(error.message)
            }
        },
        getInitialsMethod(name) {
            return getInitials(name)
        }
    },
    created: async function () {
        this.loading = true;
        const vm = this;

        vm.feedback = await datasource.getFeedbackStudent(vm.instanceId, vm.student?.id)

        vm.loading = false;


    },
    components: {
        Modal,
        RatingStars,
        Loader
    },
}
</script>

<style lang="less" scoped>
    @import url("@/styles/rules.less");

    .modal {
        color: #45474b;
    }

    .custom-radio-button {
        input[type="radio"] {
            position: absolute;
            z-index: -1;
            opacity: 0;
        }

        input[type="radio"] ~ .label-text::before {
            border-radius: 50%;
        }

        input[type="radio"]:checked ~ .label-text::before {
            border-color: #4ca7ff;
            background-color: #4ca7ff;
            background-image: url("data:image/svg+xml;charset=utf8,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 6 6'%3E%3Ccircle cx='3' cy='3' r='3' style='fill:%23fff'/%3E%3C/svg%3E");
            background-size: 35%;
        }
    }

    .custom-radio-button {
        .label-text::before {
            content: "";
            vertical-align: top;
            border: 1px solid #292c331c;
            display: inline-block;
            width: 18px;
            height: 18px;
            pointer-events: none;
            user-select: none;
            user-select: none;
            user-select: none;
            user-select: none;
            background-color: #fff;
            background-position: center center;
            background-repeat: no-repeat;
            transition: all 0.2s;
            margin-right: 0.5rem;
            border-radius: 50%;
        }
    }

    .radio-container {
        display: flex;
        color: #212529;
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
</style>