<template>
    <Modal size="lg">
        <template #header>
            <h2 style="font-size: 20px; font-weight: 500;">{{ title }}</h2>
        </template>

        <p style="color: #838790; font-weight: 500;">{{ description }}</p>

        <SearchInputMenu v-model="searchText" style="margin-top: 10px;"/>

        <p
            v-if="filteredPrograms.length === 0"
            style="margin-top: 16px; color: #838790;"
        >
            {{ emptyText }}
        </p>

        <ul class="list-unstyled filter-program">
            <li v-for="program in filteredPrograms" :key="program.id" style="display: flex; gap: 10px;">
                <label class="custom-checkbox"><input type="checkbox" @change="(e) => handleSelectProgram(e, program)" :checked="getCheckedValue(program)"  />
                    <span class="label-text"></span>
                </label>
                <span class="label-text"> <span style="color: #3b94ea;">{{ program.code }} </span> {{ program.title }}</span>
            </li>
        </ul>

        <template #footer="{ close }">
            <button class="btn btn-secondary" @click="close()">Отмена</button>
            <button class="btn btn-primary" @click="() => handleClickSelect(close)"><font-awesome-icon />Выбрать</button>
        </template>
    </Modal>
</template>

<script>
import SearchInputMenu from '@/components/shared/searchInputMenu.vue';
import Modal from '../../shared/modal.vue';

export default {
    props: {
       programs: Array,
       selectedPrograms: Array,
       updateSelectedPrograms: Function,
       title: {
            type: String,
            default: 'Выбрать образовательную программу'
        },
        description: {
            type: String,
            default: 'Выберите одну или несколько образовательных программ'
        },
        emptyText: {
            type: String,
            default: 'Образовательные программы не найдены'
        }
    },
    data: function () {
        return {
            searchText: '',
            localeSelectedPrograms: [...this.selectedPrograms]
        }
    },
    methods: {
        handleSelectProgram: function(e, program) {
            if(e?.target?.checked) {
                this.localeSelectedPrograms.push(program)
            } else this.localeSelectedPrograms = this.localeSelectedPrograms.filter(item => item.id !== program.id)
        },
        handleClickSelect: function(close) {
            this.updateSelectedPrograms(this.localeSelectedPrograms)
            close()
        },
        getCheckedValue: function(program) {
            const cur = this.localeSelectedPrograms.find(item => {
                return item.id === program.id
            })
            return cur
        }
    },
    computed: {
        filteredPrograms: vm => vm.programs.filter(program => program?.title.toLowerCase().includes(vm.searchText.toLowerCase()) || program?.code.toLowerCase().includes(vm.searchText.toLowerCase()))
    },
    components: {
        Modal,
        SearchInputMenu
    },
}
</script>

<style scoped lang="less">
    .filter-program {
        display: flex;
        flex-direction: column;
        gap: 10px;
        margin-top: 16px;
        max-height: 400px;
        overflow: hidden auto;
        scrollbar-width: thin;
        scrollbar-color: #c4c4c4 #fff;

        @supports selector(::-webkit-scrollbar) {
            &::-webkit-scrollbar {
                width: 6px;
            }

            &::-webkit-scrollbar-track {
                background-color: #fff;
            }

            &::-webkit-scrollbar-button {
                display: none;
            }

            &::-webkit-scrollbar-thumb {
                background-color: #c4c4c4;
            }
        }
    }

    .custom-checkbox {
        position: relative;
        display: inline-flex;
        align-items: center;
        cursor: pointer;

        input[type="checkbox"] {
            position: absolute;
            width: 1px;
            height: 1px;
            margin: -1px;
            padding: 0;
            overflow: hidden;
            clip: rect(0 0 0 0);
            clip-path: inset(50%);
            white-space: nowrap;
            border: 0;
        }

        input[type="checkbox"] ~ .label-text::before {
            border-radius: 0.25rem;
        }

        input[type="checkbox"]:checked ~ .label-text::before {
            border-color: #4ca7ff;
            background-color: #4ca7ff;
            background-image: url("data:image/svg+xml;charset=utf8,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 9.5 7.5'%3E%3Cpolyline points='0.75 4.35 4.18 6.75 8.75 0.75' style='fill:none;stroke:%23fff;stroke-linecap:round;stroke-linejoin:round;stroke-width:1.5px'/%3E%3C/svg%3E");
            background-size: 65%;
        }

        .label-text::before {
            content: "";
            display: inline-block;
            width: 18px;
            height: 18px;
            background-color: #fff;
            background-position: center center;
            background-repeat: no-repeat;
            transition: all 0.2s;
            border: 1px solid #292c331c;
        }
    }

</style>