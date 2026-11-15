<template>
    <Modal size="md">
        <template #header>Добавить участников</template>

        <Loader :isLoading="loading" :hasFailed="loadingFailed">
            <input type="text" class="form-control search" placeholder="Поиск" v-model="searchStr" />

            <p class="stat">
                <span class="stat-property">Всего участников: <span class="stat-property-value">{{ availableUsersCount }}</span></span>
                <span class="stat-property">Выбрано участников: <span class="stat-property-value">{{ selectedUsersCount }}</span></span>
            </p>

            <Scrollable :vertical="true" style="max-height: 400px;">
                <template v-for="(thematicGroup, i) in displayedThematicGroups">
                    <div class="thematic-group" :key="i" v-if="(thematicGroup.curator !== null) || (0 < thematicGroup.students.length)">
                        <p class="thematic-group-title" :class="{ 'mt-3': i !== 0 }">
                            <span class="checkbox participant-selected">
                                <input type="checkbox" @input="toggleThematicGroup(thematicGroup, $event.target.checked)" />
                            </span>
                            {{ thematicGroup.program.title }}
                        </p>

                        <div class="participant" v-if="thematicGroup.curator">
                            <div class="checkbox participant-selected">
                                <input type="checkbox" v-model="thematicGroup.curator.selected" />
                            </div>
                            <UserAvatar :user="thematicGroup.curator" />
                            <div class="participant-name"><span class="participant-role">{{ (1 < thematicGroups.length) && thematicGroup.isMain ? 'Главный куратор проекта' : 'Куратор проекта' }}</span><br />{{ thematicGroup.curator.fullname }}</div>
                        </div>

                        <div class="participant" v-for="student in thematicGroup.students" :key="student.id">
                            <div class="checkbox participant-selected">
                                <input type="checkbox" v-model="student.selected" />
                            </div>
                            <UserAvatar :user="student" />
                            <div class="participant-name">{{ student.fullname }}</div>
                        </div>
                    </div>
                </template>
            </Scrollable>
        </Loader>

        <template #footer="{ close }">
            <button class="btn btn-secondary" @click="close()">Отмена</button>
            <button class="btn btn-primary" @click="save(close)">Выбрать</button>
        </template>
    </Modal>
</template>

<script>
import datasource from '../../../services/datasource';
import eventBus, { MEETING_PARTICIPANTS_SELECTED } from '../../../services/event-bus';
import Loader from '../../shared/loader.vue';
import Modal from '../../shared/modal.vue';
import Scrollable from '../../shared/scrollable.vue';
import UserAvatar from '../../shared/user-avatar.vue';

const processLoadedThematicGroups = function (thematicGroups, selectedUserIds) {
    return thematicGroups.map(tg => {
        return {
            ...tg,
            curator: tg.curator !== null ? {
                ...tg.curator,
                selected: selectedUserIds.indexOf(tg.curator.userId) !== -1,
            } : null,
            students: tg.students.map(student => {
                return {
                    ...student,
                    selected: selectedUserIds.indexOf(student.userId) !== -1,
                };
            }),
        };
    });
};

const getSelectedUsers = function (thematicGroups) {
    const users = [];

    for (const tg of thematicGroups) {

        if (tg.curator && tg.curator.selected) {
            users.push({
                id: tg.curator.userId,
                fullname: tg.curator.fullname,
                photo: tg.curator.photo,
                role: (1 < thematicGroups.length) && tg.isMain ? 'Главный куратор проекта' : 'Куратор проекта',
            });
        }

        for (const student of tg.students) {
            if (student.selected) {
                users.push({
                    id: student.userId,
                    fullname: student.fullname,
                    photo: student.photo,
                    role: null,
                });
            }
        }
    }

    return users;
};

export default {
    props: {
        instanceId: String,
        selectedUserIds: Array,
    },
    data: function () {
        return {
            loading: true,
            loadingFailed: false,
            thematicGroups: [],
            searchStr: null,
        };
    },
    computed: {
        displayedThematicGroups: function () {
            const vm = this;
            return vm.searchStr ? vm.thematicGroups.map(tg => {
                return {
                    ...tg,
                    curator: (tg.curator !== null) && (tg.curator.fullname.toLowerCase().indexOf(vm.searchStr.toLowerCase()) !== -1) ? tg.curator : null,
                    students: tg.students.filter(student => student.fullname.toLowerCase().indexOf(vm.searchStr.toLowerCase()) !== -1),
                };
            }) : vm.thematicGroups;
        },
        availableUsersCount: function () {
            const vm = this;
            let counter = 0;
            for (const tg of vm.thematicGroups) {
                if (tg.curator) {
                    counter++;
                }
                counter += tg.students.length;
            }
            return counter;
        },
        selectedUsers: vm => getSelectedUsers(vm.thematicGroups),
        selectedUsersCount: vm => vm.selectedUsers.length,
    },
    methods: {
        load: async function () {
            const vm = this;
            vm.loading = true;
            try {
                const responseData = await datasource.getTeam(vm.instanceId);

                const thematicGroups = responseData.thematicGroups;

                vm.thematicGroups = processLoadedThematicGroups(thematicGroups, vm.selectedUserIds);
                vm.loadingFailed = false;
            }
            catch {
                vm.loadingFailed = true;
            }
            finally {
                vm.loading = false;
            }
        },
        save: function (close) {
            eventBus.emit(MEETING_PARTICIPANTS_SELECTED, this.selectedUsers);

            if (close) {
                close();
            }
        },
        toggleThematicGroup: function (thematicGroup, selected) {
            if (thematicGroup.curator) {
                thematicGroup.curator.selected = selected;
            }
            for (const student of thematicGroup.students) {
                student.selected = selected;
            } 
        },
    },
    created: function () {
        this.load();
    },
    components: {
        Loader,
        Modal,
        Scrollable,
        UserAvatar,
    },
}
</script>

<style lang="less" scoped>
    .search {
        margin-bottom: 16px;
    }

    .stat {
        margin-bottom: 20px;

        &-property {
            color: #adaeb0;

            &-value {
                color: #000;
            }

            &:not(&:last-child) {
                margin-right: 60px;
            }
        }
    }

    .thematic-group {
        display: flex;
        flex-direction: column;

        &-title {
            color: #4f5155;
            font-size: 14px;
            font-weight: 500;
        }
    }

    .participant {
        display: flex;
        justify-content: flex-start;
        align-items: center;
        margin-bottom: 10px;

        &-selected {
            margin-right: 10px;
        }

        &-name {
            margin-left: 10px;
        }

        &-role {
            color: #adaeb0;
        }
    }
</style>