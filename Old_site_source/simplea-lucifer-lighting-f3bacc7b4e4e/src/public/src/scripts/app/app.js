define([
    'exports',
    'viewmodel',
    'hooks',
    'logic',
    'jquery',
    'jquery.jcarousel',
	'jquery.placeholder',
	'jquery.sliderPro',
    'bootstrap'
    ],

    function (
        exports,
        viewmodel,
        hooks,
        logic,
        $
        ) {

        exports.start = function () {
            
            // Create global namespace
            window.Lucifer = window.Lucifer || {};

            $(function () {

                // Instantiate the view model
                viewmodel.init();

                // Initialize DOM hooks 
                hooks.init();
                
				// Initialize jCarousel items (but only outside CMS Desk)
				if (window.location.pathname.indexOf('/cms/getdoc/') == -1) {

					logic.configJCarousel();

					if ($('.jcarousel > div').children().length > 0) {
						$('.jcarousel').jcarousel({
							wrap: 'circular'
						}).jcarouselAutoscroll({
							interval: 7000,
							target: '+=1',
							autostart: true
						});
					}
				}

                // Initialize random callouts
                logic.initRandomElements();

                // Initialize scrolling strip elements
                logic.initScrollingStrips();

                // Initialize non-jcarousel slide arrows
				logic.initRegSlideArrows();

				// Init product family filters
				logic.initProductFamilyFilters();

				// Set filters from querystring if present
				var urlParams;
				(window.onpopstate = function () {
					var match,
						pl = /\+/g,  // Regex for replacing addition symbol with a space
						search = /([^&=]+)=?([^&]*)/g,
						decode = function (s) { return decodeURIComponent(s.replace(pl, " ")); },
						query = window.location.search.substring(1);

					urlParams = {};
					while (match = search.exec(query))
						urlParams[decode(match[1])] = decode(match[2]);
				})();
				for (var param in urlParams) {
					$('.filterOptions[data-category="' + param + '"]').find('input[value="' + urlParams[param] + '"]').prop('checked', true).change();
				}


                // Validate any links eligible to be changed to browser-history-back-one type links
                logic.initBrowserBackLinks();

                // Highlight current page in mega menu
                logic.highlightCurrentMegaMenuItem();

                // Add placeholders to forms
                logic.addPlaceholders();

                // Event-bind drop down lists that should post back on change via querystring
                logic.initQsDdls();

                // Ensure product detail social button tagalongs are properly indexed (fixes issue with gallery images)
				logic.ensureIndexOnTagalongs();

				// Initialize video carousel
				if (window.location.pathname.indexOf('/cms/getdoc/') == -1) {
					logic.configSliderPro();

					$('#video-slider').sliderPro({
						thumbnailsPosition: 'top',
						thumbnailHeight: 100,
						height: 350,
						autoplay: false
					});

					$('#featured-product-image-slider').sliderPro({
						width: 600,
						height: 459,
						arrows: false,
						buttons: false,
						fade: true,
						autoplay: false,
						autoScaleLayers: false,
						touchSwipe: false
					});

					featuredProductSlider = $('#featured-product-image-slider').data('sliderPro');
					var featuredSlideValues = new Object();
					if (featuredProductSlider && featuredProductSlider != undefined) {
						var totalSlides = featuredProductSlider.getTotalSlides();
						for (i = 0; i < totalSlides; i++) {
							featuredSlideValues[featuredProductSlider.getSlideAt(i).$slide[0].dataset.featuredOption] = i;
						}

						var activeFeatureCategory = $('#hdActiveCategoryImageFilter').val();

						$("html").on('change', ".filterOptions[data-category='" + activeFeatureCategory.toLowerCase() + "'] input[type='checkbox']", function (e) {
							if (this.checked && featuredSlideValues[$(this).val()] != undefined) {
								featuredProductSlider.gotoSlide(featuredSlideValues[$(this).val()]);
							}
						});
					}

				}

                // Initialize Placeholder to help IE9 and below
                $('input, input[type="search"], textarea').placeholder();
            });
        };
});