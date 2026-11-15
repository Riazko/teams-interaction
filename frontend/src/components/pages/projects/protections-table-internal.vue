<template>
    <div
        class="desktop-container"
        style="border: 1px solid #181c210f;"
    >
        <table>
            <thead>
                <tr>
                    <th
                        v-if="selectionEnabled"
                        class="protection-selection-cell"
                    >
                        <input
                            type="checkbox"
                            :checked="allProtectionsSelected"
                            :indeterminate.prop="isSelectionIndeterminate"
                            :disabled="selectableProjectIds.length === 0"
                            aria-label="Выбрать все проекты без назначенной защиты"
                            @change="selectAllProtections($event.target.checked)"
                        />
                    </th>
                    <th style="width: 160px;">Отзыв УрФУ</th>
                    <th style="width: 60px;">Команда</th>
                    <th style="width: 429px;">Название проекта</th>
                    <th style="width: 160px;">Отзывы партнёра</th>
                    <!-- <th style="width: 120px;">Ваша оценка</th> -->
                    <th style="width: 130px;">Дата и время защиты</th>
                    <th style="width: 100px;">Оценка по отзывам</th>
                    <th style="width: 80px;">СОЭК</th>
                    <th
                        v-if="!hiddenColumnCustomer"
                        style="width: 200px;"
                    >
                        Заказчик
                    </th>
                    <th style="width: 150px;">Куратор</th>
                    <th style="width: 170px;">Участники команды</th>
                </tr>
            </thead>
            <tbody>
                <tr
                    v-for="protection in protections"
                    :key="protection.projectInstanceId"
                >
                    <td
                        v-if="selectionEnabled"
                        class="protection-selection-cell"
                    >
                        <input
                            v-if="canSelectProtection(protection)"
                            type="checkbox"
                            :checked="isProtectionSelected(protection)"
                            :aria-label="`Выбрать проект ${protection.projectTitle}`"
                            @change="toggleProtection(protection, $event.target.checked)"
                        />
                    </td>

                    <td>
                        <span
                            v-if="isInternalCustomer(protection)"
                            class="feedback-not-required"
                        >
                            Не требуется
                        </span>

                        <button
                            v-else-if="canPlaceUrfuFeedback(protection)"
                            class="feedback-action feedback-action--create"
                            type="button"
                            @click="openCreateFeedbackModal(protection)"
                        >
                            <span class="feedback-action__icon feedback-action__icon--message"></span>
                            Разместить
                        </button>

                        <a
                            v-else-if="canViewUrfuFeedbackPage(protection)"
                            class="feedback-action feedback-action--view"
                            :href="projectFeedbackUrl(protection)"
                            target="_blank"
                            rel="noopener noreferrer"
                        >
                            <span class="feedback-action__icon feedback-action__icon--eye"></span>
                            Посмотреть
                        </a>

                        <button
                            v-else-if="canViewOwnUrfuFeedback(protection)"
                            class="feedback-action feedback-action--view"
                            type="button"
                            @click="openFeedbackModal(protection)"
                        >
                            <span class="feedback-action__icon feedback-action__icon--eye"></span>
                            Посмотреть
                        </button>

                        <span
                            v-else
                            class="partner-feedback-empty"
                        >
                            Не получены
                        </span>
                    </td>

                    <td>
                        <TwoLineTextTooltip :text="getTeamTitle(protection)" />
                    </td>

                    <td>
                        <router-link
                            class="project-title"
                            :to="`/${protection.projectInstanceId}/feedback`"
                        >
                            <TwoLineTextTooltip :text="protection.projectTitle" />
                        </router-link>
                    </td>

                    <td>
                        <a
                            v-if="getPartnerFeedback(protection)"
                            class="feedback-action feedback-action--view"
                            :href="projectFeedbackUrl(protection)"
                            target="_blank"
                            rel="noopener noreferrer"
                        >
                            <span class="feedback-action__icon feedback-action__icon--eye"></span>
                            Посмотреть
                        </a>

                        <span
                            v-else
                            class="partner-feedback-empty"
                        >
                            Не получены
                        </span>
                    </td>

                    <!-- <td>
                        <div class="d-flex">
                            <div v-if="protection?.hasScore" class="has-score" style="color: #00A366; background-color: #00A36633;">Оценен</div>
                            <div v-else class="has-score" style="color:#DC682B; background-color: #F1C72238;">Ждет оценку</div>
                        </div>
                    </td> -->

                    <td>
                        <span v-if="protection?.completed">
                            Завершен
                        </span>
                        <div v-if="!protection?.completed && protection?.protectionDate">
                            {{ formatProtectionDate(protection?.protectionDate) }}
                        </div>
                        <div
                            v-if="!protection?.completed"
                            style="white-space: nowrap;"
                        >
                            {{ protection?.protectionTimeRange ? formatProtectionTime(protection?.protectionTimeRange?.beginning) + ' - ' + formatProtectionTime(protection?.protectionTimeRange?.ending): '—' }}
                        </div>
                    </td>

                    <td>{{ formatScore(getFeedbackScore(protection)) }}</td>

                    <td>{{ formatScore(getSoekScore(protection)) }}</td>

                    <td v-if="!hiddenColumnCustomer">
                        <TwoLineTextTooltip :text="getCustomerTitle(protection)" />
                    </td>

                    <td>{{ getInitialsMethod(protection?.curatorName) }}</td>

                    <td>
                        <ProjectCalendarParticipantsPreview
                            :curator="getTeamLeader(protection)"
                            :participants="getTeamParticipants(protection)"
                            :open-modal-on-more-click="true"
                        />
                    </td>
                </tr>
            </tbody>
        </table>
    </div>

    <div class="mobile-container">
        <div
            class="card"
            v-for="protection in protections"
            :key="protection.projectInstanceId"
        >
            <div style="padding: 0 20px;">
                <div style="display: flex; gap: 6px; justify-content: space-between;">
                    <p style="font-size: 13px;">№ {{ protection?.projectInstanceNumber }}</p>

                    <div
                        style="height: 22px;"
                        class="d-flex"
                    >
                        <div
                            v-if="protection?.externalScore"
                            class="has-score"
                            style="color: #00a366; background-color: #00a36633;"
                        >
                            Оценен
                        </div>
                        <div
                            v-else
                            class="has-score"
                            style="color: #dc682b; background-color: #f1c72238;"
                        >
                            Ждет оценку
                        </div>
                    </div>
                </div>

                <div style="margin-top: 10px;">
                    <TextClamp :max-lines="2">
                        <div
                            v-html="`
                            <a class='project-title' href='/#/${protection?.projectInstanceId}/feedback'>
                                <span class='project-instance-number'>${protection?.projectTitle}</span>
                            </a>
                        `"
                        ></div>
                    </TextClamp>
                </div>

                <div style="margin-top: 8px; display: flex; gap: 8px;">
                    <span style="color: #adaeb0; font-weight: 500;">Дата и вермя защиты</span>
                    <span v-if="protection?.completed">Завершен</span>
                    <span v-else>
                        {{ protection?.protectionDate ? formatProtectionDate(protection?.protectionDate) + ',' : '' }}
                        {{ protection?.protectionTimeRange ? formatProtectionTime(protection?.protectionTimeRange?.beginning) + ' - ' + formatProtectionTime(protection?.protectionTimeRange?.ending): '-' }}
                    </span>
                </div>

                <div style="margin-top: 8px; display: flex; gap: 8px;">
                    <span style="color: #adaeb0; font-weight: 500;">Куратор</span>
                    <span>{{ getInitialsMethod(protection?.curatorName) }}</span>
                </div>

                <div
                    v-if="!hiddenColumnCustomer"
                    style="margin-top: 8px;"
                >
                    <p style="color: #adaeb0; font-weight: 500;">Заказчик</p>
                    <div>
                        <TextClamp :max-lines="2">
                            <div
                                v-html="`
                                <div>${protection?.customerName} (${protection?.customerOrgTitle})</div>
                            `"
                            ></div>
                        </TextClamp>
                    </div>
                </div>

                <div style="margin-top: 8px;">
                    <p style="color: #adaeb0; font-weight: 500;">Образовательные программы</p>
                    <div>
                        <TextClamp :max-lines="2">
                            <div
                                v-html="protection?.eduPrograms?.map(program => `
                                <span key='${program?.code}'>${program?.code} ${program?.title}</span>
                            `).join(', ')"
                            ></div>
                        </TextClamp>
                    </div>
                </div>
            </div>
            
            <div style="padding: 0 20px; border-top: 1px solid #d9d9d9; margin: 8px 0;">
                <div>
                    <p style="color: #adaeb0; font-weight: 500; margin-top: 8px;">Участники команды</p>
                    <div style="display: flex; gap: 4px; margin-top: 8px;">
                        <UserAvatar 
                            v-for="student in sortWithLeaderFirst(protection?.students)"
                            :key="student.id"
                            :user="{...student, fullname: student.name}"
                            :highlight="student?.role === 'Руководитель'"
                            :inactive="inactive"
                            v-tooltip:top="student.name"
                            :style="{marginRight: student?.role === 'Руководитель' ? '6px' : '0'}"
                        />
                    </div>
                </div>
            </div>
        </div>
    </div>
</template>
<script>
    import TwoLineTextTooltip from '@/components/shared/two-line-text-tooltip.vue';
    import ProjectCalendarParticipantsPreview from
    '@/components/pages/project-calendar/project-calendar-participants-preview.vue';
    import CreateFeedbackModal from
    '@/components/pages/project-calendar/create-feedback-modal.vue';
    import FeedbackModal from
    '@/components/pages/project-calendar/feedback-modal.vue';
    import datasource from '@/services/datasource';
    import { MESSAGE_SAVED } from '@/constants/messages';
    import TextClamp from '@/components/shared/text-clamp.vue';
    import UserAvatar from '@/components/shared/user-avatar.vue';
    import { getInitials } from '@/services/format_text';
    import {
        ROUTE_NAME_FEEDBACK,
        ROUTE_NAME_PROJECT_ESTIMATES_FEEDBACK,
    } from '@/routing/route_name';
    import { PARAMETER_NAME_WORKSPACE_ID } from '@/routing/route_parameters';
    import toaster from '@/services/toaster';

    export default {
        props: {
            protections: Array,
            selectionEnabled: {
                type: Boolean,
                default: false,
            },
            selectedProjectIds: {
                type: Array,
                default: () => [],
            },
        },
        emits: ['feedback-saved', 'selection-change'],
        data: function () {
            return {
           
            };
        },
        methods: {
            canSelectProtection(protection) {
                return !protection.completed;
            },

            isProtectionSelected(protection) {
                return this.selectedProjectIds.includes(protection.projectInstanceId);
            },

            selectAllProtections(checked) {
                this.$emit('selection-change', checked ? [...this.selectableProjectIds] : []);
            },

            toggleProtection(protection, checked) {
                const projectId = protection.projectInstanceId;
                let selectedProjectIds = this.selectedProjectIds.filter(id => id !== projectId);

                if (checked) {
                    selectedProjectIds = [...selectedProjectIds, projectId];
                }

                this.$emit('selection-change', selectedProjectIds);
            },

            getTeamTitle(protection) {
                const number = protection.projectInstanceNumber;

                return number ? `№ ${number}` : ''
            },

            canCreateFeedback(protection) {
                return protection.youCanGiveFeedback === true
            },

            projectFeedbackUrl: function (protection) {
                return this.$router.resolve({
                    name: ROUTE_NAME_PROJECT_ESTIMATES_FEEDBACK,
                    params: {
                        [PARAMETER_NAME_WORKSPACE_ID]: protection.projectInstanceId,
                    },
                }).href;
            },

            openPartnerFeedbackModal(protection) {
                this.$modals.open(FeedbackModal, {
                    feedbackData: this.getPartnerFeedback(protection),
                    canEdit: false,
                    openCreateFeedbackModal: null,
                });
            },

            async openCreateFeedbackModal(protection) {
                try {
                    const feedbackData = await this.loadFeedback(protection);

                    if (typeof feedbackData?.score !== 'number') {
                        this.redirectToFeedbackPage(protection);
                        return;
                    }

                    this.$modals.open(CreateFeedbackModal, {
                        feedbackData,
                        saveFeedback: data => this.saveFeedback(protection, data),
                    });
                } catch {
                    toaster.error('Не удалось получить данные отзыва');
                }
            },

            async openFeedbackModal(protection) {
                try {
                    const feedbackData = await this.loadFeedback(protection);

                    if (this.hasFeedbackScore(feedbackData) && !this.hasFeedbackText(feedbackData)) {
                        this.$modals.open(CreateFeedbackModal, {
                            feedbackData,
                            saveFeedback: data => this.saveFeedback(protection, data),
                        });
                        return;
                    }
                
                    this.$modals.open(FeedbackModal, {
                        feedbackData,
                        canEdit: this.canEditUrfuFeedback(protection, feedbackData),
                        openCreateFeedbackModal: () => {
                            this.openCreateFeedbackModal(protection);
                        },
                    });
                } catch {
                    toaster.error('Не удалось получить отзыв');
                }
            },

            hasOwnFeedback(protection) {
                return protection.youHaveGivenFeedback === true
            },

            getPartnerFeedback(protection) {
                return protection.partnerFeedbacksExist;
            },

            getFeedbackScore(protection) {
                return protection.externalScore;
            },

            getSoekScore(protection) {
                return protection.expertsScore;
            },

            getCustomerTitle(protection) {
                const name = protection.customerName;
                const organization = protection.customerOrgTitle;

                if (!name) {
                    return organization || '—';
                }

                return organization
                    ? `${name} (${organization})`
                    : name;
            },

            getTeamLeader(protection) {
                const leader = (protection.students || []).find(student =>
                    student.role?.toLowerCase().includes('руководитель')
                );

                return leader ? this.normalizeParticipant(leader) : null;
            },

            getTeamParticipants(protection) {
                return (protection.students || [])
                    .filter(student =>
                        !student.role?.toLowerCase().includes('руководитель')
                    )
                    .map(this.normalizeParticipant);
            },

            normalizeParticipant(student) {
                return {
                    ...student,
                    userId: student.userId || student.id,
                    fullname: student.fullname || student.name,
                };
            },

            formatScore(value) {
                return value ?? '—';
            },

            async loadFeedback(protection) {
                return await datasource.getFeedbackProtection(protection.projectInstanceId);
            },

            async saveFeedback(protection, data) {
                try {
                    await datasource.updateFeedbackProtection(protection.projectInstanceId, data);

                    toaster.success(MESSAGE_SAVED);

                    this.$emit('feedback-saved');
                } catch (error) {
                    throw new Error(error?.response?.data?.message || 'Не удалось сохранить!');
                }
            },

            isInternalCustomer(protection) {
                return protection.youAreTheInternalCustomer && !protection.youCanGiveFeedback || (!protection.customerOrgTitle.includes('Б.Н. Ельцина'));
            },

            isUrfuFeedbackCustomer(protection) {
                return protection.youAreTheCustomer;
            },

            canPlaceUrfuFeedback(protection) {
                return (protection.youAreAnExpert
                    || this.isUrfuFeedbackCustomer(protection))
                    && !protection.youHaveGivenFeedback;
            },

            canViewUrfuFeedbackPage(protection) {
                return protection.urfuFeedbacksExist
                    && !protection.youCanGiveFeedback;
            },

            canViewOwnUrfuFeedback(protection) {
                return protection.youCanGiveFeedback && protection.youHaveGivenFeedback;
            },

            hasFeedbackScore(feedbackData) {
                return typeof feedbackData?.score === 'number';
            },

            hasFeedbackText(feedbackData) {
                return typeof feedbackData?.feedback === 'string'
                    ? feedbackData.feedback.trim().length > 0
                    : !!feedbackData?.feedback;
            },

            canEditUrfuFeedback(protection, feedbackData) {
                return (
                    protection.youCanGiveFeedback
                    && protection.youHaveGivenFeedback
                    && this.hasFeedbackScore(feedbackData)
                );
            },
            
            // Метод для форматирования даты
            formatProtectionDate(protectionDate) {
                if (!protectionDate) return '';
            
                const date = new Date(protectionDate);
                const day = String(date.getDate()).padStart(2, '0');
                const month = String(date.getMonth() + 1).padStart(2, '0');
                const year = date.getFullYear();
            
                return `${day}.${month}.${year}`;
            },
        
            formatProtectionTime(beginningTime) {
                if (!beginningTime) return '';
            
                const timeParts = beginningTime.split(':');
                if (timeParts.length >= 2) {
                    const hours = timeParts[0];
                    const minutes = timeParts[1];
                    return `${hours}:${minutes}`;
                }
            
                return beginningTime;
            },
            getInitialsMethod(name) {
                return getInitials(name)
            },
            sortWithLeaderFirst(students) {
                // Разделяем на руководителей и остальных
                const leader = students.find(student => 
                    student.role && student.role.toLowerCase().includes('руководитель')
                );
            
                const others = students.filter(student => 
                    !student.role || !student.role.toLowerCase().includes('руководитель')
                );
            
                // Объединяем
                if(leader) return [leader, ...others];
                else return[...others]
            
            },

            //redirect
            redirectToFeedbackPage(protection) {
                this.$router.push({
                    name: ROUTE_NAME_FEEDBACK,
                    params: {
                        [PARAMETER_NAME_WORKSPACE_ID]: protection.projectInstanceId,
                    },
                });
            },
        },
        computed: {
            isCustomer: vm => vm.$root?.user?.roles?.isCustomer,
            hiddenColumnCustomer: vm => vm.isCustomer && Object.values(vm.$root?.user?.roles).filter(item => item).length === 1,
            selectableProjectIds: vm => vm.protections
                .filter(protection => vm.canSelectProtection(protection))
                .map(protection => protection.projectInstanceId),
            allProtectionsSelected: vm => vm.selectableProjectIds.length > 0
                && vm.selectableProjectIds.every(id => vm.selectedProjectIds.includes(id)),
            isSelectionIndeterminate: vm => vm.selectedProjectIds.length > 0
                && !vm.allProtectionsSelected,
        },
        components: {
            TextClamp,
            UserAvatar,
            TwoLineTextTooltip,
            ProjectCalendarParticipantsPreview,
        },
    }
</script>
<style lang="less" scoped>
    @import url("@/styles/rules.less");

    .desktop-container {
        border: 1px solid #181c210f;
        border-radius: 1px;
        box-shadow: 0 1px 4px 0 rgb(24 28 33 / 0.8%);

        @media @mobile-version-phone {
            display: none;
        }
    }

    .mobile-container {
        display: none;

        @media @mobile-version-phone {
            display: flex;
            flex-direction: column;
            gap: 8px;
            color: #45474b;
            align-items: center;
        }
    }

    .card {
        padding: 16px 0;
        border: 1px solid #e9eaea;
        border-radius: 4px;
        background-color: #fff;
        max-width: 396px;
    }

    th {
        height: 65px;
        padding: 0 12px !important;
    }

    .protection-selection-cell {
        width: 42px;
        min-width: 42px;

        input[type="checkbox"] {
            position: relative;
            width: 18px;
            height: 18px;
            margin: 0;
            border: 1px solid #d9dde3;
            border-radius: 3px;
            appearance: none;
            background: #fff;
            cursor: pointer;

            &:checked,
            &:indeterminate {
                border-color: #4ca7ff;
                background: #4ca7ff;
            }

            &:checked::after {
                content: "";
                position: absolute;
                left: 5px;
                top: 2px;
                width: 6px;
                height: 10px;
                border: solid #fff;
                border-width: 0 2px 2px 0;
                transform: rotate(45deg);
            }

            &:indeterminate::after {
                content: "";
                position: absolute;
                left: 4px;
                top: 8px;
                width: 8px;
                height: 2px;
                background: #fff;
            }

            &:disabled {
                border-color: #e1e3e6;
                background: #f4f5f6;
                cursor: default;
            }
        }
    }

    tbody {
        background-color: #fff;

        td {
            height: 64px;
            padding: 0 12px !important;
        }
    }

    .has-score {
        padding: 4px 10px;
        white-space: nowrap;
        font-weight: 700;
        border-radius: 20px;
        display: flex;
        align-items: center;
        justify-content: center;

        @media @mobile-version-phone {
            font-size: 13px;
        }
    }

    .feedback-action {
        display: inline-flex;
        align-items: center;
        justify-content: center;
        gap: 8px;
        min-width: 138px;
        height: 38px;
        padding: 0 16px;
        border: 1px solid currentcolor;
        border-radius: 4px;
        background: #fff;
        font-size: 14px;
        white-space: nowrap;

        &--create {
            color: #02bc77;
        }

        &--view {
            color: #4ca7ff;
        }

        &__icon {
            display: inline-block;
            flex: 0 0 auto;
            background-color: currentcolor;
            mask-repeat: no-repeat;
            mask-position: center;
            mask-size: contain;

            &--message {
                width: 16px;
                height: 16px;
                mask-image: url("@/assets/img/feedback.svg");
            }

            &--eye {
                width: 18px;
                height: 18px;
                mask-image: url("@/assets/img/eye.svg");
            }
        }
    }

    .feedback-not-required {
        color: #a9aaac;
    }

    .partner-feedback-empty {
        color: #f15b5b;
    }
</style>
