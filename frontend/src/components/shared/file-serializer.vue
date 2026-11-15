<template>
    <div>
        <input type="file" style="display: none !important;" :accept="accept" ref="fileinput" @change="change" />
        <slot name="trigger" :pick="pick"></slot>
    </div>
</template>

<script>
export default {
    props: {
        accept: String,
        loading: Boolean,
        maxSizeMb: Number,
    },
    emits: [
        'change',
        'read',
        'file-size-error',
        'update:loading',
    ],
    data: function() {
        return {
            files: [],
        };
    },
    methods: {
        pick: function () {
            this.$refs.fileinput.click();
        },
        reset: function () {
            this.files = [];
            this.$refs.fileinput.value = '';
        },
        change: function (event) {
            const vm = this;
            const file = event.target.files.item(0);

            if (!file) {
                vm.files = [];
                return;
            }

            const maxSizeInBytes = vm.maxSizeMb * 1024 * 1024;

            if (vm.maxSizeMb && file.size > maxSizeInBytes) {
                vm.reset();
                vm.$emit('update:loading', false);
                vm.$emit('file-size-error', vm.maxSizeMb);
                return;
            }
           
            vm.files = event.target.files;
            vm.$emit('change', URL.createObjectURL(vm.files.item(0)));

            vm.$nextTick(function () {
                vm.read();
            });
        },
        read: function () {
            const vm = this;
            vm.$emit('update:loading', true);
            if (vm.files.length === 1) {
                const file = vm.files.item(0);
                const fReader = new FileReader();
                fReader.onload = function (e) {
                    let binary = '';
                    const bytes = new Uint8Array(e.target.result);
                    for (var i = 0; i < bytes.byteLength; i++) {
                        binary = binary.concat(String.fromCharCode(bytes[i]));
                    }
                    vm.$emit('read', {
                        name: file.name,
                        base64: btoa(binary),
                    });
                };
                fReader.readAsArrayBuffer(file);
            }
        },
    },
}
</script>