<template>
    <Modal size="md">
        <template #header>Участники проекта</template>

        <p class="total"><span class="label">Всего участников:</span> {{ members.length }}</p>
        <div class="members">
            <div v-for="member in sortedMembers" :key="member.id" class="member">
                <UserAvatar class="avatar" :user="member" />
                <span class="member-fullname">{{ member.fullname }}</span>
            </div>
        </div>

        <template #footer="{ close }">
            <button class="btn btn-secondary" @click="close()">Закрыть</button>
        </template>
    </Modal>
</template>

<script>
import Modal from '../../shared/modal.vue';
import UserAvatar from '../../shared/user-avatar.vue';

export default {
    props: {
        members: Array,
    },
    computed: {
        sortedMembers: vm => vm.members.slice().sort((x, y) => x.fullname.localeCompare(y.fullname)),
    },
    components: {
        Modal,
        UserAvatar,
    },
}
</script>

<style lang="less" scoped>
    .total {
        font-size: 14px;
        line-height: 22px;

        .label {
            color: #adaeb0;
        }
    }

    .members {
        max-height: 300px;
        overflow-y: auto;
        margin-top: 12px;

        .member {
            margin-top: 8px;
            display: flex;
            flex-direction: row;
            align-items: center;

            &:first-child {
                margin-top: 0;
            }

            .avatar {
                display: inline-block;
            }

            .member-fullname {
                margin-left: 8px;
                font-size: 16px;
                line-height: 22px;
            }
        }
    }
</style>