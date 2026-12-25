<template>
    <div class="event-header">
        <div class="event-author">
            <UserAvatar :user="person" v-if="person" />
            <span>
                <span class="event-author-name me-1" v-if="person">{{ person.fullname }}</span>
                <slot></slot>
            </span>
        </div>
        <small class="event-time text-body-secondary"><font-awesome-icon icon="clock" class="me-1" />{{ time }}</small>
    </div>
</template>

<script>
import UserAvatar from '../../shared/user-avatar.vue';

export default {
    props: {
        person: Object,
        time: String,
    },
    components: {
        UserAvatar,
    },
}
</script>

<style lang="less" scoped>
    .event-header {
        display: flex;
        flex-wrap: wrap;
        justify-content: space-between;
        align-items: baseline;
        gap: 6px 12px;
    }

    .event-author {
        display: flex;
        align-items: center;
        gap: 10px;
        flex: 1 1 11rem;
        min-width: 0;
        overflow-wrap: normal;
        word-break: normal;
    }

    .event-author-name {
        overflow-wrap: anywhere;
    }

    .event-time {
        margin-inline-start: auto;
        white-space: nowrap;
    }
</style>