const path = require('path');
const MiniCssExtractPlugin = require("mini-css-extract-plugin");
const webpack = require('webpack');


module.exports = {
    entry: {
        site: './src/js/entrypoints/site.ts',
        validation: './src/js/entrypoints/validation.ts',
        index: './src/js/entrypoints/index.ts',
        analytics: './src/js/entrypoints/analytics.ts',
        questions: './src/js/entrypoints/questions.ts',
        thankyou: './src/js/entrypoints/thankyou.ts',
        projectDetails: './src/js/entrypoints/Project/projectdetails.ts',
        questionOption: './src/js/entrypoints/Option/optionquestion.ts',
        questionOrder: './src/js/entrypoints/Subtheme/questionOrder.ts',
        openQuestion: './src/js/entrypoints/Question/OpenQuestion/openquestion.ts',
        response: './src/js/entrypoints/Question/Response/response.ts',
        flow: './src/js/entrypoints/Project/Flow/flow.ts',
        updateproject: './src/js/entrypoints/Project/updateproject.ts',
        updateFlow: './src/js/entrypoints/Project/Flow/updateFlow.ts',
        artificieel: './src/js/entrypoints/artificieel.ts',
        circulair: './src/js/entrypoints/circulair.ts',
        questionassistanceHub: './src/js/entrypoints/questionassistancehub.ts',
        dashboardassistanceHub: './src/js/entrypoints/dashboardassistancehub.ts',
        nextQuestion: './src/js/entrypoints/Answer/nextQuestion.ts',
        logout: './src/css/logout.scss',
        notesDisplay: './src/css/NotesDisplay.scss',
        multiplechoide: './src/js/entrypoints/Question/MultipleChoice/multiplechoice.ts',
        answerform: './src/js/entrypoints/answerform.ts',
        contact: './src/js/entrypoints/contact.ts',
        login: './src/js/entrypoints/login.ts',
        register: './src/js/entrypoints/register.ts',
        addNote: './src/js/entrypoints/Note/addNote.js',
        uploadImage: './src/js/entrypoints/BucketsAndImages/uploadImage.ts',
        loadImageFromQuestion: './src/js/entrypoints/BucketsAndImages/loadImageFromQuestion.ts',
        loadLogo: './src/js/entrypoints/BucketsAndImages/loadlogo.ts',
        loadProjectImage: './src/js/entrypoints/BucketsAndImages/loadProjectImage.ts',
        loadFlowImage: './src/js/entrypoints/BucketsAndImages/loadFlowImage.ts',
        loadSubThemeImage: './src/js/entrypoints/BucketsAndImages/loadSubthemeImage.ts',
        moderation: './src/js/entrypoints/Ai/contentmoderation.ts',
        translateCookie: './src/js/entrypoints/Translation/translateCookie.ts',
        forum: './src/js/entrypoints/forum/forum.ts',
        updateOption: './src/js/entrypoints/Option/UpdateOption.ts',
        deleteOption: './src/js/entrypoints/Option/deleteOption.ts',
        scalePostIts: './src/js/entrypoints/Note/scalePostIts.ts',
        contactCollection: './src/js/entrypoints/contactCollection.ts'
    },
    output: {
        filename: '[name].entry.js',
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
                use: [MiniCssExtractPlugin.loader, 'css-loader'],
            },
            {
                test: /\.scss$/,
                use: [MiniCssExtractPlugin.loader, 'css-loader', 'sass-loader'],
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
        new MiniCssExtractPlugin({
            filename: '[name].css'
        }),
        new webpack.DefinePlugin({
            'process.env.AIzaSyDozpFz5zl_isOtrvTc03e3_F-zSIQ2eOA': JSON.stringify(process.env.AIzaSyDdH71Qx5FSCSQdblV8KT4jie1urhVduo4)
        })
    ]
};
