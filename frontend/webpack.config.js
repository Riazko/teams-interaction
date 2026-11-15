const path = require('path');
const webpack = require('webpack');
const { VueLoaderPlugin } = require('vue-loader');
const HtmlWebpackPlugin = require('html-webpack-plugin');
const MiniCssExtractPlugin = require('mini-css-extract-plugin');
const CssMinimizerPlugin = require('css-minimizer-webpack-plugin');
const TerserPlugin = require('terser-webpack-plugin');
// const CopyPlugin = require("copy-webpack-plugin");

require('dotenv').config();

let proxyConfig = {};
try {
    proxyConfig = require('./proxy.config.js');
} catch (error) {
}

const isProductionMode = process.env.NODE_ENV === "production";

module.exports = {
    mode: isProductionMode ? 'production' : 'development',

    entry: {
        custom: './src/main.js',
    },

    output: {
        filename: 'js/[contenthash].js',
        chunkFilename: 'js/[id].js',
        path: path.resolve(__dirname, 'dist'),
        publicPath: '/',
        clean: true,
    },

    resolve: {
        alias: {
            '@': path.resolve(__dirname, 'src'),
            // vue: '@vue/compat',
        },
        fallback: {
            "path": require.resolve("path-browserify"),
            "buffer": require.resolve("buffer"),
        },
    }, 

    module: {
        rules: [
            {
                test: /\.vue$/i,
                loader: 'vue-loader',
                options: {
                    compilerOptions: {
                        compatConfig: {
                            MODE: 2,
                        },
                    },
                },
            },
            {
                test: /\.m?js$/i,
                exclude: /(node_modules|bower_components)/,
                use: [ 'babel-loader' ],
            },
            {
                test: /\.css$/i,
                use: [ isProductionMode ? MiniCssExtractPlugin.loader : 'style-loader', 'css-loader' ],
            },
            {
                test: /\.less$/i,
                use: [ isProductionMode ? MiniCssExtractPlugin.loader : 'style-loader', 'css-loader', 'less-loader' ],
            },
            {
                test: /\.(png|svg|jpg|jpeg|gif)$/i,
                type: 'asset/resource',
                generator: {
                    filename: 'img/[hash][ext][query]'
                },
            },
            {
                test: /\.(woff|woff2|eot|ttf|otf)$/i,
                type: 'asset/resource',
                generator: {
                    filename: 'font/[hash][ext][query]'
                },
            },
            {
                test: /\.(pdf|docx|xlsx)$/i,
                type: 'asset/resource',
                generator: {
                    filename: 'docs/[name][ext][query]'
                },
            },
        ],
    },

    devtool: isProductionMode ? 'source-map' : 'inline-source-map',

    optimization: {
        splitChunks: {
            cacheGroups: {
                vendor: {
                    name: 'vendor',
                    test: /[\\/]node_modules[\\/]/,
                    chunks: 'all',
                },
            },
        },
        minimize: isProductionMode,
        minimizer: [
            new TerserPlugin(),
            new CssMinimizerPlugin(),
        ],
    },

    performance: {
        // задолбали предупреждения при сборке
        maxAssetSize: Number.MAX_SAFE_INTEGER,
        maxEntrypointSize: Number.MAX_SAFE_INTEGER,
    },

    stats: {
        // preset: 'minimal',
        all: false,
        colors: true,
        depth: true,

        assets: true,
        assetsSpace: 20,
        excludeAssets: (assetName) => !(assetName.endsWith('.js') || assetName.endsWith('.css')),
        groupAssetsByExtension: true,

        errors: true,
        errorsCount: true,
        warnings: true,
        warningsCount: true,
    },

    plugins: [
        // common plugins
        new webpack.DefinePlugin({
            __VUE_OPTIONS_API__: true,
            __VUE_PROD_DEVTOOLS__: false,
            __VUE_PROD_HYDRATION_MISMATCH_DETAILS__: false,

            KEYCKLOAK_URL: JSON.stringify(process.env.KEYCKLOAK_URL),
            KEYCKLOAK_REALM: JSON.stringify(process.env.KEYCKLOAK_REALM),
            KEYCKLOAK_CLIENT_ID: JSON.stringify(process.env.KEYCKLOAK_CLIENT_ID),
            LKP_URL: JSON.stringify(process.env.LKP_URL),
            TELEGRAM_BOT_NAME: JSON.stringify(process.env.TELEGRAM_BOT_NAME),
            CERTIFICATE_HOST: JSON.stringify(process.env.CERTIFICATE_HOST),
        }),
        new VueLoaderPlugin(),
        new HtmlWebpackPlugin({
            filename: 'index.html',
            title: 'Проектное обучение',
            template: 'public/index.html',
            favicon: 'public/favicon.png',
            //chunks: [ 'vendor', 'custom' ],
        }),
        // new CopyPlugin({
        //     patterns: [
        //         {
        //             from: 'public/check-sso.html',
        //         },
        //     ],
        // }),
    ].concat(
        isProductionMode
        ? [
            // production mode plugins
            new MiniCssExtractPlugin({
                filename: 'css/[contenthash].css',
                chunkFilename: 'css/[id].css',
            }),
        ]
        : [
            // development mode plugins
        ]
    ),

    devServer: {
        port: '8080',
        open: false,
        hot: true,
        https: false,
        compress: true,
        headers: {
            'Access-Control-Allow-Origin': '*',
        },
        static: {
            directory: path.join(__dirname, 'dist'),
        },
        proxy: proxyConfig,
    },
}
