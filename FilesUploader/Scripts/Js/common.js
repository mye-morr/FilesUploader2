/*************************************************************************************
*
*                                   J A V A S C R I P T
*
*                                          F O R
*
*                    A P P L I C A T I O N     W I D E     U S A G E
*
**************************************************************************************/

$(function () {

    // types of menu
    window.USER_MENU = "userMenu";
    window.TOPICS_MENU = "topicsMenu";
    window.EVENT_CONTEXT_MENU = "eventContextMenu";
    window.FILE_CONTEXT_MENU = "fileContextMenu";

    // stores type of menu that is open
    window.OPEN_MENU_TYPE = undefined;

    /* -----------------------------------------------------------------------------------
    *                                Device Capability Check
    *-----------------------------------------------------------------------------------*/
    // Checks if the device is a mobile device
    window.isMobileDevice = function() {

        // If the max width of the screen is 961px
        if (window.matchMedia("(max-width: 961px)").matches) {
            // then we consider it as mobile device
            return true;
        }

        // else it is a desktop browser
        return false;
    };

    /* -----------------------------------------------------------------------------------
     *                                Show / Hide element
     *-----------------------------------------------------------------------------------*/

    // Hides an element
    window.hide = function(ref) {
        $(ref).removeClass('show');
        $(ref).addClass('hide');
    };

    // Displays an element
    window.show = function(ref) {
        $(ref).removeClass('hide');
        $(ref).addClass('show');
    };

    // Close the context menu
    window.closeMenu = function (ref) {
        $(ref).removeClass("show").hide();
    };

    // closes all menus
    window.closeMenus = function () {
        
        if (OPEN_MENU_TYPE != undefined) {
            
            // open menu type
            switch (OPEN_MENU_TYPE) {

                case FILE_CONTEXT_MENU: {
                    closeMenu("#file-context-menu"); // Invoked on right click on file icon
                    break;
                }

                case TOPICS_MENU: {
                    closeMenu("#topics-menu");      // invoked from Hamburger on Home/Index
                    break;
                }

                case USER_MENU: {
                    closeMenu("#user-menu");        // Invoked from User-name on Home/Index
                    break;
                }

                case EVENT_CONTEXT_MENU: {
                    closeMenu("#eventContextMenu")  // Invoked from Event-box on Home/Events
                    break;
                }

            }
        }

    };

    /* -----------------------------------------------------------------------------------
     *                           Read URL Query Parameters
     *-----------------------------------------------------------------------------------*/

    // Get a value of single query parameter
    window.getQueryParam = function (param) {

        // value placeholder
        var value = null;

        // get all query params
        var queryParams = getQueryParams();

        // If we got something, get it
        if (queryParams.length > 0) {
            value = queryParams[param];
        }

        // return wht we got
        return value;
    };

    // Reads query parameters from current URL
    window.getQueryParams = function () {

        var queryParams = [], hash;
        // Get all the query params
        var hashes = window.location.href.slice(window.location.href.indexOf('?') + 1).split('&');
        for (var inx = 0; inx < hashes.length; inx++) {
            // Split on equals
            hash = hashes[inx].split('=');
            // add to our list
            queryParams.push(hash[0]);
            // and assign value
            queryParams[hash[0]] = hash[1];
        }

        // return what we built
        return queryParams;
    }
});


$(document).ready(function () {

    /* -----------------------------------------------------------------------------------
     *                                Show / Hide element
     *-----------------------------------------------------------------------------------*/

    // Auto fade the alerts after '5' seconds
    $("div .alert").fadeTo(5000, 'slow').slideUp('fast', function () {
        $(this).slideUp('fast');
    });

    // Auto fade the alerts after '10' seconds
    $('.auto-dismissible-alert:not(".d-none")').fadeTo(10000, 'slow').slideUp('fast', function () {
        $(this).slideUp('slow');
    });

    // Closes the context menu when user clicks anywhere else 
    // in the page
    $(document.body).click(function () {

        // close any open menus
        closeMenus();
    });

    /* -----------------------------------------------------------------------------------
     *                            Feature: Hamburger in Navigation Bar
     *-----------------------------------------------------------------------------------*/

    //
    // This is hit when user clicks on hamburger
    // 
    $('.hamburger').on('click', function (e) {

        // first close any open menus
        closeMenus();

        // set menu type
        OPEN_MENU_TYPE = TOPICS_MENU;

        // co-ordinates to display the menu
        var top = e.pageY
        var left = e.pageX;

        // If this is a mobile device
        if (isMobileDevice()) {

            // Display a towards left on click co-ordinates
            left = 5;
        }
        else {

            // Display a little towards right on click co-ordinates
            left = 10;
        }

        // Display the menu 
        $("#topics-menu").css({
            display: "block",
            position: "absolute",
            top: "calc(3.5rem)",
            left: left
        }).addClass("show");

        // and block the browser's default right click menu
        return false;
    });

    /* -----------------------------------------------------------------------------------
     *                            Feature: UserName in Navigation Bar
     *-----------------------------------------------------------------------------------*/
    //
    // This is invoked when user clicks on username
    // 
    $('.user-name').on('click', function (e) {

        // first close any open menus
        closeMenus();

        // set menu type
        OPEN_MENU_TYPE = USER_MENU;

        // co-ordinates to display the menu
        var right = 0;

        // If this is a mobile device
        if (isMobileDevice()) {

            // Display litle away from right edge of screen on mobile
            right = 5;
        }
        else {

            // Display litle away from right edge of screen
            right = 10;
        }

        // Display the menu 
        $("#user-menu").css({
            display: "block",
            position: "fixed",
            top: "calc(3.5rem)",
            left: "auto",
            right: right
        }).addClass("show");

        // and block the browser's default right click menu
        return false;
    });
});