<template>
    <div>
        <div class="projects__showcase-card">
            <div class="projects__showcase-img">
                <img :src="workspace?.imageUrl || require('../../../assets/img/tech_project.svg')" alt="" />
            </div>

            <div style="padding: 16px 22px 24px;">
                <router-link class="project-title" :to="routerLinkTo">
                    <h2 ref="title" class="projects__showcase-card-title" style="margin-top: 10px;">{{ truncatedProjectTitle }}</h2>
                </router-link>

                <div class="projects__showcase-card-programs">
                    <h2>Образовательная программа(-ы)</h2>
                    <div>
                        <p>
                            {{ workspace.programs[0] || '-' }} 
                            <span class="plus-test" style="color: #1e70cd; font-weight: 600; width: 200px; position: relative;">{{ workspace.programs.length > 1 ? `+${workspace.programs.length - 1}` : '' }}
                                <span class="inf">
                                    <div style="display: inline-block; border: 8px solid transparent; border-bottom: 8px solid black; position: absolute; top: -8px; left: 50%; transform: translate(-50%, -50%);"></div>
                                    {{ workspace.programs.filter((_, index) => index !== 0).join(`, \n`) }}
                                </span>
                            </span>
                        </p>
                    </div>
                </div>

                <div class="projects__showcase-card-customer">
                    <h2>Заказчик</h2>
                    <p>{{ workspace.customer || '-' }}</p>
                </div>

                <div v-if="workspace.experts?.length !== 0" class="projects__showcase-card-experts">
                    <h2>Экспертиза</h2>
                    <p>{{ workspace.experts?.filter(Boolean).join(', ') }}</p>
                </div>

                <div class="projects__showcase-card-container-status">
                    <div v-if="workspace.projectCategories?.isDigital" class="projects__showcase-card-status blue">
                        <p>Цифровой</p>
                    </div>

                    <div v-if="workspace.projectCategories?.isSocial" class="projects__showcase-card-status blue">
                        <p>Социальный</p>
                    </div>

                    <div v-if="workspace.projectCategories?.isUmnots" class="projects__showcase-card-status blue">
                        <p>УМНОЦ</p>
                    </div>

                    <div v-if="workspace.projectCategories?.isDevelopment" class="projects__showcase-card-status blue">
                        <p>ESG</p>
                    </div>

                    <div v-if="workspace.status === 'published' && (isZP || isROP || isAuditor) " class="projects__showcase-card-status green" v-tooltip="tooltipContent">
                        <p style="color: green;">{{ workspace.showcases.length > 0 ? `Опубликовано ${getShowcaseText(workspace.showcases.length)}` : `Опубликовано` }}</p>
                    </div>

                    <div v-if="workspace.status === 'draft' && (isZP || isROP || isAuditor)" class="projects__showcase-card-status yellow">
                        <p>Черновик</p>
                    </div>

                    <div v-if="workspace.status === 'forbidden' && (isZP || isROP || isAuditor)" class="projects__showcase-card-status red">
                        <p>Публикация запрещена</p>
                    </div>

                    <div v-if="workspace.status === 'customer' && (isZP || isROP || isAuditor)" class="projects__showcase-card-status yellow">
                        <p>На согласовании Заказчика</p>
                    </div>

                    <div v-if="workspace.status === 'rop' && (isZP || isROP || isAuditor)" class="projects__showcase-card-status yellow">
                        <p>На согласовании РОПа</p>
                    </div>

                    <div v-if="workspace.status === 'candidate' && (isZP || isROP || isAuditor)" class="projects__showcase-card-status light-blue">
                        <p>Кандидат на витрину</p>
                    </div>
                </div>
            </div>
        </div>
    </div>
</template>

<script>
import navigation from '../../../routing/navigation';

export default {
    props: {
        workspace: Object,
    },
    data: function () {
        return {
            activeTab: 'all-projects',

            isZP: this.$root.user && this.$root.user.roles && this.$root.user.roles.isAdmin,
            isROP: this.$root.user && this.$root.user.roles && this.$root.user.roles.isProgramHead,
            isAuditor: this.$root.user && this.$root.user.roles && this.$root.user.roles.isAuditor,
            truncatedProjectTitle: this.workspace?.projectTitle,
        };
    },
    computed: {
        routerLinkTo: vm => navigation.getRouterLinkToShowcasePage(vm.workspace.id),
        tooltipContent: vm => vm.workspace.showcases.map(showcase => showcase.title).join("<br>"),
    },
    methods: {
        setActiveTab: function (active) {
            this.activeTab = active
        },
        applyEllipsis() {
            const element = this.$refs.title;
            if (!element) return;

            element.textContent = this.workspace?.projectTitle; 

            if (element.scrollHeight <= element.clientHeight) {
                return;
            }

            let text = this.workspace?.projectTitle;
            while (text.length > 0) {
                text = text.slice(0, -1);
                element.textContent = text + '…';

                if (element.scrollHeight <= element.clientHeight) {
                this.truncatedProjectTitle = text + '…';
                return;
                }
            }
        },
        getShowcaseText(count) {
            if (count % 10 === 1 && count % 100 !== 11) {
                return `на ${count} витрине`;
            } else {
                return `на ${count} витринах`;
            }
        },
    },
    mounted() {
        this.applyEllipsis();
    },
}
</script>

<style lang="less" scoped>
.plus-test:hover .inf {
    visibility: visible;
}

.inf {
    position: absolute;
    visibility: hidden;
    background-color: black;
    border-radius: 4px;
    min-width: 170px;
    left: -500%;
    top: 25px;
    color: white;
    font-size: 12px;
    font-weight: 400;
    padding: 5px;
    cursor: pointer;
}

.projects__showcase-card {
    width: 100%;
    background-color: #fff;
    border-radius: 4px;
    min-height: 20rem;
    height: 100%;
    position: relative;
    padding-bottom: 40px;
}

.projects__showcase-img {
    aspect-ratio: 16 / 9;
    overflow: hidden;
    border-top-left-radius: 4px;
    border-top-right-radius: 4px;
}

.projects__showcase-card img {
    width: 100%;
}

.projects__showcase-card-title {
    color: #1e70cd;
    font-size: 16px;
    font-weight: 500;
    cursor: pointer;
    max-height: calc(1.2em * 4);
    overflow: hidden;
    white-space: normal;
    word-break: break-word;
}

.projects__showcase-card-title:hover {
    opacity: 0.8;
}

.projects__showcase-card-status {
    border-radius: 20px;
    padding: 4px 10px;
    display: inline-block;
}

.projects__showcase-card-status p {
    font-size: 13px;
    font-weight: 700;
}

.projects__showcase-card-programs h2 {
    color: #8a8a8b;
    font-weight: 400;
    font-size: 14px;
}

.projects__showcase-card-programs p {
    color: #45474b;
    font-weight: 400;
    font-size: 14px;
}

.projects__showcase-card-programs {
    margin-top: 8px;
}

.projects__showcase-card-customer {
    margin-top: 12px;
}

.projects__showcase-card-customer h2 {
    color: #8a8a8b;
    font-weight: 400;
    font-size: 14px;
}

.projects__showcase-card-customer p {
    color: #45474b;
    font-weight: 400;
    font-size: 14px;
}

.projects__showcase-card-experts {
    margin-top: 12px;
}

.projects__showcase-card-experts h2 {
    color: #8a8a8b;
    font-weight: 400;
    font-size: 14px;
}

.projects__showcase-card-experts p {
    color: #45474b;
    font-weight: 400;
    font-size: 14px;
}

.projects__showcase-card .blue {
    background-color: #2651c5;
    color: #fff;
}

.projects__showcase-card .red {
    background-color: #d9534f33;
    color: #bd3b37;
}

.projects__showcase-card .yellow {
    background-color: #f1c72238;
    color: #dc682b;
}

.projects__showcase-card .green {
    background-color: #00a36633;
    color: #00a366;
}

.projects__showcase-card .light-blue {
    background-color: #e7f2ff;
    color: #1e70cd;
}

.projects__showcase-card-container-status {
    position: absolute;
    right: 22px;
    bottom: 24px;
    display: flex;
    align-items: center;
    gap: 8px;
    justify-content: end;
}
</style>