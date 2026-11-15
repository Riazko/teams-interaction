<template>
    <Card class="mb-2">
        <template #header>
            <EventHeader :person="event.person" :time="event.time">
                <template v-if="moreThanOne">Добавлены новые участники</template>
                <template v-else>Добавлен новый участник</template>
            </EventHeader>
        </template>

        <font-awesome-icon class="participant-img" icon="users" />
        <ul class="list-unstyled m-0">
            <li v-for="(person, i) in event.entities" :key="i">
                <div class="d-flex justify-content-start align-items-center gap-2">
                    <UserAvatar :user="person" />
                    <span>{{ person.fullname }}</span>
                </div>
            </li>
        </ul>
    </Card>
</template>

<script>
import Card from '../../shared/card.vue';
import EventHeader from './project-timeline-event-header.vue';
import UserAvatar from '../../shared/user-avatar.vue';

export default {
    props: {
        event: Object,
    },
    computed: {
        moreThanOne: vm => 1 < vm.event.entities.length,
    },
    components: {
        Card,
        EventHeader,
        UserAvatar,
    },
}
</script>

<style lang="less" scoped>
    @import url("@/styles/rules");

    li {
        margin-bottom: 6px;

        &:last-child {
            margin-bottom: 0;
        }
    }

    .participant-img {
        position: absolute;
        width: 30px;
        height: 30px;
        border-radius: 50%;
        padding: 8px;
        left: -48px;
        top: 14px;
        color: #fff;
        background-color: #d9534f;

        @media @mobile-version {
            left: -38px !important;
        }
    }
</style>