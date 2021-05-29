
$(document).ready(function () {

    //
    // Date time picker
    //
    $(document).on('focus', '.time-picker', function () {

        $(this).datetimepicker({
            format: 'MM/DD/YYYY',

            // Icons as Bootstrap 4 is not using Glyphicons anymore
            icons: {
                time: 'fa fa-clock-o',
                date: 'fa fa-calendar',
                up: 'fa fa-chevron-up',
                down: 'fa fa-chevron-down',
                previous: 'fa fa-chevron-left',
                next: 'fa fa-chevron-right',
                today: 'fa fa-check',
                clear: 'fa fa-trash',
                close: 'fa fa-times'
            }
        });
    });
});