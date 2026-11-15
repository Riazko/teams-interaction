<template>
    <div class="card">
        <Scrollable :horizontal="true">
            <table>
                <thead>
                    <tr>
                        <th>Имя</th>
                        <th>Роль в команде</th>
                        <th>Ваша оценка</th>
                        <th></th>
                    </tr>
                </thead>
                <tbody v-if="curator">
                    <tr>
                        <td>
                            <div class="d-flex justify-content-start align-items-center gap-2">
                                <UserAvatar :user="curator.person" />
                                <span class="text-nowrap">{{ curator.person.fullname }}</span>
                            </div>
                        </td>
                        <td class="fw-bold">Куратор</td>
                        <td>
                            <GradeInput v-model="curator.score" @input="setScoreToCurator($event)" v-if="editable" />
                            <span v-else>{{ curator.score }}</span>
                        </td>
                        <td>
                            <input type="text" placeholder="Напишите комментарий" :readonly="!editable || (curator.score === null)" :value="curator.comment" @change="setCommentToCurator($event.target.value)" />
                        </td>
                    </tr>
                </tbody>
                <tbody v-for="tgroup in value.thematicGroups" :key="tgroup.id">
                    <tr v-if="1 < value.thematicGroups.length">
                        <th colspan="4" class="text-center">{{ tgroup.programTitle }}</th>
                    </tr>
                    <tr v-for="student in tgroup.students" :key="student.studentId">
                        <td>
                            <div class="d-flex justify-content-start align-items-center gap-2">
                                <UserAvatar :user="student.person" />
                                <span class="text-nowrap">{{ student.person.fullname }}</span>
                            </div>
                        </td>
                        <td>{{ student.role || 'Не указана' }}</td>
                        <td>
                            <GradeInput v-model="student.score" @input="setScoreToStudent(student, $event)" v-if="editable" />
                            <span v-else>{{ student.score }}</span>
                        </td>
                        <td>
                            <input type="text" placeholder="Напишите комментарий (мах длина 255 символов)" :readonly="!editable || (student.score === null)" :value="student.comment" @change="setCommentToStudent(student, $event.target.value)" />
                        </td>
                    </tr>
                </tbody>
            </table>
        </Scrollable>
    </div>
</template>

<script>
import datasource from '../../../services/datasource';
import toaster from '../../../services/toaster';
import GradeInput from '../../shared/grade_input.vue';
import Scrollable from '../../shared/scrollable.vue';
import UserAvatar from '../../shared/user-avatar.vue';

const showErrorMessage = function (responseData) {
    if (responseData && responseData.errors) {
        const messages = [];
        if (responseData.errors.score) {
            responseData.errors.score.forEach(message => messages.push(message));
        }
        if (responseData.errors.comment) {
            responseData.errors.comment.forEach(message => messages.push(message));
        }
        toaster.error(messages.join('\n'));
    } else {
        toaster.error('Не удалось сохранить');
    }
}

export default {
    props: {
        iterationId: Number,
        value: Object,
    },
    emits: [
        'saved',
    ],
    data: function () {
        return {};
    },
    computed: {
        curator: vm => vm.value.curator,
        editable: vm => vm.value.iteration.isGradingOpened,
        hasScores: function () {
            try {
                return this.editable && this.thematicGroups.some(tgroup => tgroup.students.some(student => student.score !== null));
            }
            catch {
                return false;
            }
        },
    },
    methods: {
        getFieldClasses: function (score) {
            return {
                'is-invalid': this.hasScores && (score === null),
            };
        },
        setScoreToStudent: function (student, score) {
            this.gradeStudent(student, {
                score: score,
            });
        },
        setScoreToCurator: function (score) {
            this.gradeCurator({
                score: score,
            });
        },
        setCommentToStudent: function (student, comment) {
            this.gradeStudent(student, {
                comment: comment,
            });
        },
        setCommentToCurator: function (comment) {
            this.gradeCurator({
                comment: comment,
            });
        },
        gradeCurator: async function (grade) {
            try {
                await datasource.estimateCurator(this.iterationId, grade);
                toaster.success("Сохранение выполнено");
            }
            catch (e) {
                showErrorMessage(e.response.data);
            }
            finally {
                this.$emit('saved');
            }
        },
        gradeStudent: async function (student, grade) {
            try {
                await datasource.estimateStudent(this.iterationId, student.studentId, grade);
                toaster.success('Сохранение выполнено');
            }
            catch (e) {
                showErrorMessage(e.response.data);
            }
            finally {
                this.$emit('saved');
            }
        },
    },
    components: {
        GradeInput,
        Scrollable,
        UserAvatar,
    },
}
</script>

<style lang="less" scoped>
    table {
        th {
            border-top: none;

            &:first-child {
                width: 22% !important;
            }

            &:nth-child(2) {
                min-width: 10% !important;
            }

            &:nth-child(3) {
                min-width: 12% !important;
            }
        }
    }
</style>