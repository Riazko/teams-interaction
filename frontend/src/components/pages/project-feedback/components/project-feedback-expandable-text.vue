<template>
    <div
        ref="container"
        class="project-feedback-expandable-text"
        :class="{
            'project-feedback-expandable-text--expanded': isExpanded,
            'project-feedback-expandable-text--overflowing': isOverflowing && !isExpanded
        }"
        @mousedown="handleMouseDown"
        @click="collapse"
    >
        <span class="project-feedback-expandable-text__value">
            {{ isExpanded ? text : displayText }}
        </span>

        <button
            v-if="isOverflowing && !isExpanded"
            type="button"
            class="project-feedback-expandable-text__expand"
            aria-label="Показать отзыв полностью"
            @click.stop="expand"
        >
            <img :src="arrowDownIcon" alt="" />
        </button>

        <div
            ref="measurement"
            class="project-feedback-expandable-text__measurement"
            aria-hidden="true"
        >
            <span ref="measurementValue"></span>
            <span
                ref="measurementArrow"
                class="project-feedback-expandable-text__measurement-arrow"
            >
                <img :src="arrowDownIcon" alt="" />
            </span>
        </div>
    </div>
</template>

<script>
import arrowDownIcon from '@/assets/img/arrow-down.svg';

const MAX_LINES = 2;

export default {
    name: 'ProjectFeedbackExpandableText',
    props: {
        text: {
            type: String,
            default: '',
        },
    },
    data: function () {
        return {
            arrowDownIcon,
            displayText: this.text,
            isExpanded: false,
            isOverflowing: false,
            resizeObserver: null,
            resizeFrame: null,
            observedWidth: null,
            selectionStarted: false,
        };
    },
    watch: {
        text: function () {
            this.isExpanded = false;
            this.$nextTick(this.calculateText);
        },
    },
    mounted: function () {
        this.$nextTick(() => {
            this.calculateText();
            this.observedWidth = this.$refs.container.clientWidth;

            this.resizeObserver = new ResizeObserver(entries => {
                const width = entries[0].contentRect.width;

                if (width === this.observedWidth) {
                    return;
                }

                this.observedWidth = width;
                cancelAnimationFrame(this.resizeFrame);
                this.resizeFrame = requestAnimationFrame(this.calculateText);
            });

            this.resizeObserver.observe(this.$refs.container);
        });
    },
    beforeDestroy: function () {
        this.resizeObserver?.disconnect();
        cancelAnimationFrame(this.resizeFrame);
    },
    methods: {
        expand: function () {
            this.isExpanded = true;
        },
        handleMouseDown: function () {
            this.selectionStarted = false;

            const handleMouseMove = () => {
                this.selectionStarted = true;
            };

            const handleMouseUp = () => {
                document.removeEventListener('mousemove', handleMouseMove);
                document.removeEventListener('mouseup', handleMouseUp);
            };

            document.addEventListener('mousemove', handleMouseMove);
            document.addEventListener('mouseup', handleMouseUp);
        },
        collapse: function () {
            const selection = window.getSelection();
            const hasSelection = selection
                && !selection.isCollapsed
                && selection.toString().trim();

            if (!this.isExpanded || this.selectionStarted || hasSelection) {
                this.selectionStarted = false;
                return;
            }

            this.isExpanded = false;
        },
        calculateText: function () {
            const measurement = this.$refs.measurement;
            const value = this.$refs.measurementValue;
            const arrow = this.$refs.measurementArrow;

            if (!measurement || !value || !arrow) {
                return;
            }

            const lineHeight = parseFloat(getComputedStyle(measurement).lineHeight);
            const maxHeight = lineHeight * MAX_LINES + 1;

            value.textContent = this.text;
            arrow.style.display = 'none';

            if (measurement.scrollHeight <= maxHeight) {
                this.displayText = this.text;
                this.isOverflowing = false;
                return;
            }

            arrow.style.display = 'inline-flex';

            let start = 0;
            let end = this.text.length;

            while (start < end) {
                const middle = Math.ceil((start + end) / 2);
                value.textContent = this.text.slice(0, middle).trimEnd();

                if (measurement.scrollHeight <= maxHeight) {
                    start = middle;
                } else {
                    end = middle - 1;
                }
            }

            this.displayText = this.text.slice(0, start).trimEnd();
            this.isOverflowing = true;
        },
    },
};
</script>

<style lang="less" scoped>
.project-feedback-expandable-text {
    position: relative;
    width: 100%;
    max-height: calc(14px * 1.4 * 2);
    overflow: hidden;
    color: #45474b;
    font-size: 14px;
    line-height: 140%;
    overflow-wrap: anywhere;

    &--expanded {
        max-height: none;
        cursor: pointer;
    }

    &__expand {
        display: inline-flex;
        align-items: center;
        justify-content: center;
        width: 14px;
        height: 12px;
        margin-left: 4px;
        padding: 0;
        border: 0;
        background: transparent;
        vertical-align: middle;
        cursor: pointer;

        img {
            display: block;
            width: 12px;
            height: auto;
        }
    }

    &__measurement {
        position: absolute;
        top: 0;
        left: 0;
        width: 100%;
        visibility: hidden;
        pointer-events: none;
    }

    &__measurement-arrow {
        display: inline-flex;
        align-items: center;
        justify-content: center;
        width: 14px;
        height: 12px;
        margin-left: 4px;
        vertical-align: middle;

        img {
            display: block;
            width: 12px;
            height: auto;
        }
    }
}
</style>