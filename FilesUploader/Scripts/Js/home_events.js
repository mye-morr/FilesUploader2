/*************************************************************************************
*
*                                   J A V A S C R I P T
*
*                                          F O R
*
*                                       HOME/EVENTS
*
**************************************************************************************/

$(document).ready(function () {

    /**************************************************************************************
    *
    *                             H E L P E R    F U N C T I O N S
    *                                   
    *                                          F O R
    *                                          
    *                                 G L O B A L     U S E 
    *
    **************************************************************************************/

    // Converts a string of given format to date
    var date = function (dt) {
        return new Date(moment(dt, 'DD-MM-YYYY h:mm:ss A').toDate());
    };

    // converts date to following string
    // 2020-11-07T08:30:00
    var dateToISO = function (date) {
        return moment(date).format('YYYY-MM-DD[T]HH:mm:ss').toString();
    };

    // adds hours to date
    Date.prototype.addHours = function (h) {
        this.setTime(this.getTime() + (h * 60 * 60 * 1000));
        return this;
    };

    // adds minutes to date
    Date.prototype.addMins = function (m) {
        this.setTime(this.getTime() + (m * 60 * 1000));
        return this;
    };

    // Calculates hash code of a string
    Object.defineProperty(String.prototype, 'hashCode', {
        value: function () {
            var hash = 0, i, chr;
            for (i = 0; i < this.length; i++) {
                chr = this.charCodeAt(i);
                hash = ((hash << 5) - hash) + chr;
                hash |= 0; // Convert to 32bit integer
            }
            return hash;
        }
    });

    // Enabled disables prev next buttons in calendar toolbar
    var togglePreNextButtons = function () {
        
        // get reference to pending actions list
        var pendingActionsList = $('form #pendingActions');

        if (pendingActionsList.children().length > 0) {
            $('.fc-header-toolbar .fc-next-button').attr('disabled', 'true');
            $('.fc-header-toolbar .fc-prev-button').attr('disabled', 'true');
        }
        else {
            $('.fc-header-toolbar .fc-next-button').removeAttr('disabled');
            $('.fc-header-toolbar .fc-prev-button').removeAttr('disabled');
        }
    };

    // Shows / Hides saving dialogs to user
    var toggleSaveDialogs = function() {
        // get reference to pending actions list
        var pendingActionsList = $('form #pendingActions');

        if (pendingActionsList.children().length > 0) {
            $('#unsavedChangesBarBig').removeClass('d-none');
            $('#unsavedChangesBarSmall').removeClass('d-none');
        }
        else {
            $('#unsavedChangesBarBig').addClass('d-none');
            $('#unsavedChangesBarSmall').addClass('d-none');
        }
    }

    // Get date in certain format
    // Format: 07-11-2020 11:09:57 AM
    var getDateStr = function (date) {
        return moment(date).format('DD-MM-YYYY hh:mm:ss A').toString();
    };

    // Finds difference between two dates in minutes
    var diffMins = function (date1, date2) {
        var md1 = moment(date1);
        var md2 = moment(date2);
        return Math.abs(md1.diff(md2, 'minutes'));
    }

    // Finds difference between two dates
    var diffHours = function (date1, date2) {

        var md1 = moment(date1);
        var md2 = moment(date2);
        return Math.abs(md1.diff(md2, 'hours'));
    }

    // Clears error fields for inputs in the parent
    var clearErrors = function (inputs) {
        // go over each input
        for (var inpInx = 0; inpInx < inputs.length; inpInx++) {
            // clear error field
            clearError(inputs[inpInx]);
        }
    };

    // clears error in field for input
    var clearError = function (element) {
        // Find the parent span where above error span is to be inserted
        var parentSpan = $(element).parent().find('span.error-field');

        // remove any existing error message
        parentSpan.children().remove();
    };

    // Shows the error message for a field
    var showError = function (element, errorMsg) {

        // create an error span
        var errorSpan = document.createElement("span");
        errorSpan.innerHTML = errorMsg;

        // Find the parent span where above error span is to be inserted
        var parentErrorSpan;
        if ($(element).parent().hasClass('input-group')) {
            // complex element
            parentErrorSpan = $(element).parent().parent().find('span.error-field')
        }
        else {
            // simple element
            parentErrorSpan = $(element).parent().find('span.error-field');
        }
        
        // First remove any existing error messages
        parentErrorSpan.children().remove();

        // and then append error span
        parentErrorSpan.append(errorSpan)
    };

    // Checks all inputs for null value
    var validateInputs = function (inputs, inputErrors) {

        // assume no error initially
        var hasError = false;

        // if we have something to validate, go further
        if (inputs != undefined || inputs != null && inputs.length > 0) {

            // clear any existing errors on the inputs
            clearErrors(inputs);

            // go over each input
            for (var inpInx = 0; inpInx < inputs.length; inpInx++) {
                //console.log(/^[\w\d\s]+[\(]{1}[\w\d\s]+[\)]{1}$/.test('m(Official)'));
                // if an input is empty
                if (inputs[inpInx].value == '') {
                    showError(inputs[inpInx], inputErrors[inpInx]);
                    hasError = true;
                }
            }

            // A name of an event must have category in brackets
            // Meeting with Dave (Official)
            if (inputs[0].value != null && inputs[0].value != '' && /^[\w\d\s]+[\(]{1}[\w\d\s]+[\)]{1}$/.test(inputs[0].value) == false) {
                showError(inputs[0], 'Name must contain category in single round brackets.');
                hasError = true;
            }

            // Minimum meeting time should be 1 minute
            if (inputs[1].value != null && inputs[1].value != '' && inputs[2].value + inputs[3].value < 1) {
                showError(inputs[1], 'Meeting cannot be less than a minute.');
            }

        }

        // inform caller that we have error
        return hasError;
    };

    // placeholer for fullcalender object
    var calendar = null;

    /*************************************************************************************
    *
    *                             H E L P E R    F U N C T I O N S
    *                                   
    *                                          F O R
    *                                          
    *                    D A Y    A T    A   G L A N C E    F E A T U R E
    *
    **************************************************************************************/

    // gets the id stored in class list of calendar event
    var getDataId = function (classList) {

        // placeholder for id
        var id;

        //Go over each class list to determine id
        for (var inx = 0; inx < classList.length; inx++) {
            if (classList[inx].startsWith('data-event')) {
                id = classList[inx].split('-')[2];
            }
        }

        return id;
    };

    // Sets title in calender to display date / day
    var setCalenderTitle = function (date) {
        // Friday, Nov 6, 2020
        $('.fc-toolbar-title').text(moment(date).format('dddd MMM D, YYYY'));
    };

    // returns diff in hrs and minutes
    var diffHrsMins = function (startStr, endStr) {
        // find difference in hours
        var diffHrs = diffHours(new Date(startStr), new Date(endStr));
        var diffMns = diffMins(new Date(startStr), new Date(endStr)) - diffHrs * 60;

        return [diffHrs, diffMns];
    };

    // Returns string indicating hours between two times
    var diffHrsMinsStr = function (startStr, endStr) {

        // find difference in hours and mins
        var dHrsMins = diffHrsMins(startStr, endStr);

        // return in string form
        return (dHrsMins[0] > 0 ? dHrsMins[0] + (dHrsMins[0] > 1 ? " hours " : " hour ") : "") + (dHrsMins[1] > 0 ? dHrsMins[1] + " minutes " : "");
    };

    // pads number with with leading zeros
    function pad(num, size=2) {
        num = num.toString();
        while (num.length < size) num = "0" + num;
        return num;
    }

    // returns hours in 12 hours format
    function twelveHrFormat(hours) {
        return hours > 12 ? hours - 12 : hours; 
    };

    // returns string AM / PM based on hours
    function ampm(hours) {
        return hours >= 12 ? 'PM' : 'AM';
    }

    // gets a time string in below form
    // HH:mm - HH:mm
    var getTimeStringForView = function (event) {
        return pad(twelveHrFormat(event.start.getHours())) + ":" + pad(event.start.getMinutes()) + " " + ampm(event.start.getHours()) + 
                ' - ' +
               pad(twelveHrFormat(event.end.getHours())) + ":" + pad(event.end.getMinutes()) + " " + ampm(event.end.getHours());
    };

    // Adds an event to day at a glance
    var addEventToDayAtAGlance = function (event) {

        // get reference to the DOM item where event is to be added
        var eventsOfDay = $('#eventsOfDay ul');

        // and add this event
        eventsOfDay.append('<li>' +
                             '<table class="w-100">' +
                                '<tr><td class="text-muted"><small>' + getTimeStringForView(event) + '</small></td>' +
                                    '<td class="text-muted text-right"><small>' + diffHrsMinsStr(event.startStr, event.endStr) + '</small></td></tr>' +
                                '<tr><td colspan="2">' + event.title + '</td></tr>' +
                             '</table>' +
                           '</li>');
    };

    // removes all li items from the day at a glance list
    var clearDayAtAGlance = function () {
        $('#eventsOfDay ul').empty();
    }

    // shows/hides the div which contains text that no events for the day
    var toggleNoEventsForDay = function (show) {

        // get reference to div
        var eventsOfDayNoEventsDiv = $('#eventsOfDay div');

        // and show the div
        if(show)
            eventsOfDayNoEventsDiv.removeClass('d-none');
        else
            eventsOfDayNoEventsDiv.addClass('d-none');
    }

    // Adds events to day at a glance section
    var populateDayAtAGlance = function (events) {

        // clear all items currently in ul list
        clearDayAtAGlance();

        // If we got no events
        if (!Array.isArray(events) || events.length == 0) {

            // show message to user on left side
            toggleNoEventsForDay(true);

            // don't move ahead
            return;
        }

        // hide message that we have no events
        toggleNoEventsForDay(false);

        // sort this array by start time
        events.sort(function (event1, event2) {
            return new Date(event1.startStr) - new Date(event2.startStr);
        });

        // go over each index
        for (var eventInx = 0; eventInx < events.length; eventInx++) {

            // and add this event to view
            addEventToDayAtAGlance(events[eventInx]);
        }
    }

    // removes all events from calendar
    var removeAllEventsFromCalendar = function () {

        // get all events
        var events = calendar.getEvents();

        // go over each index
        for (var eventInx = 0; eventInx < events.length; eventInx++) {
            // remove an event
            events[eventInx].remove();
        }
    };

    /*************************************************************************************
    *
    *                              E V E N T    H A N D L E R S
    *                                   
    *                                          F O R
    *                                          
    *                               F U L L     C A L E N D E R 
    *
    **************************************************************************************/

    //
    // Triggered when time slot is selected by user on the timeline
    //
    // Ref: https://fullcalendar.io/docs/select-callback
    //
    var onSelect = function (selectionInfo) {
        // show modal to user
        showAddEventModal(selectionInfo.startStr);
        calendar.unselect();
    };

    //
    // Triggered when event is clicked by user in the timeline
    //
    // Ref: https://fullcalendar.io/docs/eventClick
    //
    var onEventClick = function (eventClickInfo) {
        // show rename event modal
        showRenameEventModal(eventClickInfo.event.title, eventClickInfo.event.startStr, eventClickInfo.event.endStr, eventClickInfo.event.id);
    };

    //
    // Triggered when event is dragged / dropped to new time slot in timeline
    //
    // Ref: https://fullcalendar.io/docs/eventDrop
    //
    var onEventDrop = function (eventDropInfo) {

        // process this event
        doProcessEvent(EVENT_ACTION_RESCHEDULE, eventDropInfo.event);
    };

    //
    // Triggered when event is resized to increase / decrease time slot
    //
    // Ref: https://fullcalendar.io/docs/eventResize
    //
    var onEventResize = function (eventResizeInfo) {

        // process this event
        doProcessEvent(EVENT_ACTION_RESCHEDULE, eventResizeInfo.event);
    };

    //
    // Triggered when previous (<), next(>) buttons are clicked on top title bar
    //
    // Ref: https://fullcalendar.io/docs/datesSet
    //
    var onDatesSet = function (start) {

        // set calender title as date / day
        setCalenderTitle(start);

        // get all events in calendar
        var events = calendar.getEvents(); 

        // list which holds all events of current day
        var eventsOfDay = [];

        // go over each index
        for (var eventInx = 0; eventInx < events.length; eventInx++) {

            // get an event
            var event = events[eventInx];

            // if event belongs to current date
            if (start.getDate() == event.start.getDate() &&
                start.getMonth() == event.start.getMonth() && 
                start.getFullYear() == event.start.getFullYear()) {

                // add it to our list
                eventsOfDay.push(event);
            }
        }

        // pass to function to populate this into view
        populateDayAtAGlance(eventsOfDay);

        // if there are any events for this day
        if (eventsOfDay.length > 0) {

            // find out scroll to time
            var scrollTime = moment(eventsOfDay[0].startStr).subtract(1, 'hours').format("HH") + ":00:00";

            // scroll calender to first event minus 1 hour
            calendar.scrollToTime(scrollTime)
        }
    };

    //
    // This is hit when user right clicks on an event in timeline
    //
    jQuery(document.body).on('contextmenu', '.has-menu', function (e) {

        // prevent default browser menu from opening
        e.preventDefault();

        // Get class list on this item
        var classList = $(this).attr('class').split(/\s+/);

        // find out the event which is clicked
        var event = calendar.getEventById(getDataId(classList));

        // prepare modal for recategorize
        prepareRecategorizeEventModal(event.title, event.startStr, event.endStr, event.id);
        // prepare modal for delete
        prepareDeleteModelToShow(event.title, event.id);

        // show context menu
        showContextMenu(e);

    }).on("click", function () {
        // nothing to do
    });

    // Gets events from the server
    var onGetEvents = function () {
        return document.baseURI + '/Home/GetEvents';
    };

    /*************************************************************************************
    *
    *                               F U L L     C A L E N D E R 
    *                               
    *                               I N I T I A L I Z A T I O N
    *
    **************************************************************************************/

    var onEventMount = function (arg, createElement) {
        $(arg.el).addTouch();
    };

    // Initializes Calender
    var initializeCalendar = function () {

        // scroll at this time at initial view
        var scrollTime = moment().subtract(1, 'hours').format("HH") + ":00:00";
        
        // get calender div
        var calendarEl = document.getElementById('calendar');
        
        // Initialize calender
        calendar = new FullCalendar.Calendar(calendarEl, {
            headerToolbar: {
                start: 'prev',
                center: 'title',
                end: 'next'
            },
            // Function to returns events for calendar
            events: onGetEvents(),
            // Triggered when events are set
            eventsSet   : function (events)             { onDatesSet(calendar.getDate()) },
            // Triggered when time slot is selected
            select      : function (selectionInfo)      { onSelect(selectionInfo) },
            // Triggered whe event is clicked
            eventClick  : function (eventClickInfo)     { onEventClick(eventClickInfo) },
            // Triggered when event is dragged / dropped to new time slot
            eventDrop   : function (eventDropInfo)      { onEventDrop(eventDropInfo) },
            // Triggered when event is resized to increase time slot
            eventResize : function (eventResizeInfo)    { onEventResize(eventResizeInfo) },
            // Triggered when prev, next buttons are clicked
            datesSet    : function (dateInfo)           { onDatesSet(dateInfo.start); },
            initialView : 'timeGridDay',
            selectable  : true,
            selectLongPressDelay: 100,
            editable    : true,
            nowIndicator: true,
            scrollTime  : scrollTime
        });

        // and finally render
        calendar.render(); 

        // Hide parts not requried in UI
        $('.fc-scrollgrid-sync-table').hide();
        $('.fc-scrollgrid-section-header').hide();
        $('.fc-timegrid-divider').hide();

    }.apply();

    /*************************************************************************************
    *
    *                           MENU FOR RECATEGORIZE / DELETE EVENT
    *
    **************************************************************************************/

    // different menu options
    var MENU_ITEM_DELETE = "Delete";
    var MENU_ITEM_RECATEGORIZE = "Recategorize";

    //
    // This is hit when user right clicks on an event
    //
    var showContextMenu = function (e) {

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
        $("#eventContextMenu").css({
            display: "block",
            top: top,
            left: left
        }).addClass("show");

        // and block the browser's default right click menu
        return false;
    };

    // Close context menu when user clicks on menu item
    $("#eventContextMenu a").on("click", function () {
        $(this).parent().hide();

        // handle based on menu item type
        switch ($(this).text().trim()) {
            case MENU_ITEM_DELETE: showDeleteModal(); break;
            case MENU_ITEM_RECATEGORIZE:
                showRecategorizeEventModal();
                break;
        }
    });

    /*************************************************************************************
    *
    *                          MODAL FOR ADD / RENAME / DELETE EVENT
    *
    **************************************************************************************/

    var MODAL_TITLE_ADD_EVENT           = 'Add New Event';
    var MODAL_TITLE_RENAME_EVENT        = 'Rename Event';
    var MODAL_TITLE_RECATEGORIZE_EVENT  = 'Recategorize Event';
    var MODAL_BTN_ADD_TO_CALENDAR       = 'Add to Calendar';
    var MODAL_BTN_RENAME                = 'Rename';
    var MODAL_BTN_RECATEGORIZE          = 'Recategorize';
    var MODAL_BTN_DELETE                = 'Delete';
    var NEW_EVENT_ID_PREFIX             = "N";

    // generates ID for new events
    var newId = function (inx) {
        return NEW_EVENT_ID_PREFIX + inx;
    }

    // Populates various values in delete modal, but doesn't show
    var prepareDeleteModelToShow = function (title, eventId) {
        // set event title in modal
        $('#deleteEventModal .modal-body span.font-weight-bold').html(title);

        // set event id in modal
        $('#deleteEventModal .modal-body #delEventId').val(eventId);
    };

    // Shows delete modal on screen
    var showDeleteModal = function () {
        $('#deleteEventModal').modal('show');
    };

    // Populates various values in add/rename modal, but doesn't show
    var prepareAddRenameModelToShow = function (modalTitle, title, date, hrs, min, eventId, readonlyTitle, readonlyDateTime, btnTxt) {
        // get all inputs in the modal
        var inputs = $('#addNewEventModal input.requires-validation');

        // clear any existing errors on the inputs
        clearErrors(inputs);

        // go over each input
        for (var inpInx = 0; inpInx < inputs.length; inpInx++) {
            // clear error field
            clearError(inputs[inpInx]);
            // clear input field
            inputs[inpInx].value = '';
        }

        // clear hidden input fields
        $('#addNewEventModal .modal-title').html(modalTitle);

        // Set modal title
        $('#addNewEventModal #eventName').val(title);

        // Set Event name Field
        if (title != null) {
            $('#addNewEventModal #eventName').val(title);
        }

        // Set Date Field
        if (date != null) {
            $('#addNewEventModal #eventDate').val(date);
            // Calender module shown in modal
            $('#date-picker').datetimepicker({
                format: 'DD-MM-YYYY h:mm:ss A',
                useCurrent: false,
                defaultDate: moment(date, 'DD-MM-YYYY hh:mm:ss A').toDate(),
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
        }

        // Set Hour Field
        if (hrs != null) {
            $('#addNewEventModal #eventHrs').val(hrs);
        }

        // Set Minutes Field
        if (min != null) {
            $('#addNewEventModal #eventMins').val(min);
        }

        // Set event Id
        if (eventId != null) {
            $('#addNewEventModal #eventId').val(eventId);
        }

        // Set title to readonly if true
        $('#addNewEventModal #eventName').attr("readonly", readonlyTitle);
        // Set date time to readonly if true
        $('#addNewEventModal #eventDate').attr("readonly", readonlyDateTime);
        $('#addNewEventModal #eventHrs').attr("readonly", readonlyDateTime);
        $('#addNewEventModal #eventMins').attr("readonly", readonlyDateTime);

        // rename button
        $('#addNewEventModal .modal-footer button.btn-primary span').html(btnTxt);
    };

    // Prepares rename event modal
    var prepareRecategorizeEventModal = function (title, startStr, endStr, eventId) {

        // find hours and minutes of meeting
        var hrsMins = diffHrsMins(startStr, endStr);

        // show modal
        _showAddEventModal(true, false, MODAL_TITLE_RECATEGORIZE_EVENT, title, getDateStr(new Date(startStr)), hrsMins[0], hrsMins[1], eventId, false, true, MODAL_BTN_RECATEGORIZE);
    };

    // Show pre-prepared rename event modal
    var showRecategorizeEventModal = function () {

        // show the modal
        _showAddEventModal(false, true);
    };

    // Shows rename event modal
    var showRenameEventModal = function (title, startStr, endStr, eventId) {

        // find hours and minutes of meeting
        var hrsMins = diffHrsMins(startStr, endStr);

        // show modal
        _showAddEventModal(true, true, MODAL_TITLE_RENAME_EVENT, title, getDateStr(new Date(startStr)), hrsMins[0], hrsMins[1], eventId, false, true, MODAL_BTN_RENAME);
    };

    // Shows add event modal
    var showAddEventModal = function (dateStr) {

        // show modal
        _showAddEventModal(true, true, MODAL_TITLE_ADD_EVENT, '', getDateStr(new Date(dateStr)), 1, 0, null, false, false, MODAL_BTN_ADD_TO_CALENDAR);
    };

    // Shows modal on screen
    var _showAddEventModal = function (prepare, show, modalTitle, title, date, hrs, min, eventId, readonlyTitle, readonlyDateTime, btnTxt) {

        // populate values
        if (prepare)
            prepareAddRenameModelToShow(modalTitle, title, date, hrs, min, eventId, readonlyTitle, readonlyDateTime, btnTxt);

        // finally show modal on screen
        if(show)
            $('#addNewEventModal').modal('show');
    };

    /*************************************************************************************
    *
    *             FUNCTIONS FOR PERFORMING FULL CALENDAR ACTIONS LIKE ADD EVENT
    *
    **************************************************************************************/

    // Adds event to full calendar timeline
    var fcAddEvent = function (eventId, eventName, eventStartDateTimeStr, eventEndDateTimeStr) {

        // add to calendar
        var event = calendar.addEvent({
            id: eventId,
            title: eventName,
            start: eventStartDateTimeStr,
            end: eventEndDateTimeStr,
            classNames: ['has-menu', 'data-event-' + eventId]
        });
    };

    // deletes an event from full calendar timeline
    var fcDeleteEvent = function (eventId) {
        // get existing event from calendar
        var event = calendar.getEventById(eventId);

        // and remove from calendar
        event.remove();
    };

    // Renames an event already present in full calendar timeline
    var fcRenameEvent = function (eventId, newName) {

        // get existing event from calendar
        var event = calendar.getEventById(eventId);

        // and set new title
        event.setProp('title', newName);
    };

    /*************************************************************************************
    *
    *                           EVENT HANDLERS FOR MODAL BUTTONS
    *
    **************************************************************************************/

    // Possible actions in event
    var EVENT_ACTION_ADD        = "Add";
    var EVENT_ACTION_RENAME     = "Rename";
    var EVENT_ACTION_DELETE     = "Delete";
    var EVENT_ACTION_RESCHEDULE = "Reschedule";

    // names of element
    var LIST_ITEM_ID                = "Id";
    var LIST_ITEM_NAME              = "Name";
    var LIST_ITEM_START_DATE_TIME   = "StartDateTime";
    var LIST_ITEM_DURATION_HRS      = "DurationHours";
    var LIST_ITEM_DURATION_MINS     = "DurationMins";
    var LIST_ITEM_ACTION            = "Action";

    // Button names
    var BTN_SUBMIT_CHANGES          = "Submit";
    var BTN_DISCARD_CHANGES         = "Discard";


    // returns name of html element which is to be set
    var getName = function (inx, name) {
        return "[" + inx + "]." + name;
    };

    // gets an new element with given name value
    var getElement = function (name, value) {

        // create new element
        var input = document.createElement('input');
        input.type = "text";
        input.id = name;
        input.name = name;
        input.value = value;

        // return what we created
        return input;
    };

    // Deletes an event with Id from pending list
    var _deleteFromPendingList = function (eventId) {
        // remove from the list
        $('form #pendingActions #' + eventId).remove();

    };

    // Checks if the event is a newly created 
    // A event is a new event if it's ID begins with 'N'
    var isNewEvent = function (eventId) {
        return eventId.startsWith(NEW_EVENT_ID_PREFIX);
    };

    // Adds an event to pending list
    var _addEventToPendingList = function (action, eventId, eventName, eventStartDateTime, eventDurationHrs, eventDurationMins) {

        // get reference to pending actions list
        var pendingActionsList = $('form #pendingActions');

        // get existing chilren count in the list
        var elementInx = pendingActionsList.children().length;

        // create div in which event will be added
        var div = document.createElement('div');

        // perform based on action
        switch (action) {
            case EVENT_ACTION_ADD: {

                // assign id to div
                div.id = eventId == null ? newId(elementInx) : eventId;

                // add elements to div
                div.appendChild(getElement(getName(elementInx, LIST_ITEM_NAME), eventName));
                div.appendChild(getElement(getName(elementInx, LIST_ITEM_START_DATE_TIME), eventStartDateTime));
                div.appendChild(getElement(getName(elementInx, LIST_ITEM_DURATION_HRS), eventDurationHrs));
                div.appendChild(getElement(getName(elementInx, LIST_ITEM_DURATION_MINS), eventDurationMins));
                div.appendChild(getElement(getName(elementInx, LIST_ITEM_ACTION), EVENT_ACTION_ADD));

                break;
            }
            case EVENT_ACTION_RENAME: {

                // assign id to div
                div.id = eventId;

                // add elements to div
                div.appendChild(getElement(getName(elementInx, LIST_ITEM_ID), eventId));
                div.appendChild(getElement(getName(elementInx, LIST_ITEM_NAME), eventName));
                div.appendChild(getElement(getName(elementInx, LIST_ITEM_START_DATE_TIME), eventStartDateTime));
                div.appendChild(getElement(getName(elementInx, LIST_ITEM_DURATION_HRS), eventDurationHrs));
                div.appendChild(getElement(getName(elementInx, LIST_ITEM_DURATION_MINS), eventDurationMins));
                div.appendChild(getElement(getName(elementInx, LIST_ITEM_ACTION), EVENT_ACTION_RENAME));

                break;
            }
            case EVENT_ACTION_RESCHEDULE: {

                // assign id to div
                div.id = eventId;

                // add elements to div
                div.appendChild(getElement(getName(elementInx, LIST_ITEM_ID), eventId));
                div.appendChild(getElement(getName(elementInx, LIST_ITEM_NAME), eventName));
                div.appendChild(getElement(getName(elementInx, LIST_ITEM_START_DATE_TIME), eventStartDateTime));
                div.appendChild(getElement(getName(elementInx, LIST_ITEM_DURATION_HRS), eventDurationHrs));
                div.appendChild(getElement(getName(elementInx, LIST_ITEM_DURATION_MINS), eventDurationMins));
                div.appendChild(getElement(getName(elementInx, LIST_ITEM_ACTION), EVENT_ACTION_RESCHEDULE));

                break;
            }
            case EVENT_ACTION_DELETE: {

                // assign id to div
                div.id = eventId;

                // add elements to div
                div.appendChild(getElement(getName(elementInx, LIST_ITEM_ID), eventId));
                div.appendChild(getElement(getName(elementInx, LIST_ITEM_ACTION), EVENT_ACTION_DELETE));

                break;
            }
        }

        // add this div to list
        pendingActionsList.append(div);

        // return id of the div
        return div.id;
    };

    // Adds an event to be deleted to pending list
    var addDeleteEventToPendingList = function (eventId) {
        _addEventToPendingList(EVENT_ACTION_DELETE, eventId);
    };

    // Adds event to be renamed to pending list
    var addRenameEventToPendingList = function (eventId, newName, eventStartDateTime, eventDurationHrs, eventDurationMins) {
        _addEventToPendingList(EVENT_ACTION_RENAME, eventId, newName, eventStartDateTime, eventDurationHrs, eventDurationMins);
    };

    // Adds event to be added to pending list
    var addNewEventToPendingList = function (eventName, eventStartDateTime, eventDurationHrs, eventDurationMins) {
        return _addEventToPendingList(EVENT_ACTION_ADD, null, eventName, eventStartDateTime, eventDurationHrs, eventDurationMins);
    };

    // Adds event to be reschedules to pending list
    var addRescheduleEventToPendingList = function (eventId, eventName, eventStartDateTime, eventDurationHrs, eventDurationMins) {
        return  _addEventToPendingList(EVENT_ACTION_RESCHEDULE, eventId, eventName, eventStartDateTime, eventDurationHrs, eventDurationMins);
    };

    // 
    // Event handler for button on Add New Event Modal for buttons 
    // 'Add to Calender' / 'Rename' / 'Recategorize'
    //
    $('.modal-footer button.btn-primary').on('click', function (e) {

        // process event via handler by sending button text which caused this event
        doProcessEvent($(this).text().trim(), null, this);
    });

    // 
    // Event handler for button Submit on the save changes dialog
    // Submit Changes / Disard
    //
    $('.save-changes-dialog button').on('click', function (e) {

        // process event via handler by sending button text which caused this event
        doProcessEvent($(this).text().trim(), null, null);
    });

    // Processes and event
    var doProcessEvent = function (eventType, event, thisRef) {

        // assume processing will happen
        var couldProcess = true;

        // perform action depending upon the event type
        switch (eventType) {

            case MODAL_BTN_ADD_TO_CALENDAR  : couldProcess = handleAddNewEvent();          break;
            case MODAL_BTN_RECATEGORIZE     :
            case MODAL_BTN_RENAME           : couldProcess = handleRenameEvent();          break;
            case MODAL_BTN_DELETE           : couldProcess = handleDeleteEvent();          break;
            case EVENT_ACTION_RESCHEDULE    : couldProcess = handleRescheduleEvent(event); break;
            case BTN_SUBMIT_CHANGES         : couldProcess = handleSubmitChanges();        break;
            case BTN_DISCARD_CHANGES        : couldProcess = handleDiscardChanges();       break;
        }

        // if we couldprocess the event, do things further
        if (couldProcess) {

            // show / hide dialog for user to save things
            toggleSaveDialogs();

            // toggle prev next buttons
            togglePreNextButtons();

            // hide the modal
            $(thisRef).parentsUntil('div.modal').parent().modal('hide');

            // update day at a glance
            onDatesSet(calendar.getDate());
        }
    };

    //
    // Event handler for add new event
    //
    var handleAddNewEvent = function () {

        // placeholer for all input errors
        var inputErrors = [
            "Please provide event name",
            "Please provde Date/Time",
            "*",
            "*"
        ];

        // get all inputs in the modal
        var inputs = $('#addNewEventModal input.requires-validation');

        // validate inputs
        var hasError = validateInputs(inputs, inputErrors);

        // if we have error, don't go further
        if (hasError)
            return false; // indicate we could not process

        // Now that things are validated, pick the things we need
        var eventName           = $('#addNewEventModal #eventName').val();
        var eventStartDateTime  = $('#addNewEventModal #eventDate').val();
        var eventDurationHrs    = $('#addNewEventModal #eventHrs').val();
        var eventDurationMins   = $('#addNewEventModal #eventMins').val();

        var eventStartDateTimeDt    = date(eventStartDateTime);
        var eventStartDateTimeStr   = dateToISO(eventStartDateTimeDt);
        var eventEndDateTimeStr     = dateToISO(eventStartDateTimeDt.addHours(eventDurationHrs).addMins(eventDurationMins));

        // add it as pending action to be sent to server on submit button
        var eventId = addNewEventToPendingList(eventName, eventStartDateTime, eventDurationHrs, eventDurationMins);

        // Add event to full calendar
        fcAddEvent(eventId, eventName, eventStartDateTimeStr, eventEndDateTimeStr);

        // all good
        return true;
    };

    //
    // Event handler for rename / recategorize event
    //
    var handleRenameEvent = function () {

        // placeholer for all input errors
        var inputErrors = [
            "Please provide event name",
            "Please provde Date/Time",
            "*",
            "*"
        ];

        // get all inputs in the modal
        var inputs = $('#addNewEventModal input.requires-validation');

        // validate inputs
        var hasError = validateInputs(inputs, inputErrors);

        // if we have error, don't go further
        if (hasError)
            return false; // indicate we could not process

        // Now that things are validated, pick the things we need
        var eventId             = $('#addNewEventModal #eventId').val();
        var eventName           = $('#addNewEventModal #eventName').val();
        var eventStartDateTime  = $('#addNewEventModal #eventDate').val();
        var eventDurationHrs    = $('#addNewEventModal #eventHrs').val();
        var eventDurationMins   = $('#addNewEventModal #eventMins').val();

        // delete existing pending action
        _deleteFromPendingList(eventId);

        // If event is new one
        if (isNewEvent(eventId)) {

            // delete from calendar
            fcDeleteEvent(eventId);

            // and treat as add new event
            handleAddNewEvent();
        }
        else {

            // Rename event in full calendar
            fcRenameEvent(eventId, eventName);

            // add it as pending action to be sent to server on submit button
            addRenameEventToPendingList(eventId, eventName, eventStartDateTime, eventDurationHrs, eventDurationMins);
        }

        // all good
        return true;
    };

    //
    // Event handler for reschedule event
    //
    var handleRescheduleEvent = function (event) {

        // Now that things are validated, pick the things we need
        var eventId = event.id;
        var eventName = event.title;
        var eventStartDateTime = getDateStr(new Date(event.startStr));

        // find difference in hours
        var diffHrs = diffHours(new Date(event.startStr), new Date(event.endStr));

        // calculate hrs and minutes
        var eventDurationHrs = Math.floor(diffHrs);
        var eventDurationMins = diffMins(new Date(event.startStr), new Date(event.endStr)) - eventDurationHrs*60; //Math.ceil((diffHrs - eventDurationHrs) * 60);

        var eventStartDateTimeDt    = date(eventStartDateTime);
        var eventStartDateTimeStr   = dateToISO(eventStartDateTimeDt);
        var eventEndDateTimeStr     = dateToISO(eventStartDateTimeDt.addHours(eventDurationHrs).addMins(eventDurationMins));

        // delete existing pending action
        _deleteFromPendingList(eventId);

        // If event is new one i.e recently added but 
        // not committed to database
        if (isNewEvent(eventId)) {

            // delete from pending actions
            fcDeleteEvent(eventId);

            // add it as pending action to be sent to server on submit button
            eventId = addNewEventToPendingList(eventName, eventStartDateTime, eventDurationHrs, eventDurationMins);

            // Add event to full calendar
            fcAddEvent(eventId, eventName, eventStartDateTimeStr, eventEndDateTimeStr);
        }
        else {

            // otherwise add for rescheduling
            addRescheduleEventToPendingList(eventId, eventName, eventStartDateTime, eventDurationHrs, eventDurationMins);
        }

        // all good
        return true;
    };

    //
    // Event handler for delete event
    //
    var handleDeleteEvent = function () {

        // Pick the things we need
        var eventId = $('#deleteEventModal #delEventId').val();

        // Delete event from full calendar
        fcDeleteEvent(eventId);

        // delete existing pending action
        _deleteFromPendingList(eventId);

        // If event is not new one
        if (!isNewEvent(eventId)) {

            // add it as pending action to be sent to server on submit button
            addDeleteEventToPendingList(eventId);
        }

        // all good
        return true;
    };

    //
    // Event handler for submitting changes to server
    //
    var handleSubmitChanges = function () {
        // submit the form
        //document.getElementsByTagName("form").submit();
        $('form').submit();

        // all good
        return true;
    };

    //
    // Event handler for discard pending changes
    //
    var handleDiscardChanges = function () {

        // discard all saved changes
        document.getElementById("pendingActions").innerHTML = '';

        // remove all events
        removeAllEventsFromCalendar();

        // refresh the page
        calendar.refetchEvents();

        // toggle save dialog
        toggleSaveDialogs();

        // toggle prev next buttons
        togglePreNextButtons();

        // toggle no events dialog
        toggleNoEventsForDay();

        // all good
        return true;
    };


    // Invoked on clicking arrow in front of Day at a glance
    $('.toggle-day-events').click(function () {

        // Hide events
        if ($(this).hasClass('fa-angle-up')) {
            $(this).removeClass('fa-angle-up');
            $(this).addClass('fa-angle-down');
            $('#eventsOfDay').hide();
        }
        else {
            // Show events
            $('#eventsOfDay').show();
            $(this).removeClass('fa-angle-down');
            $(this).addClass('fa-angle-up');
        }
    });
});