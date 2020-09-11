/*************************************************************************************
*
*                                   J A V A S C R I P T
*
*                                          F O R
*
*                                     USERS/MANAGMENT
*
**************************************************************************************/


$(document).ready(function () {

    var dataSrc = [];

    // Instantiates the Data Table
    var initDataTable = function () {
        // If there are atleast 2 rows (header + one row)
        // the only init data table functionality
        if ($('#usersInfoTable').find('tr').length > 1) {
            $('#usersInfoTable').DataTable({
                'initComplete': function () {
                    var api = this.api();

                    // Populate a dataset for autocomplete functionality
                    api.cells('tr', [1]).every(function () {
                        // Get cell data as plain text
                        var data = $('<div>').html(this.data()).text();
                        if (dataSrc.indexOf(data) === -1) {
                            dataSrc.push(data.trim());
                        }
                    });

                    // Sort dataset alphabetically
                    dataSrc.sort();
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
            name: 'dataSrc',
            source: substringMatcher(dataSrc)
        });

});