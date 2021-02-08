/*************************************************************************************
*
*                                   J A V A S C R I P T
*
*                                          F O R
*
*                                       HOME/TABLES
*
**************************************************************************************/

$(document).ready(function () {

/*************************************************************************************
*
*                                  J A V A S C R I P T
*
*                                F O R    F E A T U R E
*
*                   T Y P E A H E A D   F O R    D A T A   T Y P E    
*                   
*                C O L U M N     I N    A D D     N E W    T A B L E
*
**************************************************************************************/
    // Placeholder for data types
    var dataTypes = [];

    // Instantiates Auto complete list for Data types
    var initDataTypes = function () {

        // Populate data types
        var datatypesList = $('#dataTypes').find('td');
        for (var inx = 0; inx < datatypesList.length; inx++) {
            dataTypes.push(datatypesList[inx].innerHTML.trim());
        }

    }.apply();

/*************************************************************************************
*
*                                  J A V A S C R I P T
*
*                                F O R    F E A T U R E
*
*               D A T A     T A B L E    W I T H    T Y P E A H E A D
*
**************************************************************************************/

    var dataSrcAll = [];

    // Instantiates the Data Table
    var initDataTable = function () {
        // If there are atleast 2 rows (header + one row)
        // the only init data table functionality
        if ($('#userTable').find('tr').length > 1) {
            $('#userTable').DataTable({
                'initComplete': function () {
                    var api = this.api();

                    // Get all columns to be queried
                    var colInxs = [];
                    for (var i = 0; i < $("#userTable").find("th").length; i++) {
                        colInxs.push(i);
                    }

                    // Populate a dataset for autocomplete functionality
                    // using data from first, second and third columns
                    api.cells('tr', colInxs).every(function () {
                        // Get cell data as plain text
                        var data = $('<div>').html(this.data()).text();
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

/*************************************************************************************
*
*                                  J A V A S C R I P T
*
*                                F O R    F E A T U R E
*
*                         C R E A T E      N E W     T A B L E
*
**************************************************************************************/

    // returns a new row with content
    var newRow = function (elementHtml) {
        return "<tr>" + 
                    "<td> " + 
                        elementHtml + 
                    "</td >"
               "</tr >";
    };

    // get a html code for new column to be added
    var newColumn = function (id) {

        return "" + 
        "<div class=\"form-row mt-2 column-row \">" + 
           "<div class=\"col-6\">" + 
                "<input class=\"form-control\" data-val=\"true\" id=\""+ id +"__Name\" name=\"["+ id +"].Name\" placeholder=\"Column name\" type=\"text\" value=\"\">" + 
                "<span class=\"text-danger column-error-field field-validation-error\" data-valmsg-for=\"["+ id +"].Name\">" + 
                "</span>" + 
            "</div>" + 
            "<div class=\"col-4\">" + 
                "<input class=\"form-control\" data-val=\"true\" id=\""+ id +"__DataType\" name=\"["+ id +"].DataType\" placeholder=\"Data type\" type=\"text\" value=\"\">" + 
                "<small class=\"form-text text-muted\">like varchar(100), decimal(5,2)</small>" + 
                "<span class=\"text-danger column-error-field field-validation-error\" data-valmsg-for=\"[" + id + "].DataType\">" + 
                "</span>" + 
            "</div>" + 
            "<div class=\"col-1 pt-2\">" +
                "<input class=\"form-control\" id=\"CreateTableForm_SchemaCols_" + id + "__Optional\" name=\"[" + id +"].Optional\" type=\"checkbox\" value=\"true\">" +
                "<input name=\"["+ id +"].Optional\" type=\"hidden\" value=\"false\">" +
                "<small class=\"text-micro text-muted\">Optional</small>" +
            "</div>" +
            "<div class=\"col-1 text-right align-baseline\" title=\"Remove column\">" + 
                "<a class=\"btn btn-sm mx-auto btn-remove-column\">" + 
                    "<i class=\"fa fa-remove\">" + "</i>" + 
                "</a>" + 
           "</div>" +
         "<div>";

    };

    // attach typeahead to newly added row's data type input field
    $('.input-tt').typeahead({
        hint: false,
        highlight: true,
        minLength: 1
    },
        {
            name: 'dataTypes',
            source: substringMatcher(dataTypes)
        });

    // Resets the html ids of the the table columns
    var resetIds = function (allColumns) {

        // Go over each column
        for (var colInx = 0; colInx < allColumns.length; colInx++) {

            // and reset id in that column row
            resetColumnRowId(allColumns.item(colInx), colInx);
        }
    };

    // Resets the html ids of particular columnn row
    var resetColumnRowId = function (columnRow, index) {

        // Get columns within this column row
        var inputsWithinRow = $(columnRow).find('input');

        // and go over each column in this row
        for (var inx = 0; inx < inputsWithinRow.length; inx++) {
            // and set the ID as supplied 
            // (one more than existing, as Id start from 1 in our case)
            resetInputId(inputsWithinRow[inx], inx, (index + 1));
        }

        // Get columns within this column row
        var spansWithinRow = $(columnRow).find('span[data-valmsg-for]');

        // and go over each column in this row
        for (var inx = 0; inx < spansWithinRow.length; inx++) {
            // and set the ID as supplied 
            // (one more than existing, as Id start from 1 in our case)
            resetSpanId(spansWithinRow[inx], (index + 1));
        }

        // Get columns within this column row
        spansWithinRow = $(columnRow).find('span span');

        // and go over each column in this row
        for (var inx = 0; inx < spansWithinRow.length; inx++) {
            // and set the ID as supplied 
            // (one more than existing, as Id start from 1 in our case)
            resetSpanId(spansWithinRow[inx], (index + 1));
        }

    };

    // Resets the html ids of particular field
    var resetInputId = function (field, inx, id) {

        // reset based on col index
        switch (inx) {

            case 0: {

                // Set values for existing attributes
                $(field).attr('id', "" + id + "__Name");
                $(field).attr('name', "[" + id + "].Name");

                break;
            }

            case 1: {

                // Set values for existing attributes
                $(field).attr('id', "" + id + "__DataType");
                $(field).attr('name', "[" + id + "].DataType");
                break;
            }

            case 2: {

                // Set values for existing attributes
                $(field).attr('id', "" + id + "__Optional");
                $(field).attr('name', "[" + id + "].Optional");
                break;

                break;
            }

            case 3: {

                // Set values for existing attributes
                $(field).attr('name', "[" + id + "].Optional");
                break;

                break;
            }
        }
    }

    // Resets the html ids of particular field
    var resetSpanId = function (field, inx) {

        // Set values for existing attributes
        if ($(field).attr('data-valmsg-for') != undefined) {
            if ($(field).attr('data-valmsg-for').endsWith("Name")) {
                $(field).attr('data-valmsg-for', "[" + inx + "].Name");
            }
            else {
                $(field).attr('data-valmsg-for', "[" + inx + "].DataType");
            }
        }
        else {
            if ($(field).attr('id').endsWith("Name")) {
                $(field).attr('id', "" + inx + "__Name-error");
            }
            else {
                $(field).attr('id', "" + inx + "__DataType-error");
            }
        }
    }

    // Adds a new column row having column name and data type input fields
    $("#addNewColumn").click(function () {

        // Get all the column rows
        var allColumns = document.querySelectorAll('.column-row');

        // add new column with id as one more than current length
        $('#columnsContainer').append(newRow(newColumn(allColumns.length + 1)));

        // Get reference to newly added row
        var dataTypeInp = $('#columnsContainer').children().last().find('input')[1];

        // and attach typeahead to this newly added row's data type input field
        $(dataTypeInp).typeahead({
            hint: false,
            highlight: true,
            minLength: 1
        },
            {
                name: 'dataTypes',
                source: substringMatcher(dataTypes)
            });
    });


    // Removes current column row from the list of columns
    $("#columnsContainer").on("click", ".btn-remove-column", function () {

        $(this.parentElement.parentElement).fadeTo(10, 'fast').slideUp('fast', function () {

            $(this).slideUp('fast');

            // remove the column row
            this.remove();

            // Get all the column rows
            var allColumns = document.querySelectorAll('.column-row');

            // reset Ids for all columns
            resetIds(allColumns);
        });

    });

    // Validation occurs when Submit button is pressed
    $("#btnCreateNewTable").click(function () {

        // placeholder indicating if form has error
        var hasError = false;

        // Get name of the table
        var tablename = $('#tablename');

        // If table name is empty
        if (tablename.val() == "") {
            showError(tablename, "Please provide name for the new table.");
            hasError = true;
        }
        // or has spaces
        else if (tablename.val().indexOf(' ') > 0) {
            showError(tablename, "Tablename cannot contain spaces.");
            hasError = true;
        }
        // or contains of the reserved words
        else if (tablename.val() == "New") {
            showError(tablename, "This name is reserved for application usage.");
            hasError = true;
        }

        // Get all the column rows
        var allColumns = document.querySelectorAll('.column-row');

        // There should be atleast 2 columns in table (one is predefined)
        // added to continue
        if (allColumns.length < 1) {
            showErrorGlobal("Atleast 2 columns are required to create a table.");
            hasError = true;
        }

        // Go over all columns
        for (var colInx = 0; colInx < allColumns.length; colInx++) {

            // get reference to inputs in this column
            var inputsInCol = $($(allColumns.item(colInx)).find('input'));

            // go over each input
            for (var inpInx = 0; inpInx < inputsInCol.length - 1; inpInx++) {

                // if the input value is not provided, show error
                if ($(inputsInCol[inpInx]).val() == "") {
                    showError((inpInx == 0 ? inputsInCol[inpInx] : $(inputsInCol[inpInx]).parent()[0]), (inpInx == 0 ? "Please provide column name." : "Please provide data type."));
                    hasError = true;
                }
                else if (inpInx == 0 && $(inputsInCol[inpInx]).val().indexOf(' ') > 0) {
                    showError(inputsInCol[inpInx], "Name cannot contain spaces.");
                    hasError = true;
                }
            }
        }

        // return to caller to indicate success or failure
        return !hasError;

    });

    // Shows error message in the top of the form
    var showErrorGlobal = function (errorMsg) {
        $('#errorMsg').html(errorMsg);
    }

    // Shows the error message for a field
    var showError = function (element, errorMsg) {

        // create an error span
        var errorSpan = document.createElement("span");
        errorSpan.innerHTML = errorMsg;

        // Find the parent span where above error span is to be inserted
        var parentSpan = $(element).parent().find('span.column-error-field');

        // First remove any existing error messages
        parentSpan.children().remove();

        // and then append error span
        parentSpan.append(errorSpan)
    };

    // Hides error message show during validation
    var hideError = function (element) {

        // Find the parent span where above error span is to be inserted
        var parentSpan = $(element).parent().find('span.column-error-field');

        // First remove any existing error messages
        parentSpan.children().remove();
    };

    $("#tablename").bind("input", "input", function () {
        // hide error message
        hideError(this);
    });

    $("#columnsContainer").bind("input", "input", function (e) {

        // assume same as target initially
        var elementRef = e.target;

        // if this element is typeahead
        if ($(e.target).hasClass('tt-input')) {
            elementRef = $(e.target).parent();
        }

        // hide error message
        hideError(elementRef);
    });

    /*************************************************************************************
    *
    *                                  J A V A S C R I P T
    *
    *                                F O R    F E A T U R E
    *
    *                           U P L O A D    F O R M    F I L E
    *                           
    *                                         A N D
    *                                         
    *                           U P L O A D   E X C E L   F I L E 
    *
    **************************************************************************************/

    // Moves upload div to the new location
    // which is top left of the table in the row
    // of search box
    var moveUploadDiv = function () {

        // if this is not a create table page
        if (document.getElementById('createTableDiv') == null) {

            // Get reference to the div containing show [10] items drop down
            var entriesChoiceList = $('#userTable_wrapper .row:eq(0) div:eq(0)');

            if (entriesChoiceList.length > 0) {

                // and add / remove few css classes for better look
                entriesChoiceList.removeClass('col-md-6');
                entriesChoiceList.removeClass('col-sm-12');
                entriesChoiceList.addClass('col-sm-6');
                entriesChoiceList.addClass('col-md-4');
                entriesChoiceList.addClass('col-7');
                entriesChoiceList.addClass('d-flex');
                entriesChoiceList.addClass('align-items-center');

                // get refernce to search bxo
                var searchBox = $('#userTable_wrapper .row:eq(0) div:eq(2)');
                searchBox.addClass('d-flex');
                searchBox.addClass('align-items-center');

                // and finally add our upload button in this div
                var htmlToPrepend = $('#fileDiv').html();
                $('#userTable_wrapper .row:eq(0)').prepend(htmlToPrepend);
            }
            else {
                var fileDiv = document.getElementById('fileDiv');
                fileDiv.classList.remove('d-none');
                fileDiv.classList.add('ml-md-5');
                fileDiv.classList.add('pl-md-1');

                //document.getElementById('userTable').classList.add('container-fluid');
                
            }
        }

    }.apply();

    // invoked on form file selection by Browse
    function handleFileSelect(evt) {

        // submit the form if we got files
        var files = evt.target.files;
        if (files != null) {

            // get action value of form element
            var form = document.getElementsByTagName('form')[0];
            var action = form.action;

            // and based on name, decide action
            switch (evt.srcElement.name) {

                case "ExcelFile": action = action.substr(0, action.lastIndexOf('/')) + '/ExcelFile';
                    break;
                case "FormFile": /* no changes in action */ break;
            }

            // set action for form
            form.action = action;
            // and submit
            $('form').submit();   
        } 
    };

    // Attach listener to the form file method
    document.getElementById('FormFile').addEventListener('change', handleFileSelect, false);

    // Attach listener to the excel file method
    document.getElementById('ExcelFile').addEventListener('change', handleFileSelect, false);
});