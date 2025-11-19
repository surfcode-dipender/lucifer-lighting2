module.exports = function(grunt) {

    // Project configuration
    grunt.initConfig({

    	// Paths
        lucifer: {
            src: 'src/public/src',
            tmp: 'src/public/tmp',
            dist: 'src/public/dist',
            devDist: 'src',
            styles: {
                src: '<%= lucifer.src %>/styles',
            },
            img: {
            	src     : '<%= lucifer.src %>/img',
                to      : 'App_Themes/lucifer-main/imgmin',
                dist    : '<%= lucifer.dist %>/<%= lucifer.img.to %>',
                devDist : '<%= lucifer.devDist %>/<%= lucifer.img.to %>' 
            },
            less: {
                src     : '<%= lucifer.styles.src %>/main.less',
                to      : 'CMSVirtualFiles/CSSStylesheets/lucifer-base.css',
                dist    : '<%= lucifer.dist %>/<%= lucifer.less.to %>',
                devDist : '<%= lucifer.devDist %>/<%= lucifer.less.to %>'
            },
            scripts: {
                src     : '<%= lucifer.src %>/scripts',
                to      : 'scripts',
                tmp     : '<%= lucifer.tmp %>/<%= lucifer.scripts.to %>',
                dist    : '<%= lucifer.dist %>/<%= lucifer.scripts.to %>',
                devDist : '<%= lucifer.devDist %>/<%= lucifer.scripts.to %>'
            },
            sprites: {
                src     : '<%= lucifer.src %>/sprites',
                css     : '<%= lucifer.styles.src %>/sprite',
                to      : '<%= lucifer.img.to %>/sprites',
                dist    : '<%= lucifer.dist %>/<%= lucifer.sprites.to %>',
                devDist : '<%= lucifer.devDist %>/<%= lucifer.sprites.to %>',
            }
        },

        clean: {
        	pre_build: {
        		options: { force: true },
        		src: [
        			'<%= lucifer.dist %>',
        			'<%= lucifer.scripts.devDist %>',
        		//	'<%= lucifer.img.devDist %>'
        		]
        	},
        	post_require: [
                '<%= lucifer.scripts.dist %>/build.txt',
                '<%= lucifer.scripts.dist %>/modules.json',
                '<%= lucifer.scripts.dist %>/app/{data,templates}',
                '<%= lucifer.scripts.dist %>/plugin',
                '<%= lucifer.scripts.dist %>/lib'
            ],
            post_dist: [
                //'<%= lucifer.sprites.css %>',
                //'<%= lucifer.tmp %>'
            ]
        },

    	copy: {
    		// Copy scripts to temporary location for modification before build
            pre_build: {
                files: [
                    {
                        expand: true,
                        cwd: '<%= lucifer.scripts.src %>/',
                        src: '**',
                        dest: '<%= lucifer.scripts.tmp %>/'
                    }
                ]
            },
            // Copies all build products to their target locations
            post_build: {
                files: [
                    {
                        expand: true,
                        cwd: '<%= lucifer.dist %>/',
                        src: '**',
                        dest: '<%= lucifer.devDist %>/'
                    }
                ]
            },
            // Copies the compiled stylesheet to its target location
            less: {
                files: [{
                    src: '<%= lucifer.less.dist %>',
                    dest: '<%= lucifer.less.devDist %>'
                }]
            }
    	},

    	// Uses Glue (https://glue.readthedocs.org/) to generate CSS sprites
        glue: {
            build: {
                src: ['<%= lucifer.sprites.src %>'],
                dest: '<%= lucifer.sprites.dist %>',
                options: {
                    project: true,
                    namespace: '',
                    cachebuster: true,
                    css: '<%= lucifer.sprites.css %>',
                    less: true,
                    url: '@{img-path}/sprites'
                }
            }
        },

        // Compress all images, including the generated sprites
        imagemin: {
            full: {
                files: [
                    {
                        expand: true,
                        cwd: '<%= lucifer.img.src %>/',
                        src: ['**/*.{png,jpg,gif}'],
                        dest: '<%= lucifer.img.dist %>'
                    },
                    {
                        expand: true,
                        cwd: '<%= lucifer.sprites.dist %>/',
                        src: ['*.png'],
                        dest: '<%= lucifer.sprites.dist %>/'
                    }
                ]
            },
			noSprites: {
                files: [
                    {
                        expand: true,
                        cwd: '<%= lucifer.img.src %>/',
                        src: ['**/*.{png,jpg,gif}'],
                        dest: '<%= lucifer.img.dist %>'
                    }
                ]
            }
        },

    	// The 'dev' target skips the image compression and JS build for a
        // faster build, so here we have a sync tasks that will copy the source
        // files directly to their respective target locations. Using sync
        // instead of copy so that these can be reused as watch responses.
        sync: {
            dev_scripts: {
                files: [{
                    cwd: '<%= lucifer.scripts.src %>',
                    src: '**',
                    dest: '<%= lucifer.scripts.devDist %>'
                }]
            },
            dev_img: {
                files: [{
                    cwd: '<%= lucifer.img.src %>',
                    src: '**',
                    dest: '<%= lucifer.img.devDist %>'
                }]
            }
        },

    	less: {
    		build: {
                files: { '<%= lucifer.less.dist %>': '<%= lucifer.less.src %>' }
            }
    	},

    	cssmin: {
    		less: {
                options: {
                    keepSpecialComments: 0,
                    report: 'min'
                },
                files: { '<%= lucifer.less.dist %>': '<%= lucifer.less.dist %>' }
            }
    	},

    	// Run the r.js optimizer to trace JS dependencies and build the
        // concatenated files. Modules definitions in src/scripts/modules.json.
        requirejs: {
            build: {
                options: {
                    mainConfigFile: '<%= lucifer.scripts.tmp %>/main.js',
                    dir: '<%= lucifer.scripts.dist %>',
                    removeCombined: true,
                    optimize: 'none',
                    paths: {
                    	jquery   : 'lib/jquery-1.10.2'
                    },
                    modules: grunt.file.readJSON('src/public/src/scripts/modules.json')
                }
            }
        },

        // Uglify the final JS files
        uglify: {
            build: {
                files: [{
                    expand: true,
                    cwd: '<%= lucifer.scripts.dist %>',
                    src: '**/*.js',
                    dest: '<%= lucifer.scripts.dist %>'
                }]
            }
        },  

        // Generates a custom Modernizr build that includes only the tests used
        // in the compiled JS and CSS
        modernizr: {
			default: {
				devFile: '<%= lucifer.scripts.src %>/modernizr.js',
				dest: '<%= lucifer.scripts.dist %>/modernizr.js',
				files: {
					src: [
						'<%= lucifer.less.dist %>',
						'<%= lucifer.scripts.dist %>/**/*.js',
						'!<%= lucifer.scripts.dist %>/{lib,plugin}/*'
					]
				}
			}
        },

        // Used for the dev target, watch for changes to less, scripts, images,
        // and sprites and act accordingly.
        watch: {
            less: {
                files: '<%= lucifer.styles.src %>/**/*.less',
                tasks: ['less', 'copy:less']
            },
            scripts: {
                files: '<%= lucifer.scripts.src %>/**/*',
                tasks: ['sync:dev_scripts']
            },
            img: {
                files: '<%= lucifer.img.src %>/**/*',
                tasks: ['sync:dev_img']
            },
            sprites: {
                files: '<%= lucifer.sprites.src %>/**/*',
                // This will generate CSS in the styles directory which will
                // trigger watch:less
                tasks: ['glue']
            }
        }
    });

	grunt.event.on('watch', function (action, filepath, target) {
        grunt.log.writeln(target + ': ' + filepath + ' has ' + action);
    });

    // Load the plugin that provides the Uglify task
    grunt.loadNpmTasks('grunt-contrib-clean');
    grunt.loadNpmTasks('grunt-contrib-copy');
    grunt.loadNpmTasks('grunt-glue-nu');
    grunt.loadNpmTasks('grunt-contrib-imagemin');
    grunt.loadNpmTasks('grunt-sync');
    grunt.loadNpmTasks('grunt-contrib-less');
    grunt.loadNpmTasks('grunt-contrib-cssmin');
    grunt.loadNpmTasks('grunt-contrib-requirejs');
    grunt.loadNpmTasks('grunt-contrib-uglify');
    grunt.loadNpmTasks("grunt-modernizr");
    grunt.loadNpmTasks("grunt-contrib-watch");

    // Task Registration
    grunt.registerTask('dev', [
        'clean:pre_build',
        'glue',
        'less',
        'copy:post_build',
        'sync:dev_scripts',
        'sync:dev_img',
        'watch'
    ]);

	grunt.registerTask('dev-new', [
        'clean:pre_build',
        'less',
        'copy:post_build',
        'sync:dev_scripts',
        'sync:dev_img',
        'watch'
    ]);
	
	grunt.registerTask('dist', [
        'clean:pre_build',
        'copy:pre_build',
        'imagemin:noSprites',
        'less',
        'cssmin',
        'requirejs',
        'clean:post_require',
        'uglify',
        'modernizr',
        'copy:post_build',
        'clean:post_dist'
    ]);
	
    grunt.registerTask('dist-full', [
        'clean:pre_build',
        'copy:pre_build',
        'glue',
        'imagemin:full',
        'less',
        'cssmin',
        'requirejs',
        'clean:post_require',
        'uglify',
        'modernizr',
        'copy:post_build',
        'clean:post_dist'
    ]);

    grunt.registerTask('default', ['dist']);
};
