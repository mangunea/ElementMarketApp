// Author: Alessandra Mangune
// Purpose: shows the element name while the user types an atomic number
(function ($) {
    'use strict';
    var timer = null;

    $('#atomicNum').on('input', function () {
        var number = $(this).val();
        clearTimeout(timer);
        timer = setTimeout(function () {
            if (!number) { $('#element-preview').text(''); return; }
            $.getJSON('/api/elements/' + number)
                .done(function (e) { $('#element-preview').text(e.elementName + ' (' + e.symbol + ')'); })
                .fail(function () { $('#element-preview').text('No such element'); });
        }, 250);
    });
})(jQuery);