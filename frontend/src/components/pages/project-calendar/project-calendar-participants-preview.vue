<template>
    <div class="participants-preview">
        <UserAvatar
            v-if="curator"
            :class="{'participants-preview-curator': isMarginAfterCurator}"
            :user="curator"
            :highlight="true"
            v-tooltip:top="curator.fullname"
        />

        <UserAvatar
            v-for="participant in displayedParticipants"
            :key="participant.userId || participant.id"
            :user="participant"
            v-tooltip:top="participant.fullname"
        />

        <div
            v-if="hiddenParticipantsCount"
            class="participants-preview-more"
            :class="{ 'participants-preview-more--clickable': canOpenParticipantsModal }"
            :title="`Ещё участников: ${hiddenParticipantsCount}`"
            :role="canOpenParticipantsModal ? 'button' : null"
            :tabindex="canOpenParticipantsModal ? 0 : null"
            @click="openParticipantsModal"
            @keydown.enter="openParticipantsModal"
            @keydown.space.prevent="openParticipantsModal"
        >
            +{{ hiddenParticipantsCount }}
        </div>
    </div>
</template>

<script>
    import UserAvatar from '../../shared/user-avatar.vue';
    import ProjectCalendarParticipantsModal from './project-calendar-participants-modal.vue';

    const MAX_PARTICIPANT_CIRCLES = 3;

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
            openModalOnMoreClick: {
                type: Boolean,
                default: false,
            },
            isMarginAfterCurator: {
                type: Boolean,
                default: true,
            },
        },
        computed: {
            displayedParticipants: function () {
                const limit = this.participants.length > MAX_PARTICIPANT_CIRCLES
                    ? MAX_PARTICIPANT_CIRCLES - 1
                    : MAX_PARTICIPANT_CIRCLES;

                return this.participants.slice(0, limit);
            },
            hiddenParticipantsCount: function () {
                return this.participants.length - this.displayedParticipants.length;
            },
            canOpenParticipantsModal: function () {
                return this.openModalOnMoreClick && this.hiddenParticipantsCount > 0;
            },
        },
        methods: {
            openParticipantsModal: function () {
                if (!this.canOpenParticipantsModal) {
                    return;
                }

                this.$modals.open(ProjectCalendarParticipantsModal, {
                    curator: this.curator,
                    participants: this.participants,
                });
            },
        },
        components: {
            UserAvatar,
        },
    }
</script>

<style lang="less" scoped>
    .participants-preview {
        display: flex;
        align-items: center;
        gap: 5px;

        &-curator {
            margin-right: 5px;
        }

        &-more {
            display: flex;
            justify-content: center;
            align-items: center;
            width: 30px;
            height: 30px;
            border-radius: 50%;
            background-color: #f38e36;
            color: #fff;
            font-size: 13px;
            line-height: 1;

            &--clickable {
                cursor: pointer;
            }
        }
    }
</style>