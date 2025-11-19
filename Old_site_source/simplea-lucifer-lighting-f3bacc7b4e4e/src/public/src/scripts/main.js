requirejs.config({

	enforceDefine: true,
	paths: {
		// jQuery
		'jquery': 'lib/jquery-1.10.2',

		// jQuery plugins
		'jquery.cookie': 'plugin/jquery.cookie',
		'jquery.jcarousel': 'plugin/jquery.jcarousel',
		'jquery.placeholder': 'plugin/jquery.placeholder',
		'jquery.sliderPro': 'plugin/jquery.sliderPro',

		// Libraries
		'bootstrap': 'lib/bootstrap',
		'knockout': 'lib/knockout',

		// App aliases
		'hooks': 'app/hooks',
		'logic': 'app/logic',
		'viewmodel': 'app/viewmodel'
	},
	shim: {
		'bootstrap': {
			deps: ['jquery'],
			exports: 'jQuery.fn.popover'
		},
		'jquery.jcarousel': {
			deps: ['jquery'],
			exports: 'jQuery.jcarousel'
		},
		'jquery.placeholder': {
			deps: ['jquery'],
			exports: 'jQuery.fn.placeholder'
		},
		'jquery.sliderPro': {
			deps: ['jquery'],
			exports: 'jQuery.fn.sliderPro'
		}
	}
});

// Application entry point
define(['app/app'], function (app) {
	app.start();
});