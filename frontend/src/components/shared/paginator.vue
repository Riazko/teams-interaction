<template>
    <ul class="pagination" v-if="pagesCount > 1">
        <li v-for="i in pagesRanges" :key="i" class="page-item" :class="{ active: i === modelValue, disabled: i === null }">
            <a class="page-link" @click="selectPage(i)">{{ i }}</a>
        </li>
    </ul>
</template>

<script>
const wrapCount = 2;
const range = function (start, end) {
    return Array(end - start + 1).fill().map((_, idx) => start + idx);
};

export default {
    compatConfig: {
        MODE: 3,
    },
    props: {
        count: Number,
        pagesize: Number,
        modelValue: Number,
    },
    emits: [
        'update:modelValue',
    ],
    data: function () {
        return {};
    },
    computed: {
        pagesCount: function () {
            return Math.ceil(this.count / this.pagesize);
        },
        pagesRanges: function () {
            // Do not change it, it`s magic!
            if (4*wrapCount < this.pagesCount) {
                if (this.modelValue <= 1 + 2*wrapCount + 1) {
                    const first = range(1, this.modelValue + wrapCount);
                    const last = range(this.pagesCount - wrapCount, this.pagesCount);
                    return [].concat(first, null, last);
                } else if (this.pagesCount - 2*wrapCount - 1 <= this.modelValue) {
                    const first = range(1, 1 + wrapCount);
                    const last = range(this.modelValue - wrapCount, this.pagesCount);
                    return [].concat(first, null, last);
                } else {
                    const first = range(1, 1 + wrapCount);
                    const last = range(this.pagesCount - wrapCount, this.pagesCount);
                    const middle = range(this.modelValue - wrapCount, this.modelValue + wrapCount);
                    return [].concat(first, null, middle, null, last);
                }
            } else {
                return range(1, this.pagesCount);
            }
        },
    },
    methods: {
        selectPage: function (pagenum) {
            this.$emit('update:modelValue', pagenum);
        },
    },
};
</script>

<style scoped>
    .pagination {
        display: flexbox;
        display: flex;
        padding-left: 0;
        list-style: none;
        border-radius: 0.25rem;
    }

    .pagination .page-item.disabled {
        width: 10px;
    }

    .pagination .page-item.disabled .page-link {
        color: #d1d2d3;
        pointer-events: none;
        cursor: auto;
        background-color: transparent;

        /* border-color: rgba(24,28,33,0.06); */

        border: 1px solid transparent;
    }

    .pagination .page-link,
 .pagination .page-link > a {
        min-width: calc(2.144rem + 2px);
        text-align: center;
        line-height: 1 !important;
        border-radius: 0.25rem;
    }

    .pagination .page-item:first-child .page-link {
        margin-left: 0;
        border-top-left-radius: 0.25rem;
        border-bottom-left-radius: 0.25rem;
    }

    .pagination .page-link:not(:disabled, .disabled) {
        cursor: pointer;
    }

    .pagination .page-link {
        height: 2.41em;
        position: relative;
        display: block;
        padding: 0.625rem 0.3125rem;
        margin-left: -1px;
        line-height: 1;
        color: #a3a4a6;
        background-color: transparent;
        border: 1px solid rgb(24 28 33 / 6%);
    }

    .pagination .page-link:hover {
        z-index: 2;
        color: #4e5155;
        text-decoration: none;
        background-color: transparent;
        border-color: rgb(24 28 33 / 10%);
    }

    .pagination .page-item.active .page-link,
 .pagination .page-item.active .page-link:hover,
 .pagination .page-item.active .page-link:focus,
 .pagination li.active > a:not(.page-link),
 .pagination li.active > a:not(.page-link):hover,
 .pagination li.active > a:not(.page-link):focus {
        border-color: #26b4ff !important;
        background-color: #26b4ff !important;
        color: #fff !important;
    }

    .pagination .page-item + .page-item .page-link,
 .pagination li + li > a:not(.page-link) {
        margin-left: 0.1875rem;
    }
</style>