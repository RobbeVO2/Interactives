const path = require('path');
const MiniCssExtractPlugin = require("mini-css-extract-plugin");

module.exports = {
    entry: {
        site: './src/js/entrypoints/site.js',
        validation: './src/js/entrypoints/validation.js',
        index: './src/js/entrypoints/index.js',
        analytics: './src/js/entrypoints/analytics.js',
        questions: './src/js/entrypoints/questions.js',
        thankyou: './src/js/entrypoints/thankyou.js',
        projectDetails: './src/js/entrypoints/Project/projectdetails.js',
        questionOption: './src/js/entrypoints/Question/optionquestion.js',
        questionOrder: './src/js/entrypoints/Subtheme/questionOrder.js',
        openQuestion: './src/js/entrypoints/Question/OpenQuestion/openquestion.js',
        rangeQuestion: './src/js/entrypoints/Question/RangeQuestion/rangequestion.js',
        response: './src/js/entrypoints/Question/Response/response.js',
        flow: './src/js/entrypoints/Project/Flow/flow.js',
        updateproject: './src/js/entrypoints/Project/updateproject.js',
        updateFlow: './src/js/entrypoints/Project/Flow/updateFlow.js',
        artificieel: './src/js/entrypoints/artificieel.js',
        circulair: './src/js/entrypoints/circulair.js',
        assistanceHub: './src/js/entrypoints/assistancehub.js',
        nextQuestion: './src/js/entrypoints/Answer/nextQuestion.js',
        logout: './src/css/logout.css',
        login: './src/js/entrypoints/login.js',
        addNote: './src/js/entrypoints/Note/addNote.js'
    },
    output: {
        filename: '[name].entry.js', // Use [name] placeholder to generate unique filenames
        path: path.resolve(__dirname, '..', 'wwwroot', 'dist')
    },
    resolve: {
        extensions: ['.tsx', '.ts', '.js'],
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
            {
                test: /\.tsx?$/,
                use: 'ts-loader',
                exclude: /node_modules/,
            },
        ]
    },
    plugins: [
        new MiniCssExtractPlugin( {
            filename: '[name].css' // Use [name] placeholder to generate unique CSS filenames
        })
    ]
};