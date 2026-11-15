<template>
    <label
        class="custom-choice"
        :class="[
            `custom-choice--${type}`,
            { 'custom-choice--disabled': disabled },
        ]"
    >
        <input
            :type="type"
            :checked="isChecked"
            :disabled="disabled"
            @change="handleChange"
        />
        <span class="custom-choice__label">
            <slot></slot>
        </span>
    </label>
</template>

<script>
    export default {
        name: 'CustomChoice',

        props: {
            modelValue: {
                type: [String, Number, Boolean, Array],
                default: null,
            },
            optionValue: {
                type: [String, Number, Boolean],
                default: true,
            },
            type: {
                type: String,
                default: 'checkbox',
                validator: value => ['checkbox', 'radio'].includes(value),
            },
            disabled: {
                type: Boolean,
                default: false,
            },
        },
        emits: ['update:modelValue'],
        computed: {
            isChecked() {
                if (Array.isArray(this.modelValue)) {
                    return this.modelValue.some(value => String(value) === String(this.optionValue));
                }

                return this.modelValue === this.optionValue;
            },
        },
        methods: {
            handleChange(event) {
                if (this.type === 'radio') {
                    this.$emit('update:modelValue', this.optionValue);
                    return;
                }

                if (!Array.isArray(this.modelValue)) {
                    this.$emit('update:modelValue', event.target.checked);
                    return;
                }

                const nextValue = event.target.checked
                    ? [...this.modelValue, this.optionValue]
                    : this.modelValue.filter(value => String(value) !== String(this.optionValue));

                this.$emit('update:modelValue', nextValue);
            },
        },
    };
</script>

<style lang="less" scoped>
.custom-choice {
    display: inline-flex;
    max-width: 100%;
    font-weight: 400;
    font-size: 14px;
    line-height: 18px;
    color: #c4c4c4;

    input {
        position: absolute;
        z-index: -1;
        opacity: 0;
    }

    &__label {
        display: inline-flex;
        align-items: flex-start;
        min-width: 0;
    }

    &__label::before {
        content: "";
        flex: 0 0 18px;
        display: inline-block;
        width: 18px;
        height: 18px;
        margin-right: 0.6rem;
        pointer-events: none;
        user-select: none;
        background-color: #fff;
        background-position: center center;
        background-repeat: no-repeat;
        transition: all 0.2s;
    }

    &--disabled {
        opacity: 0.5;
        pointer-events: none;
    }

    &--radio &__label::before {
        border-radius: 50%;
    }

    &--checkbox &__label::before {
        border-radius: 0.25rem;
    }

    input:checked ~ &__label::before {
        border-color: #4ca7ff;
        background-color: #4ca7ff;
    }

    &--radio input:checked ~ &__label::before {
        background-image: url("data:image/svg+xml;charset=utf8,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 6 6'%3E%3Ccircle cx='3' cy='3' r='3' style='fill:%23fff'/%3E%3C/svg%3E");
        background-size: 35%;
    }

    &--checkbox input:checked ~ &__label::before {
        background-image: url("data:image/svg+xml;charset=utf8,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 9.5 7.5'%3E%3Cpolyline points='0.75 4.35 4.18 6.75 8.75 0.75' style='fill:none;stroke:%23fff;stroke-linecap:round;stroke-linejoin:round;stroke-width:1.5px'/%3E%3C/svg%3E");
        background-size: 65%;
    }
}
</style>