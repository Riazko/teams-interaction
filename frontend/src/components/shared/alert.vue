<template>
    <div class="alert" :class="cssClass">
        <slot></slot>
    </div>
</template>

<script>
const ALERT_PRIMARY = 'primary';
const ALERT_SECONDARY = 'secondary';
const ALERT_DANGER = 'danger';
const ALERT_WARNING = 'warning';
const ALERT_SUCCESS = 'success';
const ALERT_INFO = 'info';

export default {
    props: {
        type: {
            type: String,
            required: false,
            default: 'primary',
        },
    },
    computed: {
        cssClass: vm => [ `alert-${vm.type}` ],
    },
};

export {
    ALERT_PRIMARY,
    ALERT_SECONDARY,
    ALERT_DANGER,
    ALERT_WARNING,
    ALERT_SUCCESS,
    ALERT_INFO,
};
</script>