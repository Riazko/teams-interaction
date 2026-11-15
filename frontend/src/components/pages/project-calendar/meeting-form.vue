<template>
    <div>
        <div v-if="canChangeType" class="mb-3">
            <label class="form-label">Тип встречи <Required /></label>
            <select :style="!internalValue.type && 'color:#292C3366'" class="custom-select" v-model="internalValue.type">
                <option :value=null disabled selected>Выберите тип встречи</option>
                <option style="color: #000;" :value="'regular'">Встреча команды</option>
                <option style="color: #000;" :value="'protection'">Защита проекта</option>
            </select>
        </div>

        <div v-if="internalValue.type === 'regular' || (permissions?.canCreateMeeting && !permissions?.canCreateProjectProtection)" class="mb-3">
            <label class="form-label">Заголовок <Required /></label>
            <input type="text" placeholder="Краткое название (не более 64 символов)" maxlength="64" v-model="internalValue.title" :class="{ 'has-error': !!errors.title }" />
            <FieldErrors :errors="errors.title" v-if="!!errors.title" />
        </div>

        <div class="mb-3">
            <label class="form-label">Описание</label>
            <textarea placeholder="Описание встречи (не более 256 символов)" v-model="internalValue.description" :class="{ 'has-error': !!errors.description }"></textarea>
            <FieldErrors :errors="errors.description" v-if="!!errors.description" />
        </div>

        <div v-if="internalValue.type === 'protection' || (permissions?.canCreateProjectProtection && !permissions?.canCreateMeeting)" class="mb-3">
            <label class="form-label">Формат проведения <Required /></label>
            <select :style="!internalValue.format && 'color:#292C3366'" class="custom-select" v-model="internalValue.format">
                <option :value=null disabled selected>Выберите формат</option>
                <option style="color: #000;" :value="'online'">Онлайн</option>
                <option style="color: #000;" :value="'fullTime'">Очно</option>
            </select>
        </div>

        <div class="mb-3">
            <label class="form-label">Место <Required /></label>
            <input type="text" placeholder="Адрес проведения / ссылка на онлайн-конференцию" v-model="internalValue.location" :class="{ 'has-error': !!errors.location }" />
            <FieldErrors :errors="errors.location" v-if="!!errors.location" />
        </div>

        <div class="mb-3" style="margin-bottom: unset;">
            <label class="form-label">Начало/окончание <Required /></label>
        </div>

        <div class="mb-3 date-time-info">
            <div class="date-time-part">
                <datepicker v-model="internalValue.date" :hasError="!!errors.date" :isDisableForMeeting="true"/>
                <FieldErrors :errors="errors.date" v-if="!!errors.date" />
            </div>
            <div class="date-time-part">
                <timepicker v-model="internalValue.beginTime" :hasError="!!errors.beginTime" :isBeginning="true" :endingTime="internalValue.endTime" :beginningTime="internalValue.beginTime" />
                <FieldErrors :errors="errors.beginTime" v-if="!!errors.beginTime" />
            </div>
            <div class="date-time-part hyphen">-</div>
            <div class="date-time-part">
                <timepicker v-model="internalValue.endTime" :hasError="!!errors.endTime" :isEnding="true" :beginningTime="internalValue.beginTime" :endingTime="internalValue.endTime"/>
                <FieldErrors :errors="errors.endTime" v-if="!!errors.endTime" />
            </div>
        </div>

        <div v-if="internalValue.type === 'regular' || (permissions?.canCreateMeeting && !permissions?.canCreateProjectProtection)" class="mb-3">
            <button class="btn btn-primary" @click="openParticipantsModal()"><font-awesome-icon icon="plus" /> Добавить участников</button> <Required />
            <FieldErrors :errors="errors.participantIds" v-if="!!errors.participantIds" />
        </div>

        <div class="mb-3">
            <div class="participant" v-for="(participant, i) in internalValue.participants" :key="participant.id">
                <UserAvatar :user="participant" />
                <div class="participant-name">
                    <template v-if="participant.role"><span class="participant-role">{{ participant.role }}</span><br /></template>
                    {{ participant.fullname }}
                </div>
                <button v-if="internalValue.type === 'regular' || (permissions?.canCreateMeeting && !permissions?.canCreateProjectProtection)" class="participant-btn-delete" title="Удалить" @click="deleteParticipant(i)">&times;</button>
            </div>
        </div>

        <div class="mb-3 mt-4">
            <!-- <h3 class="schedule-has-conflicts mb-2">Пересечение встречи с расписанием участника!</h3> -->
            <Schedule :workspaceId="workspaceId" :date="internalValue.date" :userIds="userIds" :beginTime="internalValue.beginTime" :endTime="internalValue.endTime" />
        </div>
    </div>
</template>

<script>
import Required from '../../shared/forms/required.vue';
import FieldErrors from '../../shared/forms/field-errors.vue';
import UserAvatar from '../../shared/user-avatar.vue';
import Schedule from './schedule.vue';
import { useWorkspaceStore } from '../../../stores/workspace-store';
import { mapStores } from 'pinia';

export default {
    props: {
        modelValue: Object,
        errors: Object,
        workspaceId: String,
        team: Array,
        action: String,
        permissions: Object
    },
    emits: [
        'update:modelValue',
        'change-participants',
    ],
    computed: {
        ...mapStores(useWorkspaceStore),
        internalValue: {
            get: function () {
                return this.modelValue;
            },
            set: function (v) {
                this.$emit('update:modelValue', v);
            },
        },
        userIds: vm => vm.internalValue.participants.map(participant => participant.id),
        userRoles: vm => vm.workspaceStore.roles,
        canChangeType: vm => vm.permissions?.canCreateMeeting && vm.permissions?.canCreateProjectProtection
    },
    methods: {
        openParticipantsModal: function () {
            this.$emit('change-participants');
        },
        deleteParticipant: function (index) {
            this.internalValue.participants.splice(index, 1);
        },
    },
    watch: {
        'internalValue.type': {
            handler(newValue) {
                if(newValue === 'protection') {
                    this.internalValue.participants = this.team
                } else this.internalValue.participants = []
            }
        },
        deep: true
    },
    components: {
        Required,
        FieldErrors,
        UserAvatar,
        Schedule,
    },
}
</script>

<style lang="less" scoped>
    .participant {
        display: flex;
        justify-content: flex-start;
        align-items: center;
        margin-bottom: 10px;

        &-name {
            margin-left: 10px;
        }

        &-role {
            color: #adaeb0;
        }

        &-btn-delete {
            margin-left: 10px;
            padding: 0;
            color: #b5b5b5;
            font-size: 24px;
            border: 0 none;
            text-decoration: none;
            outline: none;
            background-color: rgb(255 255 255 / 100%);
            width: 12px;
            height: 12px;
            display: flex;
            justify-content: center;
            align-items: center;
        }
    }

    .date-time-info {
        display: flex;
        flex-direction: row;
        justify-content: flex-start;
        align-items: stretch;
        gap: 6px;

        .date-time-part {
            display: flex;
            flex-direction: column;
            justify-content: flex-start;
        }

        .hyphen {
            display: flex;
            justify-content: center;
            align-items: center;
            height: 38px;
        }
    }

    .schedule-has-conflicts {
        color: red;
    }
</style>