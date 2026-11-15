<template>
    <div class="project-score clearfix" v-if="expertise">
                <template v-if="expertise.score_internal != null">
                    <span class="text-muted">Сводная оценка экспертной комиссии за проект:</span>
                    <span>{{ expertise.score_external }}</span>
                    <br />
                </template>

                <template v-if="!(project.im_student || project.im_chief_student)">
                    <span v-if="!project.report_ready || project.experts_score_int === null">Для закрытия ведомости по проекту необходимо</span>
                    <span v-if="!project.report_ready">загрузить документы в обязательные поля подраздела "Итоги проекта" раздела "Документы"</span>
                    <span v-if="!project.report_ready && !project.experts_score_int">и</span>
                    <span v-if="project.experts_score_int === null">ввести сводную оценку экспертной комиссии</span>
                </template>

                <a
                    class="btn btn-primary"
                    href="javascript:void(0);"
                    data-toggle="modal"
                    data-target="#areyousure"
                    v-if="show_curator_can_finish_estimation"
                    v-on:click="beforeEndEstimation"
                ><font-awesome-icon icon="lock" />Завершить период оценивания</a>

                <a
                    class="btn btn-primary"
                    href="javascript:void(0);"
                    v-if="(is_curator || is_supervisor) && !complete && project.is_estimation_finished"
                    v-on:click="openExpertScoreModal()"
                ><font-awesome-icon icon="star" />Поставить сводную оценку экспертной комиссии</a>

                <button
                    class="btn btn-danger"
                    :disabled ="!project.report_ready || project.experts_score_int === null"
                    href="javascript:void(0);"
                    v-if="(is_curator || is_supervisor) && !complete"
                    v-on:click="completeProject()"
                ><font-awesome-icon icon="lock" />Закрыть ведомость</button>

                <a
                    class="btn btn-danger"
                    href="javascript:void(0);"
                    v-if="complete && (is_superuser || is_supervisor)"
                    v-on:click="reopenProject()"
                ><font-awesome-icon icon="lock-open" />Отменить закрытие ведомости</a>

                <a
                    v-if="protocol"
                    class="btn btn-success"
                    href="javascript:void(0);"
                    v-on:click="downloadProtocol()"
                ><font-awesome-icon icon="file-export" />Скачать протокол</a>
            </div>
</template>