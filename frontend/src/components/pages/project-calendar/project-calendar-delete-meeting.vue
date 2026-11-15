<template>
    <Modal size="sm">
        <template #header>Подтвердите удаление</template>

        <p>Отменить удаление будет невозможно!</p>

        <template #footer="{ close }">
            <button class="btn btn-secondary" @click="close()">Отмена</button>
            <button class="btn btn-danger" @click="remove(close)"><font-awesome-icon icon="trash" />Удалить</button>
        </template>
    </Modal>
</template>

<script>
import datasource from '../../../services/datasource';
import eventBus, { MEETING_DELETED } from '../../../services/event-bus';
import toaster from '../../../services/toaster';
import Modal from '../../shared/modal.vue';

export default {
    props: {
        meetingId: String,
    },
    methods: {
        remove: async function (close) {
            const vm = this;
            let deleted = false;
            try {
                await datasource.deleteEvent(vm.meetingId);
                deleted = true;
            }
            catch {
                toaster.error('Не удалось удалить');
            }

            if (deleted) {
                toaster.success('Встреча удалена');

                eventBus.emit(MEETING_DELETED, {
                    id: vm.meetingId,
                });

                if (close) {
                    close();
                }
            }
        },
    },
    components: {
        Modal,
    },
}
</script>