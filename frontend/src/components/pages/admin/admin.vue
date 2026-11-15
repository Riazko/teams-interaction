<template>
    <PageLayout>
        <template #menu>
            <ul class="menu">
                <li>
                    <router-link to="/admin" custom v-slot="{ href, navigate, isExactActive }">
                        <a class="main-menu-link" :href="href" :class="[isExactActive && 'router-link-active']" @click="navigate"><span class="icon-wrapper"><font-awesome-icon icon="tachometer-alt" /></span>Мониторинг</a>
                    </router-link>
                </li>
                <li>
                    <router-link to="/admin/semesters" class="main-menu-link"><span class="icon-wrapper"><font-awesome-icon icon="calendar-alt" /></span>Семестры</router-link>
                </li>
                <li>
                    <router-link to="/admin/impersonation" class="main-menu-link"><span class="icon-wrapper"><font-awesome-icon icon="theater-masks" /></span>Имперсонация</router-link>
                </li>
                <li>
                    <router-link to="/admin/users" class="main-menu-link"><span class="icon-wrapper"><font-awesome-icon icon="user-cog" /></span>Пользователи</router-link>
                </li>
                <li>
                    <router-link to="/admin/features" class="main-menu-link"><span class="icon-wrapper"><font-awesome-icon icon="cogs" /></span>Feature Flags</router-link>
                </li>
            </ul>
        </template>
        <template #head>
            <PageHeader :searching="false" />
        </template>
        <template #main>
            <Loader :isLoading="loading" :hasFailed="loadingFailed">
                <template v-if="!isAdmin">
                    <Alert>Вы не являетесь администратором сервиса</Alert>
                </template>

                <template v-else>
                    <router-view />
                </template>
            </Loader>
        </template>
    </PageLayout>
</template>

<script>
import datasource from '../../../services/datasource';

import Alert from '../../shared/alert.vue';
import Loader from '../../shared/loader.vue';
import PageLayout from '../../layout/page-layout.vue';
import PageHeader from '../../layout/page-header.vue';

export default {
    data: function () {
        return {
            loading: true,
            loadingFailed: false,
            isAdmin: false,
        };
    },
    created: async function () {
        const vm = this;
        vm.loading = true;
        try {
            vm.isAdmin = await datasource.getUserIsAdmin();
            vm.loadingFailed = false;
        }
        catch {
            vm.loadingFailed = true;
        }
        finally {
            vm.loading = false;
        }
    },
    components: {
        Alert,
        Loader,
        PageLayout,
        PageHeader,
    },
}
</script>

<style lang="less" scoped>
    @import url("@/styles/rules.less");

    .menu {
        list-style: none;

        li {
            margin: 8px 0;

            @media @mobile-version {
                font-size: 16px;
            }

            a {
                display: block;
                padding-top: 12px;
                padding-bottom: 12px;
                color: #838790;
                transition: color 200ms ease;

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
            width: 30px;
        }
    }
</style>