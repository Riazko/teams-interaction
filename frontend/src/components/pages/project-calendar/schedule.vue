<template>
    <div v-if="0 < userIds.length">
        <div v-if="isLoading">
            <Spinner /><span class="ml-3">Проверка на пересечение встречи с расписанием участников...</span>
        </div>
        <Alert :type="ALERT_DANGER" v-else-if="loadingFailed">Не удалось получить расписание занятий участников встречи</Alert>
        <div v-else>
            <h3 class="has-conflicts mb-3" v-if="hasConflicts">Пересечение встречи с расписанием участника!</h3>
            <h3 class="no-conflicts mb-3" v-else>Пересечений в расписании участников не обнаружено</h3>

            <Scrollable :horizontal="true">
                <table class="schedule" v-if="schedule">
                    <colgroup>
                        <col style="width: 400px; min-width: 400px; max-width: 400px;" />
                    </colgroup>
                    <colgroup v-for="hour in hours" :key="hour">
                        <col style="width: 15px; min-width: 15px; max-width: 15px;" v-for="minute in minutes" :key="minute" />
                    </colgroup>
                    <thead>
                        <tr>
                            <th class="schedule-person">Участники</th>
                            <th class="hour" colspan="12" v-for="hour in hours" :key="hour">{{ (9 < hour) ? hour : `0${hour}` }}:00</th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr v-for="rowData in tableData" :key="rowData.id">
                            <td class="schedule-person">{{ rowData.fullname }}</td>
                            <td class="schedule-time-interval" :class="{ 'end-of-hour': columnData.isEndOfHour }" v-for="(columnData, i) in rowData.columns" :key="i" :title="columnData.interval" :colspan="columnData.colspan">
                                <div class="schedule-event" :class="{ 'has-conflict': columnData.hasConflict }" v-if="columnData.events.length">
                                    <template v-for="(event, eventIdx) in columnData.events">{{ event.discipline }}<br :key="eventIdx" v-if="eventIdx === columnData.events.length - 1" /></template>
                                </div>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </Scrollable>
        </div>
    </div>
</template>

<script>
import _ from 'lodash';
import moment from 'moment';
import datasource from '../../../services/datasource';
import Alert, { ALERT_DANGER } from '../../shared/alert.vue';
import Scrollable from '../../shared/scrollable.vue';
import Spinner from '../../shared/spinner.vue';

const minutesStep = 5;
const minutes = _.range(0, 60, minutesStep);

export default {
    props: {
        workspaceId: String,
        userIds: Array,
        date: String,
        beginTime: String,
        endTime: String,
    },
    data: function () {
        return {
            ALERT_DANGER,
            isLoading: true,
            loadingFailed: false,
            schedule: [],
            minutes: minutes,
        };
    },
    computed: {
        meetingDate: vm => moment(vm.date, 'YYYY-MM-DD'),
        meetingBeginTime: vm => moment(vm.beginTime, 'HH:mm:ss'),
        meetingEndTime: vm => moment(vm.endTime, 'HH:mm:ss'),
        meetingBeginning: vm => moment(vm.meetingDate).hour(vm.meetingBeginTime.hour()).minute(vm.meetingBeginTime.minute()),
        meetingEnding: vm => moment(vm.meetingDate).hour(vm.meetingEndTime.hour()).minute(vm.meetingEndTime.minute()),
        hasConflicts: function () {
            const vm = this;
            return vm.schedule.some(function (person) {
                return person.events.some(function (event) {
                    //return vm.meetingBeginning.isBetween(event.beginning, event.ending, undefined, '[)') || vm.meetingEnding.isBetween(event.beginning, event.ending, undefined, '(]');
                    // https://protocoder.ru/alg/datescrossing
                    // a.start < b.end AND a.end > b.start
                    return vm.meetingBeginning.isBefore(event.ending) && vm.meetingEnding.isAfter(event.beginning);
                });
            });
        },
        hours: function () {
            const pairHours = [ 9, 18 ];

            this.schedule.forEach(function (person) {
                person.events.forEach(function (event) {
                    pairHours.push(event.beginning.hour());
                    pairHours.push(event.ending.hour());
                });
            });

            const minHour = _.min(pairHours);
            const maxHour = _.max(pairHours);

            return _.range(minHour, maxHour + 1, 1);
        },
        tableData: function () {
            const vm = this;
            const rows = [];

            const minHour = _.min(vm.hours);
            const maxHour = _.max(vm.hours);

            vm.schedule.forEach(function (person) {
                const columns = [];

                let skippedColumnsCounter = 0;

                for (let hour = minHour; hour <= maxHour; hour++) {
                    for (let minute = 0; minute < 60; minute += 5) {
                        const beginTime = moment(vm.meetingDate).hour(hour).minute(minute);
                        const endTime = moment(vm.meetingDate).hour(hour).minute(minute + minutesStep);

                        if (0 < skippedColumnsCounter) {
                            skippedColumnsCounter--;
                            continue;
                        }

                        const events = person.events.filter(event => event.beginning.isBetween(beginTime, endTime, undefined, '[)'));

                        if (0 < events.length) {
                            const maxEndingTime = moment.max(events.map(event => event.ending));

                            const minutesDiff = maxEndingTime.diff(beginTime, 'minutes');
                            const columnsDiff = minutesDiff / 5;

                            skippedColumnsCounter = columnsDiff - 1;

                            columns.push({
                                interval: `${beginTime.format('HH:mm')}-${maxEndingTime.format('HH:mm')}`,
                                colspan: columnsDiff,
                                events: events,
                                // hasConflict:
                                //     vm.meetingBeginning.isBetween(beginTime, maxEndingTime, undefined, '[)') ||
                                //     vm.meetingEnding.isBetween(beginTime, maxEndingTime, undefined, '()]'),
                                hasConflict: vm.meetingBeginning.isBefore(maxEndingTime) && vm.meetingEnding.isAfter(beginTime),
                                isEndOfHour: maxEndingTime.minute() === 0,
                            });
                        } else {
                            skippedColumnsCounter = 0;

                            columns.push({
                                interval: `${beginTime.format('HH:mm')}-${endTime.format('HH:mm')}`,
                                colspan: 1,
                                events: [],
                                isEndOfHour: endTime.minute() === 0,
                            });
                        }
                    };
                };

                rows.push({
                    id: person.id,
                    fullname: person.fullname,
                    columns: columns,
                });
            });

            return rows;
        },
    },
    methods: {
        load: async function () {
            const vm = this;
            vm.isLoading = true;
            try {
                const responseData = await datasource.getSchedule(vm.workspaceId, vm.date, vm.userIds);

                vm.schedule = [];

                responseData.curators.forEach(function (curator) {
                    vm.schedule.push({
                        id: curator.id,
                        fullname: curator.fullname,
                        events: curator.events.map(function (event) {
                            return {
                                discipline: event.discipline,
                                beginning: moment(event.beginning),
                                ending: moment(event.ending),
                            };
                        }),
                    });
                });

                responseData.students.forEach(function (student) {
                    vm.schedule.push({
                        id: student.id,
                        fullname: student.fullname,
                        events: student.events.map(function (event) {
                            return {
                                discipline: event.discipline,
                                beginning: moment(event.beginning),
                                ending: moment(event.ending),
                            };
                        }),
                    });
                });

                vm.loadingFailed = false;
            }
            catch {
                vm.loadingFailed = true;
            }
            finally {
                vm.isLoading = false;
            }
        },
        getEventsByPairNum: function (events, pairNum) {
            return events.filter(event => event.pairNumber === pairNum);
        },
    },
    created: function () {
        this.load();
    },
    watch: {
        date: function () {
            this.load();
        },
        userIds: function () {
            this.load();
        },
    },
    components: {
        Alert,
        Scrollable,
        Spinner,
    },
}
</script>

<style lang="less" scoped>
    .has-conflicts {
        color: #d9534f;
        font-size: 18px;
        font-weight: 400;
        line-height: 22px;
    }

    .no-conflicts {
        color: #42b06a;
        font-size: 18px;
        font-weight: 400;
        line-height: 22px;
    }

    table.schedule {
        width: auto !important;
        table-layout: fixed;
    }

    .schedule {
        //border-collapse: collapse;
        border-collapse: separate;

        th {
            background-color: #fafbfb;
            border: 1px solid #e8e8e8;

            &.schedule-person {
                // width: 400px;

                position: sticky;
                left: 0;
                z-index: 1;
                background-color: #fafbfb;
            }

            &.hour {
                border-left: none;
                overflow-x: hidden;
            }
        }

        td {
            &.schedule-person {
                position: sticky;
                left: 0;
                z-index: 1;
                background-color: white;

                // width: 400px;
                // min-width: 400px;
                white-space: nowrap;
                padding: 8px 20px;
                // border-top: 1px solid #E8E8E8;
                border-top: none;
                border-right: 1px solid #e8e8e8;
                border-bottom: 1px solid #e8e8e8;
                border-left: 1px solid #e8e8e8;
            }

            &.schedule-time-interval {
                padding: 1px;
                // width: 15px;
                // min-width: 15px;
                // max-width: 15px;
                vertical-align: top;
                text-align: center;

                // border-top: 1px solid #E8E8E8;
                border-top: none;
                border-right: 1px solid transparent;
                border-bottom: 1px solid #e8e8e8;
                // border-left: 1px solid transparent;
                border-left: none;

                &.end-of-hour {
                    border-right: 1px solid #e8e8e8;
                }
            }
        }

        &-event {
            left: 0;
            top: 0;
            background-color: #ededed;
            border: 1px solid #ededed;
            border-radius: 4px;
            box-shadow: 0 1px 1px rgb(0 0 0 / 5%);
            box-shadow: 0 1px 1px rgb(0 0 0 / 5%);
            padding: 4px;

            &.has-conflict {
                background: #d9534f;
                color: #f2f2f2;
            }
        }
    }
</style>