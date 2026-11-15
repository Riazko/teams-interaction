<template>
    <div>
        <div class="widgets">
            <div class="widget-team">
                <TeamWidget :instanceId="instanceId" />
            </div>
            <div class="widget-progress">
                <ProgressWidget :instanceId="instanceId" />
            </div>
            <div class="widget-documents">
                <DocumentsWidget :instanceId="instanceId" />
            </div>
            <div class="widget-calendar">
                <CalendarWidget :instanceId="instanceId" />
            </div>
        </div>
        <ProjectDetails class="mt-4" :instanceId="instanceId" />
    </div>
</template>

<script>
import TeamWidget from './project-about-team.vue';
import ProgressWidget from './project-about-progress.vue';
import DocumentsWidget from './project-about-docs.vue';
import CalendarWidget from './project-about-calendar.vue';
import ProjectDetails from './project-about-details.vue';

export default {
    props: {
        workspaceId: String,
    },
    computed: {
        instanceId: vm => vm.workspaceId, // ID экземпляра проекта - это то же самое, что ID рабочего пространства (сайта)
    },
    components: {
        TeamWidget,
        ProgressWidget,
        DocumentsWidget,
        CalendarWidget,
        ProjectDetails,
    },
}
</script>

<style lang="less" scoped>
    @import url("@/styles/rules.less");

    .widgets {
        display: grid;
        gap: 22px;
        grid-template-columns: repeat(3, 1fr);
        grid-template-rows: repeat(2, 1fr);
        grid-template-areas:
            "A B C"
            "A B D";
        max-height: 502px;

        @media @mobile-version {
            grid-template-columns: auto;
            grid-template-rows: repeat(4, 1fr);
            grid-template-areas:
                "A"
                "B"
                "C"
                "D";
            max-height: 1000px;
        }
    }

    .widget-team {
        grid-area: A;
        overflow: hidden;
    }

    .widget-progress {
        grid-area: B;
        overflow: hidden;
    }

    .widget-documents {
        grid-area: C;
        overflow: hidden;
    }

    .widget-calendar {
        grid-area: D;
        overflow: hidden;
    }
</style>