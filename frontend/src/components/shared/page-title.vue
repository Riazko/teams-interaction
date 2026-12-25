<template>
    <div class="page-title-row mb-2">
        <h2 class="mb-2">{{ title }}</h2>

        <template v-if="pinControls">
            <div class="controls-wrapper" v-pin>
                <slot></slot>
            </div>
        </template>
        <template v-else>
            <div class="controls-wrapper">
                <slot></slot>
            </div>
        </template>
    </div>
</template>

<script>
export default {
    props: {
        title: String,
        pinControls: {
            type: Boolean,
            default: false,
            required: false,
        },
    },
    directives: {
        pin: {
            inserted: function (el) {
                const copyEl = document.createElement('div');
                const elDisplay = el.style.display;
                copyEl.style.height = el.offsetHeight + 'px';
                copyEl.className = el.className;
                el.classList.add('controls-pin');
                document.body.appendChild(copyEl);

                const observeEl = document.createElement('div');
                el.parentNode.insertBefore(observeEl, el);

                const options = {
                    rootMargin: '0px',
                    threshold: 1,
                };
                const observer = new IntersectionObserver(function (entries) {
                    if (entries[0].isIntersecting) {
                        copyEl.style.display = 'none';
                        el.classList.remove('controls-fixed');
                        el.classList.add('controls-relative');
                    } else {
                        copyEl.style.display = elDisplay;
                        el.classList.add('controls-fixed');
                        el.classList.remove('controls-relative');
                    }
                }, options);
                observer.observe(observeEl);
            },
        },
    },
}
</script>

<style lang="less" scoped>
    @import url("@/styles/rules.less");

    .page-title-row {
        display: flex;
        flex-flow: row wrap;
        justify-content: space-between;
        align-items: center;

        .controls-wrapper {
            display: flex;
            flex-flow: row wrap;
            justify-content: flex-end;
            align-items: center;
            gap: 6px;

            @media @mobile-version-phone {
                width: 100%;
                left: 0;
            }
        }
    }

    @media @mobile-version-phone {
        .document-page-title .controls-wrapper {
            align-items: stretch;

            :slotted(.btn) {
                flex: 1 1 0;
                min-width: 0;
                min-height: 36px;
                padding-inline: 5px;
                font-size: clamp(0.75rem, 3.5vw, 0.875rem);
                white-space: nowrap;
            }
        }
    }

    .controls-pin {
        transition: transform 0.4s;
    }

    .controls-relative {
        transition: transform 0s;
    }

    .controls-fixed {
        position: fixed;
        bottom: 100%;
        transform: translateY(100%);
        right: 0;
        padding: 12px 10px;
        left: 250px;
        z-index: 100;
        background: #f8f8f8;
        text-align: right;
        box-shadow: 0 2px 4px rgb(20 20 20 / 20%);

        @media @mobile-version {
            left: 0;
        }
    }
</style>