define([
    'exports',
    'knockout',
    'jquery'
],

    function (
        exports,
        ko,
        $
        ) {

        var _this = this;

        exports.init = function () {

            // Detect current culture
            var cultureCookieVal = document.cookie.replace(/(?:(?:^|.*;\s*)userCulture\s*\=\s*([^;]*).*$)|^.*$/, "$1");
            var culturePath = cultureCookieVal === 'int' ? 'int' : 'dom';

            // Count carousel slides
            var carouselSlidesCount = $('div.carousel-slides').find('.slide').length;

            // Find current search term, if applicable
            var currentSearch = "";

            $.each(document.location.search.substr(1).split('&'), function (index, pair) {
                var i = pair.split('=');
                if (i[0] == "searchtext" && document.location.pathname.indexOf('Search-Results') != -1) {
                    currentSearch = i[1];
                }
            });

            // Create view model object with initial properties
            exports.vm = {
                carousel: {
                    length: ko.observable(carouselSlidesCount),
                    index: ko.observable('0')
                },
                culture: {
                    isBeingChanged: ko.observable(false),
                    currentPath: ko.observable(culturePath)
                },
                megaMenu: {
                    openSection: ko.observable('')
                },
                search: {
                    term: ko.observable(currentSearch)
                }
        };

            // Add computed observables
            exports.vm.culture.currentString = ko.computed(function() {
                return _this.vm.culture.currentPath() === 'int' ? 'International' : 'U.S. + Canada';
            });
            exports.vm.megaMenu.isOpen = ko.computed(function() {
                return _this.vm.megaMenu.openSection != '';
            });

            // Kick off Knockout by applying view model bindings
            ko.applyBindings(exports.vm);
        };
    });