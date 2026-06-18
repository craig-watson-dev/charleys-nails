$(document).ready(function () {

    $('.datepicker').datepicker({
        format: 'dd-mm-yyyy',
        autoclose: true,
        startDate: '0d'
    });

    // Monotonically increasing counter — each fetchSlots call captures its own seq value
    // and discards the response if a newer fetch has started (works across both date-change
    // and nail-art-checkbox-change triggers without the date-string ambiguity).
    let fetchSeq = 0;

    function toApiDate(ddmmyyyy) {
        const parts = ddmmyyyy.split('-');
        return parts[2] + '-' + parts[1] + '-' + parts[0];
    }

    // prevTime: value string of the previously-selected slot (e.g. "4:30PM"), or null.
    // If it appears in the new slot list, re-apply .select and re-populate #Time so the
    // user's pick survives a nail-art toggle. If it's gone, #Time stays empty (already
    // cleared by the caller before fetchSlots was invoked).
    function renderSlots(slots, prevTime) {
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
            if (prevTime && slot.value === prevTime) {
                cell.addClass('select');
                $('#Time').val(prevTime);
            }
            col.append(cell);
            row.append(col);
        });
        container.append(row);
    }

    function fetchSlots(apiDate, serviceId, hasNailArt, prevTime) {
        const seq = ++fetchSeq;
        $('#slots-container').html('<p class="text-muted text-center py-3">Loading...</p>');

        fetch('/Appointments/AvailableSlots?date=' + apiDate + '&serviceId=' + serviceId + '&hasNailArt=' + hasNailArt)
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

    $('#HasNailArt').on('change', function () {
        const ddmmyyyy = $('#dp1').val();
        if (!ddmmyyyy) return;

        // Capture before clearing: renderSlots will re-select it if still available.
        const prevTime = $('#Time').val();
        $('#Time').val('');

        const apiDate = toApiDate(ddmmyyyy);
        const serviceId = $('#ServiceId').val();
        const hasNailArt = $(this).prop('checked');

        fetchSlots(apiDate, serviceId, hasNailArt, prevTime);
    });
});
