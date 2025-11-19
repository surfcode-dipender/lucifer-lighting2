define([
    'exports',
    'viewmodel',
    'logic',
    'jquery',
    'jquery.jcarousel'
    ],

    function (
        exports,
        viewmodel,
        logic,
        $
        ) {

        exports.init = function() {

            ///
            // Global Elements
            ///
            $(document).on('click', function(e) {

                // Close all open items
                $('div.product-finishes div.large.active').removeClass('active');
			});

			


            ///
            // Header and Mega Menus
            ///

            $(document).on('click', '.localize-option', function (e) {
                console.log('changing culture..');
                e.preventDefault();
                e.stopPropagation();
                logic.changeCulture(e);
            });

            $(document).on('mouseenter', 'nav li a', function(e) {
                if ($(e.target).attr('data-section')) {

                    logic.openMegaMenu(e);
                }
            });

            $('nav li a').on('mouseleave', function (e) {
                logic.closeMegaMenu(e);
            });

            ///
            // Forms and Filters
            ///

            // Manually hook up custom checkboxes to ensure IE8 compatibility
            //$(document).on('click', 'input[type="checkbox"] + label', function(e) {
            //    e.preventDefault();
            //    $(this).siblings('input').toggleClass('isChecked');
            //    $(this).siblings('input').click();
            //});

            // Open or close filter set on expander btn click
            $(document).on('click', '.expanderBtn', function() {
                $(this).parents('.filter-set').toggleClass('open');
            });

            ///
            // Product Details Page
            ///

            $('div.pager-wrapper a.view-all-btn').on('click', function(e) {
                e.preventDefault();
                logic.viewAll();
            });

            $('.carousel-slides').on('click', '.reg-slide-arrow', function () {
                var index = $('.carousel-slides .slide.current').attr('data-index');
                $(this).hasClass('carousel-slide-next') ? index++ : index--;
                var max = $('.carousel-slides').find('.slide').length;
                if (index < 0) {
                    index = max - 1;
                }
                else if (index >= max) {
                    index = 0;
                }
                logic.switchCarousel(index);
            });

            $('div.tabbed-content-tabs').on('click', '> div', function(e) {
                e.preventDefault();
                logic.swapTap(e);
            });

            $('.carousel-thumbs').on('click', 'img', function (e) {
                logic.switchCarousel($(e.target).index());
            });

            $('.carousel-indicator').on('click', '.indicator', function (e) {
                logic.switchCarousel($(e.target).index());
            });

            $(document).on('click', 'a.link--expander', function (e) {
                e.preventDefault();
                logic.toggleExpandingDiv(e);
            });

            $('div.product-finishes').on('click', '.finish-thumb img', function (e) {
                e.stopPropagation();
                $('div.product-finishes').find('div.large').removeClass('active');
                $(this).siblings('div.large').addClass('active');
            });

            $('div.product-finishes').on('click', '.finish-thumb div.large', function (e) {
                e.stopPropagation();
                $(this).removeClass('active');
            });

            $('div.item-strip').on('click', '.prevFour.active', function (e) {
                logic.slideScrollingStrips(e, false);
            });

            $('div.item-strip').on('click', '.nextFour.active', function (e) {
                logic.slideScrollingStrips(e, true);
            });

            $('a.social-btn.pinterest').on('click', function (e) {
                e.preventDefault();
                logic.pinitBookmarklet();
            });

            ///
            // Product Details Page
            ///

            $('.product-image-carousel.carousel-slides').on('click', '.slide', function (e) {
                logic.openMaxSlide(e);
			});

			$('.sp-slides').on('click', '.sp-slide', function (e) {
				logic.openMaxSlide(e);
			});
            
            $('.gallery-image-carousel.carousel-slides').on('click', '.slide', function (e) {
                logic.openMaxSlide(e);
            });
            $('.family-images.product-image-carousel').on('click', '.slide', function (e) {
                window.scrollTo(0, 0);
                logic.openMaxSlide(e);
            });

            $('.max-slides').on('click', '.fullsize.active', function (e) {
                logic.closeMaxSlides(e);
            });

            $('.max-slides-wrapper').on('click', '.reg-slide-arrow', function(e) {
                e.preventDefault();
                var index = $('.max-slides img.active').attr('data-for');
                $(this).hasClass('carousel-slide-next') ? index++ : index--;
                var max = $('.max-slides').find('img').length;
                if (index < 0) {
                    index = max - 1;
                }
                else if (index >= max) {
                    index = 0;
                }
                logic.switchMaxSlides(index);
            });

            $('.max-slides-wrapper').on('click', '.carousel-indicator .indicator', function (e) {
                logic.switchMaxSlides($(e.target).index());
            });

            $(document).on('click', '.full-shade', function (e) {
                e.stopPropagation();
                logic.closeMaxSlides(e);
            });

            ///
            // jCarousel
            ///

            $(document).on('click', '.carousel-slide-prev', function() {
                $('.jcarousel').jcarousel('scroll', '-=1');
            });

            $(document).on('click', '.carousel-slide-next', function () {
                $('.jcarousel').jcarousel('scroll', '+=1');
            });

            $(document).on('click', '.jcarousel-indicator .indicator', function (e) {
                // Calculate change vector
                var currentIndex = $('.carousel-indicator.jcarousel-indicator .indicator.current').index(),
                    newIndex = $(e.target).index();
                var difference = (Math.abs(newIndex - currentIndex));
                var direction = currentIndex < newIndex ? '+' : '-';

                // Apply change vector
                $('.jcarousel').jcarousel('scroll', direction + '=' + difference);
            });

            ///
            // Search
            ///

            $('div.search-box').on('click', 'a.search-icon', function (e) {
                e.preventDefault();
                logic.performSearch();
            });

            $('div.search-box').on('keypress', 'input', function(e) {
                if (e.which == 13) {
                    logic.performSearch();
                    e.preventDefault();
                }
            });

            ///
            // Overwrite page title if we found an element on the page triggering it
            ///
            if ($('#page_title_override').length > 0) {
                $('h1').first().text($('#page_title_override').data('pageTitle'));
            }
            
        };
});