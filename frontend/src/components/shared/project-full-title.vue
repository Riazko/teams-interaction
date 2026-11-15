<template>
    <span>
        <template v-if="project.passport_number">{{ project.passport_number }}. </template>
        <template v-if="project.project_name">{{ project.project_name }} </template>
        <template v-if="project.instance_number">({{ project.instance_number }})</template>
    </span>
</template>

<script>
export default {
    props: {
        project: Object,
    },
}
</script>