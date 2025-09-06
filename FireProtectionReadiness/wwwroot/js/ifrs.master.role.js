$(document).ready(function () {

    $('#masterRole').DataTable({
        initComplete: function () {
            this.api().columns([]).every(function (i) {
                var column = this;
                var select = $('<select><option value=""></option></select>')
                    .appendTo($(column.header()).empty())
                    .on('change', function () {
                        var val = $.fn.dataTable.util.escapeRegex(
                            $(this).val()
                        );

                        column
                            .search(val ? '^' + val + '$' : '', true, false)
                            .draw();
                    });

                column.data().unique().sort().each(function (d) {
                    t = d;
                    select.append('<option value="' + t.replace(/(<([^>]+)>)/ig, "") + '">' + t + '</option>');
                });
            });
        },
        "ordering": false
    });

});