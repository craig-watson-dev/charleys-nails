/* JS Document */

/******************************

[Table of Contents]

1. Vars and Inits
2. Hamburger Menu
3. Services Slider
4. Accordions

******************************/

$(document).ready(function () {
    "use strict";

    /*

    1. Vars and Inits

    */

    var hamburgerMenu = $('.hamburgerMenu');

    // Parallax plugin needs a nudge after window resizes settle
    $(window).on('resize', function () {
        setTimeout(function () {
            $(window).trigger('resize.px.parallax');
        }, 375);
    });

    initMenu();
    initServiceSlider();
    initAccordions();

    /*

    2. Hamburger Menu

    */

    function initMenu() {
        $('.hamburger').on('click', function () {
            hamburgerMenu.addClass('active');
        });

        $('.hamburgerMenuClose').on('click', function () {
            hamburgerMenu.removeClass('active');
        });
    }

    /*

    3. Services Slider

    */

    function initServiceSlider() {
        if ($('.serviceSlider').length) {
            var serviceSlider = $('.serviceSlider');

            serviceSlider.owlCarousel({
                items: 4,
                autoplay: true,
                loop: true,
                nav: false,
                dots: false,
                margin: 30,
                smartSpeed: 1200,
                responsive: {
                    0: { items: 1 },
                    768: { items: 2 },
                    992: { items: 3 },
                    1200: { items: 4 }
                }
            });

            $('.serviceSliderNav').on('click', function () {
                serviceSlider.trigger('next.owl.carousel');
            });
        }
    }

    /*

    4. Accordions
       (delete this section + ToC line if no .accordion markup exists outside Bootstrap)

    */

    function initAccordions() {
        $('.accordion').each(function () {
            var acc = $(this);

            // Open any accordion marked active on page load
            if (acc.hasClass('active')) {
                togglePanel(acc);
            }

            acc.on('click', function () {
                acc.toggleClass('active');
                togglePanel(acc);
            });
        });
    }

    function togglePanel(acc) {
        var panel = acc.next();

        if (panel.css('max-height') === '0px') {
            panel.css('max-height', panel.prop('scrollHeight') + 'px');
        }
        else {
            panel.css('max-height', '0px');
        }
    }
});