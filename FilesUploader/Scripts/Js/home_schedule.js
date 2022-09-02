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

    // initialize timezone to user's local
    var timezone = Intl.DateTimeFormat().resolvedOptions().timeZone;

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
    var setCalendarTitle = function (calendarDateMoment) {
        // Friday, Nov 6, 2020
        $('.fc-toolbar-title').text(calendarDateMoment.format('dddd MMM D, YYYY'));
    };

    // returns diff in hrs and minutes
    var diffHrsMins = function (startStr, endStr) {
        // find difference in hours
        var diffHrs = diffHours(new Date(startStr), new Date(endStr));
        var diffMns = diffMins(new Date(startStr), new Date(endStr)) - diffHrs * 60;

        return [diffHrs, diffMns];
    };

    // Find difference in hours and minutes between given moments
    var diffHoursMins = function (startMoment, endMoment) {

        var diffInMins = Math.abs(startMoment.diff(endMoment, 'minutes'));
        return [Math.floor(diffInMins / 60), diffInMins - (Math.floor(diffInMins / 60)) * 60];
    };

    // Find difference in hours and minutes between given moments
    var diffHoursMinsStr = function (startStr, endStr, timezone) {

        // Get moment object from these date strings
        var startMoment = moment.tz(startStr, timezone);
        var endMoment = moment.tz(endStr, timezone);
        // Find difference between moments and return
        var dHrsMins = diffHoursMins(startMoment, endMoment);

        // return in string form
        return (dHrsMins[0] > 0 ? dHrsMins[0] + (dHrsMins[0] > 1 ? " hours " : " hour ") : "") + (dHrsMins[1] > 0 ? dHrsMins[1] + " minutes " : "");
    };

    // Checks if the dates in two moments match
    var datesMatch = function (moment1, moment2) {
        return moment1.day() == moment2.day() &&
            moment1.month() == moment2.month() &&
            moment1.year() == moment1.year();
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

    // gets hours part from the date string
    var getHours = function (dateStr, timezone) {
        return moment.tz(dateStr, timezone).hours();
    };

    // get minutes from the date string
    var getMinutes = function (dateStr, timezone) {
        return moment.tz(dateStr, timezone).minutes();
    };

    // gets a time string in below form
    // HH:mm - HH:mm
    var getTimeStringForView = function (event, timezone) {
        return pad(twelveHrFormat(getHours(event.start, timezone))) + ":" + pad(getMinutes(event.start, timezone)) + " " + ampm(getHours(event.start, timezone)) + 
                ' - ' +
               pad(twelveHrFormat(getHours(event.end, timezone))) + ":" + pad(getMinutes(event.end, timezone)) + " " + ampm(getHours(event.end, timezone));
    };

    // Adds an event to planned eventsx
    var addEventToLoggedEvents = function (event, timezone) {

        // get reference to the DOM item where event is to be added
        var eventsOfDay = $('#eventsOfDay ul');

        // and add this event
        eventsOfDay.append('<li>' +
                             '<table class="w-100">' +
                                '<tr><td class="text-muted"><small>' + getTimeStringForView(event, timezone) + '</small></td>' +
                                    '<td class="text-muted text-right"><small>' + diffHoursMinsStr(event.start, event.end, timezone) + '</small></td></tr>' +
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
    var populateLoggedEvents = function (events, timezone) {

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
            addEventToLoggedEvents(events[eventInx], timezone);
        }
    };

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
    var onDatesSet = function (startStr) {

        // get timezone of calendar
        var timezone = calendar.getOption('timeZone');

        // get date set in current timezone
        var calendarDate = moment.tz(startStr, timezone);
        var calendarDateStr = calendarDate.format();

        // set calender title as date / day based on timezone
        setCalendarTitle(calendarDate);

        // Fetch events
        getEvents('/Home/GetEvents', startStr)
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
                        
                        // Convert date to current timezone
                        var eventStart = moment.tz(eventsOfDay[eventInx].start, timezone);
                        var eventEnd = moment.tz(eventsOfDay[eventInx].end, timezone);

                        // set date object in event after formatting to timezone in ISO
                        eventsOfDay[eventInx].start = eventStart.format();
                        eventsOfDay[eventInx].end = eventEnd.format();

                        // Add events to our list, if it is within today
                        // i.e. difference in days is zero
                        if (datesMatch(calendarDate, eventStart)) {
                            eventsToPopulate.push(eventsOfDay[eventInx]);
                        }
                    }   
                }

                // pass to function to populate this into view
                populateLoggedEvents(eventsToPopulate, timezone);
            });

        // store current date in form for resetting view after POSTs
        $('form #currentDate').val(calendarDateStr);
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

    // Custom function for getting schedule from server
    var onGetScheduleCustom = function (url, startStr, endStr, timezone, successCallback, failureCallback) {

        getSchedule(url, startStr)
            .then(response => response.text())
            .then(function (responseText) {
                if (responseText != '')
                    return JSON.parse(responseText);
                else
                    return null;
            })
            .then(function (schedule) {

                var schedulesInTimezone = []

                if (schedule != null) {
                    // Go over the schedules
                    for (var i = 0; i < schedule.length; i++) {

                        // get schedule at current index
                        var _schedule = schedule[i];

                        // convert UTC time to timezone time
                        _schedule.start = moment.tz(_schedule.start, timezone).format();
                        _schedule.end = moment.tz(_schedule.end, timezone).format();

                        // and push to our list
                        schedulesInTimezone.push(_schedule);
                    }
                }

                // invoke callback for rendering
                successCallback(schedulesInTimezone);
            });
    };

    // Fetches user's events from the user
    var getEvents = function (url, dateStr) {
        // fetch from server
        return fetch(document.baseURI + url + '?start=' + dateStr, {
            method: "GET"
        });
    };

    // Fetches user's schedule from the server
    var getSchedule = function (url, dateStr) {
        // fetch from server
        return fetch(document.baseURI + url + '?start=' + dateStr + '&end=' + dateStr, {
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

        // Get timezone
        timezone = $('#timezone').val();

        // If there is no timezone
        if (timezone == undefined || timezone == null || timezone == "") {
            // set it as user's local
            $('#timezone').val(Intl.DateTimeFormat().resolvedOptions().timeZone);
            timezone = Intl.DateTimeFormat().resolvedOptions().timeZone;
        }

        // scroll at this time at initial view
        var scrollTime = moment.tz(moment().utc().format(), timezone).subtract(1, 'hours').format("HH") + ":00:00";
        
        // get calender div
        var calendarEl = document.getElementById('calendar');
        
        // Initialize calender
        calendar = new FullCalendar.Calendar(calendarEl, {
            timeZone: timezone,
            headerToolbar: {
                start: 'prev',
                center: 'title',
                end: 'next'
            },
            // Function to returns events for calendar
            events: function (info, successCallback, failureCallback) { onGetScheduleCustom('Home/GetSchedule', info.startStr, info.endStr, info.timeZone, successCallback, failureCallback) }, //onGetSchedule(),
            // Triggered when events are set
            //eventsSet   : function (events)             { onDatesSet(calendar.getDate()) },
            // Triggered when time slot is selected
            select      : function (selectionInfo)      { onSelect(selectionInfo) },
            // Triggered whe event is clicked
            eventClick  : function (eventClickInfo)     { onEventClick(eventClickInfo) },
            // Triggered when event is dragged / dropped to new time slot
            eventDrop   : function (eventDropInfo)      { onEventDrop(eventDropInfo) },
            // Triggered when event is resized to increase time slot
            eventResize : function (eventResizeInfo)    { onEventResize(eventResizeInfo) },
            // Triggered when prev, next buttons are clicked
            datesSet: function (dateInfo) { onDatesSet(dateInfo.start.toISOString().substr(0, dateInfo.start.toISOString().length - 1)); },
            initialView : 'timeGridDay',
            selectable  : true,
            selectLongPressDelay: 100,
            editable    : true,
            nowIndicator: true,
            scrollTime  : scrollTime,
            slotDuration: '00:15:00',
            initialDate : moment.tz($('form #currentDate').val(), timezone).format(), //moment($('form #currentDate').val(), moment.ISO_8601, timezone).toDate()
            eventTimeFormat: { hour: 'numeric', minute: '2-digit', timeZoneName: 'short' },
            now         : moment.tz(moment().utc().format(), timezone).format() //moment.tz($('form #currentDate').val(), timezone).format()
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

        // set menu type we opened
        OPEN_MENU_TYPE = EVENT_CONTEXT_MENU;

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
            onDatesSet(calendar.getDate().toISOString().substr(0, calendar.getDate().toISOString().length - 1));
        }
    };

    //
    // Event handler for add new event
    //
    var handleAddNewEvent = function (startStr, endStr, eventName = "New Event") {

        // The start string that is coming to this function is in user's local timezone
        // but does not have a UTC suffix (that is what FullCalendar does to us)

        // Get current timezone of calendar
        var timezone = calendar.getOption('timeZone');

        // Get incoming time as time in user's timeone
        var startInTimezone = moment.tz(startStr, timezone);
        var endInTimezone = endStr != null ? moment.tz(endStr, timezone) : moment.tz(startStr, timezone).add(1, 'hours');

        // Convert created time to ISO format string
        var startInTimezoneStr = startInTimezone.format();
        var endInTimezoneStr = endInTimezone.format();

        // Calculate hours between these times
        var hrsMins = endStr != null ? diffHoursMins(startInTimezone, endInTimezone) :  hrsMins = [1, 0];

        // add it as pending action to be sent to server on submit button
        var eventId = addNewEventToPendingList(eventName, startInTimezoneStr, hrsMins[0], hrsMins[1]);  

        // Add event to full calendar
        fcAddEvent(eventId, eventName, startInTimezoneStr, endInTimezoneStr);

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