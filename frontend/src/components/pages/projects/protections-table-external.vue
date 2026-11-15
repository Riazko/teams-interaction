<template>
    <div
        class="desktop-container"
        style="border: 1px solid #181c210f;"
    >
        <table>
            <thead>
                <tr>
                    <th style="width: 60px;">Команда</th>
                    <th style="width: 429px;">Название проекта</th>
                    <th style="width: 120px;">Ваша оценка</th>
                    <th style="width: 130px;">Дата и время защиты</th>
                    <th
                        v-if="!hiddenColumnCustomer"
                        style="width: 200px;"
                    >
                        Заказчик
                    </th>
                    <th style="width: 150px;">Куратор</th>
                    <th style="width: 170px;">Участники команды</th>
                    <th style="width: 250px;">Образовательная программа</th>
                </tr>
            </thead>
            <tbody>
                <tr
                    v-for="protection in protections"
                    :key="protection.projectInstanceId"
                >
                    <td>
                        <TwoLineTextTooltip :text="getTeamTitle(protection)" />
                    </td>
                    <td>
                        <a
                            class="project-title"
                            :href="`/#/${protection.projectInstanceId}/feedback`"
                        >
                            <TwoLineTextTooltip :text="protection.projectTitle" />
                        </a>
                    </td>
                    <td>
                        <div class="d-flex">
                            <div
                                v-if="protection?.hasScore"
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
                    </td>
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
                            {{ protection?.protectionTimeRange ? formatProtectionTime(protection?.protectionTimeRange?.beginning) + ' - ' + formatProtectionTime(protection?.protectionTimeRange?.ending): '-' }}
                        </div>
                    </td>
                    <td v-if="!hiddenColumnCustomer">
                        <TwoLineTextTooltip :text="getCustomerTitle(protection)" />
                    </td>
                    <td>{{ getInitialsMethod(protection?.curatorName) }}</td>
                    <td>
                        <div style="display: flex; gap: 4px;">
                            <UserAvatar 
                                v-for="student in sortWithLeaderFirst(protection?.students).slice(0,3)"
                                :key="student.id"
                                :user="{...student, fullname: student.name}"
                                :highlight="student?.role === 'Руководитель'"
                                :inactive="inactive"
                                v-tooltip:top="student.name"
                                :style="{marginRight: student?.role === 'Руководитель' ? '6px' : '0'}"
                            />
                            <UserAvatarLetters
                                :value="'+' + `${protection?.students.length - 3}`"
                                :inactive="inactive"
                                v-if="0 < protection?.students.length - 3"
                                @click="openModal()"
                                class="icon-more-members"
                            />
                        </div>
                    </td>
                    <td>
                        <TwoLineTextTooltip :text="getEduProgramsTitle(protection)" />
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
                    <a
                        class="project-title"
                        :href="`/#/${protection.projectInstanceId}/feedback`"
                    >
                        <TwoLineTextTooltip :text="protection.projectTitle" />
                    </a>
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
                        <TwoLineTextTooltip :text="getCustomerTitle(protection)" />
                    </div>
                </div>

                <div style="margin-top: 8px;">
                    <p style="color: #adaeb0; font-weight: 500;">Образовательные программы</p>
                    <div>
                        <TwoLineTextTooltip :text="getEduProgramsTitle(protection)" />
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
    import UserAvatarLetters from '@/components/shared/user-avatar-letters.vue';
    import UserAvatar from '@/components/shared/user-avatar.vue';
    import { getInitials } from '@/services/format_text';
    import TwoLineTextTooltip from '@/components/shared/two-line-text-tooltip.vue';

    export default {
        props: {
            protections: Array,
        },
        data: function () {
            return {
           
            };
        },
        methods: {
            getTeamTitle(protection) {
                const number = protection.projectInstanceNumber;

                return number ? `№ ${number}` : '';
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
            getEduProgramsTitle(protection) {
                return (protection.eduPrograms || [])
                    .map(program => `${program.code} ${program.title}`)
                    .join(', ');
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
        },
        computed: {
            isCustomer: vm => vm.$root?.user?.roles?.isCustomer,
            hiddenColumnCustomer: vm => vm.isCustomer && Object.values(vm.$root?.user?.roles).filter(item => item).length === 1,
        },
        components: {
            UserAvatar,
            UserAvatarLetters,
            TwoLineTextTooltip,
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

    tbody {
        background-color: #fff;

        td {
            height: 64px;
            padding: 0 12px !important;
        }
    }

    .project-title {
        color: #1e70cd;
        text-decoration: none;
    }

    .project-title ::v-deep .project-feedback-text {
        color: inherit;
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
</style>