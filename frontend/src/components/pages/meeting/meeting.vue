<template>
    <Loader :isLoading="loading" :hasFailed="loadingFailed" />
</template>

<script>
import datasource from '../../../services/datasource';
import navigation from '../../../routing/navigation';
import Loader from '../../shared/loader.vue';

export default {
    props: {
        meetingId: String,
    },
    data: function () {
        return {
            loading: true,
            loadingFailed: false,
        };
    },
    created: async function () {
        const vm = this;
        try {
            const responseData = await datasource.getEventWorkspace(vm.meetingId);

            if (responseData && responseData.workspaceId) {
                vm.$router.push(navigation.getRouterLinkToCalendarMeetingPage(responseData.workspaceId, vm.meetingId));
            }
        }
        catch {
            vm.loadingFailed = true;
        }
        finally {
            vm.loading = false;
        }
    },
    components: {
        Loader,
    },
}
</script>