<template>
    <Modal size="sm">
        <template #header>Создание отчетного периода</template>

        <div class="mb-2">
            <label class="form-label">Учебный год</label>
            <input type="text" v-model="period.eduYear" />
            <p class="form-text text-body-secondary">Указывается начальный год, то есть, для 2022/2023 учебного года следует указывать 2022</p>
        </div>
        <div class="mb-2">
            <label class="form-label">Семестр</label>
            <select class="custom-select" v-model="period.eduTerm">
                <option disabled selected :value="null">Не выбран</option>
                <option :value="1">Осенний</option>
                <option :value="2">Весенний</option>
            </select>
        </div>

        <template #footer="{ close }">
            <button class="btn btn-secondary" @click="close()">Отмена</button>
            <button class="btn btn-primary" :disabled="saving" @click="save(close)"><font-awesome-icon icon="save" />Сохранить</button>
        </template>
    </Modal>
</template>

<script>
import datasource from '../../../services/datasource';
import eventBus, { PERIOD_CREATED } from '../../../services/event-bus';
import toaster from '../../../services/toaster';
import { MESSAGE_SAVED, MESSAGE_NOT_SAVED } from '../../../constants/messages';
import Modal from '../../shared/modal.vue';

export default {
    data: function () {
        return {
            saving: false,
            period: {},
        };
    },
    methods: {
        save: async function (close) {
            const vm = this;
            vm.saving = true;
            let success = false;
            try {
                await datasource.createEduPeriod(vm.period);
                success = true;
            }
            catch {
                toaster.error(MESSAGE_NOT_SAVED);
            }
            finally {
                vm.saving = false;
            }

            if (success) {
                toaster.success(MESSAGE_SAVED);
                eventBus.emit(PERIOD_CREATED, {
                    eduYear: vm.period.eduYear,
                    eduTerm: vm.period.eduTerm,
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