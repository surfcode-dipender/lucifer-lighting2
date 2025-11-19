(function ($) {
    "use strict";

    jQuery(document).ready(function ($) {
        var lightingApplications = getUrlParameter('lightingApplications');
        var projectTypes = getUrlParameter('projectType');
        if (lightingApplications.length > 0) {
            if (lightingApplications.indexOf(',') > 0) {
                var applications = lightingApplications.split(',');

                $.each(applications, function () {
                    var item = $(this);
                    $('#lightingApplication').find('button').each(function () {
                        if ($(this).text().toLocaleLowerCase().trim() == item.toLowerCase()) {
                            $(this).addClass('btn_acc active');
                        }
                    });

                });
            }
            else {
                $('#lightingApplication').find('button').each(function () {
                    if ($(this).text().toLocaleLowerCase().trim() == lightingApplications.toLowerCase()) {
                        $(this).addClass('btn_acc active');
                    }
                });
            }
        }
        if (projectTypes.length > 0) {
            if (lightingApplications.indexOf(',') > 0) {
                var projects = projectTypes.split(',');
                $.each(projects, function () {
                    var project = $(this);
                    $('#projectType').find('button').each(function () {
                        if ($(this).text().toLocaleLowerCase() == project.toLowerCase()) {
                            $(this).addClass('btn_acc active');
                        }
                    });
                });

            }
            else {
                $('#projectType').find('button').each(function () {
                    projectTypes = projectTypes.indexOf('-') > 0 ? projectTypes.replace('-', '/') : projectTypes;
                    if ($(this).text().toLocaleLowerCase() == projectTypes.toLowerCase()) {
                        $(this).addClass('btn_acc active');
                    }
                });
            }
        }


        $('.gallery-menu li a, .gallery-menu span').removeClass("active");
        var urls = window.location.href.split("/");
        if (urls && urls.length > 3) {
            try {
                if (urls[3]) {
                    var $menu = $(".mainmenu a[href='" + urls[3] + "']");
                    $menu = $menu.length > 0 ? $menu : $(".mainmenu a." + urls[3]);
                    $menu.addClass("active");
                    $(".nav-link:contains(" + urls[3].toUpperCase() + ")").addClass("active");
                }
            }
            catch (ex) { console.log(ex) };
        }
        setTimeout(function () {
            $('.filterOptions input').trigger("change");
        }, 500);
        var autoplayspeed = $("#autoplayspeed").val() || 5000;
        var smartSpeed = $("#smartSpeed").val() || 250;
        /*====  screenshot slide =====*/
        if ($.fn.owlCarousel) {
            var owl = $('.slide-main-active div');
            owl.owlCarousel({
                items: 1,
                smartSpeed: parseInt(smartSpeed),
                loop: owl.children().length > 1,
                margin: 0,
                dots: owl.children().length > 1,
                autoplay: true,
                mouseDrag: false,
                nav: false,
                autoplayTimeout: parseInt(autoplayspeed),
                autoplayHoverPause: false,
                touchDrag: false,
            });
        }

        /*====  screenshot slide =====*/
        if ($.fn.owlCarousel) {
            var owlGallery = $('.gallery-details-slide');
            owlGallery.owlCarousel({
                items: 1,
               // loop: owlGallery.children().length > 1,
                margin: 0,
                dots: owlGallery.children().length > 1,
                autoplay: false,
                mouseDrag: true,
                nav: true,
                navText: ["<i class='left-t nonl-t zmdi zmdi-chevron-left' aria-hidden='true'></i>", "<i class='right-t zmdi zmdi-chevron-right nonr-t' aria-hidden='true'></i>"],   
                autoplayHoverPause: false,
                touchDrag: true,
            });
        }


        $(".megamenu").on("click", function (e) {
            e.stopPropagation();
        });

        $(".dropdown").hover(function () {
            $(this).addClass("show");
        });
        $(function () {
            $('.active-here').click(function () { // when a .myDiv is clicked
                //$('.active-here').not(this).removeClass('active')
                $(this).toggleClass('active');
                getProductFilters();
            })
        });
        $(".finder-btn2").click(function () {
            $('.active-here').not(this).removeClass('active');
            $(".finder-single-image").removeClass("uncheck");
        });
        $(".finder-btn").click(function () {
            findProducts();
        });
        $(".close_icon i").click(function () {
            $('#slidePanel').toggle("slide", { direction: 'right' });
            if ($('.menu_fileter').hasClass('show')) {
                $('.menu_fileter').removeClass('show');
            }
        });


        $(function () {
            $('.single-color-img').click(function () { // when a .myDiv is clicked

                $('.single-color-img').not(this).removeClass('active');
                var src = $(this).find(".hdnimg")[0].src;
                $(this).find(".click-large").css('background-image', 'url(' + src + ')');
                $(this).toggleClass('active');

            })
        })

        $('#search').on("click", (function (e) {
            if ($(".megamenu").hasClass('show')) {
                $(".megamenu").removeClass('show');
            }
            $(".form-group").addClass("sb-search-open");
            $(".gallery-menu li a").removeClass("active");
            $(this).find("span").toggleClass("active");
            e.stopPropagation()
        }));

        $(document).on("click", function (e) {
            if ($(e.target).is("#search") === false && $(".form-control").val().length == 0) {
                $(".form-group").removeClass("sb-search-open");
            }
            if ($(".megamenu").hasClass('show')) {
                $(".megamenu").removeClass('show');
            }
        });

        $(".custom_mega").on("click", function (e) {
            $(this).find("a").toggleClass('active');
            $(".gallery-menu span").removeClass("active");
        });

        var alerPrimary = $(".btn_acc");
        alerPrimary.on('click', function () {
            $(this).closest('.btn_acc').toggleClass('active');
        })

        var options = {
            items: 1,
            loop: owl.children().length > 1,
            margin: 0,
            dots: owl.children().length > 1,
            autoplay: true,
            mouseDrag: false,
            nav: true,
            navText: ["<i class='zmdi zmdi-chevron-left'></i>", "<i class='zmdi zmdi-chevron-right'></i>"],
            autoplayHoverPause: false,
            touchDrag: false,
        };

        //==============Gallery Page===================
        var CurrentPage = getUrlParameter("page");
        var IsFeatured = getUrlParameter("IsFeatured");
        $('#home-tab, #profile-tab').click(function () {
            IsFeatured = 'false';
            $(".gallery-menu span").removeClass("active");
            $('.ajax-loader').show();
            if (CurrentPage > 1) {
                CurrentPage = 1;
            }
            CurrentPage = 1;
            var dataToSend = { 'searchFor': $('#search input[type="text"]').val(), 'CurrentPage': CurrentPage, 'IsFeatured': IsFeatured }
            var methodUrl = '/Gallery/getGalleriesData';
            if ($(this).attr('id') == 'home-tab') {
                methodUrl = '/Gallery/getGalleriesData?IsFeatured=true';
                dataToSend = { 'searchFor': $('#search input[type="text"]').val(), 'CurrentPage': CurrentPage }
            }

            luciferAjaxUtil.makeAjaxCall(methodUrl, 'Post', dataToSend, updateDataOnPage);

            $('.gallery-pagination .pagination-inner').show();
            $('.view-all').show();
        });

        $('#btnSearchKeyword').click(function () {
            var searchText = $('#search input[type="text"]').val();
            if (searchText == '' || searchText == undefined) {
                $('#search input[type="text"]').addClass('error');
                event.preventDefault();
                return;
            }
            if ($('#search input[type="text"]').hasClass('error')) {
                $('#search input[type="text"]').removeClass('error');
            }
            $('.ajax-loader').show();
            if (CurrentPage > 1) {
                CurrentPage = 1;
            }
            var dataToSend = { 'SearchFor': searchText, 'CurrentPage': CurrentPage, 'IsFeatured': IsFeatured }
            var methodUrl = '/Gallery/getGalleriesData?SearchFor=' + searchText + '&IsFeatured=' + IsFeatured;
            luciferAjaxUtil.makeAjaxCall(methodUrl, 'Post', dataToSend, updateDataOnPage);
            $('#search input[type="text"]').val('');
            //ajaxMethod(dataToSend, methodUrl);
            $('.gallery-pagination .pagination-inner').show();
            $('.view-all').show();
            setTimeout(function () { $('.ajax-loader').hide(); }, 3000);
            event.preventDefault();
        });

        $('#search input[type="text"]').on("keypress", function (e) {
            if (e.keyCode == 13) {
                $('#btnSearchKeyword').click();
            }
        });

        //==================Filters===================
        $('.submit_form input[type=button], #lightingApplication button, #projectType button').click(function () {
            $('.ajax-loader').show();
            var lightingApplicationSelection = "";
            var projectTypeSelection = "";
            $('#lightingApplication').find('button').each(function () {
                if ($(this).hasClass('btn_acc active')) {
                    lightingApplicationSelection += $(this).text().toLocaleLowerCase() + ',';
                }
            });

            $('#projectType').find('button').each(function () {
                if ($(this).hasClass('btn_acc active')) {
                    projectTypeSelection += $(this).text().toLocaleLowerCase() + ',';
                }
            });

            if (CurrentPage > 1) {
                CurrentPage = 1;
            }
            lightingApplicationSelection = lightingApplicationSelection.slice(0, -1);
            projectTypeSelection = projectTypeSelection.slice(0, -1);//removed Last character i.e. ',' from string.
            var parameters = "";
            if (lightingApplicationSelection) {
                parameters = 'lightingApplications=' + lightingApplicationSelection 
            }
            if (projectTypeSelection) {
                parameters = parameters.length > 0 ? parameters +  '&projectType=' + projectTypeSelection :  'projectType=' + projectTypeSelection
            }
           // var parameters = 'lightingApplications=' + lightingApplicationSelection + '&projectType=' + projectTypeSelection;
            var dataToSend = { 'lightingApplications': lightingApplicationSelection, 'projectType': projectTypeSelection, 'CurrentPage': CurrentPage }
            var methodUrl = '/Gallery/getProjectTypeAndLightingApplicationGalleries';
            if (parameters) {
                methodUrl += '?' + parameters;
            }

            luciferAjaxUtil.makeAjaxCall(methodUrl, 'Post', dataToSend, updateDataOnPage);

            var url = window.location.href;
            var temp = url.split('?');
            var newURL = parameters ? temp[0] + '?' + parameters : temp[0];
            history.pushState(null, '', newURL);

            $('.gallery-pagination .pagination-inner').show();
            $('.view-all').show();

            if ($(this).attr('value') == 'submit') {
                $('div.close_icon i').click();
            }

            setTimeout(function () { $('.ajax-loader').hide(); }, 10000)

        });


        $('.view-all').click(function () {
            $('.ajax-loader').show();
            var dataToSend = { 'searchFor': $('#search input[type="text"]').val() }
            var methodUrl = '/Gallery/getALLGalleries';

            $('.gallery-pagination .pagination-inner').hide();
            $('.view-all').hide();
            luciferAjaxUtil.makeAjaxCall(methodUrl, 'Post', dataToSend, updateDataOnPage);
        });

        //=-=============Gallery Page End==============

        function filterProducts() {

            // Get all categories available for filtering
            var categoryParentElements = $('.filterOptions');
            var categories = {};
            var categoryHasSelection;
            categoryParentElements.each(function (index) {
                categories[$(this).data('category')] = '';
            });


            $('.filterOptions input').on('change', function (e) {
                var categoryName = $(this).closest('.filterOptions').data('category');
                var categoryOptions = $(this).closest('.filterOptions').find('input');
                if ($(e.currentTarget).is(':checked')) {
                    var index = $(".one a[data-featured-category='" + categoryName.toLowerCase() + "'][data-featured-option='" + $(e.currentTarget).attr("value").toLowerCase() + "']").data("index");
                    if (index) {
                        $(".one").data("owl.carousel").to(index, 100, true);
                        // $('.product-details-right').data("owlCarousel").to(index, 300, true);
                    }
                }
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
                    filteredSheets.each(function () {
                        var exists = false;
                        for (var s in allSelectors) {
                            options = allSelectors[s].replace(/(^,)|(,$)/g, "").split(',');
                            if (options.length > 0 && options[0] != '') {
                                if ($(this).data(s.toLowerCase())) {
                                    var dataOptions = $(this).data(s.toLowerCase()).split('|');
                                    for (var option in options) {
                                        if (dataOptions.indexOf(options[option]) <= -1) {
                                            exists = false;
                                            $(this).hide();
                                            break;
                                        }
                                        exists = true;
                                        $(this).show();
                                    }
                                    if (!exists) {
                                        break;
                                    }
                                }
                            } else {
                                $(this).show();
                            }
                        }
                    });

                    // Show photometry based on selectors
                    var allPhotometry = $('#photometry-links a');
                    filter = "";
                    var filteredPhotometry = allPhotometry;
                    filteredPhotometry.each(function () {
                        var exists = false;
                        for (var s in allSelectors) {
                            options = allSelectors[s].replace(/(^,)|(,$)/g, "").split(',');
                            if (options.length > 0 && options[0] != '') {
                                if ($(this).data(s.toLowerCase())) {
                                    var dataOptions = $(this).data(s.toLowerCase()).split('|');
                                    for (var option in options) {
                                        if (dataOptions.indexOf(options[option]) <= -1) {
                                            exists = false;
                                            $(this).hide();
                                            break;
                                        }
                                        exists = true;
                                        $(this).show();
                                    }
                                    if (!exists) {
                                        break;
                                    }
                                }
                            } else {
                                $(this).show();
                            }
                        }
                    });

                    // Show tech guides based on selectors
                    var allTech = $('#tech-guide-links a');
                    filter = "";
                    var filteredTech = allTech;
                    filteredTech.each(function () {
                        var exists = false;
                        for (var s in allSelectors) {
                            options = allSelectors[s].replace(/(^,)|(,$)/g, "").split(',');
                            if (options.length > 0 && options[0] != '') {
                                if ($(this).data(s.toLowerCase())) {
                                    var dataOptions = $(this).data(s.toLowerCase()).split('|');
                                    for (var option in options) {
                                        if (dataOptions.indexOf(options[option]) <= -1) {
                                            exists = false;
                                            $(this).hide();
                                            break;
                                        }
                                        exists = true;
                                        $(this).show();
                                    }
                                    if (!exists) {
                                        break;
                                    }
                                }
                            } else {
                                $(this).show();
                            }
                        }
                    });

                }
                if ($('.filterOptions input:checked').length === 0) {
                    $('.filterOptions input').prop("disabled", false);
                    return false;
                }
                $('.filterOptions input').each(function (index) {
                    if (!$(this).is(':checked')) {
                        var catg = $(this).parents(".filterOptions").data("category").toLowerCase();
                        var value = $(this).val().toLowerCase();
                        var filter = "[data-" + catg + "=" + value + "]";
                        var found = false;
                        $('#spec-sheets-links a').each(function () {
                            if ($(this)[0].style.display == "block") {
                                found = found ? found : $(this).data(catg).toLowerCase().indexOf(value) > -1;
                            }
                        });
                        if (!found) {
                            $('#photometry-links a').each(function () {
                                if ($(this)[0].style.display == "block") {
                                    found = found ? found : $(this).data(catg).toLowerCase().indexOf(value) > -1;
                                }
                            });
                        }
                        if (!found) {
                            $('#tech-guide-links a').each(function () {
                                if ($(this)[0].style.display == "block") {
                                    found = found ? found : $(this).data(catg).toLowerCase().indexOf(value) > -1;
                                }
                            });
                        }
                        $(this).prop("disabled", !found);

                    }
                });
            });
        };

        filterProducts();
        $(".zmdi-pinterest").on("click", pinitBookmarklet);
        function pinitBookmarklet() {
            javascript: void ((function (d) { var e = d.createElement('script'); e.setAttribute('type', 'text/javascript'); e.setAttribute('charset', 'UTF-8'); e.setAttribute('src', '//assets.pinterest.com/js/pinmarklet.js?r=' + Math.random() * 99999999); d.body.appendChild(e) })(document));

        };

        $('a.header-search').click(function () {
            searchClick();
        });

        $('.input-search-header').keypress(function (e) {
            if (e.which == 13) {
                searchClick();
            }
        });

        $('#project-tab').click(function () {
            $('.ajax-loader').show();

            var url = removeURLParameter(window.location.search, "page");
            url = removeURLParameter(url, "viewall");
            url = removeURLParameter(url, "currenttab");
            var dataToSend = { 'searchFor': url.substring(1) }

            var methodUrl = '/Search/GetProjectData' + url;

            var count = $(this).find('span').text();

            if (parseInt(count) > 0) {
                luciferAjaxUtil.makeAjaxCall(methodUrl, 'Post', dataToSend, updateDataOnProjectView);
            }
            else {
                $('#project #NoResultFound').removeClass('display-none');
                $('.ajax-loader').hide();
            }
        });

        $('#resourse-tab').click(function () {
            $('.ajax-loader').show();

            var url = removeURLParameter(window.location.search, "page");
            url = removeURLParameter(url, "viewall");
            url = removeURLParameter(url, "currenttab");
            var dataToSend = { 'searchFor': url.substring(1) }
            var methodUrl = '/Search/GetResourceData' + url;

            var count = $(this).find('span').text();

            if (parseInt(count) > 0) {
                luciferAjaxUtil.makeAjaxCall(methodUrl, 'Post', dataToSend, updateDataOnResourceView);
            }
            else {
                $('#resourse #NoResultFound').removeClass('display-none');
                $('.ajax-loader').hide();
            }
        });

        $('.search-results-menu #myTab li:first-child a').click(function () {
            var url = removeURLParameter(window.location.search, "currenttab");
            url = removeURLParameter(url, "page");
            url = removeURLParameter(url, "viewall");
            window.location.href = "/Search-Results" + url;

        });

        $('#media-tab').click(function () {
            $('.ajax-loader').show();
            var ele = 'a.header-search';
            var searchText = $(ele).parent().find('.input-search-header').val();

            var dataToSend = { 'searchFor': searchText }
            var methodUrl = '/Search/GetMediaData';

            var count = $(this).find('span').text();

            if (parseInt(count) > 0) {
                luciferAjaxUtil.makeAjaxCall(methodUrl, 'Post', dataToSend, updateDataOnMediaView);
            }
            else {
                $('#media #NoResultFound').removeClass('display-none');
                $('.ajax-loader').hide();
            }
        });


        var owl = $('.gallery-details-slide.owl-carousel');
        owl.owlCarousel();
        var count = 0;
        var owlIndex = 0;
        // Listen to owl events:
        owl.on('changed.owl.carousel', function (event) {
            var photoCredit = "";
            var partNumber = "";
            if (count > 0) {
                photoCredit = $(".gallery-details-slide.owl-carousel .owl-item:eq(" + owlIndex + ")").find('img').attr("data-photo");
                partNumber = $(".gallery-details-slide.owl-carousel .owl-item:eq(" + owlIndex + ")").find('img').attr("data-partnumber");
            }
            else {
                photoCredit = $(this).find(".owl-item.active").next().find('img').attr("data-photo");
                partNumber = $(this).find(".owl-item.active").next().find('img').attr("data-partnumber");
            }
            var header = $(".gallery-details-slide.owl-carousel .owl-item.active").find('img').attr("data-caption");
            $('.liPhotoCredit').text("");
            if (photoCredit != "" && photoCredit != undefined) {
                $('.liPhotoCredit').html('<strong>' + header + ":</strong> " + photoCredit);
            }
            var headerPartNumber = $(".gallery-details-slide.owl-carousel .owl-item.active").find('img').attr("data-partnumbercaption");
            $('.liPartNumber').text("");
            if (partNumber != "" && partNumber != undefined) {
                $('.liPartNumber').html('<strong>' + headerPartNumber + ":</strong> " + partNumber);
            }
            count = 0;
        });

        $('.gallery-details-slide.owl-carousel .owl-dot').on('click', function () {
            count = 1;
            $('.owl-carousel').owlCarousel({
                autoplay: false,
            });
            $('.owl-dot').removeClass('active');
            $(this).addClass('active');
            owlIndex = parseInt($(this).index() + 2);
            var photoCredit = $(".gallery-details-slide.owl-carousel .owl-item:eq(" + owlIndex + ")").find('img').attr("data-photo");
            var header = $(".gallery-details-slide.owl-carousel .owl-item.active").find('img').attr("data-caption");
            $('.liPhotoCredit').text("");
            if (photoCredit != "" && photoCredit != undefined) {
                $('.liPhotoCredit').text(header + ": " + photoCredit);
            }
            var partNumber = $(".gallery-details-slide.owl-carousel .owl-item:eq(" + owlIndex + ")").find('img').attr("data-partnumber");
             header = $(".gallery-details-slide.owl-carousel .owl-item.active").find('img').attr("data-partnumbercaption");
            $('.liPartNumber').text("");
            if (partNumber != "" && partNumber != undefined) {
                $('.liPartNumber').text(header + ": " + partNumber);
            }
            setTimeout(function () {
                $('.owl-carousel').owlCarousel({
                    autoplay: true,
                });
            }, 3000);
        })


    });

    function removeURLParameter(url, parameter) {
        //prefer to use l.search if you have a location/link object
        var urlparts = url.split('?');
        if (urlparts.length >= 2) {

            var prefix = encodeURIComponent(parameter) + '=';
            var pars = urlparts[1].split(/[&;]/g);

            //reverse iteration as may be destructive
            for (var i = pars.length; i-- > 0;) {
                //idiom for string.startsWith
                if (pars[i].lastIndexOf(prefix, 0) !== -1) {
                    pars.splice(i, 1);
                }
            }

            return urlparts[0] + (pars.length > 0 ? '?' + pars.join('&') : '');
        }
        return url;
    }
    function getProductFilters() {
        var qString = getProductFilterQS();
        $('.ajax-loader').show();
        var dataToSend = { 'searchText': qString }
        var methodUrl = '/Search/GetProductUniqueAttributeKeyValue';
        luciferAjaxUtil.makeAjaxCall(methodUrl, 'Post', dataToSend, function (results) {

            $(".finder-single-image").removeClass("uncheck")
            //$(".finder-box img").removeClass("disable");
            for (const property in results) {
                // console.log(`${property}: ${object[property]}`);
                var key = property;
                var value = results[property];
                value = value ? value.toLowerCase() : value;
                $(".finder-box[data-category='" + key + "'] span").each(function () {
                    var $span = $(this);
                    var spanValue = $span.data("val");
                    if (spanValue) {
                        if (typeof (spanValue) == "string") {
                            spanValue = spanValue.toLowerCase();
                        }
                        spanValue = spanValue;
                    }                    
                    if (value.indexOf(spanValue) < 0) {
                        $span.parents(".finder-single-image").addClass("uncheck");
                    }
                });
            }
            $('.ajax-loader').hide();
        });

    }
    function findProducts() {
        if ($(".active span").length) {
            var qString = getProductFilterQS();
            window.location.href = "/Search-Results" + qString;
        }
    }
    function getProductFilterQS() {
        var qString = "?";
        var catCount = 0;
        $(".finder-box").each(function () {
            if ($(this).find(".active span").length > 0) {
                var category = $(this).data("category");
                category = category ? category.toLowerCase() : category;
                if (catCount > 0) {
                    qString = qString + "&";
                }
                qString += category + "=";
                var valCount = 0;
                $(this).find(".active span").each(function () {
                    var value = $(this).data("val");
                    value = value ? typeof(value) == "string" ? value.toLowerCase() : value : "";
                    if (valCount > 0) {
                        value = "|" + value;
                    }
                    qString += value;

                    valCount++;
                });
                catCount++;
            }
        });
        return qString;
    }
    function searchClick() {
        var ele = 'a.header-search';
        var searchText = $(ele).parent().find('.input-search-header').val();
        if (searchText != undefined && searchText != '') {
            window.location.href = '/Search-Results?searchtext=' + searchText;
        }
    }

    function updateDataOnProjectView(data) {
        if (data != null && data != undefined && data != '') {
            $('#project').html(data);
            $('#project').removeClass('fade');
            $('#project-tab span').html($('#projectCount').val());
            $('.ajax-loader').hide();
        }
        else {
            $('#project #NoResultFound').removeClass('display-none');
        }
        $('.ajax-loader').hide();
    }

    function updateDataOnResourceView(data) {
        if (data != null && data != undefined && data != '') {
            $('#resourse').html(data);
            $('#resourse').removeClass('fade');
            $('#resourse-tab span').html($('#resourceCount').val());
            $('.ajax-loader').hide();
        }
        else {
            $('#resourse #NoResultFound').removeClass('display-none');
        }
        $('.ajax-loader').hide();
    }

    function updateDataOnMediaView(data) {
        if (data != null && data != undefined && data != '') {
            $('#media').html(data);
            $('#media').removeClass('fade');
            $('.ajax-loader').hide();
        }
        else {
            $('#media #NoResultFound').removeClass('display-none');
        }
        $('.ajax-loader').hide();
    }

    function updateDataOnPage(data) {
        if (data != null && data != undefined && data != '') {
            $('#myTabContent').html(data);
        }


        $('#search input[type="text"]').val('');

        $('#lightingApplication').find('button').removeClass('checkedClass');
        $('#projectType').find('button').removeClass('checkedClass');

        $('#search input[type="text"]').val('');
        var projectTypeFilterVisibilityItems = $('#hdnProjectTypeToVisible').val().indexOf(',') > 0 ? $('#hdnProjectTypeToVisible').val().split(',') : $('#hdnProjectTypeToVisible').val();
        var lightingApplicationsVisibilityItems = $('#hdnLightingApplicationsToVisible').val().indexOf(',') > 0 ? $('#hdnLightingApplicationsToVisible').val().split(',') : $('#hdnLightingApplicationsToVisible').val();

        ////remove duplicate values
        if (projectTypeFilterVisibilityItems && typeof (projectTypeFilterVisibilityItems) == "object") {
            projectTypeFilterVisibilityItems.sort();
        }
        if (lightingApplicationsVisibilityItems && typeof (lightingApplicationsVisibilityItems) == "object") {
            lightingApplicationsVisibilityItems.sort();
        }
        //console.log(projectTypeFilterVisibilityItems);
        //console.log(lightingApplicationsVisibilityItems);
        if (!lightingApplicationsVisibilityItems && !projectTypeFilterVisibilityItems && $('#projectType').find('button.active').length > 0 && $('#lightingApplication').find('button.active').length > 0) {
            $('#projectType').find('button').not(".active").addClass("checkedClass");
            $('#lightingApplication').find('button').not(".active").addClass("checkedClass");
        }
        if (lightingApplicationsVisibilityItems.length > 0) {
            $('#lightingApplication').find('button').each(function () {
                if (lightingApplicationsVisibilityItems.indexOf($(this).attr('aria-labelledby')) < 0) {
                    $(this).removeClass('checkedClass').addClass('checkedClass');
                }
            });
        }
        if (projectTypeFilterVisibilityItems.length > 0) {
            $('#projectType').find('button').each(function () {
                if (projectTypeFilterVisibilityItems.indexOf($(this).attr('aria-labelledby')) < 0) {
                    $(this).removeClass('checkedClass').addClass('checkedClass');
                }
            });
        }

        updatePagingData();
    }
    function getUrlParameter(name) {
        name = name.replace(/[\[]/, '\\[').replace(/[\]]/, '\\]');
        var regex = new RegExp('[\\?&]' + name + '=([^&#]*)');
        var results = regex.exec(location.search);
        return results === null ? '' : decodeURIComponent(results[1].replace(/\+/g, ' '));
    }

    function updatePagingData() {
        var totalRows = $('#hdnTotalRecords').val();
        var pageSize = $('#hdnPageSize').val();
        var text = $('#totalProjectCountText').val();
        if (totalRows > 0) {
            $('.mleft20').text('' + totalRows + ' ' + text);
            if (totalRows < pageSize) {
                $('.view-all').hide();
            }
            $('.gallery-pagination .pagination-inner').html($('#hdnPagingHtml').html().trim());
        }
        else {
            $('.view-all').hide();
            $('.mleft20').text('');
            $('.gallery-pagination .pagination-inner').html('');
        }
        $('.ajax-loader').hide();
    }


    //=================Download page=============================
    //$('.single-acc-checbox').click(function () {
    $('.single-acc-checbox input[type=checkbox]').on('click', function () {


        var leftFilters = "";
        var isInterNational = $("#isInterNational").val() == "true" ? true : false;
        var apertureFamilyClass = isInterNational ? "apertureFamilyInt" : "apertureFamilyDom";
        var productType = getLeftFilters('ProductType');
        var apertureFamily = getLeftFilters(apertureFamilyClass);
        var surfaceMountType = getLeftFilters('surfaceMountType');
        var pathwayOptions = getLeftFilters('pathwayOptions');
        var filterData = {};
        var newURL = window.location.href;
        if (productType.length > 0) {
            leftFilters = productType;
            newURL = UpdateURLParameter(newURL, 'productType', productType);
            filterData.productType = leftFilters;
        }
        else {
            newURL = removeURLParameter(newURL, 'productType');
        }
        if (apertureFamily.length > 0) {
            leftFilters = apertureFamily;
            newURL = UpdateURLParameter(newURL, apertureFamilyClass, apertureFamily);
            if (isInterNational) {
                filterData.apertureFamilyInt = leftFilters;
            }
            else {
                filterData.apertureFamilyDom = leftFilters;
            }
            
        }
        else {
            newURL = removeURLParameter(newURL, apertureFamilyClass);
        }
        if (surfaceMountType.length > 0) {
            leftFilters = surfaceMountType;
            newURL = UpdateURLParameter(newURL, 'surfaceMountType', surfaceMountType);
            filterData.surfaceMountType = leftFilters;
        }
        else {
            newURL = removeURLParameter(newURL, 'surfaceMountType');
        }
        if (pathwayOptions.length > 0) {
            leftFilters = pathwayOptions;
            newURL = UpdateURLParameter(newURL, 'pathwayOptions', pathwayOptions);
            filterData.pathwayOptions = leftFilters;
        }
        else {
            newURL = removeURLParameter(newURL, 'pathwayOptions');
        }

        newURL = removeURLParameter(newURL, "SearchText");
        //console.log(newURL);
        console.log(leftFilters);
        history.pushState(null, '', newURL);
        var dataToSend = { 'FiltersData': filterData }
        if (leftFilters.length > 0) {
            var tempArray = newURL.split("?");
            var queryParms = tempArray[1];
            $('.ajax-loader').show();
            var methodUrl = '/Downloads/getDownloadFiltersData?' + queryParms;
            luciferAjaxUtil.makeAjaxCall(methodUrl, 'Post', dataToSend, reloadData);
        }
        else {
            //var url = window.location.href.split('?')[0];
            //var newURL = UpdateURLParameter(url, "", "");

            var dataToSend = { 'FiltersData': null }
            var methodUrl = '/Downloads/getDownloadFiltersData';
            $('.ajax-loader').show();
            luciferAjaxUtil.makeAjaxCall('/Downloads/getDownloadFiltersData', 'Post', dataToSend, reloadData);
            //setTimeout(function () { $('.ajax-loader').hide(); }, 10000);
            //history.pushState(null, '', newURL);

        }

    });

    function getLeftFilters(parentClassName) {
        var content = "";
        var leftFilters = "";
        $('.' + parentClassName + ' input:checked').each(function () {
            var elem = $(this);
            content = elem.data("value") || elem.next().text();
            if (leftFilters.indexOf(content) <= 0) {
                leftFilters = leftFilters + content + ',';
            }
        });
        return leftFilters.slice(0, -1);
    }

    function reloadData(data) {
        $('.download-right').html('');
        $('.download-right').html(data);
        $('.ajax-loader').hide();
    }

    function UpdateURLParameter(url, param, paramVal) {
        var TheAnchor = null;
        var newAdditionalURL = "";
        var tempArray = url.split("?");
        var baseURL = tempArray[0];

        if ((param == "" || param != undefined) && (paramVal == "" || paramVal == undefined)) {
            return baseURL;
        }
        var additionalURL = tempArray[1];
        var temp = "";

        if (additionalURL) {
            var tmpAnchor = additionalURL.split("#");
            var TheParams = tmpAnchor[0];
            TheAnchor = tmpAnchor[1];
            if (TheAnchor)
                additionalURL = TheParams;

            tempArray = additionalURL.split("&");

            for (var i = 0; i < tempArray.length; i++) {
                if (tempArray[i].split('=')[0] != param) {
                    newAdditionalURL += temp + tempArray[i];
                    temp = "&";
                }
            }
        }
        else {
            var tmpAnchor = baseURL.split("#");
            var TheParams = tmpAnchor[0];
            TheAnchor = tmpAnchor[1];

            if (TheParams)
                baseURL = TheParams;
        }

        if (TheAnchor)
            paramVal += "#" + TheAnchor;

        var rows_txt = temp + "" + param + "=" + paramVal;
        return baseURL + "?" + newAdditionalURL + rows_txt;
    }

    function AjaxSearchFunction() {
        var searchText = $('.search-text-download').val();

        if (searchText != '') {
            var newURL = UpdateURLParameter(window.location.href, "SearchText", encodeURIComponent(searchText));
            history.pushState(null, '', newURL);

            var dataToSend = { 'SearchText': searchText }
            $('.search-text-download').removeClass("errorBorderColor");
            $('.ajax-loader').show();
            var url = '/Downloads/GetSearchedProduct?' + searchText
            luciferAjaxUtil.makeAjaxCall(url, 'Post', dataToSend, reloadData);
            setTimeout(function () { $('.ajax-loader').hide(); }, 3000);
        }
        else {
            $('.search-text-download').addClass("errorBorderColor");
        }
    }

    $('.search-text-download').on("keypress", function (e) {
        if ($(this).val().length > -1) {
            $('.search-text-download').removeClass("errorBorderColor");
        }
        if (e.keyCode == 13 && $(this).val().length > 0) {
            AjaxSearchFunction();
        }
        else {
            $('.search-text-download').addClass("errorBorderColor");
        }
    });

    $('.download-search').click(function () {
        AjaxSearchFunction();
    });

    $(document).on('change', ".productDownloadDocument", function () {
        if (this.checked) {
            var content = $(this).attr("data-content");
            if ($("#hdnSelectedNodeIds").val() != '' && $("#hdnSelectedNodeIds").val() != undefined) {
                $("#hdnSelectedNodeIds").val($("#hdnSelectedNodeIds").val() + "," + content);
            }
            else {
                $("#hdnSelectedNodeIds").val(content);
            }
        }
        else {
            var content = $(this).attr("data-content");
            var newVal = $("#hdnSelectedNodeIds").val().replace(content, '').replace(',,', ',');
            $("#hdnSelectedNodeIds").val(newVal);
        }
        if ($("#hdnSelectedNodeIds").val() != '' && $("#hdnSelectedNodeIds").val() != undefined) {
            if (!$(".download-filter a.link-disable").hasClass("downloadBtnColor")) {
                $('.download-filter a.link-disable i').addClass('downloadBtnColor');
                $('.download-filter a.link-disable').addClass('downloadBtnColor');
            }
        }
        if ($("#hdnSelectedNodeIds").val() == ',' || $("#hdnSelectedNodeIds").val() == '' || $("#hdnSelectedNodeIds").val() == undefined) {
            $('.download-filter a.link-disable i').removeClass('downloadBtnColor');
            $('.download-filter a.link-disable').removeClass('downloadBtnColor');
        }
    });
    $(document).on('click', "a.link-disable", function () {
        //$("a.link-disable").click(function () {
        if ($("#hdnSelectedNodeIds").val() != '' && $("#hdnSelectedNodeIds").val() != undefined) {
            $('#btnDownloadFiles').click();
        }
    });
    $(document).on('click', ".download-filter a.clearAllCheckbox", function () {
        //$(".download-filter a.clearAllCheckbox").click(function () {
        $('.productDownloadDocument').prop("checked", false);
        $('.download-filter a.link-disable i').removeClass('downloadBtnColor');
        $('.download-filter a.link-disable').removeClass('downloadBtnColor');
    });

    //=================END=======================================
    //=================END=======================================
    //New Slider Start
    //https://codepen.io/halilbakilan/pen/oeYJEB
    var changeSlide = 4; // mobile -1, desktop + 1
    // Resize and refresh page. slider-two slideBy bug remove
    var slide = changeSlide;
    if ($(window).width() < 767) {
        var slide = changeSlide;
        slide--;
    }
    else if ($(window).width() > 1000) {
        var slide = changeSlide;
        slide++;
    }
    else {
        var slide = changeSlide;
    }

    //var bigimage = $(".big");
    //var thumbs = $(".thumbs");
    $(document).ready(function () {
        $('.one').owlCarousel({
            nav: true,
            items: 1,
        })
        $('.two').owlCarousel({
            nav: true,
            margin: 5,
            mouseDrag: false,
            touchDrag: false,
            responsive: {
                0: {
                    items: changeSlide - 1,
                    slideBy: changeSlide - 1
                },
                615: {
                    items: changeSlide,
                    slideBy: changeSlide
                },
                1000: {
                    items: changeSlide + 1,
                    slideBy: changeSlide + 1
                }
            }
        })
        var owl = $('.one');
        owl.owlCarousel();
        owl.on('translated.owl.carousel', function (event) {
            $(".img-slider .right").removeClass("nonr");
            $(".img-slider .left").removeClass("nonl");
            if ($('.one .owl-next').is(".disabled")) {
                $(".img-slider .right").addClass("nonr");
            }
            if ($('.one .owl-prev').is(".disabled")) {
                $(".img-slider .left").addClass("nonl");
            }
            $('.img-thumb .item').removeClass("active");
            var c = $(".img-slider .owl-item.active").index();
            $('.img-thumb .item').eq(c).addClass("active");
            var d = Math.ceil((c + 1) / (slide)) - 1;
            $(".img-thumb .owl-dots .owl-dot").eq(d).trigger('click');
        })
        $('.img-slider .right').click(function () {
            $(".img-slider .owl-next").trigger('click');
        });
        $('.img-slider .left').click(function () {
            $(".img-slider .owl-prev").trigger('click');
        });
        $('.img-thumb .item').click(function () {
            var b = $(".img-thumb .item").index(this);
            $(".img-slider .owl-dots .owl-dot").eq(b).trigger('click');
            $(".img-thumb .item").removeClass("active");
            $(this).addClass("active");
        });
        var owl2 = $('.two');
        owl2.owlCarousel();
        owl2.on('translated.owl.carousel', function (event) {
            $(".img-thumb .right-t").removeClass("nonr-t");
            $(".img-thumb .left-t").removeClass("nonl-t");
            if ($('.two .owl-next').is(".disabled")) {
                $(".img-thumb .right-t").addClass("nonr-t");
            }
            if ($('.two .owl-prev').is(".disabled")) {
                $(".img-thumb .left-t").addClass("nonl-t");
            }
        })
        $(".img-thumb .right-t").removeClass("nonr-t");
        $(".img-thumb .left-t").removeClass("nonl-t");
        if ($('.two .owl-next').is(".disabled")) {
            $(".img-thumb .right-t").addClass("nonr-t");
        }
        if ($('.two .owl-prev').is(".disabled")) {
            $(".img-thumb .left-t").addClass("nonl-t");
        }
        $('.img-thumb .right-t').click(function () {
            $(".img-thumb .owl-next").trigger('click');
        });
        $('.img-thumb .left-t').click(function () {
            $(".img-thumb .owl-prev").trigger('click');
        });


        //Video Slider
        $('.video-one').owlCarousel({
            nav: true,
            items: 1,
        })
        $('.video-two').owlCarousel({
            nav: true,
            margin: 5,
            mouseDrag: false,
            touchDrag: false,
            responsive: {
                0: {
                    items: changeSlide - 1,
                    slideBy: changeSlide - 1
                },
                767: {
                    items: changeSlide,
                    slideBy: changeSlide
                },
                1000: {
                    items: changeSlide + 1,
                    slideBy: changeSlide + 1
                }
            }
        })
        var owlvideo = $('.video-one');
        owlvideo.owlCarousel();
        owlvideo.on('translated.owl.carousel', function (event) {
            $(".video-slider .right").removeClass("nonr");
            $(".video-slider .left").removeClass("nonl");
            if ($('.video-one .owl-next').is(".disabled")) {
                $(".video-slider .right").addClass("nonr");
            }
            if ($('.video-one .owl-prev').is(".disabled")) {
                $(".video-slider .left").addClass("nonl");
            }
            $('.video-thumb.slider-two .item').removeClass("active");
            var vc = $(".video-slider .owl-item.active").index();
            $('.video-thumb.slider-two .item').eq(vc).addClass("active");
            var vd = Math.ceil((vc + 1) / (slide)) - 1;
            $(".video-thumb.slider-two .owl-dots .owl-dot").eq(vd).trigger('click');
        })
        $('.video-slider .right').click(function () {
            $(".video-slider .owl-next").trigger('click');
        });
        $('.video-slider .left').click(function () {
            $(".video-slider .owl-prev").trigger('click');
        });
        $('.video-thumb.slider-two .item').click(function () {
            var vb = $(".video-thumb.slider-two .item").index(this);
            $(".video-slider .owl-dots .owl-dot").eq(vb).trigger('click');
            $(".video-thumb.slider-two .item").removeClass("active");
            $(this).addClass("active");
        });
        var owl2video = $('.video-two');
        owl2video.owlCarousel();
        owl2video.on('translated.owl.carousel', function (event) {
            $(".video-thumb .right-t").removeClass("nonr-t");
            $(".video-thumb .left-t").removeClass("nonl-t");
            if ($('.video-two .owl-next').is(".disabled")) {
                $(".video-thumb .right-t").addClass("nonr-t");
            }
            if ($('.video-two .owl-prev').is(".disabled")) {
                $(".video-thumb .left-t").addClass("nonl-t");
            }
        })
        $(".video-thumb .right-t").removeClass("nonr-t");
        $(".video-thumb .left-t").removeClass("nonl-t");
        if ($('.video-two .owl-next').is(".disabled")) {
            $(".video-thumb .right-t").addClass("nonr-t");
        }
        if ($('.video-two .owl-prev').is(".disabled")) {
            $(".video-thumb .left-t").addClass("nonl-t");
        }
        $('.video-thumb .right-t').click(function () {
            $(".video-thumb .owl-next").trigger('click');
        });
        $('.video-thumb .left-t').click(function () {
            $(".video-thumb .owl-prev").trigger('click');
        });

    });
    // New Slide Ends

    //var bigimage = $(".big");
    //var thumbs = $(".thumbs");
    /*var owlvideobig = $(".owl-video-big");
    var owlvideothumbs = $(".owl-video-thumbs");

    //var totalslides = 10;
    var syncedSecondary = true;
    //For Products Video Slider
    owlvideobig
        .owlCarousel({
            items: 1,
            slideSpeed: 2000,
            nav: true,
            autoplay: false,
            dots: false,
            loop: true,
            responsiveRefreshRate: 200,
            navText: [
                '<i class="zmdi zmdi-chevron-left" aria-hidden="true"></i>',
                '<i class="zmdi zmdi-chevron-right" aria-hidden="true"></i>'
            ]
        })
        .on("changed.owl.carousel", syncPosition3);

    owlvideothumbs
        .on("initialized.owl.carousel", function () {
            owlvideothumbs
                .find(".owl-item")
                .eq(0)
                .addClass("current");
        })
        .owlCarousel({
            items: 4,
            dots: true,
            nav: true,
            navText: [
                '<i class="zmdi zmdi-chevron-left" aria-hidden="true"></i>',
                '<i class="zmdi zmdi-chevron-right" aria-hidden="true" ></i>'
            ],
            smartSpeed: 200,
            slideSpeed: 500,
            slideBy: 4,
            responsiveRefreshRate: 100,
            responsive: {
                0: {
                    items: 2
                },
                600: {
                    items: 4
                },
                1200: {
                    items: 4,
                    margin: 20
                }
            }
        })
        .on("changed.owl.carousel", syncPosition4);
    function syncPosition3(el) {
        var current = el.item.index;
        owlvideothumbs
            .find(".owl-item")
            .removeClass("current")
            .eq(current - 2)
            .addClass("current");
        var onscreen = owlvideothumbs.find(".owl-item.active").length - 1;
        var start = owlvideothumbs
            .find(".owl-item.active")
            .first()
            .index();
        var end = owlvideothumbs
            .find(".owl-item.active")
            .last()
            .index();

        if (current > end) {
            owlvideothumbs.data("owl.carousel").to(current, 100, true);
        }
        if (current < start) {
            owlvideothumbs.data("owl.carousel").to(current - onscreen, 100, true);
        }
    }

    function syncPosition4(el) {
        if (syncedSecondary) {
            var number = el.item.index;
            owlvideobig.data("owl.carousel").to(number, 100, true);
        }
    }

    owlvideothumbs.on("click", ".owl-item", function (e) {
        e.preventDefault();
        var number = $(this).index();
        owlvideobig.data("owl.carousel").to(number, 300, true);
    });*/
    // End Video slider

    //Set Right Hand Image height on homepage
    $(window).on("load resize", function () {
        if (window.innerWidth >= 768) {
            $('.home-right-image').each(function () {
                $('.home-right-image .txt-overflow-image').css({
                    'height': $('.home-bottom-left').height() + 'px'
                });
            });
        }
    }).resize();

    //Find-A-Rep
    $(window).on('load', function () {
        var type = window.location.hash.substr(1).split('=')[1];
        if (type != ""){
            $('#selectRep').val(type);
            $('#display-address address').hide();
            $("." + type).css('display', 'block');
        }
        $('#selectRep').on('change', function () {
            $('#display-address address').hide();
            $("[data-state='" + $("#selectRep option:selected").text() +"']").css('display', 'block');
            //location.hash = "region=" + $("#selectRep option:selected").text();
        });
    });


}(jQuery));	
