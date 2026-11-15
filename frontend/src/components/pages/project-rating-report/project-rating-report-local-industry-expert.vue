<template>
    <div class="industry-expert">
        <h2 v-if="isHasText" class="industry-expert__title">Отраслевой эксперт</h2>
        <p v-if="isHasText" class="industry-expert__help">
            Если в проекте участвовал отраслевой эксперт, не зарегистрированный в Личном
            кабинете партнера, и он готов оставить отзыв, добавьте текст отзыва, ФИО, организацию
            и должность данного эксперта, они будут размещены на “визитке” проекта
        </p>
        <div class="industry-expert__item">
            <div style="display: flex; justify-content: space-between; align-items: center;">
                <p class="industry-expert__field-title">ФИО</p>
                <button v-if="isHasClose && (experts.length !== 1)" @click="removeExpert">
                    <img src="@/assets/img/close.svg" alt="Удалить" />
                </button>
            </div>
            <input :value="experts[this.index].fullname" @input="setCustomerFullname" class="report__field industry-expert__field" placeholder="Введите ФИО" />
            <div class="industry-expert__row-fields">
                <div class="industry-expert__row-field">
                    <p class="industry-expert__field-title">Организация</p>
                    <input :value="experts[this.index].organizationName" @input="setCustomerOrganizationName" class="report__field industry-expert__field" style="border: 1px solid #e7e8e8;" placeholder="Введите организацию" />
                </div>
                <div class="industry-expert__row-field">
                    <p class="industry-expert__field-title">Должность</p>
                    <input :value="experts[this.index].position" @input="setCustomerPosition" class="report__field industry-expert__field" placeholder="Введите должность" />
                </div>
            </div>
            <p class="industry-expert__field-title">Отзыв</p>
            <textarea
                :value="experts[this.index].feedback"
                @input="setCustomerFeedback"
                class="industry-expert__field-area"
                placeholder="Внесите мнение эксперта о проекте, важности и применимости его результатов, об опыте взаимодействия со студентами УрФУ в рамках проектного обучения."
            ></textarea>
        </div>
    </div>
</template>

<script>
import { mapStores } from 'pinia';

import { useResultStore } from './project-result-store';

export default {
    props: {
        index: Number,

        expert: Object,
    },
    computed: {
        ...mapStores(useResultStore),

        localIndustryExperts: vm => vm.resultStore.localIndustryExperts,
        currentExperts: vm => vm.resultStore.resultsData.industryExperts,

        experts: vm => vm.localIndustryExperts,

        isHasClose: vm => vm.currentExperts?.length > 0 || vm.currentExperts?.length === 0,
        isHasText: vm => vm.currentExperts?.length === 0 && vm.index === 0,
    },
    methods: {
        setCustomerFullname(event) {
            this.experts[this.index].fullname = event.target.value;
        },
        setCustomerOrganizationName(event) {
            this.experts[this.index].organizationName = event.target.value;
        },
        setCustomerFeedback(event) {
            this.experts[this.index].feedback = event.target.value;
        },
        setCustomerPosition(event) {
            this.experts[this.index].position = event.target.value;
        },
        removeExpert() {
            const newExperts = this.experts.filter((expert, id) => this.index !== id);
            this.resultStore.setLocalIndustryExperts(newExperts);
        },
    },
}
</script>