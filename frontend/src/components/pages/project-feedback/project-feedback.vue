<template>
    <div>
        <PageTitle title="Отзывы по проекту" />

        <Card class="project-feedback__project-card">
            <div class="project-feedback">
                <div class="project-feedback__label">Название проекта:</div>
                <div class="project-feedback__title">{{ projectTitle }}</div>
                <div class="project-feedback__team">Команда № {{ teamNumber }}</div>
            </div>
        </Card>

        <ProjectFeedbackTeamResults
            class="project-feedback__section"
            :feedbacksAll="feedbacksAll"
            :loading="feedbacksLoading"
            :loadingFailed="feedbacksLoadingFailed"
        />

        <ProjectFeedbackIndividualResults
            class="project-feedback__section"
            :feedbacksAll="feedbacksAll"
            :loading="feedbacksLoading"
            :loadingFailed="feedbacksLoadingFailed"
        />
    </div>
</template>

<script>
import datasource from '../../../services/datasource';
import { mapStores } from 'pinia';
import ProjectFeedbackIndividualResults from './components/project-feedback-individual-results.vue';

import { useWorkspaceStore } from '../../../stores/workspace-store';
import ProjectFeedbackTeamResults from './components/project-feedback-team-results.vue';

import Card from '../../shared/card.vue';
import PageTitle from '../../shared/page-title.vue';

export default {
    props: {
        workspaceId: String,
    },
    data: function () {
        return {
            feedbacksAll: null,
            feedbacksLoading: false,
            feedbacksLoadingFailed: false,
        };
    },
    computed: {
        ...mapStores(useWorkspaceStore),
        project: vm => vm.workspaceStore.project || {},
        projectTitle: vm => vm.project.project_name || '',
        teamNumber: vm => vm.project.instance_number || '',
    },
    methods: {
        loadFeedbacksAll: async function () {
            this.feedbacksLoading = true;

            try {
                this.feedbacksAll = await datasource.getProjectFeedbacksAll(this.workspaceId);

                this.feedbacksLoadingFailed = false;
            } catch {
                this.feedbacksLoadingFailed = true;
            } finally {
                this.feedbacksLoading = false;
            }
        },
    },
    mounted: function () {
        this.loadFeedbacksAll();
    },
    watch: {
        workspaceId: function () {
            this.loadFeedbacksAll();
        },
    },
    components: {
        Card,
        PageTitle,
        ProjectFeedbackTeamResults,
        ProjectFeedbackIndividualResults,
    },
};
</script>

<style lang="less" scoped>
.project-feedback {
    padding: 4px 0;

    &__label {
        margin-bottom: 8px;
        color: #787c85;
        font-size: 14px;
    }

    &__title {
        margin-bottom: 8px;
        color: #1e70cd;
        font-size: 20px;
        line-height: 1.4;
    }

    &__team {
        color: #45474b;
        font-size: 16px;
        line-height: 1.4;
    }

    &__project-card,
    &__section {
        margin-bottom: 16px;
    }
}
</style>