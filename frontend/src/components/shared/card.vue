<template>
    <div class="card">
        <div class="card-header" v-if="hasHeaderSlot">
            <slot name="header"></slot>
        </div>

        <div class="card-body">
            <slot></slot>
        </div>

        <div class="card-footer" v-if="hasFooterSlot">
            <slot name="footer"></slot>
        </div>
    </div>
</template>

<script>
export default {
    computed: {
        hasHeaderSlot: vm => !!vm.$slots.header,
        hasFooterSlot: vm => !!vm.$slots.footer,
    },
}
</script>