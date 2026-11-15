<template>
    <div class="row">
        <div class="col-xl-12">
            <h2 class="mb-2">Управление семестрами</h2>

            <Card>
                <table class="table" style="width: auto;">
                    <thead>
                        <tr>
                            <th>Учебный год</th>
                            <th>Семестр</th>
                            <th>Активный?</th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr v-for="period in periods" :key="period.id">
                            <td>{{ period.eduYear }}/{{ period.eduYear + 1 }}</td>
                            <td>{{ getTermTitle(period.eduTerm) }}</td>
                            <td>
                                <span v-if="period.isDefault"><font-awesome-icon :icon="['far', 'check-square']" /></span>
                                <span v-else><font-awesome-icon :icon="['far', 'square']" @click="makeCurrent(period.eduYear, period.eduTerm)" /></span>
                            </td>
                        </tr>
                    </tbody>
                    <tfoot>
                        <tr>
                            <td colspan="2"></td>
                            <td><button class="btn btn-secondary" title="Создать новый семестр" @click="createPeriod()"><font-awesome-icon icon="plus" class="m-0" /></button></td>
                        </tr>
                    </tfoot>
                </table>
            </Card>
        </div>
    </div>
</template>

<script>
import datasource from '../../../services/datasource';
import eventBus, { PERIOD_CREATED, PERIOD_CHANGED } from '../../../services/event-bus';
import { MESSAGE_NOT_SAVED } from '../../../constants/messages';
import semester from '../../../constants/semester';
import toaster from '../../../services/toaster';

import Card from '../../shared/card.vue';
import CreatePeriodModal from './modal-period-create.vue';

export default {
    data: function () {
        return {
            loading: true,
            loadingFailed: false,
            periods: [],
            activePeriod: null,
        };
    },
    methods: {
        getTermTitle: function(eduTermNumber) {
            return semester.getTitle(eduTermNumber);
        },
        isDefaultPeriod: function (period) {
            return (period.year === this.activePeriod.year) && (period.term === this.activePeriod.term);
        },
        load: async function () {
            this.loading = true;
            try {
                this.periods = await datasource.getAdminEduPeriods();
                this.loadingFailed = false;
            }
            catch {
                this.loadingFailed = true;
            }
            finally {
                this.loading = false;
            }
        },
        createPeriod: function () {
            this.$modals.open(CreatePeriodModal);
        },
        makeCurrent: async function (eduYear, eduTerm) {
            try {
                await datasource.setCurrentEduPeriod(eduYear, eduTerm);
            }
            catch (e) {
                console.error(e);
                toaster.error(MESSAGE_NOT_SAVED);;
            }
            finally {
                await this.load();
            }
        },
    },
    created: function () {
        eventBus.on(PERIOD_CREATED, this.load);
        eventBus.on(PERIOD_CHANGED, this.load);

        this.load();
    },
    unmounted: function () {
        eventBus.off(PERIOD_CREATED);
        eventBus.off(PERIOD_CHANGED);
    },
    components: {
        Card,
    },
}
</script>

<style scoped>
    table tr td,
    table tr th {
        text-align: center;
        padding: 0.25rem 0.5rem;
    }

    .green {
        color: green;
    }

    .red {
        color: red;
    }
</style>