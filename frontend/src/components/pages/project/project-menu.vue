<template>
    <ul v-if="!hiddenMenu" class="menu list-unstyled m-0 p-0">
        <li>
            <router-link :to="routeLinkToAboutPage" class="main-menu-link"><span class="icon-wrapper"><font-awesome-icon icon="tachometer-alt" /></span>О проекте</router-link>
        </li>
        <li>
            <router-link :to="routeLinkToTasksPage" class="main-menu-link"><span class="icon-wrapper"><font-awesome-icon icon="thumbtack" /></span>Задачи</router-link>
        </li>
        <li>
            <router-link :to="routeLinkToTeamPage" class="main-menu-link"><span class="icon-wrapper"><font-awesome-icon icon="users" /></span>Команда</router-link>
        </li>
        <li>
            <router-link :to="routeLinkToTimelinePage" class="main-menu-link"><span class="icon-wrapper"><font-awesome-icon icon="list-ul" /></span>Лента событий</router-link>
        </li>
        <li>
            <router-link :to="routeLinkToDocumentsPage" class="main-menu-link"><span class="icon-wrapper"><font-awesome-icon icon="file-alt" /></span>Документы</router-link>
        </li>
        <li>
            <router-link :to="routeLinkToCalendarPage" class="main-menu-link"><span class="icon-wrapper"><font-awesome-icon icon="calendar-alt" /></span>Встречи команды и защита проекта </router-link>
        </li>
        <li>
            <router-link :to="routeLinkToDiscussionsPage" class="main-menu-link"><span class="icon-wrapper"><font-awesome-icon icon="comments" /></span>Обсуждение</router-link>
        </li>
        <li class="sub-menu m-0 p-0">
            <span class="sub-menu-title main-menu-link">
                <span class="icon-wrapper"><font-awesome-icon icon="star" /></span>Результаты и оценки
            </span>
            <ul class="list-unstyled">
                <li v-if="showGrading">
                    <router-link :to="routeLinkToEstimationPage" class="main-menu-link">Оценка по итерациям</router-link>
                </li>
                <li v-if="!notShowResults">
                    <router-link :to="routeLinkToEstimationReportPage" class="main-menu-link">Итоговые результаты</router-link>
                </li>
                <li v-if="canViewProjectFeedback">
                    <router-link :to="routeLinkToProjectFeedbackPage" class="main-menu-link">Отзывы по проекту</router-link>
                </li>
                <li>
                    <router-link :to="routeLinkToResultsPage" class="main-menu-link">Накопительная итоговая оценка</router-link>
                </li>
                <li v-if="showGradingDetails">
                    <router-link :to="routeLinkToEstimationDetailsPage" class="main-menu-link">Детализация</router-link>
                </li>
            </ul>
        </li>
    </ul>
</template>

<script>
import navigation from '../../../routing/navigation';
import { useWorkspaceStore } from '../../../stores/workspace-store';
import { mapStores } from 'pinia';
import { useUserStore } from '../../../stores/user-store';

export default {
    props: {
        workspaceId: String,
        showGrading: {
            type: Boolean,
            required: false,
            default: false,
        },
        showGradingDetails: {
            type: Boolean,
            required: false,
            default: false,
        },
        notShowResults: {
            type: Boolean,
            required: false,
            default: false,
        },
    },
    computed: {
        routeLinkToAboutPage: vm => navigation.getRouterLinkToAboutPage(vm.workspaceId),
        routeLinkToTasksPage: vm => navigation.getRouterLinkToTasksPage(vm.workspaceId),
        routeLinkToTeamPage: vm => navigation.getRouterLinkToTeamPage(vm.workspaceId),
        routeLinkToTimelinePage: vm => navigation.getRouterLinkToTimelinePage(vm.workspaceId),
        routeLinkToDocumentsPage: vm => navigation.getRouterLinkToDocumentsPage(vm.workspaceId),
        routeLinkToCalendarPage: vm => navigation.getRouterLinkToCalendarPage(vm.workspaceId),
        routeLinkToDiscussionsPage: vm => navigation.getRouterLinkToDiscussionsPage(vm.workspaceId),
        routeLinkToEstimationReportPage: vm => navigation.getRouterLinkToEstimationReportPage(vm.workspaceId),
        routeLinkToEstimationPage: vm => navigation.getRouterLinkToEstimationPage(vm.workspaceId),
        routeLinkToResultsPage: vm => navigation.getRouterLinkToResultsPage(vm.workspaceId),
        routeLinkToEstimationDetailsPage: vm => navigation.getRouterLinkToEstimationDetailsPage(vm.workspaceId),
        routeLinkToProjectFeedbackPage: vm => navigation.getRouterLinkToProjectFeedbackPage(vm.workspaceId),
        canViewProjectFeedback: vm => {
            const workSpaceRoles = vm.userWorkSpaceRoles || {};
            const systemSpaceRoles = vm.userSystemSpaceRoles || {};

            return workSpaceRoles.isMainProgramHead
                || workSpaceRoles.isProgramHead
                || workSpaceRoles.isMainCurator
                || workSpaceRoles.isCurator
                || workSpaceRoles.isStudent
                || systemSpaceRoles.isAdmin;
        },
        ...mapStores(useWorkspaceStore, useUserStore),
        userWorkSpaceRoles: vm => vm.workspaceStore.roles,
        userSystemSpaceRoles: vm => vm.userStore.user.roles,
        hiddenMenu: vm => vm.userSystemSpaceRoles?.isCustomer && !vm.userSystemSpaceRoles?.isAdmin && vm.userSystemSpaceRoles?.Curator
    
    },
}
</script>

<style lang="less" scoped>
    @import url("@/styles/rules.less");

    .menu {
        list-style: none;

        li {
            margin: 8px 0;
            padding: 0;

            @media @mobile-version {
                font-size: 16px;
            }

            a {
                display: block;
                font-size: 14px;
                font-weight: 400;
                padding-top: 12px;
                padding-bottom: 12px;
                color: #838790;
                transition: color 200ms ease;
                text-decoration: none;

                &:hover {
                    color: #fff;

                    @media @mobile-version {
                        color: #838790 !important;
                    }
                }

                &.router-link-active {
                    background: rgb(255 255 255 / 7%);
                    color: #fff;

                    @media @mobile-version {
                        color: #fff !important;
                    }
                }
            }
        }

        .icon-wrapper {
            display: inline-block;
        }
    }

    .sub-menu {
        position: relative;

        &::before {
            content: "";
            width: 3px;
            height: 100%;
            display: block;
            position: absolute;
            background-color: #24abf2;
        }

        ul {
            background-color: #26292f;
            padding: 0 0 0 40px;

            li {
                margin: 0;
                padding: 0;

                a {
                    font-size: 12px;
                }
            }

            .router-link-active {
                background: transparent !important;
            }
        }

        .sub-menu-title {
            display: block;
            padding-top: 12px;
            padding-bottom: 12px;
            color: #838790;
            transition: color 200ms ease;
            transition: color 200ms ease;
            background-color: #26292f;
            margin: 0;
        }

        .main-menu-link {
            display: flex !important;
            gap: 8px !important;
            align-items: center !important;
        }
    }
</style>