/*************************************************************************************
*
*                                   J A V A S C R I P T
*
*                                          F O R
*
*                                       GOALS/INDEX
*
**************************************************************************************/

$(document).ready(function () {

    /**********************************************************************/
    /*                              WEEEK DATE                            */
    /**********************************************************************/

    var WeekDate = function (date) {

        var self = this;

        self._currDate = date;
        self.currDate = moment(date);
        
        // Gets the prev week's start date
        self.getPrevWkStart = function () {
            return self.currDate.clone().subtract(7, 'days').startOf('isoWeek').isoWeekday(1);
        };

        // Gets the prev week's start date
        self.getCurrWkStart = function () {
            return self.currDate.clone().startOf('isoWeek').isoWeekday(1);
        };

        // Gets the next week's start date
        self.getNextWkStart = function () {
            return self.currDate.clone().add(7, 'days').startOf('isoWeek').isoWeekday(1);
        };

        // proceeds the dates state to next week
        self.nextWeek = function () {
            self.currDate.add(7, 'days');
        };

        // proceeds the dates state to prev week
        self.prevWeek = function () {
            self.currDate.subtract(7, 'days');
        };

        // formats date to ISO
        self.ISO = function (m) {
            return m.toISOString();
        }

        // formats date to UI
        self.UI = function (m) {
            return m.format('M/D/Y');
        };
    };

    window.Week = new WeekDate(new Date());

    // moves to next week
    window.nextWeek = function () {
        // proceed week
        Week.nextWeek();
        // and invoke loader
        bodyLoad(true);
    };

    // preceeds to prev week
    window.prevWeek = function () {
        // preceed week
        Week.prevWeek();
        // and invoke loader
        bodyLoad(true);
    };

    /**********************************************************************/
    /*                                GOALS                               */
    /**********************************************************************/

    // Constants
    window.GOAL_TYPE_DAILY  = 1;
    window.GOAL_TYPE_WEEKLY = 0;

    var GoalsUtilility = function (goalsType) {

        var self = this;

        self.goalsType = goalsType;

        // Backend API URLs
        self.ADD_GOALS = document.baseURI + '/Goals/AddGoals?';
        self.GET_GOALS = document.baseURI + '/Goals/GetGoals?';

        self.NO_GOALS = 'You have no goals';

        self.GOAL_CATEGORY_HABITS       = 0;
        self.GOAL_CATEGORY_SCHEDULE     = 1;
        self.GOAL_CATEGORY_CATEGORY     = 2;
        self.GOAL_CATEGORY_ERRAND       = 3;

        self.GOAL_UNIT_MINS     = 0;
        self.GOAL_UNIT_TIMES    = 1;
        self.GOAL_UNIT_POINTS   = 2;

        // Goals which will be selected from modal will be stored here
        self.toBeAddedGoals = []

        //
        // Handler for Goal:  Have a minimum of ____ points.
        //
        self.checkChanged_GoalMinPoints = function (ref) {

            // get inputs
            var inputs = ref.parentElement.parentElement.querySelectorAll('input');

            self.hideError(ref.parentElement.parentElement);

            // get reference to points
            var points = inputs[1];

            // if the box is checked
            if (ref.checked) {

                // indicator if form has error
                var hasError = false

                // if value for points is not defined
                if (points.value == '') {
                    hasError = true;
                    self.showError(ref.parentElement.parentElement);
                    ref.checked = false;
                }

                // move ahead if all good
                if (!hasError) {

                    // add goal to list
                    self.toBeAddedGoals.push({
                        Type: self.goalsType,
                        Category: self.GOAL_CATEGORY_HABITS,
                        Unit: self.GOAL_UNIT_POINTS,
                        Duration: parseInt(points.value),
                        Info: undefined,
                        Date: Week.ISO(Week.getCurrWkStart())
                    });

                    // disable inputs
                    points.setAttribute('disabled', true);
                }
            }
            else {

                // disable inputs
                points.removeAttribute('disabled');

                // remove this goal
                self.removeGoalFromToBeAdded(self.GOAL_CATEGORY_HABITS);
            }
        };

        //
        // Handler for Goal: Have a minimum of ____ minutes in [category] category.
        //
        self.checkChanged_GoalMinMinutesCategory = function (ref) {

            // get inputs
            var inputs = ref.parentElement.parentElement.querySelectorAll('input');

            // get selects
            var selects = ref.parentElement.parentElement.querySelectorAll('select');

            self.hideError(ref.parentElement.parentElement);

            // get reference to points
            var minutes = inputs[1];
            var category = selects[0];

            // if the box is checked
            if (ref.checked) {

                // indicator if form has error
                var hasError = false

                // if value for minutes is not defined or category is not selected
                if (minutes.value == '' || category.value == 'None') {
                    hasError = true;
                    self.showError(ref.parentElement.parentElement);
                    ref.checked = false;
                }

                // move ahead if all good
                if (!hasError) {

                    // add goal to list
                    self.toBeAddedGoals.push({
                        Type: self.goalsType,
                        Category: self.GOAL_CATEGORY_CATEGORY,
                        Unit: self.GOAL_UNIT_MINS,
                        Duration: parseInt(minutes.value),
                        Info: category.value,
                        Date: Week.ISO(Week.getCurrWkStart())
                    });

                    // disable inputs
                    minutes.setAttribute('disabled', true);
                    category.setAttribute('disabled', true);
                }
            }
            else {

                // disable inputs
                minutes.removeAttribute('disabled');
                category.removeAttribute('disabled');

                // remove this goal
                self.removeGoalFromToBeAdded(self.GOAL_CATEGORY_CATEGORY);
            }
        };

        //
        // Handler for Goal: Have a minimum of ____ minutes logged in Schedule.
        //
        self.checkChanged_GoalMinMinutesSchedule = function (ref) {

            // get inputs
            var inputs = ref.parentElement.parentElement.querySelectorAll('input');

            self.hideError(ref.parentElement.parentElement);

            // get reference to points
            var minutes = inputs[1];

            // if the box is checked
            if (ref.checked) {

                // indicator if form has error
                var hasError = false

                // if value for points is not defined
                if (minutes.value == '') {
                    hasError = true;
                    self.showError(ref.parentElement.parentElement);
                    ref.checked = false;
                }

                // move ahead if all good
                if (!hasError) {

                    // add goal to list
                    self.toBeAddedGoals.push({
                        Type: self.goalsType,
                        Category: self.GOAL_CATEGORY_SCHEDULE,
                        Unit: self.GOAL_UNIT_MINS,
                        Duration: parseInt(minutes.value),
                        Info: undefined,
                        Date: Week.ISO(Week.getCurrWkStart())
                    });

                    // disable inputs
                    minutes.setAttribute('disabled', true);
                }
            }
            else {

                // disable inputs
                minutes.removeAttribute('disabled');

                // remove this goal
                self.removeGoalFromToBeAdded(self.GOAL_CATEGORY_SCHEDULE);
            }
        };

        //
        // Handler for Goal: Have ___ times __________
        // 
        self.checkChanged_GoalMinTimesErrand = function (ref) {

            // get inputs
            var inputs = ref.parentElement.parentElement.querySelectorAll('input');

            self.hideError(ref.parentElement.parentElement);

            // get reference to points
            var times = inputs[1];
            var errand = inputs[2];

            // if the box is checked
            if (ref.checked) {

                // indicator if form has error
                var hasError = false

                // if value for times/errand is/are not defined
                if (times.value == '' || errand.value == '') {
                    hasError = true;
                    self.showError(ref.parentElement.parentElement);
                    ref.checked = false;
                }

                // move ahead if all good
                if (!hasError) {

                    // add goal to list
                    self.toBeAddedGoals.push({
                        Type: self.goalsType,
                        Category: self.GOAL_CATEGORY_ERRAND,
                        Unit: self.GOAL_UNIT_TIMES,
                        Duration: parseInt(times.value),
                        Info: errand.value,
                        Date: Week.ISO(Week.getCurrWkStart())
                    });

                    // disable inputs
                    times.setAttribute('disabled', true);
                    errand.setAttribute('disabled', true);
                }
            }
            else {

                // disable inputs
                times.removeAttribute('disabled');
                errand.removeAttribute('disabled');

                // remove this goal
                self.removeGoalFromToBeAdded(self.GOAL_CATEGORY_ERRAND);
            }
        };

        // Posts goals to be added to server
        self.goalsPost = function (goals) {

            let options = {
                method: 'POST',
                headers: {
                    'Content-Type':
                        'application/json;charset=utf-8'
                },
                body: JSON.stringify(goals)
            }

            // Post to server
            return fetch(self.ADD_GOALS, options)
                .then(function (response) {

                    if (response.url && response.url.includes('/Account/Login'))
                        // send user to login
                        redirectToLoginPage();

                    return response.json();
                });

        };

        // Saves to server
        self.save = function () {

            switch (self.goalsType) {
                case GOAL_TYPE_DAILY    : self.dailyGoalsSave(); break;
                case GOAL_TYPE_WEEKLY   : self.weeklyGoalsSave(); break;
            }
        };

        // Saves daily goals
        self.dailyGoalsSave = function () {

            // save on server
            self.goalsPost(self.toBeAddedGoals)
                .then(function (response) {

                    if (response.Error) {

                        // show error
                        showGlobalError(response.Error)
                    }
                    else {

                        // clear our array
                        self.toBeAddedGoals = []

                        // add to UI
                        for (var inx = 0; inx < response.length; inx++) {
                            self.addGoalToUi(response[inx].Id, response[inx].Type, response[inx].Date, response[inx].Category, response[inx].Duration, response[inx].Unit, response[inx].Info);
                        }

                        // show message for success
                        showGlobalMessage('Daily Goals saved successfully');
                    }

                    $('#addDailyGoalModal').modal('hide');

                });
        };

        // Saves weekly goals
        self.weeklyGoalsSave = function () {

            // save on server
            self.goalsPost(self.toBeAddedGoals)
                .then(function (response) {

                    if (response.Error) {

                        // show error
                        showGlobalError(response.Error)
                    }
                    else {

                        // clear our array
                        self.toBeAddedGoals = []

                        // add to UI
                        for (var inx = 0; inx < response.length; inx++) {
                            self.addGoalToUi(response[inx].Id, response[inx].Type, response[inx].Date, response[inx].Category, response[inx].Duration, response[inx].Unit, response[inx].Info);
                        }

                        // show message for success
                        showGlobalMessage('Weekly Goals saved successfully');
                    }

                    $('#addWeeklyGoalModal').modal('hide');
                });
        };

        // Gets goals from server
        self.goalsGet = function (date, goalType) {

            let options = {
                method: 'GET',
                headers: {
                    'Content-Type':
                        'application/json;charset=utf-8'
                }
            }

            // Get from server
            return fetch(self.GET_GOALS + new URLSearchParams({
                "goalType": goalType,
                "date": date
            }), options)
                .then(function (response) {

                    if (response.url && response.url.includes('/Account/Login'))
                        // send user to login
                        redirectToLoginPage();

                    return response.json();
                });

        };

        // Gets goals from server
        self.getGoals = function (date) {

            return self.goalsGet(date, self.goalsType);
        };

        // add a goal row to UI
        self.addGoalToUi = function(id, type, date, category, duration, unit, info) {

            // remove no goals message if necessary
            self.removeNoGoalsMessage();

            switch (self.goalsType) {
                case GOAL_TYPE_DAILY: {

                        var goalList = document.getElementById('dailyGoals');
                        self._addGoalToUi(goalList, id, type, date, category, duration, unit, info);
                        break;
                }

                case GOAL_TYPE_WEEKLY: {

                    var goalList = document.getElementById('weeklyGoals');
                    self._addGoalToUi(goalList, id, type, date, category, duration, unit, info);
                    break;
                }
            }
        };

        // adds a goal to UI on given list
        self._addGoalToUi = function (listRef, id, type, date, category, duration, unit, info) {

            var goalHtml = '';
            
            switch (category) {
                case self.GOAL_CATEGORY_HABITS: {

                    goalHtml = 'Have a minimum of <b>' + duration + '</b> points.';
                    break;
                }

                case self.GOAL_CATEGORY_CATEGORY: {

                    goalHtml = 'Have a minimum of <b>' + duration + '</b> minutes in <b>' + info + '</b> category.';

                    break;
                }

                case self.GOAL_CATEGORY_SCHEDULE: {

                    goalHtml = 'Have a minimum of <b>' + duration + '</b> minutes logged in <i>Schedule</i>.';
                    break;
                }

                case self.GOAL_CATEGORY_ERRAND: {

                    goalHtml = 'Have <b>' + duration + '</b> times <b>' + info + '</b>';
                    break;
                }
            }

            var goal = document.createElement("li");
            goal.innerHTML = goalHtml;
            listRef.appendChild(goal);

        };

        // remove goals row on UI
        self.clearGoalsUI = function () {

            switch (self.goalsType) {
                case GOAL_TYPE_DAILY: {

                    var goalList = document.getElementById('dailyGoals');
                    self._clearGoalsUI(goalList);
                    break;
                }

                case GOAL_TYPE_WEEKLY: {

                    var goalList = document.getElementById('weeklyGoals');
                    self._clearGoalsUI(goalList);
                    break;
                }
            }
        };

        // removes goals row on UI
        self._clearGoalsUI = function (goalList) {
            if (goalList.children.length > 0) {
                for (var inx = goalList.children.length - 1; inx >= 0; inx--) {
                    goalList.children[inx].remove();
                }
            }
        };

        // Show no goals message
        self.showNoGoalsMessage = function () {

            switch (self.goalsType) {
                case GOAL_TYPE_DAILY: {

                    var goalList = document.getElementById('dailyGoals');
                    var goal = document.createElement("li");
                    goal.innerHTML = self.NO_GOALS;
                    goalList.appendChild(goal);
                    break;
                }

                case GOAL_TYPE_WEEKLY: {

                    var goalList = document.getElementById('weeklyGoals');
                    var goal = document.createElement("li");
                    goal.innerHTML = self.NO_GOALS;
                    goalList.appendChild(goal);
                    break;
                }
            }
        };

        // Show no goals message
        self.removeNoGoalsMessage = function () {

            switch (self.goalsType) {
                case GOAL_TYPE_DAILY: {

                    var goalList = document.getElementById('dailyGoals');
                    if (goalList.children.length == 1 && goalList.children[0].innerText == self.NO_GOALS) {
                        goalList.removeChild(goalList.children[0]);
                    }
                    break;
                }
                        
                case GOAL_TYPE_WEEKLY: {

                    var goalList = document.getElementById('weeklyGoals');
                    if (goalList.children.length == 1 && goalList.children[0].innerText == self.NO_GOALS) {
                        goalList.removeChild(goalList.children[0]);
                    }
                    break;
                }
            }
        };

        // shows error message
        self.showError = function (row) {
            row.getElementsByClassName('error')[0].classList.remove('d-none');
        };

        // hides error message
        self.hideError = function (row) {
            row.getElementsByClassName('error')[0].classList.add('d-none');
        };

        // removes a goal from to be added goals
        self.removeGoalFromToBeAdded = function (goalCategory) {

            // go over each goal
            for (var inx = 0; inx < self.toBeAddedGoals.length; inx++) {
                var goal = self.toBeAddedGoals[inx];

                // remove if we find match
                if (goal.Category == goalCategory) {
                    self.toBeAddedGoals.splice(inx, 1);
                    break;
                }
            }
        };

    };

    window.DGoals = new GoalsUtilility(GOAL_TYPE_DAILY);
    window.WGoals = new GoalsUtilility(GOAL_TYPE_WEEKLY);

    /**********************************************************************/
    /*                         GOOD / BAD HABITS                          */
    /**********************************************************************/

    var GoodBadHabits = function () {

        var self = this;

        // Backend API URLs
        self.ADD_HABIT_URL = document.baseURI + '/Goals/AddHabit?';
        self.GET_HABITS_URL = document.baseURI + '/Goals/GetHabits';

        // adds a habit for user
        self.addHabit = function () {

            // get reference to inputs for add habit
            var addHabitIputs = document.querySelectorAll('#addHabitInputs input');

            // clear input errors
            self.clearInputErrors(addHabitIputs);

            // indicator if form has erro
            var hasError = false;

            // go over each input
            for (var inx = 0; inx < addHabitIputs.length; inx++) {
                // add error
                if (addHabitIputs[inx].value == '') {
                    addHabitIputs[inx].classList.add('input-field-error');
                    hasError = true;
                }
            }

            // move ahead if there is no error
            if (!hasError) {

                var name = addHabitIputs[0].value;
                var acronym = addHabitIputs[1].value;
                var plusPoints = addHabitIputs[2].value;
                var minusPoints = addHabitIputs[3].value;

                // Post data to server
                self.addHabitPost(name, acronym, plusPoints, minusPoints)
                    .then(function (response) {

                        // clear off any errors
                        clearGlobalError();

                        // if an error occured
                        if (response.Error) {
                            // show error
                            document.getElementById('habitAddError').innerHTML = response.Error;
                        }
                        else {

                            // invoke post add
                            self.addHabitUI(response.Id, response.Name, response.Acronym, response.PlusPoints, response.MinusPoints);

                            // clear input errors
                            self.clearInputErrors(addHabitIputs);
                            self.clearInputs(addHabitIputs);

                            // show success
                            showGlobalMessage('Habit added successfully');
                        }

                    });

            }
        };

        // Adds a habit as a table row on UI
        self.addHabitPost = function (name, acronym, plusPoints, minusPoints) {

            let options = {
                method: 'POST',
                headers: {
                    'Content-Type':
                        'application/json;charset=utf-8'
                }
            }

            // Post to server
            return fetch(self.ADD_HABIT_URL + new URLSearchParams({
                "name": name,
                "acronym": acronym,
                "plusPoints": plusPoints,
                "minusPoints": minusPoints
            }), options)
                .then(function (response) {

                    if (response.url && response.url.includes('/Account/Login'))
                        // send user to login
                        redirectToLoginPage();

                    return response.json();
                });
        };

        // Adds a row to habits table
        self.addHabitUI = function (id, name, acronym, plusPoints, minusPoints) {

            var habitsTable = document.getElementById('habits');
            var habitRow = habitsTable.insertRow(habits.rows.length > 0 ? habits.rows.length - 1 : habits.rows.length);

            // set id for the row
            habitRow.setAttribute('data-row-id', id);

            var nameCell = habitRow.insertCell(0);
            nameCell.innerHTML = name;
            nameCell.classList.add('text-left');
            nameCell.classList.add('border-right');

            var acronymCell = habitRow.insertCell(1);
            acronymCell.innerHTML = acronym;
            acronymCell.classList.add('text-center');
            acronymCell.classList.add('border-right');

            var plusPointsCell = habitRow.insertCell(2);
            plusPointsCell.innerHTML = plusPoints;
            plusPointsCell.classList.add('text-center');
            plusPointsCell.classList.add('border-right');

            var minusPointsCell = habitRow.insertCell(3);
            minusPointsCell.innerHTML = minusPoints;
            minusPointsCell.classList.add('text-center');
        };

        // gets habits data from server
        self.getHabits = function () {

            // Invoke API on server
            return fetch(self.GET_HABITS_URL)
                .then(function (response) {

                    if (response.url && response.url.includes('/Account/Login'))
                        // send user to login
                        redirectToLoginPage();

                    return response.json();
                });
        };

        // sets habits on UI
        self.setHabits = function (response) {

            // clear off any errors
            clearGlobalError();

            // if we got error
            if (response.Error) {

                // show global error
                showGlobalError(response.Error);
            }
            else {

                // go over each row
                for (var inx = 0; inx < response.length; inx++) {
                    // add each habit to table
                    self.addHabitUI(response[inx].Id, response[inx].Name, response[inx].Acronym, response[inx].PlusPoints, response[inx].MinusPoints);
                }
            }
        };

        // removes all habits from UI
        self.clearHabitsUI = function () {
            var habitsTable = document.getElementById('habits');

            if (habitsTable.rows.length > 2) {
                for (var inx = habitsTable.rows.length - 2; inx >= 1 ; inx--) {
                    habitsTable.rows[inx].remove();
                }
            }
        };

        // clears errors for inputs
        self.clearInputErrors = function (addHabitIputs) {
            // clear inputs
            for (var inx = 0; inx < addHabitIputs.length; inx++) {
                addHabitIputs[inx].classList.remove('input-field-error');
            }
        };

        // clear inputs
        self.clearInputs = function (addHabitIputs) {
            // clear inputs
            for (var inx = 0; inx < addHabitIputs.length; inx++) {
                addHabitIputs[inx].value = '';
            }
        };
    };

    window.Habits = new GoodBadHabits();

    /**********************************************************************/
    /*                         GENERAL PENALTIES                          */
    /**********************************************************************/

    var GeneralPenalties = function () {

        var self = this;

        // Backend API URLs
        self.SET_PENALTY = document.baseURI + '/Goals/SetPenalties?';
        self.GET_PENALTIES = document.baseURI + '/Goals/GetPenalties';

        // gets penalties data from server
        self.getPenalties = function () {

            // Invoke API on server
            return fetch(self.GET_PENALTIES)
                .then(function (response) {

                    if (response.url && response.url.includes('/Account/Login'))
                        // send user to login
                        redirectToLoginPage();

                    return response.json();
                });
        };

        // sets penalties on UI
        self.setPenalties = function (response) {

            // clear off any errors
            clearGlobalError();

            // if we got error
            if (response.Error) {

                // show global error
                showGlobalError(response.Error);
            }
            else {

                // go over each row
                for (var inx = 0; inx < response.length; inx++) {
                    // add each habit to table
                    self.addPenaltyUI(response[inx].Id, response[inx].PenaltyType, response[inx].PenaltyTypeStr, response[inx].Amount, response[inx].AmountStr);
                }
            }
        };

        // add a penaty row to UI
        self.addPenaltyUI = function (id, penaltyType, penaltyTypeStr, amount, amountStr) {

            var penaltiesTable = document.getElementById('penalties');
            var penaltyRow = penaltiesTable.insertRow(penaltiesTable.rows.length);

            // set id for the row
            penaltyRow.setAttribute('data-row-id', id);
            // set penalty type for the row
            penaltyRow.setAttribute('data-row-penalty-type', penaltyType);

            var typeCell = penaltyRow.insertCell(0);
            typeCell.innerHTML = penaltyTypeStr;
            typeCell.classList.add('text-left');

            var amountCell = penaltyRow.insertCell(1);
            amountCell.innerHTML = '$ ' + '<input class="form-control form-control-sm" value='+ amountStr + ' style="width: 60px;"/>';
            amountCell.classList.add('d-flex');
            amountCell.classList.add('justify-content-end');
            amountCell.classList.add('align-items-baseline');
        };

        // posts data to server
        self.save = function () {

            // get inputs
            var penaltyInputs = document.querySelectorAll('#penalties input');

            // clear input errors
            self.clearInputErrors(penaltyInputs);

            // indicator if form has erro
            var hasError = false;

            // placeholder for penalties data
            var penalties = []

            // go over each input
            for (var inx = 0; inx < penaltyInputs.length; inx++) {
                // add error
                if (penaltyInputs[inx].value == '') {
                    penaltyInputs[inx].classList.add('input-field-error');
                    hasError = true;
                }
                else {

                    var id = parseInt(penaltyInputs[inx].parentElement.parentElement.getAttribute('data-row-id'));
                    var penaltyType = penaltyInputs[inx].parentElement.parentElement.getAttribute('data-row-penalty-type');
                    var amount = penaltyInputs[inx].value;

                    penalties.push({ Id: id, PenaltyType: penaltyType, Amount: amount });
                }
            }

            // if all is good, go ahead
            if (!hasError) {

                // clear off any errors
                clearGlobalError();

                // post to server
                self.savePenaltiesPost(penalties)
                    .then(function (response) {
                        // if we got error
                        if (response.Error) {

                            // show global error
                            showGlobalError(response.Error);
                        }
                        else {

                            // show success
                            showGlobalMessage('Penalties saved successfully');
                        }
                    });

            }

        };

        // removes all penalties from UI
        self.clearPenaltiesUI = function () {
            var penaltiesTable = document.getElementById('penalties');

            if (penaltiesTable.rows.length > 2) {
                for (var inx = penaltiesTable.rows.length - 2; inx >= 0; inx--) {
                    penaltiesTable.rows[inx].remove();
                }
            }
        };

        // Saves a penalty to server
        self.savePenaltiesPost = function (penalties) {

            let options = {
                method: 'POST',
                headers: {
                    'Content-Type':
                        'application/json;charset=utf-8'
                },
                body: JSON.stringify(penalties)
            }

            // Post to server
            return fetch(self.SET_PENALTY, options)
                .then(function (response) {

                    if (response.url && response.url.includes('/Account/Login'))
                        // send user to login
                        redirectToLoginPage();

                    return response.json();
                });
        };

        // clears errors for inputs
        self.clearInputErrors = function (penaltyInputs) {
            // clear inputs
            for (var inx = 0; inx < penaltyInputs.length; inx++) {
                penaltyInputs[inx].classList.remove('input-field-error');
            }
        };
    };

    window.Penalties = new GeneralPenalties();

    /**********************************************************************/
    /*                              UTILITIES                             */
    /**********************************************************************/

    // redirects user to login page
    window.redirectToLoginPage = function () {
        window.location.href = "Account/Login";
    };

    // shows error in global box
    window.showGlobalError = function (msg) {
        var globalErrorDiv = document.getElementById('globalErrors');
        globalErrorDiv.innerHTML = msg;
        globalErrorDiv.classList.remove('d-none');
    };

    // shows message in global box
    window.showGlobalMessage = function (msg) {
        var globalMessagesDiv = document.getElementById('globalMessages');
        globalMessagesDiv.innerHTML = msg;
        globalMessagesDiv.classList.remove('d-none');

        // set timeout for auto dismiss
        setTimeout(function () { globalMessagesDiv.classList.add('d-none'); }, 5000);
    };

    // Hides global error box
    window.clearGlobalError = function () {
        var globalErrorDiv = document.getElementById('globalErrors');
        globalErrorDiv.classList.add('d-none');
    };

    /**********************************************************************/
    /*                            STARTING POINT                          */
    /**********************************************************************/

    window.bodyLoad = function (selective) {

        // set date on UI
        var weekDateButtons = document.querySelectorAll('#weekDate button');
        weekDateButtons[0].setAttribute('title', Week.UI(Week.getPrevWkStart()));
        weekDateButtons[1].innerText = 'Week of ' + Week.UI(Week.getCurrWkStart());
        weekDateButtons[2].setAttribute('title', Week.UI(Week.getNextWkStart()));

        if (!selective) {

            // Get Penalties from backend
            Penalties.getPenalties()
                .then(function (response) {

                    Penalties.clearPenaltiesUI();

                    // set on UI
                    Penalties.setPenalties(response);
                });

            // Get habits from backend
            Habits.getHabits()
                .then(function (response) {

                    Habits.clearHabitsUI();

                    // set on UI
                    Habits.setHabits(response);
                });
        }

        // Get Daily Goals
        DGoals.getGoals(Week.ISO(Week.getCurrWkStart()))
            .then(function (response) {

                DGoals.clearGoalsUI();

                // if we got goals
                if (response.length > 0) {

                    // add to UI
                    for (var inx = 0; inx < response.length; inx++) {
                        DGoals.addGoalToUi(response[inx].Id, response[inx].Type, response[inx].Date, response[inx].Category, response[inx].Duration, response[inx].Unit, response[inx].Info);
                    }
                }
                else {
                    // else show no goals
                    DGoals.showNoGoalsMessage();
                }

            });

        // Get Weekly Goals
        WGoals.getGoals(Week.ISO(Week.getCurrWkStart()))
            .then(function (response) {

                WGoals.clearGoalsUI();

                // if we got goals
                if (response.length > 0) {

                    // add to UI
                    for (var inx = 0; inx < response.length; inx++) {
                        WGoals.addGoalToUi(response[inx].Id, response[inx].Type, response[inx].Date, response[inx].Category, response[inx].Duration, response[inx].Unit, response[inx].Info);
                    }
                }
                else {
                    // else show no goals
                    WGoals.showNoGoalsMessage();
                }

            });
    };

    // invoked when body load completes
    // this shuld always be last function
    window._onBodyLoad = function () {

        // invoke handler
        bodyLoad();

    }.apply();

});