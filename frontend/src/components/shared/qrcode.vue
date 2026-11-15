<template>
    <VueQrcode :value="value" :options="{ width: 200 }" />
</template>

<script>
import VueQrcode from '@chenfengyuan/vue-qrcode';

export default {
    props: {
        value: String,
    },
    components: {
        VueQrcode,
    },
}
</script>