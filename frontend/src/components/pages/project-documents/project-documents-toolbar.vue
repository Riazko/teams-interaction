<template>
    <div>
        <button class="btn btn-primary" :disabled="!canCreate" @click="$emit('create-dir-click')">
            <font-awesome-icon icon="folder-plus" /> Создать папку
        </button>

        <button class="btn btn-primary" :disabled="!canCreate" @click="$emit('create-doc-click')">
            <font-awesome-icon icon="plus" /> Добавить документ
        </button>
    </div>
</template>

<script>
export default {
    props: {
        canCreate: Boolean,
    },
    emits: [
        'create-dir-click',
        'create-doc-click',
    ],
}
</script>