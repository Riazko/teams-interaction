export default {
    extends: [
        'stylelint-config-standard-less',
        'stylelint-config-standard-vue',
        '@stylistic/stylelint-config',
    ],
    ignoreFiles: ['dist/**', 'node_modules/**', 'coverage/**', 'bkp/**'],
    rules: {
        '@stylistic/indentation': 4,
        '@stylistic/max-line-length': 120,
        'selector-class-pattern': null,
        'media-query-no-invalid': null,
        'selector-no-vendor-prefix': [
            true,
            {
                ignoreSelectors: [
                    '::-webkit-input-placeholder',
                    '::-moz-placeholder',
                    ':-ms-input-placeholder',
                    ':-moz-placeholder',
                ],
            },
        ],
    },
};
