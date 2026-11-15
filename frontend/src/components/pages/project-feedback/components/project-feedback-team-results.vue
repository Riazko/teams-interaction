<template>
    <ProjectFeedbackAccordion title="Оценка результатов проекта и навыков команды">
        <Loader :isLoading="loading" :hasFailed="loadingFailed">
            <div class="project-feedback-team-results">
                <table class="project-feedback-team-results__table">
                    <thead>
                        <tr>
                            <th>ФИО</th>
                            <th>Роль</th>
                            <th>Организация</th>
                            <th>Оценка<br />результатов</th>
                            <th>Оценка навыков<br />команды</th>
                            <th>Отзыв по проекту</th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr v-for="item in rows" :key="item.id || item.fullname">
                            <td>{{ formatFullname(item.fullname) }}</td>
                            <td>{{ item.role || emptyValue }}</td>
                            <td>
                                <TwoLineTextTooltip
                                    v-if="item.organization"
                                    :text="item.organization"
                                />
                                <template v-else>{{ emptyValue }}</template>
                            </td>
                            <td>{{ formatValue(item.resultScore) }}</td>
                            <td>
                                <ProjectFeedbackSkillRating :value="item.teamSkillScore" />
                            </td>
                            <td>
                                <ProjectFeedbackExpandableText
                                    v-if="item.feedback"
                                    :text="item.feedback"
                                />
                                <template v-else>{{ emptyValue }}</template>
                            </td>
                        </tr>
                    </tbody>
                </table>

                <div v-if="!rows.length" class="project-feedback-team-results__empty">
                    Нет данных
                </div>
            </div>
        </Loader>
    </ProjectFeedbackAccordion>
</template>

<script>
import Loader from '@/components/shared/loader.vue';

import ProjectFeedbackAccordion from './project-feedback-accordion.vue';
import ProjectFeedbackSkillRating from './project-feedback-skill-rating.vue';
import TwoLineTextTooltip from '../../../shared/two-line-text-tooltip.vue';
import { getInitials } from '@/services/format_text';
import ProjectFeedbackExpandableText from './project-feedback-expandable-text.vue';

const EMPTY_VALUE = '—';

export default {
    name: 'ProjectFeedbackTeamResults',
    props: {
        feedbacksAll: {
            type: Object,
            default: null,
        },
        loading: {
            type: Boolean,
            default: false,
        },
        loadingFailed: {
            type: Boolean,
            default: false,
        },
    },
    data: function () {
        return {
            emptyValue: EMPTY_VALUE,
        };
    },
    computed: {
        rows: vm => vm.normalizeRows(vm.feedbacksAll),
    },
    methods: {
        normalizeRows: function (response) {
            const source = Array.isArray(response)
                ? response
                : response?.feedbacks || [];

            const normalizedRows = source
                .map((feedback, index) => {
                        const author = feedback?.author    
                    
                        return ({
                            id: `feedback-${index}`,
                            fullname: author.personName,
                            role: author.role,
                            organization: author.organization,
                            resultScore: feedback.score ?? null,
                            teamSkillScore: feedback.stars ?? null,
                            feedback: feedback.feedback ?? null,
                        })
                });

            return normalizedRows;
        },
        formatValue: function (value) {
            return value === null ? EMPTY_VALUE : value;
        },
        formatFullname: function (fullname) {
            return fullname ? getInitials(fullname) : EMPTY_VALUE;
        },
    },
    components: {
        Loader,
        ProjectFeedbackAccordion,
        ProjectFeedbackSkillRating,
        TwoLineTextTooltip,
        ProjectFeedbackExpandableText,
    },
};
</script>

<style lang="less" scoped>
.project-feedback-team-results {
    overflow-x: auto;

    &__table {
        width: 100%;
        min-width: 980px;
        border-collapse: collapse;
        color: #45474b;
        font-size: 14px;
        line-height: 140%;

        th,
        td {
            box-sizing: border-box;

            &:nth-child(3) {
                width: 176px;
            }

            &:nth-child(6) {
                width: 352px;
            }
        }

        th {
            padding: 14px 12px;
            background: #fafafb;
            color: #45474b;
            font-weight: 500;
            text-align: left;
        }

        td {
            padding: 12px;
            border-bottom: 1px solid #f1f1f2;
            vertical-align: top;
            font-weight: 400;
        }
    }

    &__empty {
        padding: 16px 0 0;
        color: #787c85;
    }
}
</style>