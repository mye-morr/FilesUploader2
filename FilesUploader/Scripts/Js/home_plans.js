/*************************************************************************************
*
*                                   J A V A S C R I P T
*
*                                          F O R
*
*                                       HOME/PLANS
*
**************************************************************************************/

$(document).ready(function () {

    var dataSrcAll = [];
    var dataSrc = [];

    // Instantiates the Data Table
    var initDataTable = function () {
        // If there are atleast 2 rows (header + one row)
        // the only init data table functionality
        if ($('#plansTable').find('tr').length > 1) {
            $('#plansTable').DataTable({
                "order": [[2, "desc"]],
                "columnDefs": [
                    { "type": "date", "targets": 2 }
                ],
                'initComplete': function () {
                    var api = this.api();

                    // Populate a dataset for autocomplete functionality
                    // using data from first, second and third columns
                    api.cells('tr', [0, 1, 2, 3, 4]).every(function () {
                        // Get cell data as plain text
                        var data = $('<div>').html(this.data()).text();

                        // If data is complex, pick only relevant
                        if (this.data().toString().includes('complex-data')) {
                            var div = document.createElement('div');
                            div.innerHTML = this.data();
                            data = div.children[0].innerHTML.trim();
                        }

                        if (dataSrcAll.indexOf(data) === -1) {
                            dataSrcAll.push(data.trim());
                        }
                    });

                    // Sort datasets alphabetically
                    dataSrcAll.sort();
                }
            });
        }
    }.apply();

    // -- Function by typeahead --
    var substringMatcher = function (strs) {
        return function findMatches(q, cb) {
            var matches, substrRegex;

            // an array that will be populated with substring matches
            matches = [];

            // regex used to determine if a string contains the substring `q`
            substrRegex = new RegExp(q, 'i');

            // iterate through the pool of strings and for any string that
            // contains the substring `q`, add it to the `matches` array
            $.each(strs, function (i, str) {
                if (substrRegex.test(str)) {
                    matches.push(str.trim());
                }
            });

            cb(matches);
        };
    };

    $('.dataTables_filter input[type="search"]').typeahead({
        hint: false,
        highlight: true,
        minLength: 1
    },
        {
            name: 'dataSrcAll',
            source: substringMatcher(dataSrcAll)
        });


    /*
    // Initialize Date time picker from tail
    tail.DateTime("#duedatetime-picker-field", {
        dateFormat: "dd-mm-YYYY",
        timeFormat: "GG:ii:ss A",
        //time12h: true,    // 12 hr clock is buggy
        position: "right"
    });
    */

    
    $('#duedatetime-picker').datetimepicker({
        format: 'DD-MM-YYYY h:mm:ss A',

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