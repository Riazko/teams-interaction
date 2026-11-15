<template>
    <div class="d-flex justify-content-between align-items-center">
        <div class="d-flex justify-content-start align-items-center">
            <UserAvatar :user="person" v-if="person" />
            <span>
                <span class="ms-2 me-1" v-if="person">{{ person.fullname }}</span>
                <slot></slot>
            </span>
        </div>
        <small class="text-body-secondary"><font-awesome-icon icon="clock" class="me-1" />{{ time }}</small>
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