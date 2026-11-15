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
                    <label class="form-label">Название итерации <Required /></label>
                    <input
                        v-model="form.title"
                        type="text"
                        placeholder="Введите название"
                    />
                </div>

                <div class="mb-3">
                    <label class="form-label">Описание</label>
                    <textarea
                        v-model="form.description"
                        placeholder="Описание итерации"
                        class="projects-assignment-modal__textarea"
                    ></textarea>
                </div>

                <div class="projects-assignment-modal__row">
                    <div class="projects-assignment-modal__field">
                        <label class="form-label">Дата начала <Required /></label>
                        <datepicker
                            v-model="form.beginning"
                            :isDisable="true"
                            :disable-past-dates="true"
                            :iteration="form"
                            :isBeginning="true"
                        />
                    </div>

                    <div class="projects-assignment-modal__field">
                        <label class="form-label">Дата окончания <Required /></label>
                        <datepicker
                            v-model="form.ending"
                            :isDisable="true"
                            :disable-past-dates="true"
                            :iteration="form"
                            :isEnding="true"
                        />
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
                    title: '',
                    description: '',
                    beginning: null,
                    ending: null,
                },
            };
        },
        computed: {
            modalTitle: function () {
                return this.selectedProjectIds.length === 1
                    ? 'Назначение итерации'
                    : 'Назначение итераций';
            },
            modalHeaderStyle: function () {
                return {
                    margin: '0 25px',
                    padding: '20px 0 10px',
                };
            },
        },
        methods: {
            assign: async function (close) {
                const vm = this;
                const dto = {
                    projectInstanceIds: [...vm.selectedProjectIds],
                    ...vm.form,
                };
                let success = false;

                vm.saving = true;

                try {
                    await datasource.createIterations(dto);
                    success = true;
                }
                catch (error) {
                    toaster.error(errorHandler(error, MESSAGE_NOT_SAVED));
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
                    iteration: { ...vm.form },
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

.projects-assignment-modal__field :deep(.mx-datepicker) {
    width: 100%;
}

.projects-assignment-modal__footer {
    display: flex;
    justify-content: flex-end;
    gap: 8px;
    margin: 0 25px;
    padding: 16px 0 18px;
    border-top: 1px solid #e9eaea;
}

@media (width <= 768px) {
    .projects-assignment-modal__row {
        grid-template-columns: 1fr;
    }
}
</style>
