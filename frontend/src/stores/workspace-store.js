import { defineStore } from 'pinia';
import { ref } from 'vue';

import datasource from '../services/datasource';

export const useWorkspaceStore = defineStore('workspace', () => {

    const permissions = ref({});
    const roles = ref({});
    const project = ref({});

    const isReady = ref(false);
    const httpResponseCode = ref(0);

    /**
     * Запросить данные с сервера
     */
    async function load(workspaceId) {
        isReady.value = false;

        try {
            const responseData = await datasource.getBriefInfo(workspaceId);

            httpResponseCode.value = 200;

            permissions.value = responseData.permissions;
            roles.value = responseData.roles;
            project.value = {
                passport_number: responseData.project.passportNumber,
                project_name: responseData.project.title,
                instance_number: responseData.instanceNumber,
            };
        }
        catch (error) {
            permissions.value = {};
            roles.value = {};
            project.value = null;

            httpResponseCode.value = error.response.status;
        }
        finally {
            isReady.value = true;
        }
    }

    return { load, isReady, httpResponseCode, permissions, roles, project }
})