<template>
    <Modal
        size="md"
        :containerStyle="{
            width: '552px',
            maxWidth: 'calc(100vw - 24px)',
            '--bs-modal-header-border-width': '0',
            '--bs-modal-footer-gap': '0',
            '--bs-modal-padding': '25px',
        }"
        :headerStyle="{ padding: '25px 25px 14px' }"
        :bodyStyle="{ padding: '0 25px' }"
    >
        <template #header>
            Участники проекта
        </template>

        <template #default="{ close }">
            <div class="project-participants-modal__divider"></div>

            <div class="project-participants-modal">
                <div v-if="curator" class="project-participants-modal__section">
                    <div class="project-participants-modal__section-title">Руководитель команды</div>

                    <div class="project-participants-modal__participant">
                        <UserAvatar
                            class="project-participants-modal__avatar project-participants-modal__avatar--curator"
                            :user="curator"
                            :highlight="true"
                        />
                        <span class="project-participants-modal__name">{{ curator.fullname }}</span>
                    </div>
                </div>

                <div v-if="participants.length" class="project-participants-modal__section">
                    <div class="project-participants-modal__section-title">Участники</div>
                    
                    <div
                        v-for="participant in filteredParticipants"
                        :key="participant.userId || participant.id"
                        class="project-participants-modal__participant"
                    >
                        <UserAvatar
                            class="project-participants-modal__avatar"
                            :user="participant"
                        />
                        <span class="project-participants-modal__name">{{ participant.fullname }}</span>
                    </div>
                </div>
            </div>

            <div class="project-participants-modal__footer">
                <button class="btn btn-secondary" type="button" @click="close()">Закрыть</button>
            </div>
        </template>
    </Modal>
</template>

<script>
import Modal from '@/components/shared/modal.vue';
import UserAvatar from '@/components/shared/user-avatar.vue';

export default {
    props: {
        curator: {
            type: Object,
            default: null,
        },
        participants: {
            type: Array,
            default: () => [],
        },
    },
    computed: {
        filteredParticipants(){
            return this.participants.sort((a, b) => a.fullname.localeCompare(b.fullname, 'ru'))
        }
    },
    components: {
        Modal,
        UserAvatar,
    },
};
</script>

<style lang="less" scoped>
    .project-participants-modal {
        padding: 16px 0 18px;

        &__divider {
            height: 0.5px;
            background-color: #e5e5e5;
        }

        &__footer {
            display: flex;
            justify-content: flex-end;
            width: 100%;
            padding: 14px 0 16px;
            border-top: 1px solid #e5e5e5;
        }

        &__section {
            margin-top: 18px;

            &:first-child {
                margin-top: 0;
            }
        }

        &__section-title {
            margin-bottom: 12px;
            color: #adaeb0;
            font-size: 13px;
            line-height: 18px;
        }

        &__participant {
            display: flex;
            align-items: center;
            margin-top: 10px;

            &:first-of-type {
                margin-top: 0;
            }
        }

        &__avatar {
            flex: 0 0 auto;
        }

        &__avatar--curator {
            border-color: #ff6442;
        }

        &__name {
            margin-left: 8px;
            color: #45474b;
            font-size: 14px;
            line-height: 20px;
        }
    }
</style>