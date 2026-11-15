<template>
    <div>
        <PageTitle title="Накопительная итоговая оценка">
            <div class="d-flex justify-content-between align-items-center gap-2">
                <button class="btn btn-primary" @click="closeScoring()" v-if="(!isAdmin || isCurator) && status.canCloseScoring"><font-awesome-icon icon="lock" />Завершить период оценивания</button>
                <button class="btn btn-primary" @click="openScoring()" v-if="(isAdmin || (isCurator && isAdmin)) && status.isScoringClosed"><font-awesome-icon icon="lock-open" />Отменить закрытие периода оценивания</button>
                <button class="btn btn-primary" @click="redirectToNewPage()" v-if="status.canSetExpertsScore"><font-awesome-icon icon="star" />Поставить сводную оценку экспертной комиссии</button>
                <button class="btn btn-primary" @click="downloadProtocol()" v-if="status.canDownloadProtocol"><font-awesome-icon icon="file-export" />Скачать протокол</button>
                <button class="btn btn-danger" @click="redirectToNewPage()" v-if="status.canCompleteProject"><font-awesome-icon icon="lock" />Закрыть ведомость</button>
                <button class="btn btn-danger" @click="redirectToNewPage()" v-if="status.canUncompleteProject"><font-awesome-icon icon="lock-open" />Отменить завершение проекта</button>
            </div>
        </PageTitle>

        <MessageForExperts class="mb-2" v-if="isExpert" />
        <EstimationRules class="mb-2" v-else />

        <Card class="mb-2 rating__warning" v-if="expertise && expertise.no_mark_users">
            <h4 class="rating__warning-text">Для расчета СОЭК не проставили свою оценку:</h4>
            <ul class="rating__ul">
                <li v-for="(name, index) in expertise.no_mark_users" :key="index">{{ name }}</li>
            </ul>
            <p>Вы можете поставить оценку вручную и загрузить протокол.</p>
        </Card>

        <Loader :isLoading="loading" :hasFailed="loadingFailed">
            <Card v-if="results">
                <ul class="mb-3">
                    <li v-for="(iteration, index) in iterations" :key="iteration.id"><strong>Итерация {{ index + 1 }}:</strong> {{ getIterationStatusTitle(iteration.status) }}</li>
                </ul>
                <Scrollable :horizontal="true">
                    <table>
                        <thead>
                            <tr>
                                <th rowspan="2"></th>
                                <th class="text-center" :colspan="iterations.length" v-if="0 < iterations.length">Итерации</th>
                                <th class="text-center" rowspan="2">По всем<br />итерациям</th>
                                <th class="text-center" rowspan="2">Коэффициент<br />участия</th>
                                <th class="text-center" rowspan="2">Сводная<br />оценка<br />экспертной<br />комиссии</th>
                                <th class="text-center" rowspan="2">Итог</th>
                                <th class="text-center" rowspan="2" v-if="isProjectCompleted">Пересдача</th>
                            </tr>
                            <tr>
                                <th class="text-center" v-for="(iteration, index) in iterations" :key="iteration.id">{{ index + 1 }}</th>
                            </tr>
                        </thead>
                        <tbody v-for="thematicGroup in thematicGroups" :key="thematicGroup.id">
                            <tr v-if="1 < thematicGroups.length">
                                <th class="text-center" :colspan="5 + iterations.length + (isProjectCompleted ? 1 : 0)">{{ thematicGroup.title }}</th>
                            </tr>
                            <!-- Куратор -->
                            <tr v-if="thematicGroup.curator">
                                <td><strong>Куратор:</strong> {{ thematicGroup.curator.fullname }}</td>
                                <td class="text-center" v-for="(score, i) in thematicGroup.curator.iterationScores" :key="i">{{ score }}</td>
                                <td class="text-center">{{ thematicGroup.curator.totalScore }}</td>
                                <th></th>
                                <th></th>
                                <td class="text-center">{{ thematicGroup.curator.finalScore }}</td>
                                <th class="text-center" v-if="isProjectCompleted"></th>
                            </tr>
                            <!-- Студенты -->
                            <tr v-for="(student, row) in thematicGroup.students" :key="student.id">
                                <td>{{ student.fullname }}</td>
                                <td
                                    v-for="item in student.iterationScores"
                                    :key="item.iterationId"
                                    v-text="item.score"
                                    :style="getStyleForScoreCell(item.isMutualScoreIgnored)"
                                    :title="getTitleForScoreCell(item.isMutualScoreIgnored)"
                                    class="text-center"
                                ></td>
                                <td class="text-center">{{ student.totalScore }}</td>
                                <td class="text-center">{{ student.coefficient }}</td>

                                <td class="text-center" :rowspan="students.length" v-if="hasExpertsScore && (curators.length === 0) && (row === 0)">{{ expertsScore }}</td>

                                <td class="text-center" v-if="!hasExpertsScore">{{ student.expertsScore }}</td>

                                <td class="text-center">{{ student.finalScore }}<template v-if="isAdmin && student.brsScore !== null && (student.finalScore !== student.brsScore)"> (было: {{ student.brsScore !== null ? student.brsScore : 'null' }})</template></td>
                                <td class="text-center pointer" @click="openRetakeScoreModal(student.id)" v-if="isProjectCompleted">
                                    <template v-if="student.retakedScore !== null">{{ student.retakedScore }}</template>
                                    <template v-else>-</template>
                                </td>
                            </tr>
                        </tbody>
                    </table>
                </Scrollable>
            </Card>
        </Loader>
    </div>
</template>

<script>
import _ from 'lodash';
import { mapStores } from 'pinia';

import { useUserStore } from '../../../stores/user-store';
import { useWorkspaceStore } from '../../../stores/workspace-store';
import datasource from '../../../services/datasource';
import eventBus, { PROJECT_STATE_CHANGED, EXPERT_SCORE_CHANGED, STUDENT_SCORE_RETAKED } from '../../../services/event-bus';
import navigation from '../../../routing/navigation';
import toaster from '../../../services/toaster';

import Card from '../../shared/card.vue';
import EstimationRules from '../../shared/estimation-rules.vue';
import Loader from '../../shared/loader.vue';
import PageTitle from '../../shared/page-title.vue';
import Scrollable from '../../shared/scrollable.vue';

import MessageForExperts from './message-for-experts.vue';
import CloseScoringModal from './modal-close-scoring.vue';
import RetakedScoreModal from './modal-retaked-score.vue';
import DownloadProtocolModal from './modal-download-protocol.vue';

export default {
    props: {
        workspaceId: String,
    },
    data: function() {
        return {
            loading: true,
            loadingFailed: false,
            results: {}, // полный DTO ответа сервера
            curators: [],
            project: null,
            expertise: null,
            protocol: null,
            show_curator_can_finish_estimation: false,
            mutualScoreIgnoredHint: 'взаимная оценка студента за итерацию стала равна нулю, потому что участник не оценил в срок всех членов команды',
        };
    },
    computed: {
        ...mapStores(useUserStore, useWorkspaceStore),
        instanceId: vm => vm.workspaceId,
        isAdmin: vm => vm.userStore.user && vm.userStore.user.roles && vm.userStore.user.roles.isAdmin,
        isExpert: vm => vm.workspaceStore.permissions.isExpert,
        isCurator: vm => vm.userStore.user && vm.userStore.user.roles && vm.userStore.user.roles.isCurator,
        status: vm => vm.results.status || {},
        isProjectCompleted: vm => vm.status.isProjectCompleted || false,
        expertsScore: vm => _.isUndefined(vm.results.expertsScore) ? null : vm.results.expertsScore,
        hasExpertsScore: vm => vm.expertsScore !== null,
        iterations: vm => vm.results.iterations || [],
        students: vm => vm.results.students || [],
        thematicGroups: vm => vm.results.thematicGroups || [],
        routerLinkTo: vm => navigation.getRouterLinkToEstimationReportPage(vm.workspaceId),
    },
    methods: {
        redirectToNewPage: function () {
            this.$router.push(navigation.getRouterLinkToEstimationReportPage(this.instanceId));
        },
        getStyleForScoreCell: function (isMutualScoreIgnored) {
            return {
                'background-color': isMutualScoreIgnored ? '#d9534f2b' : 'inherited',
            };
        },
        getTitleForScoreCell: function (isMutualScoreIgnored) {
            return isMutualScoreIgnored ? 'взаимная оценка студента за итерацию стала равна нулю, потому что участник не оценил в срок всех членов команды' : '';
        },
        load: async function () {
            const vm = this;
            vm.loading = true;
            try {
                vm.results = await datasource.getResult(vm.instanceId);
                vm.loadingFailed = false;
            }
            catch {
                vm.loadingFailed = true;
            }
            finally {
                vm.loading = false;
            }
        },
        downloadProtocol: async function () {
            const vm = this;
            if (vm.status.hasLegacyExpertsScores) {
                vm.$modals.open(DownloadProtocolModal, {
                    instanceId: vm.instanceId,
                });
            } else {
                await datasource.downloadProjectInstanceProtocol(vm.instanceId);
            }
        },
        closeScoring: async function () {
            this.$modals.open(CloseScoringModal, {
                instanceId: this.instanceId,
            });
        },
        openScoring: async function () {
            const vm = this;
            let success = false;
            try {
                await datasource.openGrading(vm.instanceId);
                success = true;
            }
            catch (e) {
                if (e.response) {
                    toaster.error(e.response.data.message);
                } else {
                    toaster.error('Не удалось выполнить');
                }
            }

            if (success) {
                eventBus.emit(PROJECT_STATE_CHANGED);
                toaster.success('Успешно выполнено');
            }
        },
        openRetakeScoreModal: function (studentId) {
            this.$modals.open(RetakedScoreModal, {
                instanceId: this.instanceId,
                studentId: studentId,
            });
        },
        getIterationStatusTitle: function (status) {
            if (status === 'IN_PAST') return 'Период оценивания завершен';
            if (status === 'IN_FUTURE') return 'Период оценивания еще не начался';
            if (status === 'IN_PROGRESS') return 'Идет период оценивания. Оценка не окончательная';
            return null;
        },
    },
    mounted: function () {
        eventBus.on(PROJECT_STATE_CHANGED, this.load);
        eventBus.on(EXPERT_SCORE_CHANGED, this.load);
        eventBus.on(STUDENT_SCORE_RETAKED, this.load);

        this.load();
    },
    unmounted: function () {
        eventBus.off(PROJECT_STATE_CHANGED);
        eventBus.off(EXPERT_SCORE_CHANGED);
        eventBus.off(STUDENT_SCORE_RETAKED);
    },
    watch: {
        workspaceId: function() {
            this.load();
        },
    },
    components: {
        Card,
        EstimationRules,
        Loader,
        PageTitle,
        Scrollable,
        MessageForExperts,
    },
};
</script>

<style lang="less" scoped>
    @import url("@/styles/rules.less");

    table th,
    table td {
        border: 1px solid #f1f1f2;
    }

    table th:first-child,
    table td:first-child {
        padding-left: 0.625rem;
    }

    table th:last-child,
    table td:last-child {
        padding-right: 0.625rem;
    }

    .pointer {
        cursor: pointer;
    }
</style>