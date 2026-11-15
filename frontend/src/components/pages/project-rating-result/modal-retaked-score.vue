<template>
    <Modal size="sm">
        <template #header>Оценка за пересдачу</template>

        <Loader :isLoading="loading" :hasFailed="loadingFailed">
            <div class="mb-3">
                <label class="form-label">Оценка:</label>
                <GradeInput v-model="retakedGrade.score" />
            </div>

            <div>
                <label class="form-label">Комментарий:</label>
                <input type="text" v-model="retakedGrade.comment" />
            </div>
        </Loader>

        <template #footer="{ close }">
            <button class="btn btn-secondary" :disabled="saving" @click="close()">Отмена</button>
            <button class="btn btn-primary" :disabled="saving" @click="save(close)" v-if="!loading"><font-awesome-icon icon="save" />Сохранить</button>
        </template>
    </Modal>
</template>

<script>
import datasource from '../../../services/datasource';
import eventBus, { STUDENT_SCORE_RETAKED } from '../../../services/event-bus';
import toaster from '../../../services/toaster';
import { MESSAGE_SAVED, MESSAGE_NOT_SAVED } from '../../../constants/messages';

import GradeInput from '../../shared/grade_input.vue';
import Loader from '../../shared/loader.vue';
import Modal from '../../shared/modal.vue';

export default {
    props: {
        instanceId: String,
        studentId: String,
    },
    data: function () {
        return {
            loading: true,
            loadingFailed: false,
            saving: false,
            retakedGrade: {},
        };
    },
    methods: {
        onlyNumbers: function (e) {
            e = (e) || window.event;
            const charCode = (e.which) ? e.which : e.keyCode;
            if ((48 <= charCode) && (charCode <= 57)) {
                return true;
            } else {
                e.preventDefault();
            }
        },
        load: async function () {
            const vm = this;
            vm.loading = true;
            try {
                vm.retakedGrade = await datasource.getStudentRetakedScore(vm.instanceId, vm.studentId);
                vm.loadingFailed = false;
            }
            catch {
                vm.loadingFailed = true;
            }
            finally {
                vm.loading = false;
            }
        },
        save: async function (close) {
            const vm = this;
            vm.saving = true;
            let success = false;
            try {
                await datasource.setStudentRetakedScore(vm.instanceId, vm.studentId, {
                    score: vm.retakedGrade.score ? vm.retakedGrade.score : null,
                    comment: vm.retakedGrade.comment ? vm.retakedGrade.comment : null,
                });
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
                eventBus.emit(STUDENT_SCORE_RETAKED, {
                    instanceId: vm.instanceId,
                    studentId: vm.studentId,
                });

                if (close) {
                    close();
                }
            }
        },
    },
    created: function () {
        this.load();
    },
    watch: {
        instanceId: function () {
            this.load();
        },
        studentId: function () {
            this.load();
        },
    },
    components: {
        GradeInput,
        Loader,
        Modal,
    },
}
</script>