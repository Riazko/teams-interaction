<template>
    <div class="row">
        <div class="col-xl-12">
            <h2 class="mb-2">Мониторинг и управление</h2>
        </div>

        <div class="col-xl-4 col-lg-6 col-md-12 mb-2">
            <Card>
                <template #header>
                    <h4>Обновление</h4>
                </template>

                <div class="row mb-2">
                    <div class="col-xl-6 col-lg-12">
                        <label>Учебный год <input type="text" v-model="period.year" /></label>
                    </div>
                    <div class="col-xl-6 col-lg-12">
                        <label>Семестр
                            <select class="custom-select" v-model="period.term">
                                <option disabled selected :value="null">Не выбран</option>
                                <option :value="1">Осенний</option>
                                <option :value="2">Весенний</option>
                            </select>
                        </label>
                    </div>
                </div>

                <div>
                    <p>Обновить:</p>
                    <div class="d-flex gap-1">
                        <button class="btn btn-primary" :disabled="!canStartImport" @click="syncProjects()">проекты</button>
                        <button class="btn btn-primary" :disabled="!canStartImport" @click="syncTeams()">команды</button>
                        <button class="btn btn-primary" @click="indexCatalogue()">каталог проектов</button>
                    </div>
                </div>
            </Card>
        </div>

        <div class="col-xl-4 col-lg-6 col-md-12 mb-2">
            <Card>
                <template #header>
                    <h4>Периодические задачи</h4>
                </template>

                <p class="mb-1"><strong>Не нажимайте, если не уверены в правильности Ваших действий!</strong></p>
                <p class="mb-1">Эта кнопка сгенерирует событие наступления нового дня, что приведет к запуску различных ежедневных задач</p>
                <p class="mb-2">Например, будут повторно высланы оповещения в телеграм-бот участникам, не оценившим итерацию</p>
                <button class="btn btn-danger" @click="runDailyJob()">Запуск ежедневной задачи</button>
            </Card>
        </div>

        <div class="col-xl-2 col-lg-3 col-md-4 mb-2">
            <Card>
                <template #header>
                    <h4>Проверка UI-компонентов</h4>
                </template>

                <button class="btn btn-primary" @click="testToast()">Показать тестовые уведомления</button>
            </Card>
        </div>
    </div>
</template>

<script>
import datasource from '../../../services/datasource';
import toaster from '../../../services/toaster';
import Card from '../../shared/card.vue';
import Loader from '../../shared/loader.vue';

export default {
    data: function () {
        return {
            loading: true,
            loadingFailed: false,
            cacheStat: null,
            period: {},
        };
    },
    computed: {
        canStartImport: vm => !!(vm.period && vm.period.year && vm.period.term),
    },
    methods: {
        load: async function () {
            const vm = this;
            vm.loading = true;
            try {
                vm.cacheStat = await datasource.getPermissionsCacheStat();
                vm.loadingFailed = false;
            }
            catch {
                vm.loadingFailed = true;
            }
            finally {
                vm.loading = false;
            }
        },
        syncProjects: async function () {
            let success = false;
            try {
                await datasource.syncProjects(this.period.year, this.period.term);
                success = true;
            }
            catch (e) {
                console.error(e);
                toaster.error('Не удалось запустить импорт данных');
            }

            if (success) {
                toaster.success('Импорт запущен');
            }
        },
        syncTeams: async function () {
            let success = false;
            try {
                await datasource.syncTeams(this.period.year, this.period.term);
                success = true;
            }
            catch (e) {
                console.error(e);
                toaster.error('Не удалось запустить импорт данных');
            }

            if (success) {
                toaster.success('Импорт запущен');
            }
        },
        indexCatalogue: async function () {
            let success = false;
            try {
                await datasource.indexCatalogue();
                success = true;
            }
            catch {
                toaster.error('Не удалось запустить индексацию данных');
            }

            if (success) {
                toaster.success('Индексация запущена');
            }
        },
        runDailyJob: async function () {
            try {
                await datasource.runDailyJob();
                toaster.success('Выполнено');
            }
            catch {
                toaster.error('Ошибка');
            }
        },
        testToast: function () {
            setTimeout(function () {
                toaster.info('Текст сообщения');
                setTimeout(function () {
                    toaster.success('Текст сообщения');
                    setTimeout(function () {
                        toaster.warning('Текст сообщения');
                        setTimeout(function () {
                            toaster.error('Текст сообщения');
                        }, 250);
                    }, 250);
                }, 250);
            }, 250);
        },
    },
    created: function () {
        this.load();
    },
    components: {
        Card,
        Loader,
    },
}
</script>