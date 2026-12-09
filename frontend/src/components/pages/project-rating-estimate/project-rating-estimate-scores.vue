<template>
    <div class="card">
        <div class="score-table">
            <table>
                <thead>
                    <tr>
                        <th>Имя</th>
                        <th>Ваша оценка</th>
                        <th>Комментарий</th>
                    </tr>
                </thead>
                <tbody v-if="curator">
                    <tr>
                        <td>
                            <div class="d-flex justify-content-start align-items-center gap-2">
                                <UserAvatar :user="curator.person" />
                                <span class="score-name" :title="curator.person.fullname"><span>{{ shortName(curator.person.fullname).surname }}</span> <span>{{ shortName(curator.person.fullname).initials }}</span></span>
                            </div>
                        </td>
                        <td>
                            <GradeInput aria-label="Ваша оценка" v-model="curator.score" @input="setScoreToCurator($event)" v-if="editable" />
                            <span v-else>{{ curator.score }}</span>
                        </td>
                        <td>
                            <input type="text" aria-label="Комментарий" placeholder="Напишите комментарий" :readonly="!editable || (curator.score === null)" :value="curator.comment" @change="setCommentToCurator($event.target.value)" />
                        </td>
                    </tr>
                </tbody>
                <tbody v-for="tgroup in value.thematicGroups" :key="tgroup.id">
                    <tr v-if="1 < value.thematicGroups.length">
                        <th colspan="3" class="text-center">{{ tgroup.programTitle }}</th>
                    </tr>
                    <tr v-for="student in tgroup.students" :key="student.studentId">
                        <td>
                            <div class="d-flex justify-content-start align-items-center gap-2">
                                <UserAvatar :user="student.person" />
                                <span class="score-name" :title="student.person.fullname"><span>{{ shortName(student.person.fullname).surname }}</span> <span>{{ shortName(student.person.fullname).initials }}</span></span>
                            </div>
                        </td>
                        <td>
                            <GradeInput aria-label="Ваша оценка" v-model="student.score" @input="setScoreToStudent(student, $event)" v-if="editable" />
                            <span v-else>{{ student.score }}</span>
                        </td>
                        <td>
                            <input type="text" aria-label="Комментарий" placeholder="Напишите комментарий (мах длина 255 символов)" :readonly="!editable || (student.score === null)" :value="student.comment" @change="setCommentToStudent(student, $event.target.value)" />
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
    </div>
</template>

<script>
import datasource from '../../../services/datasource';
import toaster from '../../../services/toaster';
import GradeInput from '../../shared/grade_input.vue';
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
        shortName(fullname) {
            const [surname, ...names] = (fullname ?? '').trim().split(/\s+/);
            const initials = names.map(name => name[0] + '.').join(' ');
            return { surname, initials };
        },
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
        UserAvatar,
    },
}
</script>

<style lang="less" scoped>
    @import url("@/styles/rules.less");

    .score-table table {
        table-layout: fixed;
    }

    th {
        border-top: 0;
    }

    thead th:first-child {
        width: 35%;
    }

    thead th:nth-child(2) {
        width: 8rem;
    }

    td,
    th {
        overflow-wrap: anywhere;
    }

    input {
        width: 100%;
        min-width: 0;
    }

    .score-name {
        min-width: 0;

        > span {
            display: inline-block;
            vertical-align: top;
            max-width: 100%;
            overflow: hidden;
            text-overflow: ellipsis;
            white-space: nowrap;
        }
    }

    @media @mobile-version-phone {
        td:first-child > .d-flex {
            flex-wrap: wrap;
        }

        thead th:first-child {
            width: 41%;
        }

        thead th:nth-child(2) {
            width: 23%;
        }

        td,
        th {
            padding: 8px 5px;
        }
    }
</style>
