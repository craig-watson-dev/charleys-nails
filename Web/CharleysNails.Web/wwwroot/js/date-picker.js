$(document).ready(function () {

    $('.datepicker').datepicker({
        format: 'dd-mm-yyyy',
        autoclose: true,
        startDate: '0d'
    });

    // Monotonically increasing counter — each fetchSlots call captures its own seq value
    // and discards the response if a newer fetch has started.
    let fetchSeq = 0;

    function toApiDate(ddmmyyyy) {
        const parts = ddmmyyyy.split('-');
        return parts[2] + '-' + parts[1] + '-' + parts[0];
    }

    function renderSlots(slots, prevTime) {
        const container = $('#slots-container');
        container.empty();

        if (slots.length === 0) {
            container.html('<p class="text-muted text-center py-3">No times available on this date.</p>');
            return;
        }

        const row = $('<div class="slotGrid"></div>');
        slots.forEach(function (slot) {
            const cell = $('<div class="cell"></div>')
                .text(slot.display)
                .data('value', slot.value);
            if (prevTime && slot.value === prevTime) {
                cell.addClass('select');
                $('#Time').val(prevTime);
            }
            row.append(cell);
        });
        container.append(row);
    }

    function fetchSlots(apiDate, serviceId, hasNailArt, prevTime) {
        const seq = ++fetchSeq;
        $('#slots-container').html('<p class="text-muted text-center py-3">Loading...</p>');

        fetch('/Services/AvailableSlots?date=' + apiDate + '&serviceId=' + serviceId + '&hasNailArt=' + hasNailArt)
            .then(function (response) {
                if (!response.ok) throw new Error('HTTP ' + response.status);
                return response.json();
            })
            .then(function (slots) {
                if (fetchSeq !== seq) return;
                renderSlots(slots, prevTime);
            })
            .catch(function () {
                if (fetchSeq !== seq) return;
                $('#slots-container').html('<p class="text-danger text-center py-3">Couldn\'t load available times - please try again.</p>');
            });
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
        const hasNailArt = $('#HasNailArt').prop('checked');

        fetchSlots(apiDate, serviceId, hasNailArt, null);
    });

});
