$(document).ready(function () {

    var dataSrc = [];

    $('#filesTable').DataTable({
        'initComplete': function () {
            var api = this.api();

            // Populate a dataset for autocomplete functionality
            // using data from first, second and third columns
            api.cells('tr', [0, 1, 2]).every(function () {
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

    // -- Function by typeahead --
    var substringMatcher = function (strs) {
        return function findMatches(q, cb) {
            var matches, substringRegex;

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


    // -----------------------
    // Carousel Functions 
    // -----------------------

    var FILE_TYPE_IMAGE = "IMAGE",
        FILE_TYPE_PDF = "PDF",
        FILE_TYPE_TXT = "TEXT";

    // Utility function to find out the type of file
    // on the basis on file extension
    var fileType = function (filePath) {
        var fileType = "UNDEFINED";

        // Check on the basis on file extension
        switch (filePath.substr(filePath.length - 4)) {
            case ".pdf": fileType = FILE_TYPE_PDF; break;

            case ".gif":
            case ".png":
            case ".jpg": fileType = FILE_TYPE_IMAGE; break;

            case ".txt": fileType = FILE_TYPE_TXT; break;

            default: // If we reach here, either it is undefined 
                // file or may be it is file with four chars in extension like jpeg
                if (filePath.substr(filePath.length - 5) == ".jpeg") {
                    fileType = FILE_TYPE_IMAGE;
                }
        }

        // return what we found
        return fileType;
    };

    // Returns file name which is extracted of the given oath
    // on the basis on file extension
    var fileName = function (filePath, removeHash) {
        // Extract filename
        var fileName = filePath.substr(filePath.lastIndexOf("/") + 1);
        
        // If we are to remove that unique number from the beginning of file name
        if (removeHash) {
            // then do so
            fileName = fileName.substr(fileName.indexOf("_") + 1);
        }
        
        // return what we extracted
        return fileName;
    };

    // Checks if this File Number matches with currInx
    // return true in that case
    var isActive = function (currInx, thisFileNumber) {
        return currInx == thisFileNumber;
    };

    // Gets the download URL path for the file
    var downloadPath = function (filePath) {
        return "/Home/DownloadFile?filePath=" + filePath;
    };

    // Gets a name present in Name column for the current 
    // clicked file
    var getName = function (current) {
        var name = $(current).closest(".files-table-row").find('td:eq(2)').text().trim();

        // if we get an empty name, then this row must be the one where no zip download
        // button is present, so in this case name is present in first column
        if (name == "") {
            name = $(current).closest(".files-table-row").find('td:eq(1)').text().trim()
        }

        // return what we got
        return name;
    };

    // Gets a id present in ID column for the current 
    // clicked file
    var getId = function (current) {
        return $(current).closest(".files-table-row").find('th').text()
    };

    // Returns a body to be placed in carousel 
    // for the file type
    var getCarouselItemBodyFor = function (fileType, filePath) {
        var body = "";

        switch (fileType) {
            case FILE_TYPE_PDF:   body = "<embed class=\"pdf-contain\" src=\"" + filePath + "#view=FitH&toolbar=0&navpanes=0&scrollbar=0\" />"; break;
            case FILE_TYPE_IMAGE: body = "<img class=\"img-fluid img-contain\" src=\"" + filePath + "\" /> "; break;
            case FILE_TYPE_TXT:   body = "<embed class=\"pdf-contain\" src=\"" + filePath + "#view=FitH\" />"; break;
        }

        // return the formed body
        return body;
    };

    // Gets a body for the div for carousel-item
    var getCarouselItemBody = function (filePath, active) {
        return "<div class=\"carousel-item" + (active ? " active\"" : "\"") + "> " + 
                            "<div class=\"content-center\"> " + 
                                "<div class=\"carousel-item-view-area\"> " + 
                                    "<div class=\"carousel-item-view-area-inner\"> " + 
                                        "<div class=\"carousel-item-file-name-header\">" + 
                                            "<div class=\"carousel-item-file-header-name\">" + fileName(filePath, true) + "</div> " + 
                                            "<div class=\"carousel-item-file-header-download\">" + 
                                                "<a href=\"" + downloadPath(filePath) + "\" data-toggle=\"tooltip\" title=\"Download File\">" + 
                                                    "<i class=\"fa fa-download fa-xs\"></i>" + 
                                                "</a>" + 
                                            "</div>" + 
                                        "</div>" + 
                                        "<div class=\"carousel-item-file\"> " + 
                                            getCarouselItemBodyFor(fileType(filePath), filePath) + 
                                        "</div> " + 
                                    "</div> " + 
                                "</div> " + 
                            "</div> " + 
                        "</div>";
    };

    // Forms the body for carousel inner div
    var getCarouselInnerBody = function (aElements, activeId) {

        var carouselInnerBody = "";

        // Go over all child elements
        for (childInx = 0; childInx < aElements.length; childInx++) {
            carouselInnerBody += getCarouselItemBody(aElements[childInx].getAttribute('data-user-file'),
                                 isActive(childInx, activeId));
        }

        // Return the formed body
        return carouselInnerBody;
    };


    // Gets the carousel indicators body which is a 'li' item
    var getCarouselIndicatorsBody = function (index, active) {
        return "<li data-target=\"#filesCarousel\" data-slide-to=\"" + index + "\"" + (active ? " class=\"active\"" : "") + "></li>";
    };

    // Gets the carousel indicators inner body which is are many 'li' items
    var getCarouselIndicatorsInnerBody = function (aElements, activeId) {
        var carouselIndicatorsInnerBody = "";

        // Go over all child elements
        for (childInx = 0; childInx < aElements.length; childInx++) {
            carouselIndicatorsInnerBody += getCarouselIndicatorsBody(childInx, isActive(childInx, activeId));
        }

        // Return the formed body
        return carouselIndicatorsInnerBody;
    };

    //
    // Event handler for 'click' when user clicks on the 
    // image icon displayed on UI. This event is hit for all
    // elements which have data-user-file attribute
    //
    $("[data-user-file]").click(function () {

        // Get all children 'a' elements
        var aItems = $(this).parent().get(0).querySelectorAll("a");

        // Get the current file number for file on which user clicked
        var currentFileNumber = $(this).attr("data-user-file-number");

        // Get the body for carousel inner div
        var carouselInnerBody = getCarouselInnerBody(aItems, currentFileNumber);

        // Get reference to files carousel
        var filesCarousel = document.querySelector('#filesViewModal .carousel-inner');

        // and set the body we created as its inner html
        filesCarousel.innerHTML = carouselInnerBody;

        // Get reference to files carousel
        var filesCarouselIndicator = document.querySelector('#filesViewModal .carousel-indicators');

        // and set the inner html
        filesCarouselIndicator.innerHTML = getCarouselIndicatorsInnerBody(aItems, currentFileNumber);

        // show the modal to the user
        $('#filesViewModal').modal('show');

        // Get reference to name area of files carousel i.e header area
        var filesCarouselName = document.querySelector('#filesViewModal .modal-title');

        // and set the name
        filesCarouselName.innerHTML = "[" + getId(this) + "] " + getName(this);

        /*
        // $(this).parent().get(0).querySelectorAll("a")[2].getAttribute('data-user-file')
        window.alert("You clicked me" +
            " [" + $(this).attr("data-user-file-number") + "] " +
            "Total = " + $(this).parent().children().length + " " +
            "File Type = " + fileType($(this).parent().get(0).querySelectorAll("a")[$(this).attr("data-user-file-number")].getAttribute('data-user-file')) + " " + 
                           $(this).attr("data-user-file"));
        */
    });

    
});

