const path = require('path');
const MiniCssExtractPlugin = require("mini-css-extract-plugin");

module.exports = {
    entry: {
        site: './src/js/entrypoints/site.js',
        validation: './src/js/entrypoints/validation.js',
        index: './src/js/entrypoints/index.js',
        analytics: './src/js/entrypoints/analytics.js',
        artificieel: './src/js/entrypoints/artificieel.js',
        circulair: './src/js/entrypoints/circulair.js',
    },
    output: {
        filename: '[name].entry.js', // Use [name] placeholder to generate unique filenames
        path: path.resolve(__dirname, '..', 'wwwroot', 'dist')
    },
    devtool: 'source-map',
    mode: 'development',
    module: {
        rules: [
            {
                test: /\.css$/,
                use: [{loader: MiniCssExtractPlugin.loader}, 'css-loader'],
            },
            {
                test: /\.(eot|woff(2)?|ttf|otf|svg)$/i,
                type: 'asset'
            },
        ]
    },
    plugins: [
        new MiniCssExtractPlugin({
            filename: '[name].css' // Use [name] placeholder to generate unique CSS filenames
        })
    ]
};
