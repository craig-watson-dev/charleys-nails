$(document).ready(function () {

    $('.datepicker').datepicker({
        format: 'dd-mm-yyyy',
        autoclose: true,
        startDate: '0d'
    });

    // Tracks the most-recently-requested date to discard stale fetch responses.
    let currentFetchDate = null;

    function toApiDate(ddmmyyyy) {
        const parts = ddmmyyyy.split('-');
        return parts[2] + '-' + parts[1] + '-' + parts[0];
    }

    function renderSlots(slots) {
        const container = $('#slots-container');
        container.empty();

        if (slots.length === 0) {
            container.html('<p class="text-muted text-center py-3">No times available on this date.</p>');
            return;
        }

        const row = $('<div class="row text-center mx-0"></div>');
        slots.forEach(function (slot) {
            const col = $('<div class="col-md-2 col-4 my-1 px-2"></div>');
            const cell = $('<div class="cell py-1"></div>')
                .text(slot.display)
                .data('value', slot.value);
            col.append(cell);
            row.append(col);
        });
        container.append(row);
    }

    // Delegated: works for dynamically rendered .cell elements.
    $('#slots-container').on('click', '.cell', function () {
        $('.cell').removeClass('select');
        $(this).addClass('select');
        $('#Time').val($(this).data('value'));
    });

    $('#dp1').on('change', function () {
        const ddmmyyyy = this.value;
        $('#Date').val(ddmmyyyy);
        $('#Time').val('');

        const apiDate = toApiDate(ddmmyyyy);
        const serviceId = $('#ServiceId').val();

        currentFetchDate = apiDate;
        const fetchDate = apiDate;

        $('#slots-container').html('<p class="text-muted text-center py-3">Loading...</p>');

        fetch('/Appointments/AvailableSlots?date=' + apiDate + '&serviceId=' + serviceId)
            .then(function (response) {
                if (!response.ok) throw new Error('HTTP ' + response.status);
                return response.json();
            })
            .then(function (slots) {
                if (currentFetchDate !== fetchDate) return;
                renderSlots(slots);
            })
            .catch(function () {
                if (currentFetchDate !== fetchDate) return;
                $('#slots-container').html('<p class="text-danger text-center py-3">Couldn\'t load available times - please try again.</p>');
            });
    });
});