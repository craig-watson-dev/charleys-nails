// wwwroot/js/pageForm.js
$(function () {
    var btn = document.getElementById('pageFormSubmitBtn');
    if (!btn) return;

    var $form = $('form');
    var $fileInput = $form.find('input[type="file"]');

    // Image live preview
    if ($fileInput.length > 0) {
        $fileInput[0].addEventListener('change', function () {
            if (!this.files || !this.files[0]) return;
            var reader = new FileReader();
            var input = this;
            reader.onload = function (e) {
                var preview = input.closest('.pageFormImageRow').querySelector('.pageFormImage');
                if (!preview) {
                    preview = document.createElement('img');
                    preview.className = 'img-thumbnail pageFormImage';
                    input.closest('.pageFormImageRow').insertBefore(preview, input.closest('.pageFormImageRow').firstChild);
                }
                preview.src = e.target.result;
            };
            reader.readAsDataURL(this.files[0]);
        });
    }

    // Show all field errors on submit click
    $(btn).on('click', function (e) {
        var formValid = $form.validate().form();
        if (!formValid) {
            e.preventDefault();
        }
    });
});
