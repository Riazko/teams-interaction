<template>
    <div>
        <PageTitle title="Обсуждение" />

        <Loader :isLoading="loading" :hasFailed="loadingFailed">
            <Card class="mb-2" v-if="canCreate">
                <div class="d-flex justify-content-between align-items-center gap-3">
                    <UserAvatar :user="user" />
                    <textarea
                        ref="text"
                        rows="1"
                        placeholder="Добавить комментарий"
                        @change="resize"
                        @cut="delayedResize"
                        @paste="delayedResize"
                        @drop="delayedResize"
                        @keyup="delayedResize"
                        v-model="newMessageText"
                    ></textarea>
                </div>
                <div class="d-flex justify-content-end align-items-center mt-2" v-if="newMessageText">
                    <button class="btn btn-outline-primary btn-xs" @click="addMessage()">Отправить</button>
                </div>
            </Card>

            <Card class="mb-2" v-for="message in messages" :key="message.id">
                <DiscussionMessage :instanceId="instanceId" :canReply="canCreate" :message="message" />
            </Card>

            <Alert type="info" v-if="messages.length === 0">Обсуждения отсутствуют</Alert>
        </Loader>
    </div>
</template>

<script>
import { mapStores } from 'pinia';

import { useUserStore } from '../../../stores/user-store';
import { useWorkspaceStore } from '../../../stores/workspace-store';
import datasource from '../../../services/datasource';
import eventBus, { MESSAGE_CREATED, MESSAGE_DELETED } from '../../../services/event-bus';
import toaster from '../../../services/toaster';

import Alert from '../../shared/alert.vue';
import Card from '../../shared/card.vue';
import DiscussionMessage from './project-discussion-message.vue';
import Loader from '../../shared/loader.vue';
import PageTitle from '../../shared/page-title.vue';
import UserAvatar from '../../shared/user-avatar.vue';

export default {
    props: {
        workspaceId: String,
    },
    data: function () {
        return {
            newMessageText: null,
            loading: true,
            loadingFailed: false,
            messages: [],
        };
    },
    computed: {
        ...mapStores(useUserStore, useWorkspaceStore),
        instanceId: vm => vm.workspaceId,
        user: vm => vm.userStore.user.person,
        canCreate: vm => vm.workspaceStore.permissions.canCreateMessage || false,
    },
    methods: {
        load: async function () {
            const vm = this;
            vm.loading = true;
            try {
                vm.messages = await datasource.getDiscussionMessages(vm.instanceId);
                vm.loadingFailed = false;
            }
            catch {
                vm.loadingFailed = true;
                toaster.error('Не удалось получить данные');
            }
            finally {
                vm.loading = false;
            };
        },
        addMessage: async function () {
            const vm = this;
            let isSuccess = false;
            try {
                await datasource.createDiscussionMessage(vm.instanceId, {
                    message: vm.newMessageText,
                });
                isSuccess = true;
            }
            catch {
                toaster.error('Не удалось отправить сообщение');
            }

            if (isSuccess) {
                vm.newMessageText = null;
                vm.load();
            }
        },
        resize: function () {
            const textarea = this.$refs.text;
            if (textarea) {
                this.$refs.text.style.height = 'auto';
                this.$refs.text.style.height = `${this.$refs.text.scrollHeight}px`;
            }
        },
        delayedResize: function () {
            const vm = this;
            window.setTimeout(vm.resize, 0);
        },
    },
    created: function () {
        const vm = this;

        vm.load();

        eventBus.on(MESSAGE_CREATED, function () {
            vm.load();
        });
        eventBus.on(MESSAGE_DELETED, function () {
            vm.load();
        });
    },
    watch: {
        projectId: function () {
            this.load();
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
        Alert,
        Card,
        DiscussionMessage,
        Loader,
        PageTitle,
        UserAvatar,
    },
}
</script>

<style scoped>
    textarea {
        resize: none;
        overflow: hidden;
        width: 100%;
        min-height: calc(2.394rem + 2px);
        padding: 0.5rem 0.875rem;
    }
</style>