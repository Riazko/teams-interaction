<template>
    <div class="input-group">
        <input id="search-input" :value="modelValue" @input="onSearch" type="text" class="pe-5" :placeholder="placeholder" />
        <label for="search-input">
            <img src="@/assets/img/search_icon.svg" class="search-icon" alt="" />
        </label>
    </div>
</template>

<script>
export default {
    props: {
        modelValue: String,
        placeholder: {
            type: String,
            required: false,
            default: 'Введите название'
        }
    },
    emits: [
        'update:modelValue',
        'search',
    ],
    data() {
        return {
            searchQuery: "",
        };
    },
    methods: {
        onSearch(event) {
            this.$emit("update:modelValue", event.target.value)
            this.$emit("search", event.target.value);
        },
    },
  };
</script>

<style scoped>
.input-group .btn {
    padding: 0.375rem 0.75rem;
}

.search-icon {
    position: absolute;
    top: 50%;
    right: 10px;
    transform: translateY(-50%);
    width: 16px;
    height: 16px;
}
</style>