<template>
    <Card class="mb-2">
        <template #header>
            <EventHeader :person="event.person" :time="event.time">
                <template v-if="moreThanOne">создал(а) новые ветви обсуждений</template>
                <template v-else>создал(а) новую ветвь обсуждений</template>
            </EventHeader>
        </template>

        <font-awesome-icon icon="comments" class="discussion-img" />
        <ul class="list-unstyled m-0">
            <li v-for="(discussion, i) in event.entities" :key="i">
                <router-link :to="routerLinkToDiscussionsPage"><font-awesome-icon icon="comments" class="file-icon" /> {{ discussion.message }}</router-link>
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
        workspaceId: String,
        event: Object,
    },
    computed: {
        moreThanOne: vm => 1 < vm.event.entities.length,
        routerLinkToDiscussionsPage: vm => navigation.getRouterLinkToDiscussionsPage(vm.workspaceId),
    },
    components: {
        Card,
        EventHeader,
    },
}
</script>

<style lang="less" scoped>
    @import url("@/styles/rules");

    .discussion-img {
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