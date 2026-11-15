<template>
    <div ref="container" class="project-feedback-text">
        <span class="project-feedback-text__value">{{ displayText }}</span><span
            v-if="isOverflowing"
            class="project-feedback-text__ellipsis"
            v-tooltip:right="text"
        >...</span>

        <div
            ref="measurement"
            class="project-feedback-text__measurement"
            aria-hidden="true"
        >
            <span ref="measurementValue"></span><span
                ref="measurementEllipsis"
                class="project-feedback-text__ellipsis"
            >...</span>
        </div>
    </div>
</template>

<script>
const MAX_LINES = 2;

export default {
    name: 'TwoLineTextTooltip',
    props: {
        text: {
            type: String,
            default: '',
        },
        maxLength: {
            type: Number,
            default: null,
        },
    },
    data: function () {
        return {
            displayText: this.text,
            isOverflowing: false,
            resizeObserver: null,
            resizeFrame: null,
            observedWidth: null,
        };
    },
    watch: {
        text: function () {
            this.$nextTick(this.calculateText);
        },
        maxLength: function () {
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

                this.resizeFrame = requestAnimationFrame(() => {
                    this.calculateText();
                });
            });

            this.resizeObserver.observe(this.$refs.container);
        });
    },
    beforeDestroy: function () {
        this.resizeObserver?.disconnect();
        cancelAnimationFrame(this.resizeFrame);
    },
    methods: {
        calculateText: function () {
            const measurement = this.$refs.measurement;
            const value = this.$refs.measurementValue;
            const ellipsis = this.$refs.measurementEllipsis;

            if (!measurement || !value || !ellipsis) {
                return;
            }

            const hasCharacterLimit = Number.isFinite(this.maxLength)
                && this.maxLength >= 0;

            const characterLimitedText = hasCharacterLimit
                ? this.text.slice(0, this.maxLength)
                : this.text;

            const isCharacterOverflowing =
                characterLimitedText.length < this.text.length;

            const lineHeight = parseFloat(
                getComputedStyle(measurement).lineHeight,
            );
            const maxHeight = lineHeight * MAX_LINES + 1;

            value.textContent = characterLimitedText;
            ellipsis.style.display = isCharacterOverflowing
                ? 'inline'
                : 'none';

            if (measurement.scrollHeight <= maxHeight) {
                this.displayText = characterLimitedText.trimEnd();
                this.isOverflowing = isCharacterOverflowing;
                return;
            }

            ellipsis.style.display = 'inline';

            let start = 0;
            let end = characterLimitedText.length;

            while (start < end) {
                const middle = Math.ceil((start + end) / 2);

                value.textContent = characterLimitedText
                    .slice(0, middle)
                    .trimEnd();

                if (measurement.scrollHeight <= maxHeight) {
                    start = middle;
                } else {
                    end = middle - 1;
                }
            }

            this.displayText = characterLimitedText
                .slice(0, start)
                .trimEnd();

            this.isOverflowing = true;
        },
    },
};
</script>

<style lang="less" scoped>
.project-feedback-text {
    position: relative;
    width: fit-content;
    max-width: 100%;
    min-width: 0;
    max-height: calc(14px * 1.4 * 2);
    overflow: hidden;
    color: #45474b;
    font-size: 14px;
    line-height: 140%;
    overflow-wrap: anywhere;

    &__value {
        white-space: normal;
    }

    &__ellipsis {
        color: #1e70cd;
        cursor: help;
        white-space: nowrap;
    }

    &__measurement {
        position: absolute;
        top: 0;
        left: 0;
        width: 100%;
        visibility: hidden;
        pointer-events: none;
    }
}
</style>