<template>
    <PageLayout>
        <template #menu>
            <ProjectsMenu v-if="activeTab === 'all-projects'" />
            <ShowcasesMenu v-if="activeTab === 'showcase-projects'" />
            <ProtectionsMenu v-if="activeTab === 'protection-projects'" />
        </template>

        <template #head>
            <PageHeader :searching="true" />
        </template>

        <template #main>
            <div class="projects__tab">
                <button v-if="!hiddenTabProjects" @click="setActiveTab('all-projects')" :class="`projects__tab-item${activeTab === 'all-projects' ? ' active' : ''}`">
                    <p>Все проекты</p>
                </button>
                <button v-if="!hiddenTabShowcase" @click="setActiveTab('showcase-projects')" :class="`projects__tab-item${activeTab === 'showcase-projects' ? ' active' : ''}`">
                    <p>Витрина проектов</p>
                </button>
                <button v-if="canAccessProjectProtection" @click="setActiveTab('protection-projects')" :class="`projects__tab-item${activeTab === 'protection-projects' ? ' active' : ''}`">
                    <p>Защиты проектов</p>
                </button>
            </div>

            <AllProjects v-if="activeTab === 'all-projects'" />
            <ShowcasesProjects v-if="activeTab === 'showcase-projects'" />
            <ProjectsProtections v-if="activeTab === 'protection-projects'"/>

            <PageFooter />
        </template>
    </PageLayout>
</template>

<script>
import { ROUTE_NAME_PROJECTS } from '@/routing/route_name'

import PageLayout from '../../layout/page-layout.vue';
import PageHeader from '../../layout/page-header.vue';
import PageFooter from '../../layout/page-footer.vue';
import ProjectsMenu from './projects-menu.vue';
import AllProjects from './projects-all-projects.vue'
import ShowcasesProjects from './projects-showcases.vue'
import ShowcasesMenu from './projects-showcase-menu.vue'
import ProjectsProtections from './projects-protections.vue';
import ProtectionsMenu from './protections-menu.vue';


export default {
    data: function () {
        return {
            activeTab: 'all-projects'
        };
    },
    created() {
        this.activeTab = this.initTab();
    },
    methods: {
        resetFilters: function() {
            const queryParams = {...this.$route.query}
            const filterToKeep = []
            Object.keys(queryParams).forEach((key) => {
                if (!filterToKeep.includes(key)) {
                    delete queryParams[key]
                }
            });

            this.$router.push({
                name: ROUTE_NAME_PROJECTS,
                query: queryParams,
            })
        },
        setActiveTab: function (active) {
            if(active === this.activeTab) return
            this.resetFilters()
            localStorage.setItem('active-tab', active)
            this.activeTab = active 
        },
        initTab: function () {
            if (this.$route.query.default_tab === 'protection-projects' && !this.canAccessProjectProtection) {
                return 'all-projects';
            }
            if(this.$route.query.default_tab) return this.$route.query.default_tab
            if(localStorage.getItem('active-tab')) return localStorage.getItem('active-tab')
            else if (this.isOnlyCustomer) return 'protection-projects'
            else return 'all-projects'
        }
    },
    computed: {
        isProgramHead: vm => vm.$root?.user?.roles?.isProgramHead,
        isCustomer: vm => vm.$root?.user?.roles?.isCustomer,
        isCurator: vm => vm.$root?.user?.roles?.isCurator,
        isExpert: vm => vm.$root?.user?.roles?.isExpert,
        isAdmin: vm => vm.$root?.user?.roles?.isAdmin,
        isAuditor: vm => vm.$root?.user?.roles?.isAuditor,
        isOnlyCustomer: vm => vm.isCustomer && Object.values(vm.$root?.user?.roles).filter(item => item).length === 1,
        isOnlyExpert: vm => vm.isExpert && Object.values(vm.$root?.user?.roles).filter(item => item).length === 1,
        hiddenTabProjects: vm => vm.isCustomer && Object.values(vm.$root?.user?.roles).filter(item => item).length === 1,
        hiddenTabShowcase: vm => (vm.isCustomer || vm.isExpert) && Object.values(vm.$root?.user?.roles).filter(item => item).length === 1 ||
        (vm.isCustomer && vm.isExpert) && Object.values(vm.$root?.user?.roles).filter(item => item).length === 2,
        canAccessProjectProtection: vm => {
            return  vm.isCustomer || 
                    vm.isExpert || 
                    vm.isAdmin || 
                    vm.isCurator || 
                    vm.isProgramHead ||
                    (vm.isAuditor && Object.values(vm.$root?.user?.roles).filter(item => item).length > 1);
        }
    },
    components: {
        PageLayout,
        PageHeader,
        PageFooter,
        ProjectsMenu,
        AllProjects,
        ShowcasesProjects,
        ShowcasesMenu,
        ProjectsProtections,
        ProtectionsMenu
    },
}
</script>

<style lang="less" scoped>
    .projects__tab {
        margin-bottom: 24px;
        display: flex;
        align-items: center;
    }

    .projects__tab-item {
        padding: 11px 20px;
        cursor: pointer;
    }

    .projects__tab-item p {
        font-weight: 400;
        font-size: 13px;
    }

    .projects__tab-item.active {
        border-bottom: 2px solid #4ca7ff;
        margin-bottom: -1px;
    }

    .projects-container {
        display: grid;
        grid-template-columns: repeat(3, 1fr);
        gap: 30px;

        @media (width <= 1440px) {
            grid-template-columns: repeat(2, 1fr);
            gap: 10px;
        }

        @media (width <= 900px) {
            grid-template-columns: repeat(1, 1fr);
        }
    }

    .summary {
        border-bottom: 1px solid #e8e8e8;
    }

    .loading {
        z-index: 999999;
        position: fixed;
        top: 0;
        height: 100vh;
        left: 0;
        width: 100%;
        background-color: #e8e8e8;
        background-size: cover;
        opacity: 0.5;
    }
</style>