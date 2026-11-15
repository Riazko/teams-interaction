<template>
    <Card class="h-100">
        <template #header>
            <div class="d-flex flex-row justify-content-between align-items-center">
                <h2 class="fw-normal fst-normal">Календарь</h2>
                <span class="header-icon-wrapper">
                    <font-awesome-icon icon="calendar-alt" size="2x" />
                </span>
            </div>
        </template>

        <Scrollable :vertical="true">
            <Loader :isLoading="loading" :hasFailed="loadingFailed">
                <div class="calendar-event" v-if="widgetData">
                    <p class="event-type fw-medium">Сегодня {{ formatDate(widgetData.today.date) }}</p>
                    <p class="event-title" v-if="widgetData.today.events.length === 0">Не запланировано</p>
                    <template v-else>
                        <p class="event-title" v-for="(title, i) in widgetData.today.events" :key="i">{{ title }}</p>
                    </template>
                </div>
                <div class="calendar-event" v-if="widgetData && (widgetData.upcoming !== null)">
                    <p class="event-type fw-medium">Ближайшее событие {{ formatDate(widgetData.upcoming.date) }}</p>
                    <p class="event-title" v-for="(title, i) in widgetData.upcoming.events" :key="i">{{ title }}</p>
                </div>
                <div class="calendar-event" v-if="widgetData && (widgetData.upcoming !== null) && (widgetData.following !== null)">
                    <p class="event-type fw-medium">Следующее событие {{ formatDate(widgetData.following.date) }}</p>
                    <p class="event-title" v-for="(title, i) in widgetData.following.events" :key="i">{{ title }}</p>
                </div>
            </Loader>
        </Scrollable>
    </Card>
</template>

<script>
import datasource from '../../../services/datasource';
import dateutils, { DATE_FORMAT_SHORT } from '../../../services/dateutils';
import Card from '../../shared/card.vue';
import Loader from '../../shared/loader.vue';
import Scrollable from '../../shared/scrollable.vue';

export default {
    props: {
        instanceId: String,
    },
    data: function () {
        return {
            loading: true,
            loadingFailed: false,
            widgetData: null,
        };
    },
    methods: {
        formatDate: function (value) {
            return dateutils.formatIsoDateTime(value, DATE_FORMAT_SHORT);
        },
        load: async function () {
            const vm = this;
            if (vm.instanceId) {
                vm.loading = true;
                try {
                    vm.widgetData = await datasource.getCalendarWidget(vm.instanceId);
                    vm.loadingFailed = false;
                }
                catch {
                    vm.widgetData = null;
                    vm.loadingFailed = true;
                }
                finally {
                    vm.loading = false;
                }
            } else {
                vm.widgetData = null;
            }
        },
    },
    created: function () {
        this.load();
    },
    watch: {
        instanceId: function () {
            this.load();
        },
    },
    components: {
        Card,
        Loader,
        Scrollable,
    },
}
</script>

<style lang="less" scoped>
    h2 {
        font-size: 20px;
        color: #4ca7ff;
    }

    .header-icon-wrapper {
        color: #4ca7ff;
    }

    .calendar-event {
        .event-type {
            font-size: 16px;
        }

        .event-title {
            font-size: 14px;
        }
    }
</style>