<template>
    <input type="number" min="0" max="100" :disabled="disabled" :placeholder="placeholder" ref="input" :value="modelValue" @input="onInput" @keypress.stop="onlyNumbers" />
</template>

<script>
export default {
    props: {
        modelValue: [Number, String],
        disabled: Boolean,
        placeholder: {
            type: String,
            default: 'Нет оценки',
        },
    },
    emits: [
        'update:modelValue',
        'input',
    ],
    data: function () {
        return {
            timeout: null,
        };
    },
    methods: {
        onInput: function () {
            const vm = this;

            if (vm.timeout) {
                clearTimeout(vm.timeout);
            }

            const value = vm.$refs.input.value;
            let intScore = null;

            if (value !== '') {
                intScore = parseInt(value);

                if (intScore < 0) {
                    intScore = 0;
                }

                if (100 < intScore) {
                    intScore = 100;
                }
            }

            vm.timeout = setTimeout(function () {
                vm.$emit('update:modelValue', intScore);
                vm.$emit('input', intScore);
                vm.$forceUpdate();
            }, 500);
        },
        onlyNumbers: function (e) {
            e = (e) ? e : window.event;
            const charCode = (e.which) ? e.which : e.keyCode;
            if ((48 <= charCode) && (charCode <= 57)) {
                return true;
            } else {
                e.preventDefault();
            }
        },
    },
}
</script>

<style scoped>
    /* Chrome, Safari, Edge, Opera */
    input::-webkit-outer-spin-button,
    input::-webkit-inner-spin-button {
        appearance: none;
        margin: 0;
    }

    /* Firefox */
    input[type="number"] {
        appearance: textfield;
    }
</style>