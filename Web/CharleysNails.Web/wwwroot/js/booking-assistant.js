// The "Ask our booking assistant" panel beside the booking form. The reply and the labels are always added
// as text, never as HTML, because an AI wrote the reply.
(function () {
    var form = document.getElementById('bookingAssistantForm');
    var button = form.querySelector('button');
    var input = form.querySelector('[name="message"]');
    var missing = document.getElementById('bookingAssistantMissing');
    var reply = document.getElementById('bookingAssistantReply');
    var error = document.getElementById('bookingAssistantError');
    var slots = document.getElementById('bookingAssistantSlots');

    function showReply(text) {
        reply.textContent = text;
        reply.hidden = false;
        error.hidden = true;
    }

    function showError() {
        reply.hidden = true;
        error.hidden = false;
    }

    function showSlots(items) {
        slots.textContent = '';
        items.forEach(function (item) {
            var link = document.createElement('a');
            link.className = 'btn btn-brand-info';
            link.href = item.url;
            link.textContent = item.label;
            $(link).data('booking', item.booking); // for the Services page's script
            slots.appendChild(link);
        });
        slots.hidden = items.length === 0;
    }

    function showMissing(text) {
        missing.textContent = text;
        input.classList.toggle('bookingFieldInvalid', !!text);
        input.setAttribute('aria-invalid', String(!!text));
    }

    input.addEventListener('input', function () {
        if (input.value.trim()) showMissing('');
    });

    // Cancel closes the assistant too.
    document.getElementById('closeBookingForm').addEventListener('click', function () { showMissing(''); });

    form.addEventListener('submit', function (event) {
        event.preventDefault();

        if (!input.value.trim()) {
            showMissing("Type what you're looking for.");
            input.focus();
            return;
        }

        // Pressing Enter does nothing either while the button is disabled.
        button.disabled = true;
        showReply('Looking for times…');
        showSlots([]);

        fetch(form.action, { method: 'POST', body: new FormData(form) })
            .then(function (response) {
                // The visitor's limit or the whole site's limit was reached.
                if (response.status === 429) {
                    return {
                        reply: "You've asked a lot of questions. Please wait a minute and try again.",
                        slots: []
                    };
                }
                if (!response.ok) throw new Error('Status ' + response.status);
                return response.json();
            })
            .then(function (answer) {
                if (answer.failed) {
                    showError();
                    return;
                }
                showReply(answer.reply);
                showSlots(answer.slots);
            })
            .catch(showError)
            .then(function () { button.disabled = false; });
    });
})();
