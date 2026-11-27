// Author: Alessandra Mangune
// Purpose: shows the allowed price range of the chosen element on the sell form
(function ($) {
    'use strict';

    /** loads the chosen element and updates the hint and the price limits */
    function updateHint() {
        var number = $('#AtomicNum').val();
        $.getJSON('/api/elements/' + number).done(function (e) {
            $('#element-thing').text(e.elementName + ' (' + e.symbol + '), mass ' + e.mass +
                '. Allowed price: ' + Number(e.minPrice).toFixed(2) + ' to ' + Number(e.maxPrice).toFixed(2));
            $('#PricePerUnit').attr({ min: e.minPrice, max: e.maxPrice });
        });
    }

    $('#AtomicNum').on('change', updateHint);
    updateHint();
})(jQuery);