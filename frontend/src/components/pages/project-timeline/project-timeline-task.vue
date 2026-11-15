<template>
    <Card class="mb-2">
        <template #header>
            <EventHeader :person="event.person" :time="event.time">
                <template v-if="moreThanOne">добавил(а) задачи</template>
                <template v-else>добавил(а) задачу</template>
            </EventHeader>
        </template>

        <font-awesome-icon icon="thumbtack" class="task-img" />
        <ul class="list-unstyled m-0">
            <li v-for="task in event.entities" :key="task.id">
                <router-link :to="getRouterLinkToTaskPage(task.id)">{{ task.title }}</router-link>
            </li>
        </ul>
    </Card>
</template>

<script>
import navigation from '../../../routing/navigation';

import Card from '../../shared/card.vue';
import EventHeader from './project-timeline-event-header.vue';

export default {
    props: {
        event: Object,
        workspaceId: String,
    },
    computed: {
        moreThanOne: vm => 1 < vm.event.entities.length,
    },
    methods: {
        getRouterLinkToTaskPage: function (taskId) {
            return navigation.getRouterLinkToTaskPage(this.workspaceId, taskId);
        },
    },
    components: {
        Card,
        EventHeader,
    },
}
</script>

<style lang="less" scoped>
    @import url("@/styles/rules");

    .task-img {
        position: absolute;
        width: 30px;
        height: 30px;
        border-radius: 50%;
        padding: 8px;
        left: -48px;
        top: 14px;
        color: #fff;
        background-color: #28c3d7;

        @media @mobile-version {
            left: -38px !important;
        }
    }

    li {
        margin-bottom: 6px;

        &:last-child {
            margin-bottom: 0;
        }
    }
</style>