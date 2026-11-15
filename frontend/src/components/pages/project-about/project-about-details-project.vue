<template>
    <div class="card">
        <div class="properties">
            <template v-if="isSingleEducationalProgram">
                <div class="property" v-if="value.shortTitle">
                    <div class="property-title text-body-secondary">Краткое название:</div>
                    <div class="property-value">{{ value.shortTitle }}</div>
                </div>
                <div class="property" v-if="value.titleForDiploma">
                    <div class="property-title text-body-secondary">Название для диплома:</div>
                    <div class="property-value">{{ value.titleForDiploma }}</div>
                </div>
                <div class="property" v-if="value.level">
                    <div class="property-title text-body-secondary">Уровень сложности:</div>
                    <div class="property-value">{{ value.level }}</div>
                </div>
                <div class="property" v-if="project.category">
                    <div class="property-title text-body-secondary">Тип проводимых работ:</div>
                    <div class="property-value">{{ getCategoryTitle(project.category) }}</div>
                </div>
            </template>
            <div class="property" v-if="project.description">
                <div class="property-title text-body-secondary">Описание:</div>
                <div class="property-value" v-html="project.description"></div>
            </div>
            <div class="property" v-if="project.goal">
                <div class="property-title text-body-secondary">Цель:</div>
                <div class="property-value" v-html="project.goal"></div>
            </div>
            <div class="property" v-if="project.result">
                <div class="property-title text-body-secondary">Требуемый результат:</div>
                <div class="property-value" v-html="project.result"></div>
            </div>
            <div class="property" v-if="project.criteria">
                <div class="property-title text-body-secondary">Критерии оценки:</div>
                <div class="property-value" v-html="project.criteria"></div>
            </div>
            <template v-if="isSingleEducationalProgram">
                <div class="property" v-if="project.competences">
                    <div class="property-title text-body-secondary">Список формируемых компетенций:</div>
                    <div class="property-value" v-html="project.competences"></div>
                </div>
                <div class="property" v-if="project.experts">
                    <div class="property-title text-body-secondary">Эксперты:</div>
                    <div class="property-value" v-html="project.experts"></div>
                </div>
            </template>
            <div class="property" v-if="project.customerOrganizationName">
                <div class="property-title text-body-secondary">Организация заказчика:</div>
                <div class="property-value">{{ project.customerOrganizationName }}</div>
            </div>
            <div class="property" v-if="project.customerPersonName">
                <div class="property-title text-body-secondary">ФИО заказчика:</div>
                <div class="property-value">{{ project.customerPersonName }}</div>
            </div>
            <template v-if="isSingleEducationalProgram">
                <div class="property" v-if="project.program">
                    <div class="property-title text-body-secondary">Образовательная программа:</div>
                    <div class="property-value">{{ project.program.code }} {{ project.program.title }}</div>
                </div>
            </template>
            <div class="property" v-if="mainProgramHead">
                <div class="property-title text-body-secondary">Главный руководитель образовательной программы:</div>
                <div class="property-value">{{ mainProgramHead.fullname }}<template v-if="mainProgramHead.email"><br />{{ mainProgramHead.email }}</template></div>
            </div>
            <div class="property" v-if="project.period">
                <div class="property-title text-body-secondary">Период выполнения:</div>
                <div class="property-value"><EduPeriodTitle :eduYear="project.period.year" :eduTerm="project.period.term" /></div>
            </div>
            <div class="property" v-if="0 < project.attachments.length">
                <div class="property-title text-body-secondary">Приложения:</div>
                <div class="property-value">
                    <template v-for="(attachment, i) in project.attachments" :key="attachment.id">
                        <span class="fake-link" @click="downloadAttachment(attachment.id)">{{ attachment.name }}</span><template v-if="(i + 1) < project.attachments.length">, </template>
                    </template>
                </div>
            </div>
        </div>
    </div>
</template>

<script>
import datasource from '../../../services/datasource';
import toaster from '../../../services/toaster';
import { PROJECT_KIND_MONOPROGRAM, PROJECT_KIND_CORE } from '../../../constants/project-kind';
import projectCategory from '../../../constants/project-category';

import EduPeriodTitle from '../../shared/edu-period.vue';

export default {
    props: {
        instanceId: String,
        value: Object,
    },
    computed: {
        project: vm => vm.value,
        isSingleEducationalProgram: vm => (vm.project.kind === PROJECT_KIND_MONOPROGRAM) || (vm.project.kind === PROJECT_KIND_CORE),
        mainProgramHead: vm => vm.isSingleEducationalProgram ? vm.project.program.programHead : vm.project.thematicGroups.main.program.programHead,
    },
    methods: {
        getCategoryTitle: function (value) {
            return projectCategory.getTitle(value);
        },
        downloadAttachment: async function (attachmentId) {
            const vm = this;
            try {
                await datasource.downloadProjectAttachment(vm.instanceId, attachmentId);
            }
            catch (e) {
                console.error(e);
                toaster.error('Не удалось скачать файл');
            }
        },
    },
    components: {
        EduPeriodTitle,
    },
}
</script>

<style lang="less" scoped>
    @import url("@/styles/rules.less");

    .card {
        min-height: unset;
    }

    .property {
        border-bottom: 1px solid #e9eaea;
        display: grid;
        grid-template-columns: 240px auto;
        padding: 12px 24px;

        @media @mobile-version {
            grid-template-columns: 120px auto;
            padding: 6px 12px;
        }

        &-title {
            grid-column: 1;
            padding: 0 24px 0 0;
        }

        &-value {
            color: #45474b;
            grid-column: 2;
            padding: 0 24px 0 0;
        }
    }

    .fake-link {
        color: #1e70cd;
        cursor: pointer;

        &:hover {
            color: #3c8ae2;
        }
    }
</style>