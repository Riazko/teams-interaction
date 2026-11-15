<template>
    <Modal
        size="lg"
        :modal-style="modalStyle"
    >
        <template #header>
            <h2 style="font-size: 20px; font-weight: 500;">Выбрать партнёра</h2>
        </template>

        <p style="color: #838790; font-weight: 500;">
            Выберите одного или нескольких партнёров
        </p>

        <SearchInputMenu v-model="searchText" style="margin-top: 10px;" placeholder="Поиск" />

        <p v-if="loading" style="margin-top: 16px; color: #838790;">
            Загрузка...
        </p>

        <p
            v-if="!loading && partners.length === 0"
            style="margin-top: 16px; color: #838790;"
        >
            Партнёры не найдены
        </p>

        <ul
            ref="partnersList"
            class="list-unstyled filter-partners"
            @scroll="handlePartnersScroll"
        >
            <li v-for="partner in partners" :key="partner.id" style="display: flex; gap: 10px;">
                <label class="custom-checkbox">
                    <input
                        type="checkbox"
                        :checked="getCheckedValue(partner)"
                        @change="(e) => handleSelectPartner(e, partner)"
                    />
                    <span class="label-text"></span>
                </label>

                <span class="label-text">{{ partner.title }} ({{ partner.inn }})</span>
            </li>

            <li v-if="loadingMore" class="filter-partners__loader">
                Загрузка...
            </li>
        </ul>

        <template #footer="{ close }">
            <button class="btn btn-secondary" @click="close()">Отмена</button>
            <button class="btn btn-primary" @click="() => handleClickSelect(close)">
                <font-awesome-icon />Выбрать
            </button>
        </template>
    </Modal>
</template>

<script>
import _ from 'lodash';

import SearchInputMenu from '@/components/shared/searchInputMenu.vue';
import Modal from '../../shared/modal.vue';
import datasource from '../../../services/datasource';
import toaster from '../../../services/toaster';

export default {
    props: {
        selectedPartners: Array,
        updateSelectedPartners: Function,
    },
    data: function () {
        return {
            searchText: '',
            partners: [],
            total: 0,
            page: 1,
            size: 15,
            loading: false,
            loadingMore: false,
            localSelectedPartners: [...this.selectedPartners],
        };
    },
    computed: {
        hasMore: vm => vm.partners.length < vm.total,
        modalStyle: function () {
            return {
                overflow: 'hidden',
            };
        },
    },
    watch: {
        searchText: function () {
            this.debouncedLoadPartners();
        },
    },
    created: function () {
        this.debouncedLoadPartners = _.debounce(this.loadPartners, 300);
        this.loadPartners();
    },
    methods: {
        normalizePartner: function (partner) {
            return {
                id: partner.id,
                title: partner.displayedName,
                inn: partner.inn
            };
        },
        loadPartners: async function () {
            this.page = 1;
            this.loading = true;

            try {
                const response = await datasource.getCompanies({
                    search: this.searchText,
                    page: this.page,
                    size: this.size,
                });

                const items = Array.isArray(response) ? response : response.items;

                this.partners = items.map(this.normalizePartner);
                this.total = response.total || this.partners.length;
            }
            catch {
                this.partners = [];
                this.total = 0;
                toaster.error('Не удалось получить данные');
            }
            finally {
                this.loading = false;
            }
        },
        loadNextPage: async function () {
            if (this.loading || this.loadingMore || !this.hasMore) {
                return;
            }

            this.loadingMore = true;

            try {
                const nextPage = this.page + 1;
                const response = await datasource.getCompanies({
                    search: this.searchText,
                    page: nextPage,
                    size: this.size,
                });

                const items = Array.isArray(response) ? response : response.items;

                this.partners = [
                    ...this.partners,
                    ...items.map(this.normalizePartner),
                ];
                this.total = response.total || this.partners.length;
                this.page = nextPage;
            }
            catch {
                toaster.error('Не удалось получить данные');
            }
            finally {
                this.loadingMore = false;
            }
        },
        handleSelectPartner: function (e, partner) {
            if (e?.target?.checked) {
                this.localSelectedPartners.push(partner);
            } else {
                this.localSelectedPartners = this.localSelectedPartners.filter(item => item.id !== partner.id);
            }
        },
        handleClickSelect: function (close) {
            this.updateSelectedPartners(this.localSelectedPartners);
            close();
        },
        getCheckedValue: function (partner) {
            return this.localSelectedPartners.some(item => item.id === partner.id);
        },
        handlePartnersScroll: function (e) {
            const { scrollTop, scrollHeight, clientHeight } = e.target;
            const scrollOffset = 80;

            if (scrollTop + clientHeight >= scrollHeight - scrollOffset) {
                this.loadNextPage();
            }
        },
    },
    components: {
        Modal,
        SearchInputMenu,
    },
};
</script>

<style scoped lang="less">
    .filter-partners {
        display: flex;
        flex-direction: column;
        gap: 10px;
        margin-top: 16px;
        max-height: 400px;
        overflow: hidden auto;
        scrollbar-width: thin;
        scrollbar-color: #c4c4c4 #fff;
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

    .filter-partners__loader {
        color: #838790;
        padding: 8px 0;
        text-align: center;
    }
</style>