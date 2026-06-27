/* JS Document */

/******************************

[Table of Contents]

1. Vars and Inits
2. Hamburger Menu
3. Services Slider
4. Accordions
5. Appointment Tables

******************************/

$(document).ready(function () {
    "use strict";

    /*

    1. Vars and Inits

    */

    var hamburgerMenu = $('.hamburgerMenu');

    initMenu();
    initServiceSlider();
    initAccordions();

    document.querySelectorAll('.apptWidget').forEach(function (w) { initAppointmentsTable(w); });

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

    /*

    5. Appointment Tables
       Container-scoped pagination/filter/sort for the appointments table widget.
       Used by the Staff list and the injected Customer History panel. Exposed on
       window so AJAX-injected widgets can be initialised on demand.

    */

    function initAppointmentsTable(widget) {
        if (!widget) { return; }
        var table = widget.querySelector('.apptTable');
        if (!table) { return; }

        var pageSize = 5;
        var currentPage = 1;

        var statusFilter = widget.querySelector('.apptStatusFilter');
        var serviceFilter = widget.querySelector('.apptServiceFilter');
        var emailFilter = widget.querySelector('.apptEmailFilter');
        var prevBtn = widget.querySelector('.apptPrevPage');
        var nextBtn = widget.querySelector('.apptNextPage');
        var pagination = widget.querySelector('.apptPagination');
        var sortHeader = widget.querySelector('.apptSortDate');
        var sortArrow = widget.querySelector('.apptSortArrow');

        function rows() {
            return Array.prototype.slice.call(table.querySelectorAll('tbody tr'));
        }

        function filtered() {
            var status = statusFilter ? statusFilter.value.toLowerCase() : '';
            var service = serviceFilter ? serviceFilter.value.toLowerCase() : '';
            var email = emailFilter ? emailFilter.value.toLowerCase() : '';
            return rows().filter(function (r) {
                var matchStatus = !status || (r.dataset.status || '').toLowerCase() === status;
                var matchService = !service || (r.dataset.service || '').toLowerCase() === service;
                var matchEmail = !email || (r.dataset.email || '').toLowerCase().indexOf(email) !== -1;
                return matchStatus && matchService && matchEmail;
            });
        }

        function render() {
            var visible = filtered();
            var totalPages = Math.max(1, Math.ceil(visible.length / pageSize));
            if (currentPage > totalPages) { currentPage = 1; }

            rows().forEach(function (r) { r.style.display = 'none'; });

            var pageRows = visible.slice((currentPage - 1) * pageSize, currentPage * pageSize);
            var hasFuture = pageRows.some(function (r) { return r.dataset.past === 'false'; });
            var hasPast = pageRows.some(function (r) { return r.dataset.past === 'true'; });
            var separatorInserted = false;
            pageRows.forEach(function (r) {
                r.style.display = '';
                if (!separatorInserted && hasFuture && hasPast && r.dataset.past === 'true') {
                    r.style.borderTop = '2px solid #BA55D3';
                    separatorInserted = true;
                } else {
                    r.style.borderTop = '';
                }
            });

            if (prevBtn) { prevBtn.disabled = currentPage <= 1; }
            if (nextBtn) { nextBtn.disabled = currentPage >= totalPages; }

            if (pagination) {
                pagination.innerHTML = '';
                for (var i = 1; i <= totalPages; i++) {
                    var li = document.createElement('li');
                    li.className = 'page-item' + (i === currentPage ? ' active' : '');
                    li.innerHTML = '<a class="page-link" href="#">' + i + '</a>';
                    (function (page) {
                        li.querySelector('a').addEventListener('click', function (e) {
                            e.preventDefault();
                            currentPage = page;
                            render();
                        });
                    })(i);
                    pagination.appendChild(li);
                }
            }
        }

        if (prevBtn) {
            prevBtn.addEventListener('click', function () {
                if (currentPage > 1) { currentPage--; render(); }
            });
        }
        if (nextBtn) {
            nextBtn.addEventListener('click', function () {
                var totalPages = Math.max(1, Math.ceil(filtered().length / pageSize));
                if (currentPage < totalPages) { currentPage++; render(); }
            });
        }

        var sortAsc = true;
        if (sortHeader) {
            sortHeader.addEventListener('click', function () {
                sortAsc = !sortAsc;
                if (sortArrow) { sortArrow.innerHTML = sortAsc ? '▴' : '▾'; }
                var tbody = table.querySelector('tbody');
                Array.prototype.slice.call(tbody.querySelectorAll('tr'))
                    .sort(function (a, b) {
                        var da = new Date(a.cells[0].textContent.trim());
                        var db = new Date(b.cells[0].textContent.trim());
                        return sortAsc ? da - db : db - da;
                    })
                    .forEach(function (r) { tbody.appendChild(r); });
                currentPage = 1;
                render();
            });
        }

        if (statusFilter) { statusFilter.addEventListener('change', function () { currentPage = 1; render(); }); }
        if (serviceFilter) { serviceFilter.addEventListener('change', function () { currentPage = 1; render(); }); }
        if (emailFilter) { emailFilter.addEventListener('input', function () { currentPage = 1; render(); }); }

        table.querySelector('tbody').addEventListener('click', function (e) {
            var row = e.target.closest('tr.apptRow');
            if (row && row.dataset.href) {
                window.location.href = row.dataset.href;
            }
        });

        render();
    }

    // Exposed so AJAX-injected widgets (e.g. the Customer History panel) can init on demand.
    window.initAppointmentsTable = initAppointmentsTable;
});