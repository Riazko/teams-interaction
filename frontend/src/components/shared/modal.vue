<template>
    <VueFinalModal>
        <template #default="{ close }">
            <div class="modal" tabindex="-1" role="dialog" ref="modal" :style="modalStyle">
                <div class="modal-dialog" :class="modalCssClass" role="document">
                    <div class="modal-content" :style="containerStyle">
                        <div class="modal-header" :style="headerStyle" v-if="closeable || hasHeaderSlot">
                            <h4 class="modal-title">
                                <slot name="header" :close="close"></slot>
                            </h4>

                            <button type="button" class="btn-close" data-dismiss="modal" aria-label="Закрыть" @click="close" v-if="closeable"></button>
                        </div>
                        <div class="modal-body" :style="bodyStyle">
                            <slot :close="close"></slot>
                        </div>
                        <div
                            :style="[
                                footerStyle,
                                {
                                    position: stickyFooter ? 'sticky' : undefined,
                                    bottom: stickyFooter ? '0' : undefined,
                                },
                            ]"
                            class="modal-footer"
                            v-if="hasFooterSlot"
                        >
                            <slot name="footer" :close="close"></slot>
                        </div>
                    </div>
                </div>
            </div>
        </template>
    </VueFinalModal>
</template>

<script>
import { VueFinalModal } from 'vue-final-modal';

export default {
    props: {
        headerStyle: Object,
        bodyStyle: Object,
        footerStyle: Object,
        containerStyle: Object,
        size: [String, null],
        modalStyle: Object,
        closeable: {
            type: Boolean,
            required: false,
            default: true,
        },
        stickyFooter: {
            type: Boolean,
            required: false,
            default: false,
        },
    },
    computed: {
        modalCssClass: vm => vm.size ? `modal-${vm.size}` : null,
        hasHeaderSlot: vm => !!vm.$slots.header,
        hasFooterSlot: vm => !!vm.$slots.footer,
    },
    components: {
        VueFinalModal,
    },
}
</script>

<style>
    .vfm {
        z-index: 1070 !important;
    }
</style>

<style scoped>
    .modal {
        display: block !important;
        z-index: 1070 !important;
    }

    .modal-footer {
        background-color: #fff;
    }
</style>
