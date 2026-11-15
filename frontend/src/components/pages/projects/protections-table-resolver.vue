<template>
    <ProtectionsTableExternal
        v-if="isExternal"
        :protections="protections"
    />

    <ProtectionsTableInternal
        v-else
        :protections="protections"
        :selection-enabled="selectionEnabled"
        :selected-project-ids="selectedProjectIds"
        @feedback-saved="$emit('feedback-saved')"
        @selection-change="$emit('selection-change', $event)"
    />
</template>

<script>
import { mapStores } from 'pinia';

import { useUserStore } from '../../../stores/user-store';
import ProtectionsTableExternal from './protections-table-external.vue';
import ProtectionsTableInternal from './protections-table-internal.vue';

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
    computed: {
        ...mapStores(useUserStore),
        isExternal: vm => vm.userStore.user.roles.isExternal,
    },
    components: {
        ProtectionsTableExternal,
        ProtectionsTableInternal,
    },
}
</script>
