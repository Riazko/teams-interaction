import globals from 'globals';
import js from '@eslint/js';
// import pluginImport from 'eslint-plugin-import';
import pluginVue from 'eslint-plugin-vue';
import pluginStylisticJs from '@stylistic/eslint-plugin-js';

// monkeypatch from https://github.com/sindresorhus/globals/issues/239#issue-2158403971
const GLOBALS_BROWSER_FIX = {
    ...globals.browser,
    AudioWorkletGlobalScope: globals.browser['AudioWorkletGlobalScope '],
};
delete GLOBALS_BROWSER_FIX['AudioWorkletGlobalScope '];
// end

const normalizeGlobals = (source) =>
    Object.fromEntries(Object.keys(source).map((key) => [key, 'readonly']));

export default [
    {
        ignores: ['dist/**', 'node_modules/**', 'coverage/**', 'bkp/**'],
    },
    js.configs.recommended,
    ...pluginVue.configs['flat/strongly-recommended'], // essential
    {
        plugins: {
            '@stylistic/js': pluginStylisticJs,
        },
        rules: {
            'vue/multi-word-component-names': 'off',
            'vue/max-attributes-per-line': [
                'warn',
                {
                    singleline: { max: 1 },
                    multiline: { max: 1 },
                },
            ],
            'vue/require-default-prop': 'off',
            'vue/html-indent': [
                'warn',
                4,
                {
                    attribute: 1,
                    baseIndent: 1,
                    closeBracket: 0,
                    alignAttributesVertically: false,
                    ignores: [],
                },
            ],
            'vue/html-self-closing': [
                'warn',
                {
                    html: {
                        void: 'always',
                        normal: 'never',
                        component: 'always',
                    },
                    svg: 'always',
                    math: 'always',
                },
            ],
            'vue/attribute-hyphenation': 'off',
            'vue/v-on-event-hyphenation': 'off',
            'vue/singleline-html-element-content-newline': 'off',
            'vue/script-indent': [
                'warn',
                4,
                {
                    baseIndent: 1,
                },
            ],
            '@stylistic/js/semi': 'off',
            '@stylistic/js/quotes': ['warn', 'single'],
            '@stylistic/js/no-multiple-empty-lines': [
                'warn',
                {
                    max: 1,
                    maxBOF: 0,
                    maxEOF: 0,
                },
            ],
            '@stylistic/js/comma-dangle': [
                'warn',
                {
                    arrays: 'always-multiline',
                    objects: 'always-multiline',
                    imports: 'always-multiline',
                    exports: 'always-multiline',
                    functions: 'never',
                    importAttributes: 'never',
                    dynamicImports: 'never',
                },
            ],
        },
        languageOptions: {
            sourceType: 'module',
            globals: {
                ...normalizeGlobals(GLOBALS_BROWSER_FIX),
                require: 'readonly',
            },
        },
    },
];
