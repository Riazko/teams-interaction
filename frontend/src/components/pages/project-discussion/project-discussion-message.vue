<template>
    <div class="d-flex justify-content-start align-items-start gap-3">
        <UserAvatar :user="message.author" />

        <section class="discussion-content pt-1" style="width: 100%;">
            <div class="d-flex justify-content-between align-items-center mb-2">
                <strong>{{ message.author.fullname }}</strong>
                <small class="text-body-secondary">{{ formatDate(message.createdAt) }} в {{ formatTime(message.createdAt) }}</small>
            </div>

            <div class="mb-2">{{ message.message }}</div>

            <div class="d-flex justify-content-start align-items-center gap-2">
                <button class="btn btn-outline-success btn-xs" :class="{ answerActive: answerShown }" @click="answerShown = !answerShown" v-if="canReply">{{ answerShown ? 'Отменить ответ' : 'Ответить' }}</button>
                <button class="btn btn-outline-danger btn-xs" @click="deleteMessage()" v-if="message.isThisMyComment">Удалить</button>
            </div>

            <div class="thread-answer" v-if="answerShown">
                <textarea
                    class="mt-3 new-comment"
                    rows="1"
                    ref="text"
                    placeholder="Добавить ответ"
                    v-model="newMessageText"
                    @change="resize"
                    @cut="delayedResize"
                    @paste="delayedResize"
                    @drop="delayedResize"
                    @keyup="delayedResize"
                ></textarea>
                <div class="d-flex justify-content-end mt-3">
                    <button class="btn btn-outline-primary btn-xs" @click="createMessage()" v-if="newMessageText">Отправить</button>
                </div>
            </div>

            <div v-if="message.replies">
                <ProjectDiscussionMessage class="mt-3 pt-3 answer" v-for="reply in message.replies" :key="reply.id" :instanceId="instanceId" :message="reply" :canReply="canReply" />
            </div>
        </section>
    </div>
</template>

<script>
import datasource from '../../../services/datasource';
import dateutils, { DATE_FORMAT_LONG, TIME_FORMAT_SHORT } from '../../../services/dateutils';
import eventBus, { MESSAGE_CREATED } from '../../../services/event-bus';
import toaster from '../../../services/toaster';
import DeleteMessageModal from './project-discussion-message-delete.vue';
import ProjectDiscussionMessage from './project-discussion-message.vue';
import UserAvatar from '../../shared/user-avatar.vue';

export default {
    name: 'ProjectDiscussionMessage',
    props: {
        instanceId: String,
        message: Object,
        canReply: Boolean,
    },
    data: function () {
        return {
            newMessageText: null,
            answerShown: false,
        };
    },
    methods: {
        createMessage: async function () {
            const vm = this;
            let isSuccess = false;
            try {
                await datasource.createDiscussionMessage(vm.instanceId, {
                    parentMessageId: vm.message.id,
                    message: vm.newMessageText,
                });
                isSuccess = true;
            }
            catch {
                toaster.error('Не удалось отправить сообщение');
            }

            if (isSuccess) {
                vm.newMessageText = null;
                vm.answerShown = false;
                eventBus.emit(MESSAGE_CREATED);
            }
        },
        deleteMessage: async function () {
            const vm = this;

            vm.$modals.open(DeleteMessageModal, {
                message: vm.message,
            });
        },
        resize: function () {
            if (this.answerShown) {
                this.$refs.text.style.height = 'auto';
                this.$refs.text.style.height = `${this.$refs.text.scrollHeight}px`;
            }
        },
        delayedResize: function () {
            const vm = this;
            window.setTimeout(vm.resize, 0);
        },
        formatDate: function (value) {
            return dateutils.formatIsoDateTime(value, DATE_FORMAT_LONG);
        },
        formatTime: function (value) {
            return dateutils.formatIsoDateTime(value, TIME_FORMAT_SHORT);
        },
    },
    mounted: function () {
        const vm = this;
        vm.resize();
        window.addEventListener("resize", vm.resize);
    },
    unmounted: function () {
        const vm = this;
        window.removeEventListener("resize", vm.resize);
    },
    components: {
        ProjectDiscussionMessage,
        UserAvatar,
    },
}
</script>

<style lang="less" scoped>
    @import url("@/styles/rules.less");

    .new-comment {
        min-height: calc(2.394rem + 2px);
        overflow: hidden;
        resize: none;
        width: 100%;
    }

    .answer {
        border-top: 1px solid rgb(24 28 33 / 10%);
    }

    @media @mobile-version {
        .discussion-content {
            margin-left: 10px !important;
            width: calc(100% - 40px) !important;
        }
    }
</style>