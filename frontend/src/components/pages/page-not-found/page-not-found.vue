<template>
    <PageLayout>
        <template #menu>
            <ProjectsMenu />
        </template>
        <template #head>
            <PageHeader :searching="false" />
        </template>
        <template #main>
            <h2 class="mb-3">404: Страница не найдена</h2>
            <p><router-link :to="{ name: ROUTE_NAME_PROJECTS }">Перейти к списку проектов</router-link></p>

            <PageFooter />
        </template>
    </PageLayout>
</template>

<script>
import { ROUTE_NAME_PROJECTS } from '../../../routing/route_name';

import PageLayout from '../../layout/page-layout.vue';
import PageHeader from '../../layout/page-header.vue';
import PageFooter from '../../layout/page-footer.vue';

export default {
    data: function () {
        return {
            ROUTE_NAME_PROJECTS,
        };
    },
    components: {
        PageLayout,
        PageHeader,
        PageFooter,
    },
}
</script>