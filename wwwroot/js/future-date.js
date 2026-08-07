// Client-side adapter for the FutureDateAttribute custom validation.
// This works with jQuery Unobtrusive Validation. The server-side
// FutureDateAttribute always re-validates on POST, so this is just
// a UX enhancement — validation remains solid even if JS is disabled.
(function ($) {
    $.validator.addMethod("futuredate", function (value, element) {
        // Empty value is handled by [Required] — don't double-report
        if (!value) {
            return true;
        }

        var date = new Date(value);
        if (isNaN(date.getTime())) {
            return false;
        }

        // Must be strictly later than today (rejects yesterday and today)
        var today = new Date();
        today.setHours(0, 0, 0, 0);
        date.setHours(0, 0, 0, 0);

        return date > today;
    }, "Program date must be in the future.");

    $.validator.unobtrusive.adapters.addBool("futuredate");
})(jQuery);