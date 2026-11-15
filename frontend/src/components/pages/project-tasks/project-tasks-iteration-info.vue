<template>
    <Card class="iteration-info-container">
        <div class="d-flex justify-content-between align-items-center mb-1">
            <div>
                <p class="fw-bold">Итерация: {{ iteration.title }}</p>
            </div>
            <div class="d-flex justify-content-between align-items-center gap-2" v-if="iteration.canChange || iteration.canDelete">
                <button class="btn btn-xs btn-outline-secondary" @click="changeIteration()" v-if="iteration.canChange">Редактировать</button>
                <button class="btn btn-xs btn-outline-danger" @click="deleteIteration()" v-if="iteration.canDelete">Удалить</button>
            </div>
        </div>

        <p>{{ iteration.description }}</p>

        <template #footer>
            <ul class="list-unstyled m-0">
                <li v-if="iteration.dates.beginning"><span class="text-body-secondary">Дата начала:</span> {{ formatDate(iteration.dates.beginning) }}</li>
                <li v-if="iteration.dates.ending"><span class="text-body-secondary">Дата окончания:</span> {{ formatDate(iteration.dates.ending) }}</li>
            </ul>
        </template>
    </Card>
</template>

<script>
import dateutils, { DATE_FORMAT_LONG } from '../../../services/dateutils';

import Card from '../../shared/card.vue';
import ChangeIterationModal from './project-tasks-modal-iteration-change.vue';
import DeleteIterationModal from './project-tasks-modal-iteration-delete.vue';

export default {
    props: {
        iteration: Object,
        iterations: []
    },
    methods: {
        formatDate: function (value) {
            return dateutils.formatIsoDateTime(value, DATE_FORMAT_LONG);
        },
        changeIteration: function () {
            this.$modals.open(ChangeIterationModal, {
                iteration: this.iteration,
                iterations: this.iterations
            });
        },
        deleteIteration: function() {
            this.$modals.open(DeleteIterationModal, {
                iteration: this.iteration,
            });
        },
    },
    components: {
        Card,
    },
}
</script>