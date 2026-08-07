// Mimics React Hook Form's onTouched validation mode:
// - A field's error only appears after the user interacts with it (blur/touch)
// - After touching, the field re-validates live on every keystroke/change
// - Server-side validation still runs on POST, so this is purely a UX layer
(function ($) {
    // Run setDefaults IMMEDIATELY (synchronously at script load).
    // jQuery Validate attaches its onkeyup/onclick/onfocusout handlers at
    // validator creation time, so defaults must be in place before any
    // validator is created to prevent those handlers from attaching.
    $.validator.setDefaults({
        onkeyup: false,
        onclick: false,
        onfocusout: false
    });

    $(document).ready(function () {
        $('form').each(function () {
            var $form = $(this);
            var validator = $form.data('validator');

            // Unobtrusive validation initializes validators in its OWN
            // $(document).ready() callback, which runs BEFORE this one, so
            // the default handlers may already be attached. jQuery Validate
            // namespaces all its event handlers under ".validation" — remove
            // them here to guarantee no premature live validation.
            $form.off('focusin.validation');
            $form.off('focusout.validation');
            $form.off('keyup.validation');
            $form.off('click.validation');

            // Re-init with the (already set) defaults if a validator hasn't
            // been created yet, e.g. non-unobtrusive forms.
            if (!validator) {
                $form.validate();
                validator = $form.data('validator');
            }
            if (!validator) return;

            // If the server re-renders the form with validation errors
            // (invalid POST redisplay), mark those fields as touched so
            // errors stay visible and re-validate live as the user edits.
            $form.find('.input-validation-error').each(function () {
                $(this).data('touched', true);
            });

            // Touch = blur: mark the field as touched, then validate it once.
            $form.find('input, select, textarea').on('blur', function () {
                var $el = $(this);
                $el.data('touched', true);
                validator.element(this);
            });

            // After a field is touched, re-validate it live on each
            // keystroke or dropdown change.
            $form.find('input, textarea, select').on('input change', function () {
                var $el = $(this);
                if ($el.data('touched')) {
                    validator.element(this);
                }
            });
        });
    });
})(jQuery);