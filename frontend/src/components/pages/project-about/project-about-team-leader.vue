<template>
    <div class="d-flex flex-row justify-content-start align-items-center gap-2">
        <div>
            <UserAvatar :user="user" v-if="user" />
            <UserAvatarUnknown v-else />
        </div>
        <div>
            <p class="user-role text-body-secondary" v-if="roleTitle">{{ roleTitle }}</p>
            <p>{{ user ? user.fullname : 'Не назначен' }}</p>
        </div>
    </div>
</template>

<script>
import UserAvatar from '../../shared/user-avatar.vue';
import UserAvatarUnknown from '../../shared/user-unknown.vue';

export default {
    props: {
        user: Object,
        roleTitle: String,
    },
    components: {
        UserAvatar,
        UserAvatarUnknown,
    },
}
</script>

<style scoped>
    .user-role {
        font-size: 12px;
    }
</style>