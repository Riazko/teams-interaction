<template>
    <div class="report__card-item" style="border: 1px solid #e9eaea; border-radius: 6px; padding: 16px;">
        <div style="display: flex; justify-content: space-between; align-items: center;">
            <p class="report__title-field">ФИО</p>
            <button v-if="!isDisabled" @click="removeExpert">
                <img src="@/assets/img/close.svg" alt="" />
            </button>
        </div>
        <input :disabled="isDisabled" :value="fullname" @input="updateFullname" class="report__field" style="border: 1px solid #e7e8e8;" placeholder="Введите ФИО" />
        <div style="display: flex; gap: 16px;">
            <div style="flex: 1; display: flex; flex-direction: column; gap: 8px;">
                <p class="report__title-field">Организация</p>
                <input :disabled="isDisabled" :value="organizationName" @input="updateOrganizationName" class="report__field" style="border: 1px solid #e7e8e8;" placeholder="Введите организацию" />
            </div>
            <div style="flex: 1; display: flex; flex-direction: column; gap: 8px;">
                <p class="report__title-field">Должность</p>
                <input :disabled="isDisabled" class="report__field" :value="position" @input="updatePosition" style="border: 1px solid #e7e8e8;" placeholder="Введите должность" />
            </div>
        </div>
        <p class="report__title-field">Отзыв</p>
        <textarea
            :disabled="isDisabled"
            :value="feedback"
            @input="updateFeedback"
            class="report__area"
            style="min-height: 126px;"
            placeholder="Внесите мнение эксперта о проекте, важности и применимости его результатов, об опыте взаимодействия со студентами УрФУ в рамках проектного обучения."
        ></textarea>
    </div>
</template>

<script>
import { mapStores } from 'pinia';

import { useResultStore } from './project-result-store';

export default {
    props: {
        expert: Object,
    },
    data() {
        return {
            fullname: '',
            organizationName: '',
            position: '',
            feedback: '',
        };
    },
    computed: {
        ...mapStores(useResultStore),
        resultsData: vm => vm.resultStore.resultsData,
        isDisabled: vm => vm.resultsData?.permissions?.canSave === false,

        localIndustryExperts: vm => vm.resultStore.localIndustryExperts,
        changedExperts: vm => vm.resultStore.changedExperts,
    },
    methods: {
        addExpertsId() {
            const currentExpert = {
                id: this.expert?.id,
                fullname: this.fullname,
                organizationName: this.organizationName,
                position: this.position,
                feedback: this.feedback,
            };

            if (!this.changedExperts?.find(ex => ex.id === this.expert?.id)) {
                this.resultStore.setChangedExperts([
                    ...this.changedExperts,
                    currentExpert,
                ]);
            } else {
                const changed = this.changedExperts.map(ex => {
                    if (ex.id === this.expert?.id) {
                        return currentExpert;
                    }
                    return ex;
                })
                this.resultStore.setChangedExperts(changed);
            }
        },
        updateFullname(event) {
            this.fullname = event.target.value
            this.addExpertsId()
        },
        updateOrganizationName(event) {
            this.organizationName = event.target.value
            this.addExpertsId()
        },
        updatePosition(event) {
            this.position = event.target.value
            this.addExpertsId()
        },
        updateFeedback(event) {
            this.feedback = event.target.value
            this.addExpertsId()
        },
        async removeExpert() {
            await this.resultStore.deleteIndustryExpert(this.expert.id);

            if (this.resultsData?.industryExperts.length === 1 && this.localIndustryExperts.length === 0) {
                const newExperts = [{
                    fullname: '',
                    organizationName: '',
                    position: '',
                    feedback: '',
                }]
                this.resultStore.setLocalIndustryExperts(newExperts);
            }
            this.changedExperts.filter(expert => expert.id !== this.expert?.id)
        },
    },
    mounted() {
        this.fullname = this.expert?.personName;
        this.organizationName = this.expert?.organizationName;
        this.position = this.expert?.jobPosition;
        this.feedback = this.expert?.feedback;
    },
}
</script>