/*************************************************************************************
*
*                                   J A V A S C R I P T
*
*                                          F O R
*
*                                       HOME/TOPICS
*
**************************************************************************************/

$(document).ready(function () {

    var dataSrcAll = [];
    var dataSrc = [];

    // Instantiates the Data Table
    var initDataTable = function () {
        // If there are atleast 2 rows (header + one row)
        // the only init data table functionality
        if ($('#filesTable').find('tr').length > 1) {
            $('#filesTable').DataTable({
                'initComplete': function () {
                    var api = this.api();

                    // Populate a dataset for autocomplete functionality
                    // using data from first, second and third columns
                    api.cells('tr', [0, 1, 2]).every(function () {
                        // Get cell data as plain text
                        var data = $('<div>').html(this.data()).text();
                        if (dataSrcAll.indexOf(data) === -1) {
                            dataSrcAll.push(data.trim());
                        }
                    });

                    // Populate a dataset for autocomplete functionality
                    // in Move Form using data from second (name) column only
                    api.cells('tr', [1]).every(function () {
                        // Get cell data as plain text
                        var data = $('<div>').html(this.data()).text();
                        if (dataSrc.indexOf(data) === -1) {
                            dataSrc.push(data.trim());
                        }
                    });

                    // Sort datasets alphabetically
                    dataSrcAll.sort();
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
            name: 'dataSrcAll',
            source: substringMatcher(dataSrcAll)
        });


    /*************************************************************************************
    *
    *                                   J A V A S C R I P T
    *                                   
    *                                          F O R
    *                                          
    *                             U T I L I T Y   F U N C T I O N S
    *
    **************************************************************************************/

    
    // Various file types supported by application
    var FILE_TYPE_IMAGE = "IMAGE",
        FILE_TYPE_PDF = "PDF",
        FILE_TYPE_TXT = "TEXT",
        FILE_TYPE_AUDIO = "AUDIO";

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

            case ".ogg": 
            case ".wav": 
            case ".mp3": fileType = FILE_TYPE_AUDIO; break;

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
        var fileName = filePath.substring(filePath.lastIndexOf("/") + 1);
        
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
        return "Home/DownloadFile?filePath=" + filePath;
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
        //return $(current).closest(".files-table-row").find('th').text()
        return $(current).closest(".files-table-row").find('.files-table-col-id-div div')[0].innerHTML;
    };

    // Gets the unique folder name after Uploads
    // i.e. ../Uploads/178156381/1595589421_sample.jpg
    // So this function would return 178156381 which is a unique 
    // folder name
    var uniqueFolderName = function (filePath) {
        return filePath.split('/')[2];
    };

    // Gets the file name form the relative path provided
    // i.e. ../Uploads/178156381/1595589421_sample.jpg
    // So this function would return 1595589421_sample.jpg
    // which is the name of the file
    var getFileName = function (filePath) {
        return filePath.split('/')[3];
    }

    // Gets the unique folders for all the files in the files table
    var getUniqueFolders = function (files_table, file_holder_div) {

        // initially we have no folders
        var uniqueFolders = [];

        // Get reference to file holder div
        fileHolderDiv = $(files_table + " tr").find(file_holder_div);

        // Go over each div found
        for (inx = 0; inx < fileHolderDiv.length; inx++) {

            // and extract unqiue folder from file path
            var uniqueFolder = uniqueFolderName(fileHolderDiv.get(inx).querySelector('a').getAttribute('data-user-file'));

            // and push into the list
            uniqueFolders.push(uniqueFolder);
        }

        // Return what we built
        return uniqueFolders;
    };


    //
    // NOTE: THIS FUNCTION REQUIRES CHANGES IF FILES TABLE UI CHANGES
    //
    // Gets a unique folder name where the files for the
    // corresponding upload 'name' are stored
    var getUniqueFolderFor = function (name) {

        // assume to ne nothing initially
        var uniqueName = "";

        // Get the reference to the column which contains this name in the files table
        // Go to a element with id = 'filesTable' and inside that go to an element which has class 
        // as 'files-table-row-table' and inside that element, check if any column (td) contains a 
        // text as data in name. If yes, get a reference to this particular column
        //var nameCol = $("#filesTable .files-table-row-table td:contains('" + name + "')");
        var nameCol = $("#filesTable .files-table-col-name div:contains('" + name + "')");

        // If we don't find exactly one row, then it means 
        // there isn't a row with this full name
        // So we will not move ahead
        // '2' means there are two div found, which is okay as 
        // per design in UI since name column has two divs
        // Col with index [1] contains name
        if (nameCol.length == 2 && $(nameCol[1]).text().trim() == name) {

            // Get the path where the first file for this particular 'name' is stored
            var filePath = nameCol.
                parentsUntil('.files-table-row').                  // Find parent of this column. It will give one less than parent
                parent().                                          // So move to the parent i.e, we are at the tr row
                children().                                        // and in this row, get all the children (even children of children)
                find('a[data-user-file], div[data-user-file]').    // and in these children, find the one which is 'a' or 'div' and has attribute 'data-user-file-number'
                get(0).                                            // since there might be many, pick the first one (we are at file thumbnails now)
                getAttribute('data-user-file')                     // and get the value of its attribute 'data-user-file'


            // find unique folder name for this path
            uniqueName = uniqueFolderName(filePath);
        }

        // and return the unique folder name for this path
        return uniqueName;
    };


    // Gets the value of attributes 
    // File Path ('data-user-file') and 
    // Icon Path ('src') which are on an element
    var getFileAndIconPath = function (ref) {

        //
        // Applicable for file types: IMAGE, PDF, TXT
        //

        // Get the icon path
        var iconPath = $(ref).attr('src');
        // and file path of the element on which menu was clicked
        var filePath = $(ref).parent().attr('data-user-file');

        //
        // Applicable for file types: AUDIO
        //

        if (iconPath == undefined && filePath == undefined) {
            filePath = $(ref).attr('data-user-file');
            iconPath = filePath;
        }

        // return whatever we populated
        return [filePath, iconPath];
    }

    /*************************************************************************************
    *
    *                                    J A V A S C R I P T
    *                                    
    *                                  F O R    F E A T U R E
    *                                  
    *                                     C A R O U S E L
    *
    *************************************************************************************/

    // Returns a body to be placed in carousel 
    // for the file type
    var getCarouselItemBodyFor = function (inx, fileType, filePath) {
        var body = "";

        switch (fileType) {
            case FILE_TYPE_PDF:   body = "<embed class=\"pdf-contain\" src=\"" + filePath + "#view=FitH&toolbar=0&navpanes=0&scrollbar=0\" />"; break;
            case FILE_TYPE_IMAGE: body = "<img class=\"img-fluid img-contain\" src=\"" + filePath + "\" /> "; break;
            case FILE_TYPE_TXT:   body = "<embed class=\"pdf-contain\" src=\"" + filePath + "#view=FitH\" />"; break;
            case FILE_TYPE_AUDIO: body = "<div class=\"audio-container-large\" data-user-file=\"" + filePath + "\"" +
                                                 "id=\"audio_carousel_" + inx + "\">"  +    
                                                "<a id=\"play\" class=\"show link-simple\">" + 
                                                    "<i class=\"fa fa-play-circle-o fa-5x\"></i>" + 
                                                "</a>" + 
                                                "<a id=\"pause\" class=\"hide link-simple\">" + 
                                                    "<i class=\"fa fa-pause-circle-o fa-5x\"></i>" + 
                                                "</a>" + 
                                            "</div>";
                break;
        }

        // return the formed body
        return body;
    };

    // Gets a body for the div for carousel-item
    var getCarouselItemBody = function (inx, filePath, active) {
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
                                            getCarouselItemBodyFor(inx, fileType(filePath), filePath) + 
                                        "</div> " + 
                                    "</div> " + 
                                "</div> " + 
                            "</div> " + 
                        "</div>";
    };

    // Forms the body for carousel inner div
    var getCarouselInnerBody = function (aElements, activeId) {

        var carouselInnerBody = "";
        var childInx = 0

        // Go over all child elements
        for (childInx = 0; childInx < aElements.length; childInx++) {
            carouselInnerBody += getCarouselItemBody(childInx, getFileAndIconPath($(aElements[childInx]))[0],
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
        var childInx = 0;

        // Go over all child elements
        for (childInx = 0; childInx < aElements.length; childInx++) {
            carouselIndicatorsInnerBody += getCarouselIndicatorsBody(childInx, isActive(childInx, activeId));
        }

        // Return the formed body
        return carouselIndicatorsInnerBody;
    };

    // Gets all the 'a' elements which are basically the thumbnails
    // displayed in the Files column
    var getAElements = function (ref) {

        // For FileTypes - PDF, IMAGE, TEXT ==> 'a'
        // For FileTypes - AUDIO            ==> exclude 'a' with an id 'pause'

        // if this is audio file
        if (ref.classList.contains('audio-container')) {

            // So query parent of parent all 'a' which do not have 'id' as 'pause'
            return $(ref).parent().parent().get(0).querySelectorAll("a:not(#pause)");
        }
        else { // Other files like PDF, Image, Text

            // So query parent all 'a' which do not have 'id' as 'pause'
            return $(ref).parent().get(0).querySelectorAll("a:not(#pause)");
        }
    }


    // Displays on the large modal on screen
    // where files can be viewed in near full screen
    var displayModal = function (thisRef) {

        // Get all children 'a' elements
        var aItems = getAElements(thisRef);

        // Get the current file number for file on which user clicked
        var currentFileNumber = $(thisRef).attr("data-user-file-number");

        // Get the body for carousel inner div   
        var carouselInnerBody = getCarouselInnerBody(aItems, currentFileNumber);  // TODO not working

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
        filesCarouselName.innerHTML = "[" + getId(thisRef) + "] " + getName(thisRef);
    };

    //
    // Event handler for displaying Carousel on screen
    //
    // Invoked when users on the image icon displayed on UI. 
    // This event is hit for all elements which have 
    // class 'thumbnail-wth-menu' and  attribute data-user-file
    //
    // Invoked for file types: IMAGE, PDF, TEXT
    //
    $(".on-click-display-modal").click(function () {

        // handle via function
        displayModal(this);
    });

    
    // Invoked for file types: AUDIO
    $(".on-dblclick-display-modal").dblclick(function () {

        // handle via function
        displayModal(this);
    });
    

    /*************************************************************************************
    *
    *                                  J A V A S C R I P T
    *                                  
    *                                F O R    F E A T U R E
    *                                
    *                            M E N U   M O V E   D E L E T E
    *
    **************************************************************************************/

    // Sets the thumbnail in the Move File form
    // For file types IMAGE, PDF, TXT it will be an image
    // For file types AUDIO it will be audio player
    var setThumbnailImageInForm = function (modalName, filePath, iconPath) {

        // Get reference to containers
        var audioContainer = document.querySelector(modalName + ' .audio-container');
        var thumbnailContainer = document.querySelector(modalName + ' .file-img-thumb');

        // Based on the type of file, set the image for thumbnail
        switch (fileType(filePath)) {

            // These have a thumbnail to be set
            case FILE_TYPE_IMAGE:
            case FILE_TYPE_PDF:
            case FILE_TYPE_TXT:
                // Hide Audio Container
                hide(audioContainer);
                // and show thumbnail container
                show(thumbnailContainer);
                // set the path as the one we obtained just now
                thumbnailContainer.src = iconPath;
                // and also set the name of the file as tooltip
                thumbnailContainer.title = getFileName(filePath);
                break;


            // This will have a audio player controls
            case FILE_TYPE_AUDIO:
                // Hide thumbnail container
                hide(thumbnailContainer);
                // and show audio container
                show(audioContainer);
                // set the path as the one we obtained just now
                audioContainer.setAttribute('data-user-file', filePath);
                // and also set the name of the file as tooltip
                audioContainer.title = getFileName(filePath);
                break;
        }

    };

    // Sets the path in the Move File form where file is currently present
    var setExistingFilePathInForm = function (modalName, filePath) {
        // HTML Reference: MoveFileForm_ExistingFilePath .move-existing-file-path
        // Get reference to file path (hidden) input in the form
        var moveExistingFilePath = document.querySelector(modalName + ' .existing-file-path');
        // and set the path as the one we obtained just now
        moveExistingFilePath.value = filePath;
    };

    //
    // This is hit when user right clicks on an file icon
    // in the files table
    $('.thumbnail-with-menu').on('contextmenu', function (e) {

        // Get the file path and icon path for this file (thumbnail) on which 
        // menu was clicked
        var paths = getFileAndIconPath($(this));

        // and set these values to the context-menu's div element
        $("#file-context-menu").attr('data-file-path', paths[0]);
        $("#file-context-menu").attr('data-icon-path', paths[1]);        

        // co-ordinates to display the menu
        var top = e.pageY
        var left = e.pageX;

        // If this is a mobile device
        if (isMobileDevice()) {

            // Display a little above the on click co-ordinates
            top = top - 20;
            // Display a towards left on click co-ordinates
            left = left - 200;
        }
        else { 

            // Display a little above the on click co-ordinates
            top = e.pageY - 10;
            // Display a little towards right on click co-ordinates
            left = e.pageX + 10; 
        }

        // Display the menu 
        $("#file-context-menu").css({
            display: "block",
            top: top,
            left: left
        }).addClass("show");

        // set menu type we opened
        OPEN_MENU_TYPE = FILE_CONTEXT_MENU;

        // and block the browser's default right click menu
        return false; 
    }).on("click", function () {
        closeMenu("#file-context-menu");
    });

    // Close context menu when user clicks on menu item
    $("#file-context-menu a").on("click", function () {
        closeMenu($(this).parent());
    });

    // Invoked when user selects 'Move' in the 
    // context menu 
    $('#file-context-menu-move').on('click', function (e) {

        // Extract icon and file path from the parent of this element
        var iconPath = $(this).parent().attr('data-icon-path');
        var filePath = $(this).parent().attr('data-file-path');

        // Set the Thumbnail in the Move File Form
        setThumbnailImageInForm('#moveFileModal', filePath, iconPath);

        // and set the Name in the Move File Form
        setExistingFilePathInForm('#moveFileModal', filePath)

        // and finally show the modal to the user
        $('#moveFileModal').modal('show');
    });

    // Invoked when user selects 'Delete' in the 
    // context menu 
    $('#file-context-menu-delete').on('click', function (e) {

        // Extract icon and file path from the parent of this element
        var iconPath = $(this).parent().attr('data-icon-path');
        var filePath = $(this).parent().attr('data-file-path');

        // Set the Thumbnail in the Delete File Form
        setThumbnailImageInForm('#deleteFileModal', filePath, iconPath);

        // and set the Name in the Delete File Form
        setExistingFilePathInForm('#deleteFileModal', filePath)

        // and finally show the modal to the user
        $('#deleteFileModal').modal('show');
    });

    // Invoked when the text changes inside the Move Form input name
    // Resets the error message for invalid name
    $('#MoveFileForm_Name').bind('input', function () { 
        // hide error message
        hide($('#moveFileModal #errInvalidInput'));
    });

    // Attach is listener to the name field (MoveFileForm_Name) in 
    // the Move form. When user types name, we will set
    // the MoveFileForm_NewDirName field in the form
    $('#moveFileModal .modal-footer button[value="Move"]').on('click', function (e) {
        // Find file stored against the value typed in the box
        // and obtain its unique folder name
        var uniqueFolderName = getUniqueFolderFor($('#MoveFileForm_Name').val());

        // If we could find a unique folder name against the input name
        if (uniqueFolderName != "") {

            // hide error message
            hide($('#moveFileModal #errInvalidInput'));

            // indicate all good to caller
            return true;
        }
        else {

            // otherwise show error to the user
            show($('#moveFileModal #errInvalidInput'));

            // and indicate problem to caller
            return false;
        }
    });

    // Register Typeahead for the move file form's 
    // name field, so that text is predicted
    $('#MoveFileForm_Name').typeahead({
        hint: false,
        highlight: true,
        minLength: 1
    },
        {
            name: 'dataSrc',
            source: substringMatcher(dataSrc)
        });


    /*************************************************************************************
    *
    *                                  J A V A S C R I P T
    *                                  
    *                                         F O R    
    *                                         
    *                           A U D I O   C U S T O M I Z A T I O N
    *
    **************************************************************************************/

    // Displays the Pause Button in Audio controls
    var showPause = function (ref) {
        hide($(ref));
        show($(ref).siblings()[0]);
    }

    // Displays the Play Button in Audio controls
    var showPlay = function (ref) {
        hide($(ref));
        show($(ref).siblings()[0]);
    }

    // Handles click on 'play' button
    // on an audio file
    var handlePlay = function (event, thisRef) {

        // If some audio file was playing and not paused
        if ($('#player').attr('data-current-audio-id') != "") {
            // then first pause that
            // Logic: Since that audio clip is already playing so Pause button is currently displayed
            // over there. So send a reference to the function showPlay, so that it hides the reference 
            // passed and shows the sibiling (i.e. play button)
            showPlay(document.querySelector('#' + $('#player').attr('data-current-audio-id') + ' #pause'));
        }

        // Change audio value to relevant file
        $('#player').attr('src', $(thisRef).parent().attr('data-user-file'));

        // set in the audio player that we are playing this ID's audio
        $('#player').attr('data-current-audio-id', $(thisRef).parent().attr('id'));

        // and play the audio
        document.getElementById('player').play();

        // toggle buttons
        showPause($(thisRef));
    };


    // Handles click on 'pause' button
    // on an audio file
    var handlePause = function (event, thisRef) {

        // pause the audio as requested
        document.getElementById('player').pause();

        // toggle buttons
        showPlay($(thisRef));
    };

    // Invoked when user presses Play on the Audio file
    jQuery(document.body).on('click', 'a#play', function (event) {
        // handle via function
        handlePlay(event, this);
    });

    // Invoked when user presses Pause on the Audio file
    jQuery(document.body).on('click', 'a#pause', function (event) {

        // handle via function
        handlePause(event, this);
    });

    // When the audio completes playing, handle pause event
    $('#player').on('ended', function (event) {

        // handle via function
        showPlay(document.querySelector('#' + $('#player').attr('data-current-audio-id') + ' #pause')); 
    });


    /**********************************************************************
    *
    *                        J A V A S C R I P  T
    *                               F O R
    *                    H A M B U R G E R    M E N U 
    *
    **********************************************************************/
    
    // This is invoked when user clicks on 'Add New Topic'
    // from the Hamburger menu
    $('#topics-menu-add-new').on('click', function (e) {

        // Show the Topic name field in form
        show($('#addFilesModalCenter .modal-body .form-group:eq(0)'));

        // Change the title of the modal
        $('#addFilesModalCenter .modal-title').text("Add New Topic (with files)");

        // Set the topic name as blank
        $('#addFilesModalCenter .modal-body .form-group:eq(0) #UploadForm_Topic').val('');
    });

    // This is invoked when user clicks on 'Add Files'
    // from the Hamburger menu
    $('#add-files').on('click', function (e) {

        // Hide the Topic name field in form
        hide($('#addFilesModalCenter .modal-body .form-group:eq(0)'));

        // Set the topic name as the name of current topic
        $('#addFilesModalCenter .modal-body .form-group:eq(0) #UploadForm_Topic').val($('#current-topic').text());

        // Change the title of the modal
        $('#addFilesModalCenter .modal-title').text("Add Files");
    });

    // Invoked when the text changes inside the Upload Form input Topic
    // Resets the error message for already existing topic name
    $('#UploadForm_Topic').bind('input', function () {
        // hide error message
        hide($('#addFilesModalCenter #errInvalidInput'));
    });

    // This is invoked when the user clicks on 'Upload' button on the 
    // Add Files Form
    $('#addFilesModalCenter .modal-footer button[value="Upload"]').on('click', function (e) {

        // If the topic name is visible on screen, it means user can change its value, so we have 
        // to validate it
        if ($('#addFilesModalCenter .modal-body .form-group:eq(0) #UploadForm_Topic').is(":visible")) {

            // Get the new topic name which user entered
            var newTopicName = $('#addFilesModalCenter .modal-body .form-group:eq(0) #UploadForm_Topic').val();

            // Go over existing topics name
            for (var inx = 0; inx < $('#topics-menu .dropdown-item:not(#topics-menu-add-new) a').length; inx++) {

                // pick a topic name from existing list
                var existingTopicName = $($('#topics-menu .dropdown-item:not(#topics-menu-add-new) a')[inx]).text().trim();

                // if the two match
                if (newTopicName == existingTopicName) {

                    // show error message
                    show($('#addFilesModalCenter #errInvalidInput'));

                    return false;  // means topic name entered is exsiting
                }
            }
        }

        // means topic name entered is not exsiting
        return true;
    });

    /**********************************************************************
     * 
     *                        J A V A S C R I P  T 
     *                               F O R
     *                 M O B I L E     U I    T W E A K I N G
     * 
    **********************************************************************/

    //
    // Sets the height dynamically for below:
    // files container: in files table col 'files'
    // div: in files table col 'id'
    //
    var setHeightForFilesContainer = function () {

        // If we are on mobile device
        if (isMobileDevice()) {

            // get the divs which are present in col 'name'
            // and for each such div
            $('#filesTable .files-table-col-name-div').each(function (index, item) {

                // Get height of the div
                var itemHeight = $(item).height();

                // height shoud be set as minimum 70px
                if (itemHeight <= 70) {
                    itemHeight = 70;
                }

                // Get the existing height of files container
                var existingHeightOfFilesContainer = $('#filesTable .files-container:eq(' + index + ')').height();

                // and if its height is greater than the one we want
                if (existingHeightOfFilesContainer > itemHeight) {
                    // in that case set desired height of files container grid
                    $('#filesTable .files-container:eq(' + index + ')').height(itemHeight);
                }

                // and and set height of the 'id' column's div
                $('#filesTable .files-table-col-id-div:eq(' + index + ')').height(itemHeight);
            });
            
        }
    }.apply();


    /**********************************************************************
     * 
     *                        J A V A S C R I P  T 
     *                               F O R
     *            P A G E    L O A D    C O M P L E T I O N
     * 
    **********************************************************************/

    // Invoked when page loading is completed
    var onPageLoadComplete = function () {

        // If we have to show the add new topic modal
        if (getQueryParam("a") == "NewTopic") {
            // then do so
            $('#topics-menu-add-new').click();
            $('#addFilesModalCenter').modal('show');
        }

    }.apply();

});

