<template>
    <Card>
        <template #header>
            <div class="d-flex flex-row justify-content-between align-items-center">
                <strong>{{ iteration.title }}</strong>

                <template v-if="iteration.isEditable">
                    <div class="d-flex flex-row justify-content-end align-items-center gap-2" v-if="isEditing">
                        <button class="btn btn-secondary" :disabled="isSaving" @click="editingOff()">Отменить</button>
                        <button class="btn btn-danger" :disabled="isSaving" @click="saveOverridenGrades()">Сохранить изменения</button>
                    </div>

                    <button class="btn btn-outline-danger" @click="editingOn()" v-else>Внести изменения</button>
                </template>
            </div>
        </template>

        <Scrollable :horizontal="true">
            <table>
                <thead>
                    <tr>
                        <th class="top-left-corner">
                            <div class="left-bottom">Кто:</div>
                            <div class="right-top">Кому:</div>
                        </th>
                        <td v-for="student in students" :key="student.id" v-html="space2br(student.fullname)"></td>
                        <td v-if="showCurator">Куратор</td>
                    </tr>
                </thead>
                <tbody>
                    <tr v-for="(fromStudent, fromStudentIdx) in students" :key="fromStudent.id">
                        <td>{{ fromStudent.fullname }}</td>
                        <td
                            v-for="(toStudent, toStudentIdx) in students"
                            :key="toStudent.id"
                            :class="{
                                'inactive': fromStudent.id === toStudent.id,
                                'score-less-than-threshold': isScoreLessThanThreshold(iteration.scores.studentToStudent[fromStudentIdx][toStudentIdx])
                            }"
                        >
                            <template v-if="fromStudent.id !== toStudent.id">
                                <input
                                    type="text"
                                    :value="iteration.scores.studentToStudent[fromStudentIdx][toStudentIdx]"
                                    @keypress="onlyNumbers"
                                    @change.stop.prevent="setStudentToStudentScore(fromStudentIdx, toStudentIdx, $event.target.value)"
                                    v-if="isEditing"
                                />
                                <template v-else>{{ iteration.scores.studentToStudent[fromStudentIdx][toStudentIdx] }}</template>
                            </template>
                        </td>
                        <td v-if="showCurator">
                            <input
                                type="text"
                                :value="iteration.scores.studentToCurator[fromStudentIdx]"
                                @keypress="onlyNumbers"
                                @change.stop.prevent="setStudentToCuratorScore(fromStudentIdx, $event.target.value)"
                                v-if="isEditing"
                            />
                            <template v-else>{{ iteration.scores.studentToCurator[fromStudentIdx] }}</template>
                        </td>
                    </tr>
                    <tr>
                        <td>Куратор</td>
                        <td v-for="(student, studentIdx) in students" :key="student.id">
                            <input
                                type="text"
                                :value="iteration.scores.curatorToStudent[studentIdx]"
                                @keypress="onlyNumbers"
                                @change.stop.prevent="setCuratorToStudentScore(studentIdx, $event.target.value)"
                                v-if="isEditing"
                            />
                            <template v-else>{{ iteration.scores.curatorToStudent[studentIdx] }}</template>
                        </td>
                        <td class="inactive" v-if="showCurator"></td>
                    </tr>
                </tbody>
            </table>
        </Scrollable>
    </Card>
</template>

<script>
import _ from 'lodash';
import datasource from '../../../services/datasource';
import toaster from '../../../services/toaster';
import { MESSAGE_SAVED, MESSAGE_NOT_SAVED } from '../../../constants/messages';

import Card from '../../shared/card.vue';
import Scrollable from '../../shared/scrollable.vue';

export default {
    props: {
        students: Array,
        iteration: Object,
        showCurator: Boolean,
    },
    emits: [
        'change',
    ],
    data: function () {
        return {
            details: {
                members: [],
            },
            isEditing: false,
            overrides: {
                studentToStudent: [],
                studentToCurator: [],
                curatorToStudent: [],
            },
            isSaving: false,
        };
    },
    methods: {
        isScoreLessThanThreshold: function (score) {
            return (score !== null) && (score < 40);
        },
        onlyNumbers: function (e) {
            e = (e) ? e : window.event;
            const charCode = (e.which) ? e.which : e.keyCode;
            if ((48 <= charCode) && (charCode <= 57)) {
                return true;
            } else {
                e.preventDefault();
            }
        },
        space2br: function (value) {
            if (value) {
                return String(value).replace(/ /g, '<br />');
            } else {
                return null;
            }
        },
        editingOn: function () {
            this.isEditing = true;
        },
        editingOff: function () {
            this.overrides = {
                studentToStudent: [],
                studentToCurator: [],
                curatorToStudent: [],
            };
            this.isEditing = false;
        },
        setStudentToStudentScore: function (fromStudentIdx, toStudentIdx, score) {
            const vm = this;
            const fromStudentId = vm.students[fromStudentIdx].id;
            const toStudentId = vm.students[toStudentIdx].id;

            if ((score !== '') && (score !== null)) {
                let exists = false;

                vm.overrides.studentToStudent.forEach(function (x) {
                    if ((x.fromStudentId === fromStudentId) && (x.toStudentId === toStudentId)) {
                        x.score = score;
                        exists = true;
                    }
                });

                if (!exists) {
                    vm.overrides.studentToStudent.push({
                        fromStudentId,
                        toStudentId,
                        score,
                    });
                }
            } else {
                _.remove(vm.overrides.studentToStudent, x => (x.fromStudentId === fromStudentId) && (x.toStudentId === toStudentId));
            }
        },
        setStudentToCuratorScore: function (fromStudentIdx, score) {
            const vm = this;
            const fromStudentId = vm.students[fromStudentIdx].id;

            if ((score !== '') && (score !== null)) {
                let exists = false;

                vm.overrides.studentToCurator.forEach(function (x) {
                    if (x.fromStudentId === fromStudentId) {
                        x.score = score;
                        exists = true;
                    }
                });

                if (!exists) {
                    vm.overrides.studentToCurator.push({
                        fromStudentId,
                        score,
                    });
                }
            } else {
                _.remove(vm.overrides.studentToCurator, x => (x.fromStudentId === fromStudentId));
            }
        },
        setCuratorToStudentScore: function (toStudentIdx, score) {
            const vm = this;
            const toStudentId = vm.students[toStudentIdx].id;

            if ((score !== '') && (score !== null)) {
                let exists = false;

                vm.overrides.curatorToStudent.forEach(function (x) {
                    if (x.toStudentId === toStudentId) {
                        x.score = score;
                        exists = true;
                    }
                });

                if (!exists) {
                    vm.overrides.curatorToStudent.push({
                        toStudentId,
                        score,
                    });
                }
            } else {
                _.remove(vm.overrides.curatorToStudent, x => (x.toStudentId === toStudentId));
            }
        },
        saveOverridenGrades: async function () {
            const vm = this;
            vm.isSaving = true;

            let success = false;
            try {
                await datasource.saveOverriddenGrades(vm.iteration.id, vm.overrides);
                success = true;
            }
            catch {
                toaster.error(MESSAGE_NOT_SAVED);
                success = false;
            }
            finally {
                vm.isSaving = false;
            }

            if (success) {
                toaster.success(MESSAGE_SAVED);
                vm.editingOff();

                vm.$emit('change');
            }
        },
    },
    components: {
        Card,
        Scrollable,
    },
}
</script>

<style lang="less" scoped>
    table {
        th,
 td {
            border: 1px solid #f1f1f2;
            text-align: center;

            &:first-child {
                padding-left: 0.625rem;
                text-align: left;
            }

            &:last-child {
                padding-right: 0.625rem;
            }
        }

        th.top-left-corner {
            position: relative;
            background-image:
 linear-gradient(
                to top right,
                #fafafa calc(50% - 1px),
                #f1f1f2,
                #fafafa calc(50% + 1px)
            );

            .left-bottom {
                position: absolute;
                left: 0.625rem;
                bottom: 0.625rem;
            }

            .right-top {
                position: absolute;
                top: 0.625rem;
                right: 0.625rem;
            }
        }

        td.inactive {
            background-color: #fafafa;

            &::after {
                content: "x";
            }
        }

        tfoot > tr > th {
            border-top-width: 2px;
            background-color: #26b4ff14;
        }

        td input {
            text-align: center;
        }
    }

    .score-less-than-threshold {
        background-color: #d9534f2b;
    }
</style>