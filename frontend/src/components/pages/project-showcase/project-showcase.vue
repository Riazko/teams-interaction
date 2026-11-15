<template>
    <PageLayout>
        <template #menu>
            <ProjectMenu />
        </template>
        <template #head>
            <PageHeader :searching="false" />
        </template>
        <template #main>
            <div
                class="loading d-flex justify-content-center align-items-center"
                v-if="loading"
            >
                <Spinner />
            </div>
            <div
                class="showcase-card"
                v-else
            >
                <router-link
                    class="project-title"
                    :to="routerLinkToCatalogue"
                    v-if="!isRouteFromRatingReport"
                >
                    <button class="showcase-card__link-back">Назад к проектам</button>
                </router-link>

                <ul
                    class="showcase-card__status"
                    :style="{marginTop: !isRouteFromRatingReport ? 22 : 0}"
                >
                    <li
                        v-if="data?.projectCategories?.isDigital"
                        class="blue"
                    >
                        Цифровой
                    </li>
                    <li
                        v-if="data?.projectCategories?.isSocial"
                        class="blue"
                    >
                        Социальный
                    </li>
                    <li
                        v-if="data?.projectCategories?.isUmnots"
                        class="blue"
                    >
                        УМНОЦ
                    </li>
                    <li
                        v-if="data?.projectCategories?.isDevelopment"
                        class="blue"
                    >
                        ESG
                    </li>
                    <li
                        v-if="data?.status === 'draft' && (roles.isProgramHead || roles.isAdmin || roles.isAuditor)"
                        class="yellow"
                    >
                        Черновик
                    </li>
                    <li
                        v-if="data?.status === 'forbidden' && (roles.isProgramHead || roles.isAdmin || roles.isAuditor)"
                        class="red"
                    >
                        Публикация запрещена
                    </li>
                    <li
                        v-if="data?.status === 'published' && (roles.isProgramHead || roles.isAdmin || roles.isAuditor)"
                        class="green"
                    >
                        Опубликовано
                    </li>
                    <li
                        v-if="data?.status === 'customer' && (roles.isProgramHead || roles.isAdmin || roles.isAuditor)"
                        class="yellow"
                    >
                        На согласовании Заказчика
                    </li>
                    <li
                        v-if="data?.status === 'rop' && (roles.isProgramHead || roles.isAdmin || roles.isAuditor)"
                        class="yellow"
                    >
                        На согласовании РОПа
                    </li>
                    <li
                        v-if="data?.status === 'candidate' && (roles.isProgramHead || roles.isAdmin || roles.isAuditor)"
                        class="light-blue"
                    >
                        Кандидат на витрину
                    </li>
                </ul>

                <h1 class="showcase-card__title">{{ data?.projectTitle }}</h1>

                <div class="showcase-card__block">
                    <ul class="showcase-card__experts">
                        <li
                            v-if="data?.customer"
                            :style="{ paddingTop: data?.customer?.orgLogoUrl ? '26px' : '89.50px', display: 'flex', flexDirection: 'column' }"
                        >
                            <img
                                v-if="data?.customer?.orgLogoUrl"
                                :src="data?.customer?.orgLogoUrl"
                                alt=""
                                style="height: 50px; object-fit: contain; object-position: left;"
                            />
                            <div>
                                <h2>Заказчик проекта</h2>
                                <p>{{ data?.customer?.orgName || data?.customer?.personName }}</p>
                            </div>
                        </li>
                        <li
                            v-for="(expert, expertIndex) in uniqueCompanies"
                            :key="expertIndex"
                            :style="{ paddingTop: expert?.orgLogoUrl ? '26px' : '89.50px', display: 'flex', flexDirection: 'column' }"
                        >
                            <img
                                v-if="expert?.orgLogoUrl"
                                :src="expert?.orgLogoUrl"
                                alt=""
                                style="width: 100px; height: 50px; object-fit: contain;"
                            />
                            <div>
                                <h2>Экспертиза</h2>
                                <p>{{ expert?.orgName || expert?.personName }}</p>
                            </div>
                        </li>
                        <li
                            v-if="data?.curator"
                            :style="{ paddingTop: data?.curator?.orgLogoUrl ? '26px' : '89.50px', display: 'flex', flexDirection: 'column' }"
                        >
                            <img
                                v-if="data?.curator?.orgLogoUrl"
                                :src="data?.curator?.orgLogoUrl"
                                alt=""
                                style="width: 100px; height: 50px; object-fit: contain;"
                            />
                            <div>
                                <h2>Куратор</h2>
                                <p>{{ data?.curator?.personName || data?.curator?.orgName }}</p>
                            </div>
                        </li>
                    </ul>

                    <div style="padding: 0 24px; margin-top: 24px;">
                        <h2 style="color: #1e70cd; font-weight: 500; font-size: 20px;">Образовательные программы</h2>
                        <p style="color: #45474b; font-size: 16px; font-weight: 400; margin-top: 16px;">{{ programms }}</p>
                    </div>

                    <div
                        v-if="data?.projectGoal"
                        style="margin-top: 24px; padding: 22px; background-color: #f1f2f2;"
                    >
                        <h2 style="color: #1e70cd; font-weight: 500; font-size: 20px;">Цель</h2>
                        <div
                            class="containerProjectGoal"
                            style="margin-top: 16px; font-size: 16px;"
                            v-html="$sanitize(parsedProjectGoal)"
                        ></div>
                    </div>

                    <div style="padding: 0 0 0 24px; margin-top: 24px; display: flex; gap: 40px;">
                        <div style="flex: 1.1;">
                            <h2 style="color: #1e70cd; font-weight: 500; font-size: 20px;">Результат</h2>
                            <div
                                v-if="parsedProjectResult"
                                class="containerProjectResult"
                                style="margin-top: 16px; font-size: 16px; height: 295px; overflow: auto;"
                                v-html="$sanitize(parsedProjectResult)"
                            ></div>
                            <div
                                v-else
                                style="height: 40px;"
                            ></div>
                        </div>

                        <div
                            style="width: 596px;"
                            v-if="images.length !== 0"
                        >
                            <Images :additionalImageUrls="images" />
                        </div>
                    </div>

                    <div style="margin-top: 24px;">
                        <Feedbacks
                            :feedbacks="allFeedbacks"
                            :openModalFeedback="openModalFeedback"
                        />
                    </div>

                    <div
                        v-if="students?.length !== 0"
                        style="padding: 0 0 0 24px; margin-top: 24px;"
                    >
                        <h2 style="color: #1e70cd; font-weight: 500; font-size: 20px;">Над проектом работали</h2>
                        <ul style="display: flex; flex-wrap: wrap; gap: 20px; margin-top: 24px;">
                            <li
                                v-for="(student, studentIdx) in sortedStudents"
                                :key="studentIdx"
                                style="border-bottom: 1px solid #1e70cd; padding: 24px 0; width: 19.5%;"
                            >
                                <h2 style="color: #45474b; font-weight: 600; font-size: 14px;">{{ student?.personName }}</h2>
                                <p style="font-weight: 400; font-size: 14px; margin-top: 2px; color: #a9aaac;">{{ student?.role }}</p>
                                <p style="font-size: 14px; font-weight: 400; color: #a9aaac;">{{ student?.competencyBasedRole }}</p>
                            </li>
                        </ul>
                    </div>
                </div>
                <div
                    v-if="isRouteFromRatingReport && (roles.isMainProgramHead || roles.isAdmin) && isExamSheetClosed && (data?.status !== 'forbidden')"
                    style="margin-top: 32px; display: flex; gap: 8px;"
                >
                    <router-link
                        target="_blank"
                        class="project-title"
                        :to="routerLinkTo"
                    >
                        <button class="showcase-edit-button">Редактировать</button>
                    </router-link>

                    <button
                        @click="openPublicationProjectShowcaseModal"
                        class="btn btn-primary report__button"
                        style="background-color: #02bc77; border-color: #02bc77; color: white;"
                    >
                        <font-awesome-icon icon="check" />
                        {{ data?.status === 'published' ? 'Изменить публикацию' : 'Опубликовать' }}
                    </button>
                </div>
            </div>
            <PageFooter />
        </template>
    </PageLayout>
</template>

<script>
    import datasource from '../../../services/datasource';
    import toaster from '@/services/toaster';
    import navigation from '../../../routing/navigation';

    import PageLayout from '../../layout/page-layout.vue';
    import PageHeader from '../../layout/page-header.vue';
    import PageFooter from '../../layout/page-footer.vue';
    import Feedbacks from './swiper-feedback.vue'
    import Spinner from '../../shared/spinner.vue';
    import Images from './swiper-images.vue'

    import { errorHandler } from '@/services/error_handler';

    import publicationProjectShowcaseModal from '../project-rating-report/modals/publish-showcase-modal.vue'
    import showcaseFeedbackModal from './modal-feedback.vue'
    import { useResultStore } from '../project-rating-report/project-result-store';
    import { mapStores } from 'pinia';

    export default {
        props:  {
            workspaceId: String,
        },
        emits: [
            'saved',
        ],
        data: function () {
            return {
                loading: true,
                loadingFailed: false,
                workspaceInfo: null,
                siteExists: true,
                forbidden: false,
                isExamSheetClosed: false,
                data: {
                    status: '',
                },
                allFeedbacks: [],
                programms: '',
                parsedProjectGoal: '',
                parsedProjectResult: '',
                students: [],
                images: [],

                roles: {
                    isCurator: false,
                    isMainCurator: false,
                    isProgramHead: false,
                    isMainProgramHead: false,
                    isTeamLeaderStudent: false,
                    isTeamAdminStudent: false,
                    isExpert: false,
                    isAdmin: false,
                },

                roleOrder: {
                    'Руководитель': 0,
                    'Администратор': 1,
                },

                isRouteFromRatingReport: this.$route.query.isRouteFromRatingReport,

                swiperInstance: null,
            }
        },
        computed: {
            ...mapStores(useResultStore),
            id() { return this.$route.params.workspaceId },
            permissions: vm => (vm.workspaceInfo !== null) ? vm.workspaceInfo.permissions : {},
            routerLinkTo: vm => navigation.getRouterLinkToEstimationReportPage(vm.workspace),
            routerLinkToCatalogue: () => navigation.getRouterLinkToCatalogue(),
            project: function () {
                if (this.workspaceInfo !== null) {
                    return {
                        passport_number: this.workspaceInfo.project.passportNumber,
                        project_name: this.workspaceInfo.project.title,
                        instance_number: this.workspaceInfo.instanceNumber,
                    };
                } else {
                    return {};
                }
            },
            sortedStudents: vm => vm.sortByRole(vm.students),
            uniqueCompanies: vm => {
                const uCompanies = new Map()

                for(const expert of vm.data.experts) {
                    if(!uCompanies.has(expert.orgName)) {
                        uCompanies.set(expert.orgName, expert)
                    }
                }

                return Array.from(uCompanies.values())
            },
        },
        methods: {
            onSwiper(swiper) {
                console.log(swiper);
                this.swiperInstance = swiper; // Сохраняем экземпляр Swiper
            },
            onSlideChange() {
                console.log('slide change');
            },
            goToPrev() {
                if (this.swiperInstance) {
                    this.swiperInstance.slidePrev(); // Переход на предыдущий слайд
                }
            },
            goToNext() {
                if (this.swiperInstance) {
                    this.swiperInstance.slideNext(); // Переход на следующий слайд
                }
            },
            getBriefInfo: async function () {
                try {
                    const payload = await datasource.getBriefInfo(this.id);
                    this.roles = payload.roles;
                    this.roles.isAdmin = this.$root.user && this.$root.user.roles && this.$root.user.roles.isAdmin;
                    this.roles.isAuditor = this.$root.user && this.$root.user.roles && this.$root.user.roles.isAuditor;

                    if (this.isRouteFromRatingReport) {
                        await this.getProjectResult();
                    }
                }
                finally {
                    this.$emit('saved');
                }
            },
            getShowcaseCard: async function () {
                try {
                    const payload = await datasource.getShowcaseCard(this.workspaceId)
                    this.data = payload
                    this.data.status = payload.status
                    console.log(payload)
                    const experts = payload.experts.map(expert => { return { ...expert, who: 'Эксперт' } })
                    const industrialExperts = payload.industryExperts.map(expert => { return { ...expert, who: 'Отраслевой эксперт' } })
                    if(payload?.mainImageUrl) {
                        this.images.push({img: payload?.mainImageUrl, title: 'Обложка проекта'})
                    } 
                    if(payload?.additionalImageUrls) {
                        payload?.additionalImageUrls.forEach(img => {

                            this.images.push({img: img, title: 'Дополнительная иллюстрация'})
                        });
                    }

                    this.allFeedbacks = [{ ...payload.customer, who: 'Заказчик' }, ...experts, { ...payload.curator, who: 'Куратор' }, ...industrialExperts, { feedback: payload.zpFeedback, who: 'Заведующий проектным обучением' }, { who: 'Руководитель образовательной программы', ...payload.programHead }, { who: 'Студенты', feedback: payload.studentTeam.feedback }].filter(feed => feed.feedback)

                    this.students = payload?.studentTeam?.students

                    this.programms = payload.programs.reduce((acc, curr, id, arr) => {
                        if (arr.length <= 1) return curr.title

                        if (id === 0) {
                            acc += curr.title
                        } else {
                            acc += `, ${curr.title}`
                        }

                        return acc

                    }, '')

                    this.parsedProjectGoal = payload.projectGoal
                    this.parsedProjectResult = payload.projectResult
                    console.log(this.parsedProjectResult)

                } catch (e) {
                    console.error(e);
                    const error = errorHandler(e, 'Не удалось загрузить данные визитки')
                    toaster.error(error);
                } finally {
                    this.loading = false
                }
            },
            getProjectResult: async function () {
                try {
                    await this.resultStore.load(this.id)
                    this.isExamSheetClosed = this.resultStore.resultsData.isExamSheetClosed
                }
                catch (e) {
                    console.error(e);
                }
                finally {
                    this.$emit('saved');
                }
            },
            truncateString: function (str, maxLength) {
                if (str.length <= maxLength) return str;
                return str.slice(0, maxLength - 3) + '...';
            },
            openModalFeedback: function (who, name, feed) {
                this.$modals.open(showcaseFeedbackModal, {
                    who: who,
                    personName: name,
                    feedback: feed,
                });
            },
            openPublicationProjectShowcaseModal: function () {
                this.$modals.open(publicationProjectShowcaseModal, {
                    sendApproval: this.sendApproval,
                });
            },
            sendApproval: async function (flags, close = false) {
                try {
                    await datasource.sendApproval(this.id, flags)
                    toaster.success('Данные успешно опубликованы');
                    await this.getShowcaseCard()
                    if (close) close()
                }
                catch (e) {
                    console.error(e);
                    const error = errorHandler(e, 'Не удалось опубликовать данные')
                    toaster.error(error);
                }
            },
            sortByRole: function(students) {
                const roleOrder = ['Руководитель', 'Администратор'];
                return [...students].sort((a, b) => {
                    const indexA = roleOrder.indexOf(a.role);
                    const indexB = roleOrder.indexOf(b.role);

                    if (indexA !== -1 && indexB !== -1) {
                        return indexA - indexB;
                    }
                    if (indexA !== -1) return -1;
                    if (indexB !== -1) return 1;
                    if (a.role && !b.role) return -1;
                    if (!a.role && b.role) return 1;
                    return 0;
                });
            },
        },
        created() {
            this.getBriefInfo()
            this.getShowcaseCard()

            if (this.isRouteFromRatingReport) {
                this.resultStore.updateId(this.id)
            }
        },
        components: {
            PageLayout,
            PageHeader,
            PageFooter,
            Feedbacks,
            Images,
            Spinner,
        },
    };
</script>

<style lang="less" scoped>
.showcase-card__link-back {
    color: #1e70cd;
    font-weight: 500;
    font-size: 14px;
}

.showcase-card__status {
    margin-top: 22px;
    display: flex;
    align-items: center;
    gap: 8px;
}

.showcase-card__status li {
    padding: 4px 10px;
    display: inline-block;
    border-radius: 20px;
    font-size: 13px;
    font-weight: 700;
}

.showcase-card__status .blue {
    background-color: #2651c5;
    color: #fff;
}

.showcase-card__status .green {
    background-color: #00a36633;
    color: #00a366;
}

.showcase-card__status .red {
    background-color: #d9534f33;
    color: #bd3b37;
}

.showcase-card__status .yellow {
    background-color: #f1c72238;
    color: #dc682b;
}

.showcase-card__status .light-blue {
    background-color: #e7f2ff;
    color: #1e70cd;
}

.showcase-card__title {
    margin-top: 8px;
    font-size: 23px;
    font-weight: 700;
}

.showcase-card__block {
    background-color: #fff;
    width: 100%;
    padding: 24px;
    margin-top: 32px;
}

.showcase-card__experts {
    display: flex;
    gap: 20px;
    flex-wrap: wrap;
    align-items: stretch;
}

.showcase-card__experts li {
    padding: 26px 22px;
    border: 1px solid #e1e1e1;
    width: 400px;
    display: flex;
    flex-direction: column;
    align-items: stretch;
}

.showcase-card__experts li img {
    height: 46px;
}

.showcase-card__experts li div h2 {
    margin-top: 24px;
    font-size: 14px;
    font-weight: 400;
    color: #8a8a8b;
    overflow-wrap: break-word;
    text-overflow: ellipsis;
    white-space: normal;
    flex-grow: 1;
}

.showcase-card__experts li div p {
    font-size: 16px;
    font-weight: 500;
    color: #45474b;
}

.showcase-card__carousel {
    // display: flex;
    // flex-direction: column;
}

.showcase-card__carousel-feedback-slide {
    border: 1px solid rgb(216 216 216);
    padding: 24px;
}

.showcase-card__carousel-feedback-nav {
    // align-self: flex-end
    margin-left: calc(100% - 108px);
    margin-top: 14px;
    display: flex;
    gap: 20px;
}

.showcase-card__carousel-feedback-nav button {
    width: 44px;
    height: 44px;
    display: flex;
    align-items: center;
    justify-content: center;
    background-color: #f1f2f2;
    border-radius: 4px;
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
<style scoped>
::v-deep(.containerProjectGoal ul) {
    list-style-type: disc !important;
    padding-left: 20px !important;
}

::v-deep(.containerProjectResult ul) {
    list-style-type: disc !important;
    padding-left: 20px !important;
}

::v-deep(.containerProjectResult ol) {
    list-style-type: decimal !important;
    padding-left: 20px !important;
}

::v-deep(.containerProjectGoal ol) {
    list-style-type: decimal !important;
    padding-left: 20px !important;
}
</style>
