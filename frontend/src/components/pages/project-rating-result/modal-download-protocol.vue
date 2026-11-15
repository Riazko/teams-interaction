<template>
    <Modal size="sm">
        <template #header>Протоколы экспертной комиссии</template>

        <Loader :isLoading="loading" :hasFailed="loadingFailed">
            <div class="mb-3" v-for="subgroup in subgroups" :key="subgroup.subgroupId">
                <label class="form-label">Протокол для подгруппы: <template v-for="(student, i) in subgroup.students">{{ student }}<template v-if="i !== (subgroup.students.length - 1)">, </template></template></label>
                <p>Скан протокола: <span v-if="subgroup.hasProtocol"><a href="javascript:void(0)" @click="downloadProtocol(subgroup.subgroupId)">скачать</a></span><span v-else>не загружен</span></p>
            </div>
        </Loader>

        <template #footer="{ close }">
            <button class="btn btn-secondary" @click="close()">Закрыть</button>
        </template>
    </Modal>
</template>

<script>
import datasource from '../../../services/datasource';
import Loader from '../../shared/loader.vue';
import Modal from '../../shared/modal.vue';

export default {
    props: {
        instanceId: String,
    },
    data: function () {
        return {
            loading: true,
            loadingFailed: false,
            subgroups: [],
        };
    },
    methods: {
        load: async function () {
            const vm = this;
            vm.loading = true;
            try {
                vm.subgroups = await datasource.getExpertsScoreOld(vm.instanceId);
                vm.loadingFailed = false;
            }
            catch {
                vm.loadingFailed = true;
            }
            finally {
                vm.loading = false;
            }
        },
        downloadProtocol: async function (subgroupId) {
            await datasource.downloadSubgroupProtocol(subgroupId);
        },
    },
    created: function () {
        this.load();
    },
    components: {
        Loader,
        Modal,
    },
}
</script>