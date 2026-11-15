<template>
    <input
        :type="type || 'text'"
        :value="modelValue"
        :placeholder="placeholder"
        :disabled="disabled"
        :readonly="readonly"
        @input="onInput"
    />
</template>

<script>
export default {
    props: {
        modelValue: [String, Number, null],
        type: [String, null],
        placeholder: [String, null],
        disabled: {
            type: Boolean,
            required: false,
            default: false,
        },
        readonly: {
            type: Boolean,
            required: false,
            default: false,
        },
        debounceTime: {
            type: Number,
            required: false,
            default: 500,
        },
    },
    emits: [
        'update:modelValue',
    ],
    data: function () {
        return {
            timeout: null,
            internalValue: null,
        };
    },
    methods: {
        onInput: function (e) {
            const vm = this;
            clearTimeout(vm.timeout);
            vm.timeout = setTimeout(function () {
                vm.$emit('update:modelValue', e.target.value);
            }, vm.debounceTime);
        },
    },
}
</script>