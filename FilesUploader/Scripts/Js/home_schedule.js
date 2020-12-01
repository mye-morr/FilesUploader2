/*************************************************************************************
*
*                                   J A V A S C R I P T
*
*                                          F O R
*
*                                       HOME/SCHEDULE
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
                // if an input is empty
                if (inputs[inpInx].value == '') {
                    showError(inputs[inpInx], inputErrors[inpInx]);
                    hasError = true;
                }
            }

            /*
             * Commented as Category is optional on UI
            // A name of an event must have category in brackets
            // Meeting with Dave (Official)
            if (inputs[0].value != null && inputs[0].value != '' && /^[\w\d\s]+[\(]{1}[\w\d\s]+[\)]{1}$/.test(inputs[0].value) == false) {
                showError(inputs[0], 'Name must contain category in single round brackets.');
                hasError = true;
            }
            */

            // Minimum meeting time should be 1 minute atleast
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
            if (classList[inx].startsWith('data-schedule')) {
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

    // checks if two dates match in terms of date, month, year
    function datesMatch(dt1, dt2) {
        return dt1.getDate() == dt2.getDate() &&
               dt1.getMonth() == dt2.getMonth() &&
               dt1.getYear() == dt2.getYear();
    }

    // gets a time string in below form
    // HH:mm - HH:mm
    var getTimeStringForView = function (event) {
        return pad(twelveHrFormat(event.start.getHours())) + ":" + pad(event.start.getMinutes()) + " " + ampm(event.start.getHours()) + 
                ' - ' +
               pad(twelveHrFormat(event.end.getHours())) + ":" + pad(event.end.getMinutes()) + " " + ampm(event.end.getHours());
    };

    // Adds an event to planned eventsx
    var addEventToPlannedEvents = function (event) {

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
    var clearLoggedEvents = function () {
        $('#eventsOfDay ul').empty();
    }

    // shows/hides the div which contains text that no logged events for the day
    var toggleNoLoggedEventsForDay = function (show) {

        // get reference to div
        var eventsOfDayNoEventsDiv = $('#eventsOfDay div');

        // and show the div
        if(show)
            eventsOfDayNoEventsDiv.removeClass('d-none');
        else
            eventsOfDayNoEventsDiv.addClass('d-none');
    }

    // Adds events to logged events section
    var populateLoggedEvents = function (events) {

        // clear all items currently in ul list
        clearLoggedEvents();

        // If we got no events
        if (!Array.isArray(events) || events.length == 0) {

            // show message to user on left side
            toggleNoLoggedEventsForDay(true);

            // don't move ahead
            return;
        }

        // hide message that we have no events
        toggleNoLoggedEventsForDay(false);

        // sort this array by start time
        events.sort(function (event1, event2) {
            return new Date(event1.startStr) - new Date(event2.startStr);
        });

        // go over each index
        for (var eventInx = 0; eventInx < events.length; eventInx++) {

            // and add this event to view
            addEventToPlannedEvents(events[eventInx]);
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

        // process this event
        doProcessEvent(EVENT_ACTION_ADD, null, [selectionInfo.startStr, null]);
        calendar.unselect();
    };

    //
    // Triggered when event is clicked by user in the timeline
    //
    // Ref: https://fullcalendar.io/docs/eventClick
    //
    var onEventClick = function (eventClickInfo) {
        hideRenameBox();  // hide any old rename box in other event
        showRenameEventBox(eventClickInfo.event);
    };

    //
    // Triggered when event is dragged / dropped to new time slot in timeline
    //
    // Ref: https://fullcalendar.io/docs/eventDrop
    //
    var onEventDrop = function (eventDropInfo) {

        // process this event
        doProcessEvent(EVENT_ACTION_RESCHEDULE, eventDropInfo.event, eventDropInfo.event.title);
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

        // Fetch events
        getEvents('/Home/GetEvents', calendar.getDate())
            .then(response => response.text())
            .then(function (responseText) {
                if (responseText != '')
                    return JSON.parse(responseText);
                else
                    return null;
            })
            .then(function (eventsOfDay) {

                // palceholder for events to be populated
                var eventsToPopulate = null;

                // if we got events
                if (eventsOfDay != null) {

                    // create an array
                    eventsToPopulate = [];

                    // go over each index
                    for (var eventInx = 0; eventInx < eventsOfDay.length; eventInx++) {
                        // set date object in event
                        eventsOfDay[eventInx].start = moment(eventsOfDay[eventInx].start).toDate();
                        eventsOfDay[eventInx].end = moment(eventsOfDay[eventInx].end).toDate();

                        // Add events to our list, if it is within today
                        if (datesMatch(calendar.getDate(), eventsOfDay[eventInx].start)) {
                            eventsToPopulate.push(eventsOfDay[eventInx]);
                        }
                    }   
                }

                // pass to function to populate this into view
                populateLoggedEvents(eventsToPopulate);
            });

        // store current date in form for resetting view after POSTs
        $('form #currentDate').val(calendar.getDate().toISOString());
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

        // set event id in temp space
        $('#tempEventId').val(event.id);

        // show context menu
        showContextMenu(e);

    }).on("click", function () {
        // nothing to do
    });

    // Gets schedule from the server
    var onGetSchedule = function () {
        return document.baseURI + '/Home/GetSchedule';
    };

    // Fetches user's events from the user
    var getEvents = function (url, date) {
        // fetch from server
        return fetch(document.baseURI + url + '?start=' + date.toDateString(), {
            method: "GET"
        });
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
            events: onGetSchedule(),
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
            scrollTime  : scrollTime,
            slotDuration: '00:30:00',
            initialDate : new Date($('form #currentDate').val())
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

        // get event id from temp saved area
        var eventId = $('#tempEventId').val();

        // handle based on menu item type
        switch ($(this).text().trim()) {
            case MENU_ITEM_DELETE: doProcessEvent(EVENT_ACTION_DELETE, null, eventId); break;
            case MENU_ITEM_RECATEGORIZE:
                hideRenameBox(); // hide rename box in any other event
                showRenameEventBox(calendar.getEventById(eventId));
                break;
        }
    });

    var NEW_EVENT_ID_PREFIX = "N";

    // generates ID for new events
    var newId = function (inx) {
        return NEW_EVENT_ID_PREFIX + inx;
    }

    // Hides event rename box
    window.hideRenameBox = function () {

        var element = $('.fc-event-title-container input').parentsUntil('.has-menu').parent()[0];
        if (element != undefined) {

            // get Id of the event
            var eventId = getDataId($('.fc-event-title-container input').parentsUntil('.has-menu').parent()[0].classList);

            // get existing event from calendar
            var event = calendar.getEventById(eventId);

            event.setProp('title', event.title);
            $($('.fc-event-title-container input')).parentsUntil('.fc-event-title-container').html('');
        }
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
            classNames: ['has-menu', 'data-schedule-' + eventId]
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

        // reset the pending list Ids based on index
        resetPendingListIds();
    };

    // Reorders elements in the pending list to match the 
    // Ids with indexes
    var resetPendingListIds = function () {

        // get divs in pending list
        var divs = $('#pendingActions div');

        // go over each div
        for (var divInx = 0; divInx < divs.length; divInx++) {

            // get all inputs in this div
            var inputs = $('#pendingActions #' + divs[divInx].id + ' input');

            // go over each input
            for (var inx = 0; inx < inputs.length; inx++) {
                // get id of this element
                var inpId = inputs[inx].id;
                inputs[inx].id = '[' + divInx + ']' + inpId.substring(inpId.indexOf('.'));
                inputs[inx].name = inputs[inx].id;
            }
        }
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

    // Adds event to be rescheduled to pending list
    var addRescheduleEventToPendingList = function (eventId, name, eventStartDateTime, eventDurationHrs, eventDurationMins) {
        _addEventToPendingList(EVENT_ACTION_RENAME, eventId, name, eventStartDateTime, eventDurationHrs, eventDurationMins);
    };

    // Adds event to be renamed to pending list
    var addRenameEventToPendingList = function (eventId, newName, eventStartDateTime, eventDurationHrs, eventDurationMins) {
        _addEventToPendingList(EVENT_ACTION_RENAME, eventId, newName, eventStartDateTime, eventDurationHrs, eventDurationMins);
    };

    // Adds event to be added to pending list
    var addNewEventToPendingList = function (eventName, eventStartDateTime, eventDurationHrs, eventDurationMins) {
        return _addEventToPendingList(EVENT_ACTION_ADD, null, eventName, eventStartDateTime, eventDurationHrs, eventDurationMins);
    };

    // 
    // Event handler for button Submit on the save changes dialog
    // Submit Changes / Disard
    //
    $('.save-changes-dialog button').on('click', function (e) {

        // process event via handler by sending button text which caused this event
        doProcessEvent($(this).text().trim(), null, null);
    });

    // Shows in-place rename box
    var showRenameEventBox = function (event) {

        // create input div with input text box
        var inputDiv = '<div class="rename-div field">' +
            '<div class="event-rename-close-btn"><a onclick="hideRenameBox()"><i class="fa fa-times-circle-o"></i></a></div>' +
            '<input type="input" value="' + event.title + '" class="rename-input" placeholder="Enter Name" required />' +
            '</div >';

        $('.data-schedule-' + event.id + ' .fc-event-title-container').html(inputDiv)
        var currVal = $('.' + event.classNames[1] + ' .fc-event-title-container input').val();
        $('.' + event.classNames[1] + ' .fc-event-title-container input').focus();
        $('.' + event.classNames[1] + ' .fc-event-title-container input').val('');

        // Move cursor to end of input if this is not a New event
        if (currVal != 'New Event') {    
            $('.' + event.classNames[1] + ' .fc-event-title-container input').val(currVal);
        }
    };

    // Processes and event
    // where:
    //  params are
    //      startDateTimeStr, endDateTimeStr in cae of Add event
    //      new name in case of rename
    var doProcessEvent = function (eventType, event, params) {

        // assume processing will happen
        var couldProcess = true;

        // perform action depending upon the event type
        switch (eventType) {

            case EVENT_ACTION_ADD           : couldProcess = handleAddNewEvent(params[0], params[1]);   break;
            case MENU_ITEM_RECATEGORIZE:
            case EVENT_ACTION_RENAME        : couldProcess = handleRenameEvent(event, params);          break;
            case EVENT_ACTION_DELETE        : couldProcess = handleDeleteEvent(params);                 break;
            case EVENT_ACTION_RESCHEDULE    : couldProcess = handleRescheduleEvent(event);              break;
            case BTN_SUBMIT_CHANGES         : couldProcess = handleSubmitChanges();                     break;
            case BTN_DISCARD_CHANGES        : couldProcess = handleDiscardChanges();                    break;
        }

        // if we couldprocess the event, do things further
        if (couldProcess) {

            // show / hide dialog for user to save things
            toggleSaveDialogs();

            // toggle prev next buttons
            togglePreNextButtons();

            // update day at a glance
            onDatesSet(calendar.getDate());
        }
    };

    //
    // Event handler for add new event
    //
    var handleAddNewEvent = function (startStr, endStr, eventName = "New Event") {

        var eventStartDateTimeDt    = new Date(startStr);
        var eventStartDateTimeStr = dateToISO(eventStartDateTimeDt);
        var eventEndDateTimeStr;
        var hrsMins;

        if (endStr == null) {
            eventEndDateTimeStr = dateToISO(eventStartDateTimeDt.addHours(1));
            hrsMins = [1, 0];
        }
        else {
            eventEndDateTimeStr = dateToISO(new Date(endStr));

            // find hours and minutes of meeting
            hrsMins = diffHrsMins(startStr, endStr);
        }

        // add it as pending action to be sent to server on submit button
        var eventId = addNewEventToPendingList(eventName, startStr, hrsMins[0], hrsMins[1]);
        
        // Add event to full calendar
        fcAddEvent(eventId, eventName, eventStartDateTimeStr, eventEndDateTimeStr);

        // all good
        return true;
    };

    //
    // Event handler for rename / recategorize event
    //
    var handleRenameEvent = function (event, newName) {

        // get value
        var valToSet = newName;

        if (valToSet == undefined || valToSet.trim() == '')
            valToSet = event.title;

        // and set new title
        event.setProp('title', valToSet);

        // get id of event
        var eventId = event.id;

        // delete existing pending action
        _deleteFromPendingList(eventId);

        // If event is new one
        if (isNewEvent(eventId)) {

            // delete from calendar
            fcDeleteEvent(eventId);

            // and treat as add new event
            handleAddNewEvent(event.startStr, event.endStr, event.title);
        }
        else {

            // Rename event in full calendar
            fcRenameEvent(eventId, event.title);

            // find hours and minutes of meeting
            var hrsMins = diffHrsMins(event.startStr, event.endStr);

            // add it as pending action to be sent to server on submit button
            addRenameEventToPendingList(eventId, event.title, event.startStr, hrsMins[0], hrsMins[1]);
        }

        // all good
        return true;
    };

    //
    // Event handler for reschedule event
    //
    var handleRescheduleEvent = function (event) {

        // get id of event
        var eventId = event.id;

        // delete existing pending action
        _deleteFromPendingList(eventId);

        // If event is new one
        if (isNewEvent(eventId)) {

            // delete from calendar
            fcDeleteEvent(eventId);

            // and treat as add new event
            handleAddNewEvent(event.startStr, event.endStr, event.title);
        }
        else {

            // find hours and minutes of meeting
            var hrsMins = diffHrsMins(event.startStr, event.endStr);

            // add it as pending action to be sent to server on submit button
            addRescheduleEventToPendingList(eventId, event.title, event.startStr, hrsMins[0], hrsMins[1]);
        }

        // all good
        return true;
    };

    //
    // Event handler for delete event
    //
    var handleDeleteEvent = function (eventId) {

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

    //
    // Invoked when user presses enter key when renaming event title
    //
    $(document).on('keyup', '.fc-event-title-container input', function (e) {
        // get Id of the event
        var eventId = getDataId($(this).parentsUntil('.has-menu').parent()[0].classList)

        // get existing event from calendar
        var event = calendar.getEventById(eventId);

        // Enter Key
        if (e.keyCode === 13) {

            // process via handler
            doProcessEvent(EVENT_ACTION_RENAME, event, $(this).val());
            
            $(this).parentsUntil('.fc-event-title-container').html('');
        }
        // Escape
        else if (e.keyCode === 27) {
            // and old  title
            event.setProp('title', event.title);
            $(this).parentsUntil('.fc-event-title-container').html('');
        }
    });

     /*************************************************************************************
    *
    *                                 DEBUG FUNCTIONS
    *
    **************************************************************************************/

    window.printPendingActions = function () {

        var inputs = $('#pendingActions input');
        for (var inx = 0; inx < inputs.length; inx++) {
            console.log(inputs[inx].name + ' --> ' + inputs[inx].value);
        }
    };
});