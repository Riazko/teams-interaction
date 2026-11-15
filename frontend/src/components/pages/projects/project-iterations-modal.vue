<template>
    <Modal
        size="md"
        :header-style="{ margin: '0 25px', padding: '20px 0 10px' }"
        :body-style="{ padding: '24px 25px' }"
        :footer-style="{ margin: '0 25px', padding: '12px 0' }"
    >
        <template #header>Итерации</template>

        <div
            v-if="loading"
            class="project-iterations-modal__loading"
        >
            <Spinner />
        </div>

        <Alert
            v-else-if="errorMessage"
            type="danger"
        >
            {{ errorMessage }}
        </Alert>

        <p
            v-else-if="iterations.length === 0"
            class="project-iterations-modal__empty"
        >
            Итерации не назначены
        </p>

        <div
            v-else
            class="project-iterations-modal__list"
        >
            <article
                v-for="iteration in iterations"
                :key="iteration.id"
                class="project-iterations-modal__iteration"
            >
                <h5 class="project-iterations-modal__title">{{ iteration.title }}</h5>

                <p class="project-iterations-modal__period">
                    <span class="project-iterations-modal__period-label">Период итерации:</span>
                    <span class="project-iterations-modal__period-value">{{ formatPeriod(iteration) }}</span>
                </p>

                <p
                    v-if="iteration.description"
                    class="project-iterations-modal__description"
                >
                    {{ iteration.description }}
                </p>
            </article>
        </div>

        <template #footer="{ close }">
            <button
                class="btn btn-secondary"
                type="button"
                @click="close()"
            >
                Закрыть
            </button>
        </template>
    </Modal>
</template>

<script>
    import datasource from '../../../services/datasource';
    import dateutils, { DATE_FORMAT_SHORT } from '../../../services/dateutils';
    import { errorHandler } from '../../../services/error_handler';

    import Alert from '../../shared/alert.vue';
    import Modal from '../../shared/modal.vue';
    import Spinner from '../../shared/spinner.vue';

    export default {
        props: {
            instanceId: {
                type: [String, Number],
                required: true,
            },
        },
        data: function () {
            return {
                iterations: [],
                loading: true,
                errorMessage: '',
            };
        },
        methods: {
            loadIterations: async function () {
                this.loading = true;
                this.errorMessage = '';

                try {
                    this.iterations = await datasource.getIterations(this.instanceId);
                }
                catch (error) {
                    this.iterations = [];
                    this.errorMessage = errorHandler(error, 'Не удалось загрузить итерации');
                }
                finally {
                    this.loading = false;
                }
            },
            formatPeriod: function (iteration) {
                const beginning = this.formatDate(iteration.livePeriod?.beginning);
                const ending = this.formatDate(iteration.livePeriod?.ending);

                if (!beginning || !ending) {
                    return '—';
                }

                return `${beginning} — ${ending}`;
            },
            formatDate: function (value) {
                return dateutils.formatIsoDateTime(value, DATE_FORMAT_SHORT);
            },
        },
        created: function () {
            this.loadIterations();
        },
        components: {
            Alert,
            Modal,
            Spinner,
        },
    };
</script>

<style lang="less" scoped>
    .project-iterations-modal__loading {
        display: flex;
        justify-content: center;
        padding: 40px 0;
    }

    .project-iterations-modal__empty {
        margin: 0;
        color: #787c85;
    }

    .project-iterations-modal__list {
        max-height: 65vh;
        overflow-y: auto;
    }

    .project-iterations-modal__iteration {
        padding: 18px 0;
        border-bottom: 1px solid #ebebeb;

        &:first-child {
            padding-top: 0;
        }

        &:last-child {
            padding-bottom: 0;
            border-bottom: 0;
        }
    }

    .project-iterations-modal__title {
        margin: 0 0 12px;
        color: #45474b;
        font-size: 16px;
        font-weight: 500;
        line-height: 22px;
    }

    .project-iterations-modal__period {
        display: flex;
        gap: 10px;
        margin: 0 0 12px;
        color: #45474b;
        font-size: 14px;
        line-height: 20px;
    }

    .project-iterations-modal__period-label {
        color: #adaeb0;
    }

    .project-iterations-modal__period-value {
        font-weight: 500;
    }

    .project-iterations-modal__description {
        margin: 0;
        color: #45474b;
        font-size: 14px;
        line-height: 20px;
        white-space: pre-wrap;
    }
</style>
