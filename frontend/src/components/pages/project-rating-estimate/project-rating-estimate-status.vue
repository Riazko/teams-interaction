<template>
    <Card :class="[ isGradingOpened ? 'info' : 'warning' ]" v-if="value">
        <div v-if="isGradingOpened">
            Можно ставить оценки до {{ formatDate(gradingPeriod.ending) }} включительно (оценки ставятся по 100-балльной шкале)
        </div>
        <div v-else>
            <p>Возможность ставить оценки заблокирована.</p>
            <p v-if="gradingPeriod">Период для оценивания итогов выбранной итерации: с {{ formatDate(gradingPeriod.beginning) }} по {{ formatDate(gradingPeriod.ending) }}</p>
        </div>
        <div v-if="hasMutualGradingInfo">
            <p>Вы оценили <strong>{{ fromMeToOthers }}</strong> {{ pluralizeParticipants(fromMeToOthers) }} из <strong>{{ numberOfStudents }}</strong>.</p>
            <p>Вас оценили <strong>{{ fromOthersToMe }}</strong> {{ pluralizeParticipants(fromOthersToMe) }} из <strong>{{ numberOfStudents }}</strong>.</p>
        </div>
    </Card>
</template>

<script>
import dateutils, { DATE_FORMAT_LONG } from '../../../services/dateutils';
import pluralizer from '../../../services/pluralizer';

import Card from '../../shared/card.vue';

export default {
    props: {
        value: Object,
    },
    computed: {
        isGradingOpened: vm => vm.value.iteration.isGradingOpened,
        gradingPeriod: vm => vm.value.iteration.gradingPeriod,
        hasMutualGradingInfo: vm => !!vm.value.mutualGradingInfo,
        fromMeToOthers: vm => vm.value.mutualGradingInfo.numberOfGradesFromMeToOthers,
        fromOthersToMe: vm => vm.value.mutualGradingInfo.numberOfGradesFromOthersToMe,
        numberOfStudents: function () {
            const vm = this;
            let amount = 0;
            vm.value.thematicGroups.forEach(function (tgroup) {
                amount += tgroup.students.length;
            });
            return amount;
        },
    },
    methods: {
        formatDate: function (value) {
            return dateutils.formatIsoDateTime(value, DATE_FORMAT_LONG);
        },
        pluralizeParticipants: function (numberOf) {
            return pluralizer.pluralize(numberOf, 'участник', 'участника', 'участников');
        },
    },
    components: {
        Card,
    },
}
</script>

<style lang="less" scoped>
    @import url("@/styles/colors.less");

    .info {
        border: 1px solid @color-success;
        color: @color-success;
    }

    .warning {
        border: 1px solid @color-warning;
        color: @color-warning;
    }
</style>