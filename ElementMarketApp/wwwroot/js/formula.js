// Author: Alessandra Mangune
// Purpose: calls the formula Web API and shows what is available for each element
(function ($) {
    'use strict';

    $('#formula-form').on('submit', function (e) {
        e.preventDefault();
        var formula = $('#formula').val().trim();
        var result = $('#formula-result').empty();
        $('#formula-hidden').val(formula);

        $.getJSON('/api/formula', { formula: formula }).done(function (r) {
            if (r.error) {
                result.append($('<div class="alert alert-danger">').text(r.error));
                $('#buy-all-form').addClass('d-none');
                return;
            }

            var table = $('<table class="table">')
                .append('<thead><tr><th>Element</th><th>Needed</th><th>Found</th><th>Sellers</th></tr></thead>');
            var body = $('<tbody>').appendTo(table);
            r.lines.forEach(function (l) {
                var sellers = l.picks.map(function (p) {
                    return p.quantity + ' x $' + p.pricePerUnit.toFixed(2) + ' (' + p.seller + ')';
                }).join(', ');
                $('<tr>').toggleClass('table-danger', !l.isSatisfied).append(
                    $('<td>').text(l.symbol + ' - ' + l.elementName),
                    $('<td>').text(l.required),
                    $('<td>').text(l.found),
                    $('<td>').text(sellers || 'None for sale')).appendTo(body);
            });

            result.append(table).append($('<p>').text('Total cost: $' + r.totalCost.toFixed(2)));
            if (!r.isComplete) {
                result.append($('<div class="alert alert-warning">').text('Not enough elements are for sale to build ' + formula + '.'));
            }
            $('#buy-all-form').toggleClass('d-none', !r.isComplete);
        }).fail(function () {
            result.append($('<div class="alert alert-danger">').text('Search failed.'));
        });
    });
})(jQuery);