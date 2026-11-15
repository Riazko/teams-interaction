<template>
    <div :style="{ ...styles, position: 'relative', overflow: 'auto' }">
        <ckeditor v-model="internalValue" :config="editorConfig" :editor="editor" />
        <p v-if="!modelValue" style="position: absolute; z-index: 1; left: 8.5px; top: 50px; color: rgb(41 44 51 / 40%); font-size: 14px; pointer-events: none;">{{ placeholder }}</p>
        <div v-if="disabled" style="position: absolute; left: 0; top: 0; width: 100%; height: 100%; border-radius: 4px;" class="vizivik__disable"></div>
    </div>
</template>

<script>
import CKEditor from '@ckeditor/ckeditor5-vue';
import ClassicEditor from '@ckeditor/ckeditor5-build-classic'

const lightConfig = {
    toolbar: {
        items: [
            'undo', 'redo',
            '|', 'bold', 'italic',
            '|', 'bulletedList', 'numberedList', 'outdent', 'indent',
        ],
        shouldNotGroupWhenFull: false,
    },
    list: {
        properties: {
            styles: true,
            startIndex: true,
            reversed: true,
        },
    },
    removePlugins: ['Markdown', 'ListStyle'],
}

export default {
    props: {
        modelValue: [String, null],
        small: { type: Boolean, required: false, default: false },
        disabled: Boolean,
        placeholder: String,
        styles: Object,
    },
    emits: [
        'update:modelValue',
    ],
    data: function () {
        return {
            editorConfig: lightConfig,
            editor: ClassicEditor,
        };
    },
    computed: {
        internalValue: {
            get: function () {
                return this.modelValue || '';
            },
            set: function (value) {
                this.$emit('update:modelValue', value);
            },
        },
    },
    methods: {
        setInput(e) {
            console.log(e.target.value);
        },
    },
    components: {
        ckeditor: CKEditor.component,
    },
}
</script>


<style>
.ck-content {
    flex: 1;
    min-width: 100%;
    height: 100%;
    border-color: rgb(24 28 33 / 10%) !important;
}

.ck .ck-sticky-panel__content {
    border-color: rgb(24 28 33 / 10%) !important;
}

.ck.ck-editor {
    height: calc(100% - 40px) !important;
}

.ck .ck-editor__top .ck-reset_all {
    min-height: 20px !important;
}

.ck .ck-editor__main {
    flex: 1;
    height: 100%;
}

.vizivik__disable {
    background-color: rgb(231 232 232 / 50%);
    z-index: 9 !important;
}

.ck .ck-reset .ck-editor .ck-rounded-corners {
    height: 100% !important;
}

.ck-content ul,
 .ck-content ol {
    list-style: initial !important;
    padding-left: 20px !important;
}

.ck-content ol {
    list-style-type: decimal !important;
    padding-left: 20px;
}

.ck-content ul {
    list-style-type: disc !important;
    padding-left: 20px;
}
</style>