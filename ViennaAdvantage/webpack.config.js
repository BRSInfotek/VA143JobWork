// This script is responsible for configuring webpack for building and bundling assets.
// It sets up rules for handling JavaScript and CSS files, optimization for minimizing files,
// and plugins for extracting CSS into separate files.

// NOTE: Please replace 'VA143' with the prefix of your module.

const path = require('path');
const MiniCssExtractPlugin = require('mini-css-extract-plugin');
const CssMinimizerPlugin = require('css-minimizer-webpack-plugin');
const TerserPlugin = require('terser-webpack-plugin');
const { CleanWebpackPlugin } = require('clean-webpack-plugin');
const fs = require('fs');

// Function to delete files by pattern from a directory
const deleteFilesByPattern = (directory, pattern) => {
    const files = fs.readdirSync(directory);
    const regex = new RegExp(pattern);
    files.forEach(file => {
        if (regex.test(file)) {
            fs.unlinkSync(path.join(directory, file));
        }
    });
};


// Delete JavaScript and CSS files with specific patterns
deleteFilesByPattern(path.resolve(__dirname, 'Areas/VA143/Contents'), /^VA143\.all\.min\d+\.\d+\.\d+\.\d+\.css$/);


// Define versions for different asset types
const versions = {
    'VA143Js': '1.0.0.0', // JS Version
    //'VA143reactjs': '1.0.0.0', // React version
    'VA143Style': '1.0.0.0' // CSS version
};

module.exports = {
    mode: 'development', // or 'production'
    // Entry points for different assets
    entry: {
        'VA143Js': './Areas/VA143/Scripts/src/VA143js.js',
       // 'VA143reactjs': './Areas/VA143/Scripts/src/VA143reactjs.js',
        'VA143Style': './Areas/VA143/Contents/src/VA143Style.css'
    },
    output: {
        // Output file names with versioning
        filename: ({ chunk }) => {
            const name = chunk.name;
            const version = versions[name] || '1.0.0'; // Default version if not specified
            return `${name}.min${version}.js`;
        },
        path: path.resolve(__dirname, 'Areas/VA143/Scripts/dist')
    },
    resolve: {
        extensions: ['.jsx', '.js'],
    },
    module: {
        rules: [
            {
                // Rule for handling JavaScript/JSX files
                test: /\.(js|jsx)$/,
                exclude: /node_modules/,
                use: {
                    loader: 'babel-loader'
                },
            },
            {
                // Rule for handling CSS/Sass files
                test: /\.(css|sass)$/,
                use: [MiniCssExtractPlugin.loader, {
                    loader: 'css-loader',
                    options: {
                        url: false,
                    }
                }
				// ,
                // {
                    // loader: 'sass-loader',
                    // options: {
                        // sassOptions: {
                            // url: false
                        // }
                    // }
                // }
                ],
            }
        ]
    },
    plugins: [
        // Plugin for extracting CSS into separate files
        new CleanWebpackPlugin(),
        new MiniCssExtractPlugin({
            filename: ({ chunk }) => {
                const name = chunk.name;
                const version = versions[name] || '1.0.0'; // Default version if not specified
                return `../../Contents/${name}.all.min${version}.css`;
            },
        }),
	],
    optimization: {
		minimize: true, // Webpack 5 uses "minimize" instead of "minimizer"
		minimizer: [
			new CssMinimizerPlugin(), // Minify CSS
			new TerserPlugin({
				terserOptions: {
					format: {
						comments: false,
					},
				},
				extractComments: false,
			}), // Minify JavaScript
		]
	},
};
