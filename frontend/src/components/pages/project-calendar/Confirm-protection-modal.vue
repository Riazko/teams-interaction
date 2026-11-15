<template>
    <Modal size="lg">
        <template #header><span style="color: #45474b;">Подтверждение</span></template>
        <div style="color: #45474b;">При назначении Защиты проекта письмо с приглашением к участию со ссылкой на форму цифрового отзыва будет автоматически отправлено:</div>
        
        <div class="mt-2">
            <span class="label">Заказчику проекта: </span>
            <span>
                {{ allParcipants?.customer?.fullname }}, (<span style="color: #3b94ea;">{{ allParcipants?.customer?.contacts?.email }}</span>)
            </span>
        </div>

        <div v-if="allParcipants?.experts?.length" class="mt-2">
            <span class="label">Экспертам: </span>
            <span v-for="expert, index in allParcipants?.experts" :key="expert.fullName">
                {{ expert?.fullname }}, {{ expert?.organization }} <span style="color: #3b94ea;">{{ expert?.contacts?.email && '('+ expert?.contacts?.email + ')' }}</span>{{ index === allParcipants?.experts.length - 1  ? '' : ', ' }}
            </span>
        </div>

        <div class="mt-2">
            <span class="label">А также студентам команды проекта, РОПу, куратору</span>
        </div>

        <template #footer="{ close }">
            <button class="btn btn-secondary" @click="close()">Отмена</button>
            <button class="btn btn-primary" :disabled="saving" @click="() => handleSave(close)"><font-awesome-icon />Подтвердить</button>
        </template>
    </Modal>
</template>

<script>

import Modal from '../../shared/modal.vue';



export default {
    props: {
        save: Function,
        allParcipants: Object
    },
    data: function () {
        return {
            
        };
    },
    methods: {
        handleSave: function (close) {
            this.save()
            close()
        }
    },
    components: {
        Modal,
    },
}
</script>

<style scoped>
    .label {
        font-weight: 500;
        color: #45474b;
    }
</style>