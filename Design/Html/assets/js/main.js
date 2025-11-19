(function ($) {
	"use strict";

    jQuery(document).ready(function($){
        
           /*====  screenshot slide =====*/
        if ($.fn.owlCarousel) {
            $('.slide-main-active').owlCarousel({
                items: 1,
                loop: true,
                margin: 0,
                dots: false,
                autoplay: true,
                mouseDrag: false,
                autoplayHoverPause: false,
                touchDrag: false,
                nav: true,
                navText: ["<i class='zmdi zmdi-chevron-left'></i>", "<i class='zmdi zmdi-chevron-right'></i>"],
            });
        }
        
           /*====  screenshot slide =====*/
        if ($.fn.owlCarousel) {
            $('.gallery-details-slide').owlCarousel({
                items: 1,
                loop: true,
                margin: 0,
                dots: true,
                autoplay: true,
                mouseDrag: false,
                autoplayHoverPause: false,
                touchDrag: false,
                nav: true,
                navText: ["<i class='zmdi zmdi-chevron-left'></i>", "<i class='zmdi zmdi-chevron-right'></i>"],
            });
        }


        $(".megamenu").on("click", function(e) {
                e.stopPropagation();
            });

            $(".dropdown").hover(function(){
                $(this).addClass("show");
            });


           $(".close_icon i").click(function (){
                $('#slidePanel').toggle( "slide",{direction: 'right'});
                if($('.menu_fileter').hasClass('show')){
                      $('.menu_fileter').removeClass('show');
                }
              });


            $(function() {
              $('.single-color-img').click(function() { // when a .myDiv is clicked
                $('.single-color-img').not(this).removeClass('active')
                $(this).toggleClass('active')
              })
            })



          $('#search').on("click",(function(e){
          $(".form-group").addClass("sb-search-open");
            e.stopPropagation()
          }));
           $(document).on("click", function(e) {
            if ($(e.target).is("#search") === false && $(".form-control").val().length == 0) {
              $(".form-group").removeClass("sb-search-open");
            }
          });



        var alerPrimary = $(".btn_acc");
         alerPrimary.on('click', function(){
            $(this).closest('.btn_acc').toggleClass('active');
        })



        // -------------------------------------------------------------
        // Magnific popup 
        // -------------------------------------------------------------
        if ($.fn.magnificPopup) {
            $('.single_popup').magnificPopup({
                type: 'image',
                mainClass: 'mfp-with-zoom',
                zoom: {
                    enabled: true,
                    duration: 300,
                    easing: 'ease-in-out'
                },
                gallery: {
                    enabled: true
                }
            });

        }


       $('.check').click(function(){
          $('.check').toggleClass('uncheck');
        });

     $(function() {
          $('.active-here').click(function() { // when a .myDiv is clicked
            $('.active-here').not(this).removeClass('active')
            $(this).toggleClass('active')
          })
        })

      });
  
    /*====  Window Load Function =====*/
    jQuery(window).load(function(){





        
    });


}(jQuery));	