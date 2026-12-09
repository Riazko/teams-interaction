<template>
    <Loader :isLoading="loading" :hasFailed="loadingFailed">
        <PageTitle title="Встречи команды и защита проекта">
            <button class="btn btn-primary" @click="showCreateEventModal()" v-if="canCreate">
                <font-awesome-icon icon="plus" />Назначить встречу/защиту
            </button>
        </PageTitle>

        <dialog ref="eventPreview" class="calendar-event-preview" aria-label="Запланированное событие" @close="selectedEvent = null">
            <div v-if="selectedEvent">
                <p class="text-body-secondary mb-2">Запланированное событие</p>
                <h3 class="mb-3">{{ selectedEvent.title }}</h3>
                <div class="d-flex flex-wrap gap-2">
                    <button type="button" class="btn btn-primary" @click="openEventDetails">Подробнее</button>
                    <form method="dialog">
                        <button class="btn btn-outline-secondary" autofocus>Закрыть</button>
                    </form>
                </div>
            </div>
        </dialog>

        <div class="row">
            <div class="col-xl-12">
                <Card>
                    <section class="cv-calendar-wrapper">
                        <CalendarView
                            :show-date="showDate"
                            :startingDayOfWeek="1"
                            :items="eventsWithClasses"
                        >
                            <template #header="{headerProps}">
                                <CalendarViewHeader :headerProps="headerProps" @input="setShowDate" />
                            </template>
                            <template #item="{ value, top }">
                                <button
                                    type="button"
                                    class="cv-item calendar-event"
                                    :class="value.classes"
                                    :style="{ top, '--calendar-event-row': value.itemRow }"
                                    :title="value.title"
                                    aria-haspopup="dialog"
                                    @click.stop="showEventPreview(value)"
                                >
                                    <span class="calendar-event-title">{{ value.title }}</span>
                                </button>
                            </template>
                        </CalendarView>
                    </section>
                </Card>
            </div>
        </div>
    </Loader>
</template>

<script>
import {mapStores} from 'pinia';
import {CalendarView, CalendarViewHeader} from 'vue-simple-calendar';
import '../../../../node_modules/vue-simple-calendar/dist/vue-simple-calendar.css';

import {useWorkspaceStore} from '../../../stores/workspace-store';
import datasource from '../../../services/datasource';
import navigation from '../../../routing/navigation';
import Card from '../../shared/card.vue';
import PageTitle from '../../shared/page-title.vue';
import Loader from '../../shared/loader.vue';

export default {
    props: {
        workspaceId: String,
    },
    data: function () {
        return {
            loading: true,
            loadingFailed: false,
            events: [],
            showDate: new Date(),
            selectedEvent: null,
            canCreate: false,
        };
    },
    computed: {
        ...mapStores(useWorkspaceStore),
        instanceId: (vm) => vm.workspaceId,
        eventsWithClasses() {
            return this.events.map((event) => {
                return {
                    ...event,
                    // Добавляем CSS класс в зависимости от типа
                    classes: this.getEventClass(event.id),
                };
            });
        },
    },
    created: function () {
        this.load();
    },
    methods: {
        load: async function () {
            const vm = this;
            vm.loading = true;
            try {
                const data = await datasource.getEvents(vm.instanceId);
                vm.canCreate = data?.permissions?.canCreateMeeting || data?.permissions?.canCreateProjectProtection;
                vm.events = data.meetings.map((event) => {
                    return {
                        id: event.id,
                        startDate: event.beginning,
                        endDate: event.ending,
                        title: event.title,
                    };
                });
                vm.loadingFailed = false;
            } catch {
                vm.loadingFailed = true;
            } finally {
                vm.loading = false;
            }
        },
        getEventClass(type) {
            const classMap = {
                protection: ['event-type-protection'],
            };
            return classMap[type] || ['event-type-default'];
        },
        showEventPreview(event) {
            this.selectedEvent = event;
            this.$nextTick(() => this.$refs.eventPreview.showModal());
        },
        openEventDetails() {
            const event = this.selectedEvent;
            this.$refs.eventPreview.close();
            this.showChangeEventModal(event);
        },
        showChangeEventModal: function (event) {
            const workspaceRoles = this.workspaceStore.roles;
            const isProtection = event.id === 'protection';

            if (isProtection && workspaceRoles?.isExpert && !workspaceRoles?.isMainCurator) {
                this.$router.push({name: 'feedback', params: {workspaceId: this.workspaceId}});
                return;
            }

            this.$router.push(navigation.getRouterLinkToCalendarMeetingPage(this.workspaceId, event.id));
        },
        showCreateEventModal: function () {
            if (this.canCreate) {
                this.$router.push(navigation.getRouterLinkToCreateMeetingPage(this.workspaceId));
            }
        },
        setShowDate: function (d) {
            this.showDate = d;
        },
    },
    watch: {
        projectId: function () {
            this.load();
        },
    },
    components: {
        CalendarView,
        CalendarViewHeader,
        Card,
        Loader,
        PageTitle,
    },
};
</script>

<style lang="less">
@import url("@/styles/rules.less");

.calendar-event-preview {
    inset: 1rem 0 auto;
    margin: 0 auto;
    width: min(28rem, calc(100% - 2rem));
    padding: 1rem;
    border: 0;
    border-radius: 0.5rem;
    box-shadow: 0 0.5rem 1.5rem rgb(0 0 0 / 20%);
    overflow-wrap: anywhere;

    &::backdrop {
        background: rgb(0 0 0 / 20%);
    }
}

.cv-calendar-wrapper {
    container-type: inline-size;

    .cv-item {
        border-radius: 3px;

        &:hover {
            cursor: pointer;
            border: 1px solid #26b4ff;
            border-radius: 3px;
        }
    }

    @media @mobile-version-phone {
        .calendar-event.cv-item {
            top: calc(50% + var(--calendar-event-row, 0) * 20px) !important;
            display: grid;
            place-items: center;
            height: 20px;
            margin: 0;
            padding: 0;
            transform: translateY(-50%);
            border: 0;
            background: transparent !important;
            color: #2463a6;

            &:focus-visible {
                outline: 2px solid currentColor;
                outline-offset: -2px;
            }

            &::before {
                content: "";
                width: 7px;
                height: 7px;
                border-radius: 50%;
                background: currentColor;
            }

            .calendar-event-title {
                position: absolute;
                width: 1px;
                height: 1px;
                overflow: hidden;
                clip-path: inset(50%);
            }
        }
    }

    .cv-wrapper {
        width: calc(100% - 2px);
    }

    .cv-header {
        border: none;
        background: #fff;

        @media @mobile-version {
            display: block;
        }

        .periodLabel {
            justify-content: flex-end;
            margin-right: 0;
            padding-right: 0;
            margin-bottom: 20px;
            text-transform: capitalize;

            @media @mobile-version {
                justify-content: center;
            }
        }
    }

    .cv-header-nav {
        margin-left: 0;
        margin-bottom: 20px;

        @media @mobile-version {
            display: grid;
            grid-template-columns: repeat(2, 2rem) minmax(0, 1fr) repeat(2, 2rem);
            gap: 4px;
            margin-right: 0;
        }

        button {
            cursor: pointer;
            white-space: nowrap;
            user-select: none;
            user-select: none;
            user-select: none;
            user-select: none;
            padding: 0.438rem 1.125rem;
            font-size: 1em;
            line-height: 1.63;
            border-radius: 0.25rem;
            transition: all 0.2s ease-in-out;
            transition: all 0.2s ease-in-out;
            border-color: rgb(24 28 33 / 10%);
            background: transparent;
            color: #4e5155;
            margin-right: 5px;

            @media @mobile-version {
                margin-right: 0;
                padding-inline: 2px;
                min-height: 36px;
                font-size: 0.875rem;
            }

            &:hover {
                border-color: rgb(24 28 33 / 10%);
                background: rgb(24 28 33 / 6%);
                color: #4e5155;
            }

            &.currentPeriod {
                text-transform: capitalize;

                @media @mobile-version {
                    white-space: normal;
                    line-height: 1.25;
                }

                &:hover {
                    border-color: rgb(24 28 33 / 10%);
                    background: transparent;
                    cursor: initial;
                }
            }

            &.nextYear {
                @media @mobile-version {
                    margin-right: 0 !important;
                }
            }
        }
    }

    .cv-week {
        min-height: 8em;

        @media @mobile-version {
            min-height: clamp(2.5rem, 14.28cqi, 8em);
        }
    }

    .cv-wrapper.future,
    .cv-wrapper.past {
        .currentPeriod {
            border-color: transparent;
            background: #26b4ff;
            color: #fff;

            &:hover {
                border-color: transparent;
                background: #24abf2;
                color: #fff;
                cursor: pointer;
            }
        }
    }

    .cv-weeks .today {
        background-color: #26b4ff14;
    }

    .cv-header-day {
        background-color: #f8f8f8;
    }

    .cv-day {
        cursor: pointer;

        &.outsideOfMonth {
            background-color: #fbfbfb;
        }
    }

    .cv-day.dow6 .cv-day-number,
    .cv-day.dow0 .cv-day-number,
    .cv-header-day.dow6,
    .cv-header-day.dow0 {
        color: #ce4f4b;
    }

    .cv-event {
        overflow: hidden;
        text-overflow: ellipsis;
        font-size: 0.9em !important;
        border: none;
        background: #02bc7714;
        color: #4e5155;
        cursor: pointer;
        transition: all 0.2s ease-in-out;
        transition: all 0.2s ease-in-out;

        &:hover {
            background: #02b371;
            color: #fff;
        }
    }
}

.event-type-protection {
    background-color: #00a36633 !important;
    display: flex;
    align-items: center;
    justify-content: center;
    height: 54px;
    border: 1px solid #00a36633;
    margin: 2px;
}

.event-type-default {
    background-color: #d8d8d8 !important;
    display: flex;
    align-items: center;
    justify-content: center;
    border: 1px solid #d8d8d8;
    margin: 2px;
}
</style>
