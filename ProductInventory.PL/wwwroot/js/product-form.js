// Client-side validation rules that DataAnnotations cannot generate on their own.
// They mirror the server-side rules (NotInThePastAttribute and the "category requires an expiry date" rule in ProductService).
$(function () {
    if (!$.validator) {
        return;
    }

    $.validator.addMethod("notinthepast", function (value) {
        if (!value) {
            return true;
        }

        // <input type="date"> always gives yyyy-MM-dd.
        var parts = value.split("-");
        var chosen = new Date(parts[0], parts[1] - 1, parts[2]);
        var today = new Date();
        today.setHours(0, 0, 0, 0);

        return chosen >= today;
    }, "Expiry date cannot be in the past.");

    // Each <option> of the category drop-down carries data-requires-expiry="true|false" (set from the Categories table).
    $.validator.addMethod("requiredforcategory", function (value) {
        var requires = String($("#CategoryId option:selected").attr("data-requires-expiry")) === "true";
        return !requires || !!value;
    }, "Expiry date is required for the selected category.");

    var $expiry = $("#ExpiryDate");
    $expiry.rules("add", { notinthepast: true, requiredforcategory: true });

    // Re-check the expiry date as soon as the category changes.
    $("#CategoryId").on("change", function () {
        $expiry.valid();
    });
});
