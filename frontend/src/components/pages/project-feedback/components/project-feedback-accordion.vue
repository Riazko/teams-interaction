<template>
    <div class="project-feedback-accordion" :class="rootClass">
       <button
            class="project-feedback-accordion__header"
            :class="headerClass"
            type="button"
            @click="toggle"
        >
            <span class="project-feedback-accordion__title">{{ title }}</span>
            <img
                class="project-feedback-accordion__arrow"
                :src="isExpanded ? arrowUpIcon : arrowDownIcon"
                alt=""
            />
        </button>

        <div v-if="isExpanded" class="project-feedback-accordion__body">
            <slot></slot>
        </div>
    </div>
</template>

<script>
import arrowDownIcon from '@/assets/img/arrow-down.svg';
import arrowUpIcon from '@/assets/img/arrow-up.svg';

export default {
    name: 'ProjectFeedbackAccordion',
    props: {
        title: {
            type: String,
            required: true,
        },
        initiallyExpanded: {
            type: Boolean,
            default: true,
        },
        headerClass: {
            type: String,
            default: '',
        },
        rootClass: {
            type: String,
            default: '',
        },
    },
    data: function () {
        return {
            isExpanded: this.initiallyExpanded,
            arrowDownIcon,
            arrowUpIcon,
        };
    },
    methods: {
        toggle: function () {
            this.isExpanded = !this.isExpanded;
        },
    },
};
</script>

<style lang="less" scoped>
.project-feedback-accordion {
    overflow: hidden;
    border: 1px solid rgb(0 163 102 / 20%);
    border-radius: 4px;
    background: #fff;

    &--blue {
        border: rgb(59 148 234 / 16%);
    }

    &__header {
        display: flex;
        width: 100%;
        min-height: 54px;
        align-items: center;
        justify-content: space-between;
        padding: 16px;
        border: 0;
        background: rgb(0 163 102 / 20%);
        cursor: pointer;

        &--blue {
            background: rgb(59 148 234 / 16%);
        }
    }

    &__title {
        color: #45474b;
        font-size: 16px;
        font-weight: 500;
        line-height: 140%;
        text-align: left;
    }

    &__arrow {
        width: 16px;
        height: 16px;
        flex: 0 0 auto;
    }

    &__body {
        padding: 16px;
    }
}
</style>