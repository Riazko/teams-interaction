<template>
    <Modal size="md">
        <template #header>Удаление сообщения</template>

        <div class="d-flex justify-content-between align-items-center mb-3">
            <div class="d-flex justify-content-start align-items-center gap-2">
                <UserAvatar :user="message.author" />
                <strong>{{ message.author.fullname }}</strong>
            </div>
            <div>
                <small>{{ formatDate(message.createdAt) }} в {{ formatTime(message.createdAt) }}</small>
            </div>
        </div>

        <div>
            <p>{{ shortText }}</p>
        </div>

        <template #footer="{ close }">
            <button class="btn btn-secondary" @click="close()">Отмена</button>
            <button type="button" class="btn btn-danger" @click="deleteMessage(close)"><font-awesome-icon icon="trash" />Удалить</button>
        </template>
    </Modal>
</template>

<script>
import _ from 'lodash';
import datasource from '../../../services/datasource';
import dateutils, { DATE_FORMAT_LONG, TIME_FORMAT_SHORT } from '../../../services/dateutils';
import eventBus, { MESSAGE_DELETED } from '../../../services/event-bus';
import toaster from '../../../services/toaster';
import Modal from '../../shared/modal.vue';
import UserAvatar from '../../shared/user-avatar.vue';

export default {
    props: {
        message: Object,
    },
    computed: {
        shortText: vm => _.truncate(vm.message.message, {
            'length': 300,
            'separator': ' ',
        }),
    },
    methods: {
        formatDate: function (value) {
            return dateutils.formatIsoDateTime(value, DATE_FORMAT_LONG);
        },
        formatTime: function (value) {
            return dateutils.formatIsoDateTime(value, TIME_FORMAT_SHORT);
        },
        deleteMessage: async function (close) {
            const vm = this;
            let isSuccess = false;
            try {
                await datasource.deleteDiscussionMessage(vm.message.id);
                isSuccess = true;
            }
            catch {
                toaster.error('Не удалось удалить');
            }

            if (isSuccess) {
                eventBus.emit(MESSAGE_DELETED);

                if (close) {
                    close();
                }
            }
        },
    },
    components: {
        Modal,
        UserAvatar,
    },
}
</script>