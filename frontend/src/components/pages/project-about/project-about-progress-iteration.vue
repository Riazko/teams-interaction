<template>
    <div class="pb-2">
        <p class="fw-medium mb-2">
            <span class="iteration-header-title me-3">{{ iteration.title }}</span>
            <span>{{ formatDate(iteration.dates.beginning) }} &mdash; {{ formatDate(iteration.dates.ending) }}</span>
        </p>
        <div class="d-flex flex-row justify-content-between align-items-center gap-2 mb-2" v-if="isCompleted || isExecuting">
            <div class="flex-grow-1">
                <ProgressBar :value="percentage" :type="isAllTasksCompleted ? 'success' : (isCompleted ? 'danger' : null)" />
            </div>
            <span class="iteration-progress-percents text-right text-nowrap fw-medium">{{ percentage }}%</span>
        </div>
        <p class="mb-1">
            <span class="text-body-secondary me-1">Задачи:</span>
            <template v-if="iteration.totalNumberOfTasks">
                <template v-if="isScheduled">запланировано {{ iteration.totalNumberOfTasks }}</template>
                <template v-else>выполнено {{ iteration.numberOfCompletedTasks }} из {{ iteration.totalNumberOfTasks }}</template>
            </template>
            <template v-else>не запланировано</template>
        </p>
        <p class="iteration-incomplete text-danger" v-if="isCompleted && !isAllTasksCompleted">Срок итерации прошел, не все задачи выполнены</p>
    </div>
</template>

<script>
import dateutils, { DATE_FORMAT_SHORT } from '../../../services/dateutils';
import ProgressBar from '../../shared/progressbar.vue';

export default {
    props: {
        iteration: Object,
    },
    computed: {
        isCompleted: vm => vm.iteration.state === 'completed',
        isExecuting: vm => vm.iteration.state === 'executing',
        isScheduled: vm => vm.iteration.state === 'scheduled',
        percentage: vm => (0 < vm.iteration.totalNumberOfTasks) ? Math.floor((vm.iteration.numberOfCompletedTasks / vm.iteration.totalNumberOfTasks) * 100) : 0,
        isAllTasksCompleted: vm => vm.iteration.numberOfCompletedTasks === vm.iteration.totalNumberOfTasks,
    },
    methods: {
        formatDate: function (value) {
            return dateutils.formatIsoDateTime(value, DATE_FORMAT_SHORT);
        },
    },
    mounted: function () {
        const vm = this;
        if (vm.isExecuting) {
            vm.$nextTick(function () {
                vm.$el.scrollIntoView(false);
            });
        }
    },
    components: {
        ProgressBar,
    },
}
</script>

<style lang="less" scoped>
    .iteration-header-title {
        font-size: 16px;
    }

    .iteration-progress-percents {
        width: 50px;
    }

    .iteration-incomplete {
        font-size: 13px;
    }
</style>