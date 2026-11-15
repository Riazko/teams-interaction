<template>
    <Modal size="lg">
        <template #header>Выбрать эксперта</template>

        <div class="mb-3">
            <input type="text" placeholder="Введите ФИО, почту, ИНН или название организации" v-model="searchTerm" />
        </div>

        <div class="mb-3 d-flex flex-row justify-content-between align-items-center">
            <div class="flex-fill pe-2" style="max-width: 50%;">
                <label class="form-label">Образовательная программа</label>
                <select class="custom-select" v-model="programId">
                    <option :value="null">---</option>
                    <option :value="program.uniId" v-for="program in programs" :key="program.uniId">{{ program.code }} {{ program.name }}</option>
                </select>
            </div>
            <div class="flex-fill ps-2" style="max-width: 50%;">
                <label class="form-label">Навыки и компетенции</label>
                <select class="custom-select" v-model="competenceId">
                    <option :value="null">---</option>
                    <option :value="competence.id" v-for="competence in competences" :key="competence.id">{{ competence.name }}</option>
                </select>
            </div>
        </div>

        <Loader :isLoading="loading" :hasFailed="loadingFailed">
            <Scrollable :horizontal="true">
                <table>
                    <tbody>
                        <tr v-for="expert in experts" :key="expert.id">
                            <td>
                                <input type="checkbox" :checked="isExpertSelected(expert.userId)" @click.stop="toggleExpert($event, expert.userId)" />
                            </td>
                            <td>
                                <UserAvatar :user="{ fullname: buildFullname(expert.user.lastName, expert.user.firstName, expert.user.middleName) }" v-if="expert.user" />
                            </td>
                            <td>
                                <p class="text-nowrap" v-if="expert.user">
                                    {{ buildFullname(expert.user.lastName, expert.user.firstName, expert.user.middleName) }} 
                                    <img src="./verified.svg" alt="верифицирован" title="верифицирован" v-if="expert.user.verificationStatus === 'approved'" />
                                    <img src="./noverified.svg" alt="не верифицирован" title="не верифицирован" v-else />
                                </p>
                                <p class="text-body-secondary" v-if="expert.user && expert.user.org && expert.user.org.fullOrgName">{{ expert.user.org.fullOrgName }}</p>
                                <p class="text-nowrap">
                                    <a :href="'mailto:' + expert.user.email" v-if="expert.user && expert.user.email">{{ expert.user.email }}</a>
                                </p>
                            </td>
                            <td class="text-end">
                                <span class="text-nowrap user-status-active" v-if="expert.user && (expert.user.activationStatus === 'Activated')">Активирован</span>
                                <span class="text-nowrap user-status-inactive" v-else>Не активирован</span>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </Scrollable>
            <div class="d-flex justify-content-center">
                <Paginator :pagesize="pageSize" :count="expertsCount" v-model="pageNum" />
            </div>
        </Loader>

        <template #footer="{ close }">
            <div class="d-flex flex-row justify-content-between align-items-center flex-fill">
                <span class="text-body-secondary">
                    <template v-if="0 < selectedExperts.length">{{ countText }}</template>
                    <template v-else>Не выбрано ни одного эксперта</template>
                </span>
                <div class="d-flex flex-row justify-content-end align-items-center gap-2">
                    <button class="btn btn-secondary" @click="close()">Отмена</button>
                    <button class="btn btn-primary" @click="invite(close)" :disabled="saving">Пригласить</button>
                </div>
            </div>
        </template>
    </Modal>
</template>

<script>
import datasource from '../../../services/datasource';
import { MESSAGE_NOT_SAVED } from '../../../constants/messages';
import pluralizer from '../../../services/pluralizer';
import toaster from '../../../services/toaster';
import Loader from '../../shared/loader.vue';
import Modal from '../../shared/modal.vue';
import Paginator from '../../shared/paginator.vue';
import Scrollable from '../../shared/scrollable.vue';
import UserAvatar from '../../shared/user-avatar.vue';

const PAGE_SIZE = 4;

export default {
    props: {
        workspaceId: String,
    },
    data: function () {
        return {
            programs: [],
            programId: null,
            competences: [],
            competenceId: null,
            loading: true,
            loadingFailed: false,
            experts: [],
            expertsCount: 0,
            pageSize: PAGE_SIZE,
            pageNum: 1,
            searchTerm: null,
            selectedExperts: [],
            saving: false,
        };
    },
    computed: {
        countText: vm => pluralizer.pluralize(vm.selectedExperts.length, `Выбран ${vm.selectedExperts.length} эксперт`, `Выбрано ${vm.selectedExperts.length} эксперта`, `Выбрано ${vm.selectedExperts.length} экспертов`),
    },
    methods: {
        buildFullname: function (l, f, m) {
            try {
                const parts = [];
                if (l) parts.push(l);
                if (f) parts.push(f);
                if (m) parts.push(m);

                return parts.join(' ');
            }
            catch {
                console.error('Invalid expert full name', l, f, m);
            }
            return null;
        },
        isExpertSelected: function (userId) {
            return this.selectedExperts.indexOf(userId) !== -1;
        },
        toggleExpert: function (event, userId) {
            const vm = this;
            var chk = event.target.checked;
            var index = vm.selectedExperts.indexOf(userId);
            if (chk) {
                if (index === -1) {
                    vm.selectedExperts.push(userId);
                }
            } else {
                vm.selectedExperts.splice(index, 1);
            }
        },
        load: async function () {
            const vm = this;
            vm.loading = true;
            try {
                const responseData = await datasource.getExperts({
                    limit: vm.pageSize,
                    page: vm.pageNum,
                    search: vm.searchTerm,
                    program: vm.programId,
                    comps: vm.competenceId,
                });

                vm.experts = responseData.data;
                vm.expertsCount = responseData.count;
                vm.loadingFailed = false;
            }
            catch {
                vm.loadingFailed = true;
            }
            finally {
                vm.loading = false;
            };
        },
        invite: async function (close) {
            const vm = this;
            vm.saving = true;

            let success = false;
            let errorMessage = null;
            try {
                await datasource.inviteExperts(vm.workspaceId, vm.selectedExperts);
                success = true;
            }
            catch (e) {
                success = false;

                if (e.response.data.message) {
                    errorMessage = e.response.data.message;
                }
            }
            finally {
                vm.saving = false;
            }

            if (success) {
                toaster.success("Эксперт приглашен");

                if (close) {
                    close();
                }
            } else {
                if (errorMessage) {
                    toaster.error(errorMessage, MESSAGE_NOT_SAVED);
                } else {
                    toaster.error(MESSAGE_NOT_SAVED);
                }
            }
        },
    },
    created: async function () {
        this.programs = await datasource.getExpertsPrograms();
        this.competences = await datasource.getExpertsCompetences();
        this.load();
    },
    watch: {
        pageNum: function () {
            this.load();
        },
        searchTerm: function () {
            this.pageNum = 1;
            this.load();
        },
        programId: function () {
            this.pageNum = 1;
            this.load();
        },
        competenceId: function () {
            this.pageNum = 1;
            this.load();
        },
    },
    components: {
        Loader,
        Modal,
        Paginator,
        Scrollable,
        UserAvatar,
    },
};
</script>

<style scoped>
.user-status-active {
    height: 22px;
    border-radius: 20px;
    padding: 4px 10px;
    font-size: 12px;
    line-height: 14px;
    background: #00a36633;
    color: #02bc77;
}

.user-status-inactive {
    height: 22px;
    border-radius: 20px;
    padding: 4px 10px;
    font-size: 12px;
    line-height: 14px;
    color: #838790;
    background: #292c331c;
}
</style>