define([
    'exports',
    'knockout',
    'viewmodel',
    'jquery',
    'jquery.cookie',
	'jquery.jcarousel',
	'jquery.sliderPro'
],

    function (
        exports,
        ko,
        viewmodel,
        $
        ) {

        exports.changeCulture = function(e) {

            var cultureChoice = $(e.target).attr('data-culture');

            // User has explicitly selected a culture - store this value in the culture cookie
            // This effectively overwrites the culture value IP2Location determined
            $.cookie('userCulture', cultureChoice, {
                expires: 365,
                path: '/'
            });

            // Return if no change is needed
            if (viewmodel.vm.culture.currentPath() === cultureChoice) return;

            // Update view model to reflect new culture choice
            viewmodel.vm.culture.currentPath(cultureChoice);

            // Build the new culture-infused path of current page
            var cultureRegex = new RegExp("^/(dom|int)"),
                oldPath = window.location.pathname,
                newPath;
            newPath = cultureRegex.test(oldPath) ?
                oldPath.replace(cultureRegex, "/" + cultureChoice) :
                "/" + viewmodel.vm.culture.currentPath() + oldPath;

            // Redirect browser
            var origin = window.location.origin;

            // Fix for IE, which doesn't have access to window.location.origin
            if (!window.location.origin) {
                origin = window.location.protocol + "//" + window.location.hostname + (window.location.port ? ':' + window.location.port: '');
            }
            window.location = origin + newPath;
        };

        exports.openMegaMenu = function(e) {

            viewmodel.vm.megaMenu.openSection($(e.target).attr('data-section'));
        };

        exports.closeMegaMenu = function() {

            viewmodel.vm.megaMenu.openSection('');
        };

        exports.swapTap = function(e) {

            var index = $(e.target).parents('div').index();

            // Change current tab indicator
            $('div.tabbed-content-tabs').find('h5').removeClass('current');
            $(e.target).parent().find('h5').addClass('current');

            // Change current tab content for corresponding tab
            var $tabbedContentAreas = $('div.tabbed-content-wrapper');
            $tabbedContentAreas.find('> p, > div').removeClass('current');
            $.each($tabbedContentAreas, function() {
                $($(this).find('> p, > div')[index]).addClass('current');
            });
        };

        exports.initRegSlideArrows = function() {
            if ($('.carousel-slides').find('.slide').length > 1) {
                $('.carousel-slides .reg-slide-arrow').addClass('active');
            }
        };

        exports.switchCarousel = function (index) {

            // Switch carousel slides
            $('.carousel-slides').find('.slide').removeClass('current');
            $($('.carousel-slides').find('.slide')[index]).addClass('current');
            viewmodel.vm.carousel.index(index);

            // Also switch any tagalong elements whose display is tied to this carousel's index
            $.each($('.carousel-slide-tagalong'), function() {
                if ($(this).attr('data-tagalong-index') == index) {
                    $(this).addClass('current');
                } else {
                    $(this).removeClass('current');
                }
            });
        };

        exports.openMaxSlide = function (e) {
            var fullsizeImgs = $('.max-slides');

            // Adjust right positioning of zoomed in photos to center them in page
            var imgs = fullsizeImgs.find('img');


			var numberFeatured = 0;
			numberFeatured = $('.sp-slide.featured').length;

            for (var i = 0, max = imgs.length; i < max; i++) {

                // Only do this once per image per pageload; doesn't need to be done repeatedly
                if ($(imgs[i]).attr('style') != undefined) {
                    continue;
                }
                exports.adjustBasedOnNaturalWidth(imgs[i]);
            }

            // Open the max slide show
            fullsizeImgs.find('img').addClass('open');
			var eventIndex = $(e.target).attr('data-index') || $(e.target).parent().attr('data-index');
			if ($(e.target).attr('data-featured') != "true") {
				eventIndex = parseInt(eventIndex) + numberFeatured;
			}

			fullsizeImgs.find('.fullsize[data-for="' + eventIndex + '"]').addClass('active');
            $('.full-shade').addClass('active');
			$('.family-download-image[data-for="' + eventIndex + '"]').addClass('active');
            // Activate slide controls too if more than one slide exists
            if (fullsizeImgs.find('img').length > 1) {
                $('.max-slides-wrapper .reg-slide-arrow').addClass('active');
                $('.max-slides-wrapper .carousel-indicator').addClass('active');
            }
        };

        exports.adjustBasedOnNaturalWidth = function(elem) {

            var newImg = new Image();
            newImg.onload = function () {
                $(elem).css('right', ((905 - newImg.width) / 2));
            }
            newImg.src = elem.src;
        };

        exports.closeMaxSlides = function (e) {
            $('.max-slides').find('.fullsize').removeClass('active open');
            $('.full-shade').removeClass('active');
            $('.max-slides-wrapper .reg-slide-arrow').removeClass('active');
            $('.max-slides-wrapper .carousel-indicator').removeClass('active');
            $('.family-download-image').removeClass('active');
        };

        exports.switchMaxSlides = function(index) {
            // Switch carousel slides
            $('.max-slides').find('img').removeClass('active ie8active');
            var $newCurrent = $($('.max-slides').find('img')[index]);
            $newCurrent.addClass('active');

            // Invoke carousel change on regular carousel, too
            exports.switchCarousel(index);
        };

        exports.toggleExpandingDiv = function (e) {
            var expandee = $(e.target).attr('data-expands');
            $(expandee).toggleClass('open');
        };

        exports.configJCarousel = function() {
            $('.jcarousel').on('jcarousel:createend', function() {

                // Add ready class to slides
                // This helps ensure slides aren't displayed out of order briefing while loading in the browser
                $('.jcarousel > div').children().addClass('ready');

                // Populate slide indicators and tag each jCarousel slide with data-index attr to help update current indicator
                var slides = $('.jcarousel > div').children().length,
                    indicator;
                if (slides > 1) {

                    $('.carousel-slide-prev').addClass('active');
                    $('.carousel-slide-next').addClass('active');

                    for (var i = 0; i < slides; i++) {
                        var isCurrent = i == 0 ? " current" : "";
                        indicator = '<div class="indicator available' + isCurrent + '"></div>';
                        $('.jcarousel-indicator').append(indicator);
                        $($('.jcarousel > div').children()[i]).attr('data-index', i);
                    }
                }
                if (slides > 0) {
                    $('.under-carousel.underline--dotted-blue').addClass('active');
                    $('.carousel-slides.empty').removeClass('empty');
                }
            });

            $('.jcarousel').on('jcarousel:animate', function(event, carousel) {

                // On animate, change the current indicator to match slide position
                $('.jcarousel-indicator .indicator').removeClass('current');
                $($('.jcarousel-indicator .indicator')[$(carousel.first()).attr('data-index')]).addClass('current');

                // Increment carousel tagalongs too
                $.each($('.carousel-slide-tagalong'), function () {
                    if ($(this).attr('data-tagalong-index') == $(carousel.first()).attr('data-index')) {
                        $(this).addClass('current');
                    } else {
                        $(this).removeClass('current');
                    }
                });
            });
		};

		exports.configSliderPro = function () {
			
		};

        exports.initRandomElements = function() {
            var $randomContainers = $('div.randomize--one');
            for (var n = 0, max = $randomContainers.length; n < max; n++) {

                var $candidates = $($randomContainers[n]).children();

                // First, see if there's an always-show div - if so, set the first one as active and ignore all others
                if ($($randomContainers[n]).find('.always-show').length > 0) {
                    $($randomContainers[n]).find('.always-show:first').addClass('active');
                    continue;
                }

                // For each randomize container, pick a random number between 0 and the number of child elements
                // Display the element at that random integer's index;
                var randomInt = Math.floor((Math.random() * $($candidates).length));
                $($($candidates)[randomInt]).addClass('active');
            }
        };

        exports.initScrollingStrips = function () {

            // Detect scrolling strips
            var scrollingStrips = $('div.item-strip');

            // Tag each with data attr to assist with scrolling and activate next buttons where necessary
            for (var i = 0, max = scrollingStrips.length; i < max; i++) {
                $(scrollingStrips[i]).attr('data-item-index', 0);
                var items = $($(scrollingStrips[i]).find('.item-strip-item-wrapper').children()).length;
                $(scrollingStrips[i]).attr('data-item-count', items);
                if (items > 5) {
                    $(scrollingStrips[i]).find('.nextFour').addClass('active');
                }
            }
		};

		exports.initProductFamilyFilters = function () {

			// Get all categories available for filtering
			categoryParentElements = $('.filterOptions');
			categories = {};
			categoryParentElements.each(function (index) {
				categories[$(this).data('category')] = '';
			});

			$('.filterOptions input').on('change', function (e) {
				var categoryName = $(this).closest('.filterOptions').data('category');
				var categoryOptions = $(this).closest('.filterOptions').find('input');

				// Clear current category selections
				categories[categoryName] = '';

				// Add each option selected in current category to filter
				categoryOptions.each(function (index) {
					if ($(this).is(':checked')) {
						categories[categoryName] += (',' + $(this).val());
						categoryHasSelection = true;
					}
				});

				// Create element selector
				var allSelectors = {};
				var categorySelector = '';
				//for (var key in categories) {
				//	var optionsSelector = categories[key].replace(/(^,)|(,$)/g, "");
				//	var options = optionsSelector.split(',');
				//	categorySelector = '';
				//	for (i = 0; i < options.length; i++) {
				//		categorySelector += ",[data-" + key + "='" + options[i] + "']";
				//	}
				//	categorySelector = categorySelector.replace(/(^,)|(,$)/g, "");
				//	if (categorySelector !== "[data-" + key + "='']") {
				//		allSelectors[key] = categorySelector;
				//	}
				//}
				for (var key in categories) {
					allSelectors[key] = categories[key];
				}
				console.log(allSelectors);

				// Hide all spec sheets and photometry
				$('#spec-sheets-links a').hide();
				$('#photometry-links a').hide();
				$('#tech-guide-links a').hide();

				// If all filters are empty, show all
				if (allSelectors.length === 0) {
					$('#spec-sheets-links a').show();
					$('#photometry-links a').show();
					$('#tech-guide-links a').show();
				} else {
					var options;
					// Show sheets based on selectors
					var allSheets = $('#spec-sheets-links a');
					var filter = "";
					var filteredSheets = allSheets;
					for (var s in allSelectors) {
						options = allSelectors[s].replace(/(^,)|(,$)/g, "").split(',');
						if (options.length > 0 && options[0] != '') {
							filter += '[data-' + s + '*="';
							for (var option in options) {
								if (options[option] != '') {
									filter += options[option] + ',';
								}
							}
							filter = filter.replace(/(^,)|(,$)/g, "");
							filter += '"]';
							filteredSheets = filteredSheets.filter(function () {
								var exists = false;
								var dataOptions = $(this).data(s).split('|');
								for (var dataOption in dataOptions) {
									exists = $.inArray(dataOptions[dataOption], options) > -1 || exists;
								}
								return exists;
							});
						}
						
						
					}
					filteredSheets.show();

					// Show photometry based on selectors
					var allPhotometry = $('#photometry-links a');
					filter = "";
					var filteredPhotometry = allPhotometry;
					for (var s in allSelectors) {
						options = allSelectors[s].replace(/(^,)|(,$)/g, "").split(',');
						if (options.length > 0 && options[0] != '') {
							filter += '[data-' + s + '*="';
							for (var option in options) {
								if (options[option] != '') {
									filter += options[option] + ',';
								}
							}
							filter = filter.replace(/(^,)|(,$)/g, "");
							filter += '"]';
							filteredPhotometry = filteredPhotometry.filter(function () {
								var exists = false;
								var dataOptions = $(this).data(s).split('|');
								for (var dataOption in dataOptions) {
									exists = $.inArray(dataOptions[dataOption], options) > -1 || exists;
								}
								return exists;
							});
						}


					}
					filteredPhotometry.show();

					// Show tech guides based on selectors
					var allTech = $('#tech-guide-links a');
					filter = "";
					var filteredTech = allTech;
					for (var s in allSelectors) {
						options = allSelectors[s].replace(/(^,)|(,$)/g, "").split(',');
						if (options.length > 0 && options[0] != '') {
							filter += '[data-' + s + '*="';
							for (var option in options) {
								if (options[option] != '') {
									filter += options[option] + ',';
								}
							}
							filter = filter.replace(/(^,)|(,$)/g, "");
							filter += '"]';
							filteredTech = filteredTech.filter(function () {
								var exists = false;
								var dataOptions = $(this).data(s).split('|');
								for (var dataOption in dataOptions) {
									exists = $.inArray(dataOptions[dataOption], options) > -1 || exists;
								}
								return exists;
							});
						}


					}
					filteredTech.show();
				}
			});
		};

        exports.slideScrollingStrips = function(event, isForward) {

            var index = parseInt($(event.target).parent().attr('data-item-index')),
                distance = -660 * (((index + 5) / 5));

            if (isForward) {
                    $(event.target).parent().attr('data-item-index', index + 5);
                    $(event.target).siblings('.item-strip-overflow').find('.item-strip-item-wrapper').css('marginLeft', distance);
                if ((index + 5) >= ($(event.target).parent().attr('data-item-count') - 5)) {
                    $(event.target).removeClass('active');
                } else {
                    $(event.target).addClass('active');
                }
                $(event.target).siblings('.prevFour').addClass('active');
            } else {
                distance = -660 * (((index - 5) / 5));
                $(event.target).parent().attr('data-item-index', index - 5);
                $(event.target).siblings('.item-strip-overflow').find('.item-strip-item-wrapper').css('marginLeft', distance);
                if (index < 6) {
                    // No more prev images, disable prev button
                    $(event.target).removeClass('active');
                } else {
                    $(event.target).addClass('active');
                }
                $(event.target).siblings('.nextFour').addClass('active');
            }
        };

        exports.initBrowserBackLinks = function() {
            
            var links = $('a.browser-history-eligible'),
                referrer = document.referrer,
                domainRegex = /^http(s){0,1}:\/\/(localhost|((www.){0,1}|(staging.){0,1})luciferlighting)/;
            
            // If the referring domain is one of the following:
            //    DEV
            //    STAGING
            //    PRODUCTION
            //    With or without www, HTTP or HTTPS
            // Change the link from its default behavior to that of browser back
            if (domainRegex.test(referrer)) {
                for (i = 0, max = links.length; i < max; i++) {
                    $(links[i]).attr('href', '#');
                    $(links[i]).attr('onclick', 'window.history.back(); return false;');
                }
            }
        };

        exports.highlightCurrentMegaMenuItem = function() {

            var path = document.location.pathname.replace('/dom/', '/').replace('/int/', '/'),
                path1Regex = /^\/(\w|\-)+/,
                path2Regex = /^\/(\w|\-)+\/(\w|\-)+/;

            var mainNavLinks = $('nav li').find('a');
            var megaMenuLinks = $('div.mega-menu li').find('a');

            // Don't perform this check on home page
            if (path.match(path1Regex) === null) return;

            // Loop through nav and mega menu links, finding the current item. Tag it current and break loop.
            for (var i = 0, max = mainNavLinks.length; i < max; i++) {
                if (path.match(path1Regex)[0] == $(mainNavLinks[i]).attr('href')) {
                    $(mainNavLinks[i]).addClass('current');
                    break;
                }
            }

            // No longer highlighting pages links within dropdown nav
            //if (path.match(path2Regex) != null) {
            //    for (var i = 0, max = megaMenuLinks.length; i < max; i++) {
            //        if (path.match(path2Regex)[0] == $(megaMenuLinks[i]).attr('href')) {
            //            $(megaMenuLinks[i]).addClass('current');
            //            break;
            //        }
            //    }
            //}

            // explicitly highlight Products menu when on any product-by-category path
            if (path.toLowerCase().indexOf('/products') > -1) {                
                mainNavLinks.first().addClass('current');
            }

            // explicitly highlight Contact menu when on Find a Rep page
            if (path.toLowerCase().indexOf('/find-a-rep') > -1) {
                $(mainNavLinks[4]).addClass('current');
            }
        };

        exports.performSearch = function() {

            document.location = "/Search-Results?searchtext=" + viewmodel.vm.search.term() + "&searchmode=allwords";
        };

        exports.addPlaceholders = function() {

            var fields = $("div.form-with-labels").find('.form-group');
            $.each(fields, function () {
                if ($(this).find('input').attr('type') == "text" || $(this).find('textarea').length > 0) {
                    var label = $(this).find('label').text();
                    $(this).find('input').attr('placeholder', label);
                    $(this).find('textarea').attr('placeholder', label);
                }
            });
        };

        exports.initQsDdls = function() {

            var ddl = $('.js-querystringBasedDdl');
            $.each(ddl, function () {

                // Preselect current querystring value, if applicable
                var key = $(this).attr('data-key');
                var value = exports.getQuerystringParam(key);
                if (value != "") {
                    ddl.val(value);
                }

                // Bind on change event
                $(this).on('change', function () {

                    // Ignore option groups
                    if ($(this).val() == "--") { return; }

                    var qs = $(this).val() == "" ? "" : "?" + key + "=" + $(this).val();
                    window.location = window.location.toString().split('?')[0] + qs;
                });
            });
        };

        exports.getQuerystringParam = function(key) {

            var qs = window.location.search.substring(1);
            var qsPairs = qs.split('&');
            for (var i = 0, max = qsPairs.length; i < max; i++) {
                var pair = qsPairs[i].split("=");
                if (pair[0] == key) {
                    return pair[1].toString();
                }
            }
            return "";
        };

        exports.viewAll = function() {
            var href = document.location.href;
            var hasQs = href.indexOf('?') > -1;
            document.location = hasQs ? href + "&ViewAll=true" : href + "?ViewAll=true";
        };

        exports.ensureIndexOnTagalongs = function() {

            // Social button indices
            var i = 0,
                socialBtns = $('.product-social-wrapper .social-btn.download');
            $.each(socialBtns, function () {
                if ($(this).attr('data-tagalong-index') == null) {
                    $(this).attr('data-tagalong-index', i);
                }
                i = i + 1;
            });

            // Carousel slide indices
            var j = 0;
            var productSlides = $('.product-image-carousel.carousel-slides .slide');
            $.each(productSlides, function() {
                if ($(this).attr('data-index') == null) {
                    $(this).attr('data-index', j);
                }
                j = j + 1;
            });

            // Max slide indices
            var k = 0;
            var maxSlides = $('.product-image-max-slides.max-slides img');
            $.each(maxSlides, function () {
                if ($(this).attr('data-for') == null) {
                    $(this).attr('data-for', k);
                }
                // Also populate the max slideshow carousel indicators
                $('.product-image-max-slides').siblings('.carousel-indicator').append("<div class='indicator' data-bind='css: { available: $root.carousel.length() > 1, current: $root.carousel.index() == " + k + " }'></div>");
                k = k + 1;
            });

            // If max slides are present, ensure the newly-added carousel indicators are bound to the Knockout Viewmodel
            //if (maxSlides.length > 0) {
            //    ko.applyBindings(viewmodel.vm, $('.product-image-max-slides').siblings('.carousel-indicator')[0]);
            //}
        };

        exports.pinitBookmarklet = function () {
            $('.max-slides-wrapper img').addClass('invisible-to-pinterest');
            javascript: void ((function (d) { var e = d.createElement('script'); e.setAttribute('type', 'text/javascript'); e.setAttribute('charset', 'UTF-8'); e.setAttribute('src', '//assets.pinterest.com/js/pinmarklet.js?r=' + Math.random() * 99999999); d.body.appendChild(e) })(document));
            setTimeout(function() {
                $('.max-slides-wrapper img').removeClass('invisible-to-pinterest');
            }, 1000);
        };
    });