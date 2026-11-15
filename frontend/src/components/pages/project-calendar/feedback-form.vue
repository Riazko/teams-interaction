<template>
    <div>
        <Loader :isLoading="loading">
            <div v-if="projectData">
                <PageTitle title="Оценка результатов и команды проекта" />

                <div class="row">
                    <div class="col-xl-12">
                        <Card>
                            <p style="color: #787c85;">Название проекта:</p>
                            <h2 class="title">{{ projectData?.project.title }}</h2>
                            <p class="teamNumber">Команда № {{ projectData?.teamNumber }}</p>

                            <div style="margin-top: 24px;" class="d-flex flex-column gap-3">
                                <ExpandableContent
                                title="Проектное задание"
                                :initially-expanded="false"
                                @toggle="handleToggle"
                                >
                                    <div>
                                        <p style="color: #72808e;">Цель</p>
                                        <div style="margin-top: 4px;" v-html="projectData?.project?.goal"></div>
                                    </div>

                                    <div class="mt-4">
                                        <p style="color: #72808e;">Результат (продукт)</p>
                                        <div style="margin-top: 4px;" v-html="projectData?.project?.result"></div>
                                    </div>

                                    <div class="mt-4">
                                        <p style="color: #72808e;">Критерии приемки</p>
                                        <div style="margin-top: 4px;" v-html="projectData?.project?.criteria"></div>
                                    </div>

                                    <div class="mt-4">
                                        <p style="color: #72808e;">Описание проекта</p>
                                        <div style="margin-top: 4px;" v-html="projectData?.project?.description"></div>
                                    </div>
                                </ExpandableContent>

                                <ExpandableContent
                                title="Результаты по итерациям"
                                :initially-expanded="false"
                                @toggle="handleToggle"
                                >
                                    <ExpandableContent v-for="iteration in projectData?.iterations" :key="iteration?.id"
                                        :title="iteration.title"
                                        :subtitle="'(' + iteration?.livePeriod?.beginning.split('-').reverse().join('.') + ' - ' + iteration?.livePeriod?.ending.split('-').reverse().join('.') + ')'"
                                        :initially-expanded="false"
                                        :showArrow="iteration?.result"
                                        @toggle="handleToggle"
                                    >
                                        <div style="display: flex; flex-direction: column; gap: 20px;">
                                            <div>
                                                <p class="label-document">Документы:</p>
                                                <div class="iterationDocContainer">
                                                    <p 
                                                      v-for="file in iteration?.result?.files"
                                                      :key="file.id" class="value-document"
                                                      @click="() => handleDownloadDocument(file.id)">
                                                        {{ file.title }}
                                                    </p>
                                                </div>
                                            </div>

                                            <div v-if="iteration?.result?.teamComment" style="display: flex; flex-direction: column; gap: 8px;">
                                                <p class="label-document">Комментарий команды</p>
                                                <div class="cardComment">
                                                    <p style="color: #787c85;">{{ formatDate(iteration?.result?.teamComment?.createdAt) }}</p>
                                                    <p style="margin-top: 4px;">{{ iteration?.result?.teamComment?.authorName }}{{ iteration?.result?.teamComment?.authorRole ? ` (${iteration?.result?.teamComment?.authorRole})` : '' }}: {{ iteration?.result?.teamComment?.comment }}</p>
                                                </div>
                                            </div>

                                            <div v-if="iteration?.result?.customerComment" style="display: flex; flex-direction: column; gap: 8px;">
                                                <p class="label-document">Комментарий заказчика</p>
                                                <div class="cardComment">
                                                    <p style="color: #787c85;">{{ formatDate(iteration?.result?.customerComment?.createdAt) }}</p>
                                                    <p style="margin-top: 4px;">{{ iteration?.result?.customerComment?.authorName }}{{ iteration?.result?.customerComment?.authorRole ? ` (${iteration?.result?.customerComment?.authorRole})` : '' }}: {{ iteration?.result?.customerComment?.comment }}</p>
                                                </div>
                                            </div>
                                        </div>
                                    </ExpandableContent>
                                </ExpandableContent>

                                <ExpandableContent
                                    title="Итоговые документы"
                                    :initially-expanded="false"
                                    @toggle="handleToggle"
                                >
                                    <div class="documentsContainers">
                                        <div class="documentsContainer">
                                            <div>
                                                <p class="label-document">Отчет:</p>
                                                <p class="value-document" @click="() => handleDownloadDocument(projectData?.resultDocuments?.report?.id)">{{ projectData?.resultDocuments?.report?.title }}</p>
                                            </div>

                                            <div>
                                                <p class="label-document">Презентация:</p>
                                                <p class="value-document" @click="() => handleDownloadDocument(projectData?.resultDocuments?.presentation?.id)">{{ projectData?.resultDocuments?.presentation?.title }}</p>
                                            </div>
                                        </div>
                                        <div class="documentsContainer">
                                            <div>
                                                <p class="label-document">Доп.материалы:</p>
                                                <div>
                                                    <p 
                                                      v-for="file in projectData?.resultDocuments?.files"
                                                      :key="file.id" class="value-document"
                                                      @click="() => handleDownloadDocument(file.id)">
                                                        {{ file.title }}
                                                    </p>
                                                </div>
                                            </div>

                                            <div>
                                                <p class="label-document">Внешний источник доп.материалов:</p>
                                                <div>
                                                    <p v-for="link in projectData?.resultDocuments?.links" :key="link.id"><a  class="value-link" :href="link.url">{{ link.title }}</a></p>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </ExpandableContent>

                                <ExpandableContent
                                title="Оценка результатов проекта"
                                :initially-expanded="true"
                                @toggle="handleToggle"
                                >
                                    <p>
                                        Поставьте оценку от 0 до 100. Этот балл будет учитываться при расчете сводной экспертной оценки за проект команды <Required/> 
                                        <img style="margin-left: 8px;" src="@/assets/img/question-icon.svg" alt="подсказка" v-tooltip="tooltipContent1" />
                                    </p>
                                    <div class="scoreContainer">
                                        <GradeInput :disabled="!projectData?.canSave" class="scoreInput" v-model="feedbackData.score"/>
                                        <button
                                          class="btn btn-primary"
                                          style="min-width: 168px;"
                                          v-if="projectData?.canSave"
                                          :disabled="savingScore || feedbackData?.score === null || feedbackData?.score === scoreBeforeSaving"
                                          @click="saveScore()">
                                            Оценить команду
                                        </button>

                                        <button
                                          class="btn btn-success feedbackButton"
                                          v-if="showCreateButtonFeedback && projectData?.canSave"
                                          @click="openCreateFeedbackModal()">
                                            <img src="@/assets/img/feedback.svg" alt="отзыв"/>
                                            <span class="buttonFeedback-text">Оставить отзыв</span>
                                        </button>

                                        <button
                                          class="btn btn-primary feedbackButton"
                                          v-if="showButtonFeedback"
                                          @click="openFeedbackModal()">
                                            <img src="@/assets/img/documents-icon.svg" alt="отзыв"/>
                                            <span class="buttonFeedback-text">Посмотреть отзыв</span>
                                        </button>
                                    </div>
                                </ExpandableContent>

                                <ExpandableContent
                                    title="Оценка участников команды"
                                    :initially-expanded="true"
                                    @toggle="handleToggle"
                                >
                                    <p style="color: #45474b;">
                                        Оставьте персональную оценку участникам команды. Вы можете оценить только «отличившихся» студентов. Ваши оценки с комментариями будут доступны в Личном кабинете партнера для будущего отбора кандидатов.
                                    </p>

                                    <p style="color: #a9aaac; margin-top: 8px;">
                                        1 — не принимал участия в проекте, 5 — оценка 5+, выдающийся вклад в результат
                                        <img style="margin-left: 8px;" src="@/assets/img/question-icon.svg" alt="подсказка" v-tooltip="tooltipContent2" />
                                    </p>
                                    <div style="display: flex; flex-direction: column; gap: 20px;">
                                        <div v-for="program in projectData?.thematicGroups" :key="program?.id" style="margin-top: 8px;">
                                            <p class="label-document">Образовательная программа:</p>
                                             <TextClamp
                                                :max-lines="3"
                                            >
                                                <div v-html="`<p style='margin-top: 4px;'><span style='color: #3B94EA'>${program?.eduProgram?.code}</span> ${program?.eduProgram?.title}</p>`"></div>
                                            </TextClamp>
                                            

                                            <div>
                                                <div
                                                v-for="student, index in sortWithLeaderFirst(program?.students)"
                                                :key="student?.id"
                                                :style="{padding: '16px 0', borderBottom: index !== program?.students?.length - 1 ?  'solid 1px #E7E8E8' : ''}"
                                                class="d-flex justify-content-between aling-center">
                                                    <div style="margin: auto 0;">
                                                        <p style="color: #45474b; font-weight: 500;">{{ getInitialsMethod(student?.name) }}</p>
                                                        <p v-if="student?.role === 'Руководитель'" style="color: #72808e; margin-top: 2px;">Руководитель проекта</p>
                                                        <RatingStars 
                                                            v-model="student.stars"
                                                            :disabled="!projectData?.canSave"
                                                            @change="() => handleChangeStudentRating(student)"
                                                            class="rating-mobile"
                                                        />
                                                    </div>

                                                    <div class="d-flex gap-3 align-items-center feedback-buttons-container">
                                                        <RatingStars 
                                                            v-model="student.stars"
                                                            :disabled="!projectData?.canSave"
                                                            :size="'small'"
                                                            @change="() => handleChangeStudentRating(student)"
                                                            class="rating-desktop"
                                                        />
                                                        <button
                                                            v-if="!student.hasFeedback"
                                                            class="btn btn-success feedbackStudentButton"
                                                            :disabled="saving || !projectData?.canSave"
                                                            @click="() => openCreateFeedbackStudentModal(student)">
                                                                <img src="@/assets/img/feedback.svg" alt="отзыв"/>
                                                                <span class="buttonFeedback-text">Оставить отзыв</span>
                                                        </button>

                                                        <button
                                                            v-if="student.hasFeedback"
                                                            class="btn btn-primary feedbackStudentButton"
                                                            @click="() => openFeedbackStudentModal(student)">
                                                                <img src="@/assets/img/documents-icon.svg" alt="отзыв"/>
                                                                <span class="buttonFeedback-text">Посмотреть отзыв</span>
                                                        </button>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    
                                </ExpandableContent>

                            </div>

                            
                        </Card>
                    </div>
                </div>
            </div>
        </Loader>
    </div>
</template>


<script>
import Card from '../../shared/card.vue';
import Loader from '../../shared/loader.vue';
import PageTitle from '../../shared/page-title.vue';
import datasource from '../../../services/datasource';
import ExpandableContent from '@/components/shared/expandable-content.vue';
import Required from '@/components/shared/forms/required.vue';
import GradeInput from '@/components/shared/grade_input.vue';
import CreateFeedbackModal from './create-feedback-modal.vue';
import FeedbackModal from './feedback-modal.vue';
import toaster from '../../../services/toaster';
import { MESSAGE_SAVED } from '@/constants/messages';
import RatingStars from '@/components/shared/rating-stars.vue';
import CreateFeedbackStudentModal from './create-feedback-student-modal.vue';
import FeedbackStudentModal from './feedback-student-modal.vue';
import { getInitials } from '@/services/format_text';
import TextClamp from '@/components/shared/text-clamp.vue';


export default {
    props: {
        workspaceId: String,
    },
    data: function () {
        return {
            savingScore: false,
            savingStudentFeedback: false,
            loading: false,
            projectData: null,
            feedbackData: null,
            showCreateButtonFeedback: false,
            showButtonFeedback: false,
            scoreBeforeSaving: null,
            tooltipContent1: `
                <div style='line-height: 120%'>
                    Если для проекта не применяются особые требования по расчету оценки (уточните у Куратора или РОП), 
                    ориентируйтесь на следующие критерии выставления оценки:<br/><br/>0 — неявка студентов. Защита проекта не состоялась.<br/> 
                    1-39 — Неудовлетворительно. Цели проекта (далее — цели) не достигнуты<br/ 
                    >40-59 — Удовлетворительно. Цели достигнуты не полностью.<br/> 
                    60-79 — Хорошо. Цели достигнуты, но к результату есть конструктивные замечания.<br/ 
                    >80-100 — Отлично. Цели достигнуты полность. Результат превысил ожидания 
                </div>
            `,
            tooltipContent2: `
                <div style='line-height: 120%'>1 — не принимал участие<br/>2 — участие посредственное<br/>3 — эпизодически принимал участие<br/> 
                    4 — активно выполнял задачи<br/>5 — выдающийся вклад в результат
                </div>`
        }
    },
    methods: {
        handleDownloadDocument: async function(id) {
            await datasource.downloadDocument(id);
        },
        openCreateFeedbackModal: function () {
            const vm = this;
            vm.$modals.open(CreateFeedbackModal, {
                feedbackData: vm.feedbackData,
                saveFeedback: (data) => vm.saveFeedback(data)
            });
        },
        openFeedbackModal: function() {
            const vm = this;
            vm.$modals.open(FeedbackModal, {
                feedbackData: vm.feedbackData,
                openCreateFeedbackModal: () => vm.openCreateFeedbackModal(),
                canEdit: vm.projectData?.canSave
            });
        },
        openFeedbackStudentModal: function(student) {
            const vm = this;
            vm.$modals.open(FeedbackStudentModal, {
                student: student,
                instanceId: vm.workspaceId,
                openCreateFeedbackStudentModal: () => vm.openCreateFeedbackStudentModal(student),
                canEdit: vm.projectData?.canSave
            });
        },
        openCreateFeedbackStudentModal: function(student) {
            const vm = this;
            vm.$modals.open(CreateFeedbackStudentModal, {
                student: student,
                instanceId: vm.workspaceId,
                saveStudentFeedback: (id, data) => vm.saveStudentFeedback(id, data)
            });
        },
        formatDate(isoString) {
            const date = new Date(isoString);
            
            const day = String(date.getDate()).padStart(2, '0');
            const month = String(date.getMonth() + 1).padStart(2, '0');
            const year = date.getFullYear();
            const hours = String(date.getHours()).padStart(2, '0');
            const minutes = String(date.getMinutes()).padStart(2, '0');
            
            return `${day}.${month}.${year} ${hours}:${minutes}`;
        },
        handleChangeStudentRating: async function(student) {
            const vm = this;
            if(vm.savingStudentScore) return
            vm.savingStudentScore= true
            try {
                await datasource.updateFeedbackStudent(vm.workspaceId, student?.id, {stars: student?.stars})
                toaster.success(MESSAGE_SAVED)
                this.openCreateFeedbackStudentModal(student)
            } catch (error) {
                console.log(error)
            }
            vm.savingStudentScore = false
        },
        saveScore: async function() {
            const vm = this;
            vm.savingScore = true;
            
            try {
                await datasource.updateFeedbackProtection(vm.workspaceId, vm.feedbackData)
                toaster.success(MESSAGE_SAVED)
                vm.showCreateButtonFeedback = true;
                vm.scoreBeforeSaving = vm.feedbackData?.score;
                this.openCreateFeedbackModal()
            } catch (error) {
                console.log(error)
            }

            vm.savingScore = false;
        },
        saveFeedback: async function(data) {
            const vm = this;

            try {
                await datasource.updateFeedbackProtection(vm.workspaceId, data)
                toaster.success(MESSAGE_SAVED)
                vm.feedbackData = {...vm.feedbackData, ...data}
                this.showButtonFeedback = true;
                this.showCreateButtonFeedback = false;
            } catch (error) {
                throw new Error(error?.response?.data?.message || 'Не удалось сохранить!')
            }
        },

        saveStudentFeedback: async function(id, data) {
            const vm = this;
            try {
                await datasource.updateFeedbackStudent(vm.workspaceId, id, data)
                const protectionData = await datasource.getProtectionDataForExpert(vm.workspaceId);
                vm.projectData = protectionData;
                toaster.success(MESSAGE_SAVED)
            } catch (error) {
                console.log(error)
            }
        },

        sortWithLeaderFirst(students) {
            // Разделяем на руководителей и остальных
            const leader = students.find(student => 
                student.role && student.role.toLowerCase().includes('руководитель')
            );
            
            const others = students.filter(student => 
                !student.role || !student.role.toLowerCase().includes('руководитель')
            );
            
            // Объединяем
            if(leader) return [leader, ...others];
            else return[...others]
           
        },
        getInitialsMethod(name) {
            return getInitials(name)
        }
    },
    created: async function () {
        this.loading = true;
        const vm = this;
        try {
             const protectionData = await datasource.getProtectionDataForExpert(vm.workspaceId);
            vm.projectData = protectionData;
            
            vm.feedbackData = await datasource.getFeedbackProtection(vm.workspaceId);
            vm.scoreBeforeSaving = vm.feedbackData?.score;
            if(vm.feedbackData?.feedback) vm.showButtonFeedback = true;
            else if(typeof(vm.feedbackData?.score) === 'number') vm.showCreateButtonFeedback = true;
        } catch (error) {
            if(error.status === 403) this.$router.replace('about')
        }
       

        vm.loading = false;


    },
    components: {
        Card,
        Loader,
        PageTitle,
        ExpandableContent,
        Required,
        GradeInput,
        CreateFeedbackModal,
        RatingStars,
        CreateFeedbackStudentModal,
        FeedbackStudentModal,
        TextClamp
    },
}
</script>
<style lang="less" scoped>
    @import url("@/styles/rules.less");

    .title {
        color: #1e70cd;
        font-size: 20px;
        font-weight: 400;
        margin-top: 4px;
    }

    .teamNumber {
        margin-top: 4px;
        color: #45474b;
        font-size: 16px;
    }

    .label-document {
        color: #787c85;
    }

    .value-document {
        color: #4ca7ff;
        margin-top: 4px;
        cursor: pointer;
    }

    .value-link {
        text-decoration: none;
        color: #4ca7ff;
        margin-top: 4px;
        cursor: pointer;
    }

    .scoreInput {
        width: 200px;
    }

    .scoreContainer {
        margin-top: 16px;
        display: flex;
        gap: 16px;
    }

    .feedbackButton,
 .feedbackStudentButton {
        display: flex;
        align-items: center;
        gap: 8px;
        min-width: 48px;
        white-space: nowrap;
        justify-content: center;
    }

    .feedbackStudentButton {
        width: 176px;

        @media @mobile-version-phone {
            width: 48px;
            height: 38px;
        }
    }

    .buttonFeedback-text {
        white-space: nowrap;

        @media @mobile-version-phone {
            display: none;
        }
    }

    .documentsContainers {
        display: flex;
        flex-direction: column;
        gap: 16px;
    }

    .documentsContainer {
        display: grid;
        grid-template-columns: 50% 50%;
        width: 100%;

        @media @mobile-version-phone {
            display: flex;
            flex-direction: column;
            gap: 1rem;
        }
    }

    .iterationDocContainer {
        display: grid;
        grid-template-columns: 50% 50%;

        @media @mobile-version-phone {
            display: block;
        }
    }

    .cardComment {
        padding: 16px;
        border-radius: 6px;
        background-color: #f1f2f2;
    }

    .rating-desktop {
        @media @mobile-version-phone {
            display: none;
        }
    }

    .rating-mobile {
        display: none;

        @media @mobile-version-phone {
            margin-top: 8px;
            display: flex;
        }
    }

    .feedback-buttons-container {
        @media @mobile-version-phone {
            align-items: end !important;
        }
    }
</style>