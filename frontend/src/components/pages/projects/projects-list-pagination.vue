<template>
    <div class="projects-list-pagination">
        <div class="projects-list-pagination__page-size">
            <span>Выводить по</span>

            <select
                class="custom-select projects-list-pagination__select"
                v-model.number="internalPageSize"
            >
                <option
                    v-for="option in pageSizeOptions"
                    :key="option"
                    :value="option"
                >
                    {{ option }}
                </option>
            </select>

            <div
                class="projects-list-pagination__page-size-options"
                role="group"
                aria-label="Количество записей на странице"
            >
                <button
                    v-for="option in pageSizeOptions"
                    :key="option"
                    type="button"
                    class="projects-list-pagination__page-size-option"
                    :class="{ 'projects-list-pagination__page-size-option--active': option === pageSize }"
                    :aria-pressed="option === pageSize"
                    @click="selectPageSize(option)"
                >
                    {{ option }}
                </button>
            </div>
        </div>

        <div class="projects-list-pagination__pages">
            <button
                type="button"
                class="projects-list-pagination__button projects-list-pagination__button--mobile"
                aria-label="Первая страница"
                :disabled="modelValue <= 1"
                @click="selectPage(1)"
            >
                «
            </button>

            <button
                type="button"
                class="projects-list-pagination__button"
                aria-label="Предыдущая страница"
                :disabled="modelValue <= 1"
                @click="selectPage(modelValue - 1)"
            >
                ‹
            </button>

            <button
                v-for="(page, index) in pages"
                :key="page ?? `gap-${index}`"
                type="button"
                class="projects-list-pagination__button projects-list-pagination__button--number"
                :class="{ 'projects-list-pagination__button--active': page === modelValue }"
                :disabled="page === null"
                :aria-current="page === modelValue ? 'page' : undefined"
                @click="selectPage(page)"
            >
                {{ page || '...' }}
            </button>

            <span
                class="projects-list-pagination__page-indicator"
                aria-live="polite"
            >
                {{ modelValue }} / {{ pagesCount }}
            </span>

            <button
                type="button"
                class="projects-list-pagination__button"
                aria-label="Следующая страница"
                :disabled="modelValue >= pagesCount"
                @click="selectPage(modelValue + 1)"
            >
                ›
            </button>

            <button
                type="button"
                class="projects-list-pagination__button projects-list-pagination__button--mobile"
                aria-label="Последняя страница"
                :disabled="modelValue >= pagesCount"
                @click="selectPage(pagesCount)"
            >
                »
            </button>
        </div>

        <div class="projects-list-pagination__summary">
            <span class="projects-list-pagination__summary-full">
                Показано с {{ firstItem }} по {{ lastItem }} из {{ count }}
            </span>
            <span class="projects-list-pagination__summary-mobile">
                {{ firstItem }}–{{ lastItem }} из {{ count }}
            </span>
        </div>
    </div>
</template>

<script>
    const range = (start, end) => Array(end - start + 1).fill().map((_, index) => start + index);

    export default {
        props: {
            count: Number,
            modelValue: Number,
            pageSize: Number,
            pageSizeOptions: {
                type: Array,
                default: () => [15, 30, 50, 100],
            },
        },
        emits: ['update:modelValue', 'update:pageSize'],
        computed: {
            pagesCount: vm => Math.max(Math.ceil(vm.count / vm.pageSize), 1),
            firstItem: vm => vm.count === 0 ? 0 : (vm.modelValue - 1) * vm.pageSize + 1,
            lastItem: vm => Math.min(vm.modelValue * vm.pageSize, vm.count),
            internalPageSize: {
                get() {
                    return this.pageSize;
                },
                set(value) {
                    this.$emit('update:pageSize', value);
                    this.$emit('update:modelValue', 1);
                },
            },
            pages: function () {
                if (this.pagesCount <= 7) {
                    return range(1, this.pagesCount);
                }

                if (this.modelValue <= 4) {
                    return [...range(1, 5), null, this.pagesCount];
                }

                if (this.modelValue >= this.pagesCount - 3) {
                    return [1, null, ...range(this.pagesCount - 4, this.pagesCount)];
                }

                return [1, null, this.modelValue - 1, this.modelValue, this.modelValue + 1, null, this.pagesCount];
            },
        },
        methods: {
            selectPageSize: function (option) {
                if (option !== this.pageSize) {
                    this.internalPageSize = option;
                }
            },
            selectPage: function (page) {
                if (!page || page === this.modelValue) {
                    return;
                }

                this.$emit('update:modelValue', page);
            },
        },
    };
</script>

<style lang="less" scoped>
.projects-list-pagination {
    position: sticky;
    bottom: 0;
    z-index: 5;
    display: grid;
    grid-template-columns: 1fr auto 1fr;
    align-items: center;
    gap: 16px;
    min-width: 100%;
    padding: 16px;
    border: 1px solid #e9eaea;
    border-top: 0;
    background: #fff;
    box-shadow: 0 -4px 12px rgb(24 28 33 / 6%);
}

.projects-list-pagination__page-size {
    display: flex;
    align-items: center;
    gap: 12px;
}

.projects-list-pagination__select {
    width: 80px;
    height: 38px;
}

.projects-list-pagination__page-size-options {
    display: none;
}

.projects-list-pagination__page-size-option {
    flex: 1;
    min-width: 0;
    height: 38px;
    padding: 0 4px;
    border: 1px solid #e9eaea;
    border-radius: 4px;
    background: #fff;
    color: #45474b;
}

.projects-list-pagination__page-size-option--active {
    border-color: #4ca7ff;
    background: #4ca7ff;
    color: #fff;
}

.projects-list-pagination__pages {
    display: flex;
    justify-content: center;
    gap: 6px;
}

.projects-list-pagination__button {
    min-width: 38px;
    height: 38px;
    border: 1px solid #e9eaea;
    border-radius: 4px;
    background: #fff;
    color: #787c85;
}

.projects-list-pagination__button--mobile,
.projects-list-pagination__page-indicator,
.projects-list-pagination__summary-mobile {
    display: none;
}

.projects-list-pagination__button--active {
    border-color: #4ca7ff;
    background: #4ca7ff;
    color: #fff;
}

.projects-list-pagination__button:disabled {
    color: #c7c9cc;
    background: #fafafa;
    cursor: default;
}

.projects-list-pagination__summary {
    justify-self: end;
    color: #45474b;
}

@media (width <= 900px) {
    .projects-list-pagination {
        grid-template-columns: minmax(0, 1fr) auto;
        gap: 12px 8px;
        padding: 12px;
    }

    .projects-list-pagination__page-size {
        grid-column: 1 / -1;
        gap: 8px;
        white-space: nowrap;
    }

    .projects-list-pagination__select {
        display: none;
    }

    .projects-list-pagination__page-size-options {
        display: flex;
        flex: 1;
        gap: 4px;
        min-width: 0;
    }

    .projects-list-pagination__pages {
        grid-column: 1;
        grid-row: 2;
        align-items: center;
    }

    .projects-list-pagination__button--mobile {
        display: block;
    }

    .projects-list-pagination__button--number,
    .projects-list-pagination__summary-full {
        display: none;
    }

    .projects-list-pagination__page-indicator {
        display: block;
        min-width: 64px;
        text-align: center;
        white-space: nowrap;
    }

    .projects-list-pagination__summary {
        grid-column: 2;
        grid-row: 2;
        font-size: 12px;
        text-align: right;
    }

    .projects-list-pagination__summary-mobile {
        display: inline;
    }
}

@media (width <= 420px) {
    .projects-list-pagination__pages {
        grid-column: 1 / -1;
    }

    .projects-list-pagination__summary {
        grid-column: 1 / -1;
        grid-row: 3;
        justify-self: center;
    }
}
</style>
