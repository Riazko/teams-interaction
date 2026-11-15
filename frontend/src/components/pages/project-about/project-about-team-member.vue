<template>
    <div class="d-flex flex-row justify-content-start align-items-center gap-2">
        <UserAvatar :user="user" />
        <p>{{ user.fullname }}</p>
    </div>
</template>

<script>
import UserAvatar from '../../shared/user-avatar.vue';

export default {
    props: {
        user: Object,
    },
    components: {
        UserAvatar,
    },
}
</script>