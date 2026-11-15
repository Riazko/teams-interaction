<template>
    <ul class="breadcrumbs fw-medium mx-0 mt-0 mb-3 p-0">
        <li class="d-inline-block"><router-link to="/">Список проектов</router-link></li>
        <li class="d-inline-block"><span class="arrow"></span></li>
        <li class="d-inline-block text-body-secondary"><slot></slot></li>
    </ul>
</template>

<script>
    import { useWorkspaceStore } from '../../../stores/workspace-store';
    import { mapStores } from 'pinia';

    export default {
         computed: {
            ...mapStores(useWorkspaceStore),
            userRoles: vm => vm.workspaceStore.roles,
        },
    }
</script>
    
<style scoped>
.arrow {
    display: inline-block;
    position: relative;
    top: -1px;
    width: 6px;
    height: 6px;
    border: 1px solid #a3a4a6;
    border-top: 0;
    border-left: 0;
    margin: 0 7px;
    transform: rotate(-45deg);
    transform: rotate(-45deg);
}
</style>