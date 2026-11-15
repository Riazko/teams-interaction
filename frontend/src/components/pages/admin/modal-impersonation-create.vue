<template>
    <Modal size="md">
        <template #header>Настроить новую имперсонацию</template>

        <div class="stepper-wrapper">
            <div class="stepper-item" :class="{ completed: originalUser !== null }">
                <div class="step-counter">1</div>
            </div>
            <div class="stepper-item" :class="{ completed: impersonatedUser !== null }">
                <div class="step-counter">2</div>
            </div>
            <div class="stepper-item">
                <div class="step-counter">3</div>
            </div>
        </div>

        <div class="mb-2" v-if="originalUser === null">
            <label class="form-label">1. Поиск пользователя, для которого будет настроена имперсонация</label>
            <UserPicker @select="selectUser" :key="1" />
        </div>
        <div class="mb-2" v-else-if="impersonatedUser === null">
            <label class="form-label">2. Поиск пользователя, от имени которого будет производиться вход</label>
            <UserPicker @select="selectImpersonation" :key="2" />
        </div>
        <div class="mb-2" v-else>
            <label class="form-label">3. Проверка данных перед сохранением</label>
            <p>{{ originalUser.fullname }} => {{ impersonatedUser.fullname }}</p>
        </div>

        <template #footer="{ close }">
            <button class="btn btn-secondary" @click="close()">Отмена</button>
            <template v-if="(originalUser !== null) && (impersonatedUser !== null)">
                <button class="btn btn-primary" :disabled="saving" @click="createUserImpersonation(close)"><font-awesome-icon icon="save" />Создать</button>
            </template>
        </template>
    </Modal>
</template>

<script>
import datasource from '../../../services/datasource';
import eventBus, { USER_IMPERSONATION_CREATED } from '../../../services/event-bus';
import toaster from '../../../services/toaster';
import { MESSAGE_SAVED, MESSAGE_NOT_SAVED } from '../../../constants/messages';
import Modal from '../../shared/modal.vue';
import UserPicker from './user-picker.vue';

export default {
    data: function () {
        return {
            originalUser: null,
            impersonatedUser: null,
            saving: false,
        };
    },
    methods: {
        selectUser: function (user) {
            this.originalUser = user;
        },
        selectImpersonation: function (user) {
            this.impersonatedUser = user;
        },
        createUserImpersonation: async function (close) {
            const vm = this;
            vm.saving = true;
            let success = false;

            try {
                await datasource.changeUserImpersonation(vm.originalUser.id, {
                    userId: vm.impersonatedUser.id,
                });
                success = true;
            }
            catch (e) {
                console.error(e);
                success = false;
                toaster.error(MESSAGE_NOT_SAVED);
            }
            finally {
                vm.saving = false;
            }
            
            if (success) {
                toaster.success(MESSAGE_SAVED);
                eventBus.emit(USER_IMPERSONATION_CREATED);

                if (close) {
                    close();
                }
            }
        },
    },
    components: {
        Modal,
        UserPicker,
    },
}
</script>

<style lang="less" scoped>
.stepper-wrapper {
    margin-top: auto;
    display: flex;
    justify-content: space-between;
    margin-bottom: 20px;

    .stepper-item {
        position: relative;
        display: flex;
        flex-direction: column;
        align-items: center;
        flex: 1;

        &.active {
            font-weight: bold;
        }

        &.completed {
            &::after {
                position: absolute;
                content: "";
                border-bottom: 2px solid #4bb543;
                width: 100%;
                top: 20px;
                left: 50%;
                z-index: 3;
            }

            .step-counter {
                background-color: #4bb543;
            }
        }

        &::before {
            position: absolute;
            content: "";
            border-bottom: 2px solid #ccc;
            width: 100%;
            top: 20px;
            left: -50%;
            z-index: 2;
        }

        &::after {
            position: absolute;
            content: "";
            border-bottom: 2px solid #ccc;
            width: 100%;
            top: 20px;
            left: 50%;
            z-index: 2;
        }

        &:first-child::before {
            content: none;
        }

        &:last-child::after {
            content: none;
        }

        @media (width <= 768px) {
            font-size: 12px;
        }

        .step-counter {
            position: relative;
            z-index: 5;
            display: flex;
            justify-content: center;
            align-items: center;
            width: 40px;
            height: 40px;
            border-radius: 50%;
            background: #ccc;
            margin-bottom: 6px;
        }
    }
}
</style>