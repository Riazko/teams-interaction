<template>
    <div v-if="recommendedZPAndROP" class="report__recomended">
        <p>
            Куратор считает, что проект может претендовать на размещение на витрине лучших. Заполните отзыв по проекту,
            при необходимости можете отредактировать данные «визитки», заполненные студентом и куратором, и опубликуйте
            проект. Если считаете, что проект не подходит для размещения, снимите отметку «Кандидат на витрину
            проектов».
        </p>
    </div>
    <div v-else-if="recommendedCurator" class="report__recomended">
        <p>
            Команда проекта, считает что проект может претендовать на размещение на витрине лучших проектов, разместила
            отчетные данные и заполнила визитку проекта. Если вы согласны с их решением, заполните свой отзыв
            по проекту, можете отредактировать данные «визитки». Иначе снимите отметку «претендент на витрину».
        </p>
    </div>
    <div v-else-if="recommendedStudent" class="report__recomended">
        <p>Уважаемая команда проекта!</p>
        <p>
            Учитывая вашу заинтересованность в проекте, отдачу и достигнутые результаты, куратор/РОП/зав. проектным обучением рекомендовали этот
            проект на витрину лучших! Вам необходимо заполнить данные для визитки проекта.
        </p>
    </div>
</template>

<script>
    import { mapStores } from 'pinia';

    import { useUserStore } from '@/stores/user-store';
    import { useWorkspaceStore } from '@/stores/workspace-store';
    import { useResultStore } from '../project-result-store';

    /*
Что тут происходит, я и сам не в курсе.
Я не автор.
Я просто вытащил сюда кусок кода, ничего в нем не меняя, когда разбивал огромный компонент на более мелкие и понятные части.
*/

    export default {
        computed: {
            ...mapStores(useUserStore, useWorkspaceStore, useResultStore),

            isZP: vm => vm.userStore.user && vm.userStore.user.roles && vm.userStore.user.roles.isAdmin,

            userRolesInProject: vm => vm.workspaceStore.roles,

            isROP: vm => vm.userRolesInProject.isMainProgramHead,
            isAdditionalROP: vm => vm.userRolesInProject.isProgramHead && !vm.userRolesInProject.isMainProgramHead,
            isAdditionalCurator: vm => vm.userRolesInProject.isCurator && !vm.userRolesInProject.isMainCurator,
            isCurator: vm => vm.userRolesInProject.isMainCurator,
            isStudent: vm => vm.$root.user.roles.isStudent,

            isCandidateForPublishing: vm => vm.resultsData?.isCandidateForPublishing,
            recommendedByAdmin: vm => vm.resultsData?.recommendedByAdmin,
            recommendedByProgramHead: vm => vm.resultsData?.recommendedByProgramHead,
            recommendedByCurator: vm => vm.resultsData?.recommendedByCurator,
            recommendedByStudents: vm => vm.resultsData?.recommendedByStudents,

            recommendedStudent: vm => vm.getIsStudent() && vm.isCandidateForPublishing && (vm.recommendedByCurator || vm.recommendedByProgramHead ||  vm.recommendedByAdmin),
            recommendedCurator: vm => vm.getIsCurator() && vm.isCandidateForPublishing && vm.recommendedByStudents,
            recommendedZPAndROP: vm => (vm.isZP || vm.isROP) && vm.isCandidateForPublishing && (vm.recommendedByCurator || vm.recommendedByStudents),

            resultsData: vm => vm.resultStore.resultsData,
        },
        methods: {
            getIsStudent() {
                return this.isStudent && !this.isCurator && !this.isROP && !this.isZP;
            },
            getIsCurator() {
                const curator = this.isCurator && !this.isStudent && !this.isROP && !this.isZP;
                const curatorAndStudent = this.isCurator && this.isStudent && !this.isROP && !this.isZP;
                const curatorAndROP = this.isCurator && !this.isStudent && this.isROP && !this.isZP;
                const curatorAndZP = this.isCurator && !this.isStudent && !this.isROP && this.isZP;
                const curatorAndROPAndZP = this.isCurator && !this.isStudent && this.isROP && this.isZP;

                return curator || curatorAndStudent || curatorAndROP || curatorAndZP || curatorAndROPAndZP;
            },
        },
    }
</script>

<style scoped>
.report__recomended {
    padding: 1rem;
    background-color: #00a36633;
    border-radius: 4px;
    border: 1px solid #02bc77;
}

.report__recomended p {
    color: #45474b;
    font-weight: 500;
}
</style>