<template>
    <div class="card project-card" :class="{ 'project-completed': !workspace.isActive }">
        <section class="project-card-section d-flex flex-row justify-content-between align-items-center">
            <span>
                <span class="project-passport-number">{{ workspace.passportNumber }}</span>
                <span class="project-type" v-if="workspace.projectKind === 'CORE'">ОП</span>
                <span class="project-type" v-else-if="workspace.projectKind === 'INTERPROGRAM'">МП</span>
            </span>

            <span class="project-status-completed fw-medium" v-if="!workspace.isActive">Завершенный</span>
        </section>

        <section class="project-card-section project-main">
            <router-link class="project-title" :to="routerLinkTo">
                <span>{{ workspace.title }}</span>
                <span class="project-instance-number">{{ workspace.instanceNumber }}</span>
            </router-link>

            <p class="project-customer" v-if="workspace.customerOrganizationName"><span class="label">Заказчик:</span> {{ workspace.customerOrganizationName }}</p>
        </section>

        <div class="divider" v-if="workspace.isActive"></div>

        <section class="project-card-section project-current-iteration" v-if="workspace.isActive">
            <p>
                <span class="label me-1">Сроки текущей итерации:</span>
                <span v-if="workspace.currentIteration">{{ formatDate(workspace.currentIteration.beginning) }}-{{ formatDate(workspace.currentIteration.ending) }}</span>
                <span v-else>нет итерации</span>
                <span class="ms-1">(всего {{ workspace.numberOfIterations }})</span>
            </p>
            <p v-if="workspace.currentIteration">
                <span class="label me-1">В текущей итерации:</span>
                <span class="me-1" v-if="0 < workspace.currentIteration.numberOfTasks">{{ workspace.currentIteration.numberOfTasks }}</span>
                <span class="me-1" v-else>Нет</span>
                <span>{{ pluralize(workspace.currentIteration.numberOfTasks, 'задача', 'задачи', 'задач') }}</span>
            </p>
        </section>

        <div class="divider"></div>

        <section class="project-card-section">
            <ProjectTeam :curator="workspace.mainCurator" :members="workspace.students" :inactive="!workspace.isActive" />
        </section>
    </div>
</template>

<script>
import dateutils, { DATE_FORMAT_SHORT } from '../../../services/dateutils';
import navigation from '../../../routing/navigation';
import pluralizer from '../../../services/pluralizer';

import ProjectTeam from './projects-card-team.vue';

export default {
    props: {
        workspace: Object,
    },
    computed: {
        onlyCustomer: vm => vm.$root?.user?.roles?.isCustomer && Object.values(vm.$root?.user?.roles).filter(item => item).length === 1,
        routerLinkTo: vm => vm.onlyCustomer ? `${vm.workspace.id}/feedback` : navigation.getRouterLinkToAboutPage(vm.workspace.id),
    },
    methods: {
        formatDate: function (value) {
            return dateutils.formatIsoDateTime(value, DATE_FORMAT_SHORT);
        },
        pluralize: function (numberOf, x1, x2, x3) {
            return pluralizer.pluralize(numberOf, x1, x2, x3);
        },
    },
    components: {
        ProjectTeam,
    },
};
</script>

<style lang="less" scoped>
    @import url("@/styles/rules.less");

    @indent: 20px;
    @line-color: #E9EAEA;
    @label-color: #ADAEB0;

    .label {
        color: @label-color;
    }

    .divider {
        height: 0;
        border-top: 1px solid @line-color;
        margin: 8px 0;
    }

    .project-card-section {
        margin: 0 @indent;

        &:first-child {
            margin-top: @indent;
            // flex-grow: 1;
        }

        &:last-child {
            margin-bottom: @indent;
            // flex-grow: 1;
        }

        &.project-main {
            flex-grow: 1;
        }
    }

    .project-type {
        color: #fb799e;

        &::before {
            content: "|";
            color: #45474b;
            margin-left: 4px;
            margin-right: 4px;
        }
    }

    .project-status-completed {
        height: 22px;
        border-radius: 20px;
        padding: 4px 10px;
        font-size: 12px;
        line-height: 14px;
        color: #fff;
        background: #787c85;
    }

    .project-title {
        margin-top: 12px;
        display: inline-block;
        max-width: 100%;
        overflow-wrap: anywhere;

        .project-instance-number {
            margin-left: 4px;

            &::before {
                content: "(";
            }

            &::after {
                content: ")";
            }
        }
    }

    .project-customer {
        margin-top: 12px;
        font-size: 14px;
        line-height: 22px;
    }

    .project-current-iteration {
        p {
            font-size: 14px;
            line-height: 22px;
        }
    }

    .project-completed {
        .project-passport-number,
        .project-type,
        .project-title,
        .project-title .project-instance-number,
        .project-customer,
        .project-current-iteration {
            color: @label-color;
        }

        .project-title:hover,
        .project-title .project-instance-number:hover {
            color: #787c85;
        }
    }
</style>