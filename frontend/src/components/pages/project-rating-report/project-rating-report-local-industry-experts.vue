<template>
    <LocalIndustryExpert v-for="(expert, id) in experts" :key="id" :expert="expert" :index="id" />
    <button class="add-expert-btn" :disabled="isDisabled" @click="add()">Добавить дополнительного отраслевого эксперта</button>
</template>

<script>
import { mapStores } from 'pinia';

import { checkArray } from '@/services/check';
import { useResultStore } from './project-result-store';
import LocalIndustryExpert from './project-rating-report-local-industry-expert.vue';

export default {
    computed: {
        ...mapStores(useResultStore),

        experts: vm => vm.resultStore.localIndustryExperts,

        isDisabled: (vm) => (0 < vm.experts) && checkArray(vm.experts),
    },
    methods: {
        add: function () {
            this.resultStore.addLocalIndustryExpert();
        },
    },
    components: {
        LocalIndustryExpert,
    },
}
</script>

<style>
.add-expert-btn {
    margin-top: 16px;
    font-weight: 400;
    max-width: 340px;
    font-size: 13px;
    color: #4ca7ff;
    border: 1px solid #4ca7ff;
    padding: 3px 8px;
 border-radius: 4px;
}

.add-expert-btn:disabled {
    color: rgb(41 44 51 / 40%);
    border-color: rgb(41 44 51 / 40%);
}
</style>a