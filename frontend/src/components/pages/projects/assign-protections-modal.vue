<template>
    <Modal
        size="lg"
        :header-style="modalHeaderStyle"
        :body-style="{ padding: '0' }"
    >
        <template #header>{{ modalTitle }}</template>

        <template #default="{ close }">
            <div class="projects-assignment-modal">
                <div class="mb-3">
                    <label class="form-label">Описание</label>
                    <textarea
                        v-model="form.description"
                        placeholder="Описание защиты"
                        class="projects-assignment-modal__textarea"
                    ></textarea>
                </div>

                <div class="mb-3">
                    <label class="form-label">Формат проведения <Required /></label>
                    <select
                        class="custom-select"
                        v-model="form.format"
                        :style="!form.format && 'color:#292C3366'"
                    >
                        <option
                            :value="null"
                            disabled
                        >
                            Выберите формат
                        </option>
                        <option
                            style="color: #000;"
                            value="fullTime"
                        >
                            Очная
                        </option>
                        <option
                            style="color: #000;"
                            value="online"
                        >
                            Онлайн
                        </option>
                    </select>
                </div>

                <div class="mb-3">
                    <label class="form-label">Место <Required /></label>
                    <input
                        v-model="form.location"
                        type="text"
                        placeholder="Адрес проведения / ссылка на онлайн-конференцию"
                    />
                </div>

                <div class="projects-assignment-modal__row">
                    <div class="projects-assignment-modal__field">
                        <label class="form-label">Дата начала <Required /></label>
                        <datepicker
                            v-model="form.date"
                            :is-disable-for-meeting="true"
                        />
                    </div>

                    <div class="projects-assignment-modal__field">
                        <label class="form-label">Время начала и окончания <Required /></label>

                        <div class="projects-assignment-modal__time-range">
                            <timepicker
                                v-model="form.beginTime"
                                :isBeginning="true"
                                :beginningTime="form.beginTime"
                                :endingTime="form.endTime"
                            />

                            <span class="projects-assignment-modal__dash">-</span>

                            <timepicker
                                v-model="form.endTime"
                                :isEnding="true"
                                :beginningTime="form.beginTime"
                                :endingTime="form.endTime"
                            />
                        </div>
                    </div>
                </div>
            </div>

            <div class="projects-assignment-modal__footer">
                <button
                    class="btn btn-secondary"
                    type="button"
                    @click="close()"
                >
                    Отмена
                </button>
                <button
                    class="btn btn-primary"
                    type="button"
                    :disabled="saving"
                    @click="assign(close)"
                >
                    Назначить
                </button>
            </div>
        </template>
    </Modal>
</template>

<script>
    import datasource from '../../../services/datasource';
    import { errorHandler } from '../../../services/error_handler';
    import toaster from '../../../services/toaster';
    import { MESSAGE_SAVED, MESSAGE_NOT_SAVED } from '../../../constants/messages';
    import Modal from '../../shared/modal.vue';
    import Required from '../../shared/forms/required.vue';

    export default {
        props: {
            selectedProjectIds: {
                type: Array,
                default: () => [],
            },
        },
        emits: ['assigned'],
        data: function () {
            return {
                saving: false,
                form: {
                    description: '',
                    format: null,
                    location: '',
                    date: null,
                    beginTime: '08:00:00',
                    endTime: null,
                },
            };
        },
        computed: {
            modalTitle: function () {
                return this.selectedProjectIds.length === 1
                    ? 'Назначение защиты'
                    : 'Назначение защит';
            },
            modalHeaderStyle: function () {
                return {
                    margin: '0 25px',
                    padding: '20px 0 10px',
                };
            },
        },
        methods: {
            isFormValid: function () {
                return this.selectedProjectIds.length > 0
                    && !!this.form.format
                    && !!this.form.location.trim()
                    && !!this.form.date
                    && !!this.form.beginTime
                    && !!this.form.endTime;
            },
            assign: async function (close) {
                const vm = this;

                if (!vm.isFormValid()) {
                    toaster.error('Заполните все обязательные поля!');
                    return;
                }

                const dto = {
                    projectInstanceIds: [...vm.selectedProjectIds],
                    date: vm.form.date,
                    beginTime: vm.form.beginTime,
                    endTime: vm.form.endTime,
                    location: vm.form.location,
                    description: vm.form.description,
                    online: vm.form.format === 'online',
                };
                let success = false;

                vm.saving = true;

                try {
                    await datasource.createProtections(dto);
                    success = true;
                }
                catch (error) {
                    if (error.response?.status === 403) {
                        toaster.error('У вас нет прав доступа на внесение изменений в проект, обратитесь к главному куратору или РОПу проекта');
                    }
                    else {
                        toaster.error(errorHandler(error, MESSAGE_NOT_SAVED));
                    }
                }
                finally {
                    vm.saving = false;
                }

                if (!success) {
                    return;
                }

                toaster.success(MESSAGE_SAVED);
                vm.$emit('assigned', {
                    projectIds: vm.selectedProjectIds,
                    protection: { ...vm.form },
                });

                close();
            },
        },
        components: {
            Modal,
            Required,
        },
    };
</script>

<style lang="less" scoped>
.projects-assignment-modal {
    padding: 25px 25px 16px;
}

.projects-assignment-modal__textarea {
    min-height: 102px;
}

.projects-assignment-modal__row {
    display: grid;
    grid-template-columns: 1fr 1fr;
    align-items: end;
    gap: 16px;
}

.projects-assignment-modal__field {
    display: flex;
    flex-direction: column;
}

.projects-assignment-modal__time-range {
    display: grid;
    grid-template-columns: 1fr 24px 1fr;
    align-items: center;
    gap: 8px;
}

.projects-assignment-modal__dash {
    text-align: center;
}

.projects-assignment-modal__footer {
    display: flex;
    justify-content: flex-end;
    gap: 8px;
    margin: 0 25px;
    padding: 16px 0 18px;
    border-top: 1px solid #e9eaea;
}

.projects-assignment-modal__field :deep(.mx-datepicker),
.projects-assignment-modal__time-range :deep(.mx-datepicker) {
    width: 100%;
}

@media (width <= 768px) {
    .projects-assignment-modal__row {
        grid-template-columns: 1fr;
    }
}
</style>
