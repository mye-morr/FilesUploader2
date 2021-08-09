$(document).ready(function () {

    /**********************************************************************/
    /*                                GOALS                               */
    /**********************************************************************/

    // Constants
    window.GOAL_TYPE_DAILY = 1;
    window.GOAL_TYPE_WEEKLY = 0;

    window.GOAL_CATEGORY_HABITS = 0;
    window.GOAL_CATEGORY_SCHEDULE = 1;
    window.GOAL_CATEGORY_CATEGORY = 2;
    window.GOAL_CATEGORY_ERRAND = 3;
    window.GOAL_CATEGORY_TIMED = 4;
    
    window.GOAL_UNIT_MINS = 0;
    window.GOAL_UNIT_TIMES = 1;
    window.GOAL_UNIT_POINTS = 2;
    window.GOAL_UNIT_SECS_FROM_MIDNIGHT = 3;

    var GoalsUtilility = function (goalsType) {

        var self = this;

        self.goalsType = goalsType;

        // Backend API URLs
        self.ADD_GOALS = document.baseURI + '/Goals/AddGoals?';
        self.GET_GOALS = document.baseURI + '/Goals/GetGoals?';

        self.NO_GOALS = 'You have no goals';

        // Goals which will be selected from modal will be stored here
        self.toBeAddedGoals = []

        //
        // Handler for Goal:  Have ____ to ____ points in _____ category.
        // This goal is for Habits
        //
        self.checkChanged_GoalMinPoints = function (ref) {

            // get inputs
            var inputs = ref.parentElement.parentElement.querySelectorAll('input');
            var select = ref.parentElement.parentElement.querySelector('select');

            self.hideError(ref.parentElement.parentElement);

            // get reference to points
            var elMinPoints = inputs[1];
            var elMaxPoints = inputs[2];
            var elPenalty = inputs[3];
            var elCategory = select;

            // if the box is checked
            if (ref.checked) {

                // indicator if form has error
                var hasError = false

                // if value for points/penalty is not defined or category is not chosen
                if (elMinPoints.value == '' ||
                    elMaxPoints.value == '' || parseInt(elMaxPoints.value) <= parseInt(elMinPoints.value) ||
                    elPenalty.value == '' || elCategory.value == 'None') {

                    hasError = true;
                    self.showError(ref.parentElement.parentElement);
                    ref.checked = false;
                }

                // move ahead if all good
                if (!hasError) {

                    // add goal to list
                    self.toBeAddedGoals.push({
                        Type: self.goalsType,
                        Category: GOAL_CATEGORY_HABITS,
                        Unit: GOAL_UNIT_POINTS,
                        Duration: parseInt(elMinPoints.value),          // Habits Min points
                        MaxDuration: parseInt(elMaxPoints.value),       // Habits Max points
                        Info: elCategory.value,                         // Habits Category
                        Date: GoalsViewUtils.currentWk(),
                        Penalty: parseFloat(elPenalty.value)
                    });

                    // disable inputs
                    elMinPoints.setAttribute('disabled', true);
                    elMaxPoints.setAttribute('disabled', true);
                    elPenalty.setAttribute('disabled', true);
                }
            }
            else {

                // disable inputs
                elMinPoints.removeAttribute('disabled');
                elMaxPoints.removeAttribute('disabled');
                elPenalty.removeAttribute('disabled');

                // remove this goal
                self.removeGoalFromToBeAdded(GOAL_CATEGORY_HABITS);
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
            var penalty = inputs[2];
            var category = selects[0];
            
            // if the box is checked
            if (ref.checked) {

                // indicator if form has error
                var hasError = false

                // if value for minutes/penalty is not defined or category is not selected
                if (minutes.value == '' || penalty.value == '' || category.value == 'None') {
                    hasError = true;
                    self.showError(ref.parentElement.parentElement);
                    ref.checked = false;
                }

                // move ahead if all good
                if (!hasError) {

                    // add goal to list
                    self.toBeAddedGoals.push({
                        Type: self.goalsType,
                        Category: GOAL_CATEGORY_CATEGORY,
                        Unit: GOAL_UNIT_MINS,
                        Duration: parseInt(minutes.value),
                        Info: category.value,
                        Date: GoalsViewUtils.currentWk(),
                        Penalty: parseFloat(penalty.value)
                    });

                    // disable inputs
                    minutes.setAttribute('disabled', true);
                    category.setAttribute('disabled', true);
                    penalty.setAttribute('disabled', true);
                }
            }
            else {

                // enable inputs
                minutes.removeAttribute('disabled');
                category.removeAttribute('disabled');
                penalty.removeAttribute('disabled');

                // remove this goal
                self.removeGoalFromToBeAdded(GOAL_CATEGORY_CATEGORY);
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
            var penalty = inputs[2];

            // if the box is checked
            if (ref.checked) {

                // indicator if form has error
                var hasError = false

                // if value for points/penalty is not defined
                if (minutes.value == '' || penalty.value == '') {
                    hasError = true;
                    self.showError(ref.parentElement.parentElement);
                    ref.checked = false;
                }

                // move ahead if all good
                if (!hasError) {

                    // add goal to list
                    self.toBeAddedGoals.push({
                        Type: self.goalsType,
                        Category: GOAL_CATEGORY_SCHEDULE,
                        Unit: GOAL_UNIT_MINS,
                        Duration: parseInt(minutes.value),
                        Info: undefined,
                        Date: GoalsViewUtils.currentWk(),
                        Penalty: parseFloat(penalty.value)
                    });

                    // disable inputs
                    minutes.setAttribute('disabled', true);
                    penalty.setAttribute('disabled', true);
                }
            }
            else {

                // disable inputs
                minutes.removeAttribute('disabled');
                penalty.removeAttribute('disabled');

                // remove this goal
                self.removeGoalFromToBeAdded(GOAL_CATEGORY_SCHEDULE);
            }
        };

        //
        // Handler for Goal: Take between ___ to ___ steps with $____ credit on each step
        // 
        self.checkChanged_GoalMinTimesErrand = function (ref) {

            // get inputs
            var inputs = ref.parentElement.parentElement.querySelectorAll('input');

            self.hideError(ref.parentElement.parentElement);

            // get reference to inputs
            var elMinTimes = inputs[1];
            var elMaxTimes = inputs[2];
            var elErrand = inputs[3];
            var elStepReward = inputs[4];
            var elPenalty = inputs[5];

            // if the box is checked
            if (ref.checked) {

                // indicator if form has error
                var hasError = false

                // if value for times/errand/penalty is/are not defined or step reward not provided
                if (elMinTimes.value == '' ||
                    elMaxTimes.value == '' || parseInt(elMaxTimes.value) <= parseInt(elMinTimes.value) ||
                    elStepReward.value == '' ||
                    elErrand.value == '' || elPenalty.value == '') {
                    hasError = true;
                    self.showError(ref.parentElement.parentElement);
                    ref.checked = false;
                }

                // move ahead if all good
                if (!hasError) {

                    // add goal to list
                    self.toBeAddedGoals.push({
                        Type: self.goalsType,
                        Category: GOAL_CATEGORY_ERRAND,
                        Unit: GOAL_UNIT_TIMES,
                        Duration: parseInt(elMinTimes.value),           // Min steps
                        MaxDuration: parseInt(elMaxTimes.value),        // Max steps
                        Info: elErrand.value,
                        Date: GoalsViewUtils.currentWk(),
                        Penalty: parseFloat(elPenalty.value),
                        StepReward: parseFloat(elStepReward.value)
                    });

                    // disable inputs
                    elMinTimes.setAttribute('disabled', true);
                    elMaxTimes.setAttribute('disabled', true);
                    elStepReward.setAttribute('disabled', true);
                    elErrand.setAttribute('disabled', true);
                    elPenalty.setAttribute('disabled', true);
                }
            }
            else {

                // disable inputs
                elMinTimes.removeAttribute('disabled');
                elMaxTimes.setAttribute('disabled', true);
                elStepReward.setAttribute('disabled', true);
                elErrand.removeAttribute('disabled');
                elPenalty.removeAttribute('disabled');

                // remove this goal
                self.removeGoalFromToBeAdded(GOAL_CATEGORY_ERRAND);
            }
        };

        //
        // Handler for Goal: Do _____ by ________
        //
        self.checkChanged_GoalTimed = function (ref) {

            // get inputs
            var inputs = ref.parentElement.parentElement.querySelectorAll('input');

            self.hideError(ref.parentElement.parentElement);

            // get reference to individual inputs
            var errand = inputs[1];
            var by = inputs[2];
            var penalty = inputs[3];

            // if the box is checked
            if (ref.checked) {

                // indicator if form has error
                var hasError = false

                // if value for by/errand/penalty is/are not defined
                if (by.value == '' || errand.value == '' || penalty.value == '') {
                    hasError = true;
                    self.showError(ref.parentElement.parentElement);
                    ref.checked = false;
                }

                // move ahead if all good
                if (!hasError) {

                    // add goal to list
                    self.toBeAddedGoals.push({
                        Type: self.goalsType,
                        Category: GOAL_CATEGORY_TIMED,
                        Unit: GOAL_UNIT_SECS_FROM_MIDNIGHT,
                        Duration: GoalsViewUtils.fromTimeToSeconds(by.value),
                        Info: errand.value,
                        Date: GoalsViewUtils.currentWk(),
                        Penalty: parseFloat(penalty.value)
                    });

                    // disable inputs
                    by.setAttribute('disabled', true);
                    errand.setAttribute('disabled', true);
                    penalty.setAttribute('disabled', true);
                }
            }
            else {

                // disable inputs
                by.removeAttribute('disabled');
                errand.removeAttribute('disabled');
                penalty.removeAttribute('disabled');

                // remove this goal
                self.removeGoalFromToBeAdded(GOAL_CATEGORY_TIMED);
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

            // if we have nothing to save, do nothing
            if (self.toBeAddedGoals.length == 0)
                return;

            switch (self.goalsType) {
                case GOAL_TYPE_DAILY: self.dailyGoalsSave(); break;
                case GOAL_TYPE_WEEKLY: self.weeklyGoalsSave(); break;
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
                            self.addGoalToUi(response[inx].Id, response[inx].Type, response[inx].Date,
                                             response[inx].Category, response[inx].Duration, response[inx].MaxDuration,
                                             response[inx].Unit, response[inx].Info, response[inx].Penalty, response[inx].StepReward);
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
                            self.addGoalToUi(response[inx].Id, response[inx].Type, response[inx].Date,
                                             response[inx].Category, response[inx].Duration, response[inx].MaxDuration,
                                             response[inx].Unit, response[inx].Info, response[inx].Penalty, response[inx].StepReward);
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
        self.addGoalToUi = function (id, type, date, category, duration, maxDuration, unit, info, penalty, stepReward) {

            // remove no goals message if necessary
            self.removeNoGoalsMessage();

            var goalList = undefined;
            var goal = undefined;

            switch (self.goalsType) {
                case GOAL_TYPE_DAILY: {

                    goalList = document.getElementById('dailyGoals');
                    goal = self.getGoalForUi(id, type, date, category, duration, maxDuration, unit, info, penalty.toFixed(2), stepReward);
                    break;
                }

                case GOAL_TYPE_WEEKLY: {

                    goalList = document.getElementById('weeklyGoals');
                    goal = self.getGoalForUi(id, type, date, category, duration, maxDuration, unit, info, penalty.toFixed(2), stepReward);
                    break;
                }
            }

            goalList.appendChild(goal);
        };

        // adds a goal to UI on given list
        self.getGoalForUi = function (id, type, date, category, duration, maxDuration, unit, info, penalty, stepReward) {

            var goalHtml = '';

            switch (category) {
                case GOAL_CATEGORY_HABITS: {

                    goalHtml = 'Have <b>' + duration + '</b> to <b>' + maxDuration + '</b> points in <b>' + info + '</b> category or a penalty of <b class="c-red">$ ' + penalty + '</b> for failure to do so.';
                    break;
                }

                case GOAL_CATEGORY_CATEGORY: {

                    goalHtml = 'Have a minimum of <b>' + duration + '</b> minutes in <b>' + info + '</b> category or a penalty of <b class="c-red">$ ' + penalty + '</b> for failure to do so.';

                    break;
                }

                case GOAL_CATEGORY_SCHEDULE: {

                    goalHtml = 'Have a minimum of <b>' + duration + '</b> minutes logged in <i>Schedule</i> or a penalty of <b class="c-red">$ ' + penalty + '</b> for failure to do so.';
                    break;
                }

                case GOAL_CATEGORY_ERRAND: {

                    goalHtml = 'Take between <b>' + duration + '</b> to <b>' + maxDuration + '</b> steps in <b>' + info + '</b> with <b> $ ' + stepReward + '</b> credit on each step or a penalty of <b class="c-red">$ ' + penalty + '</b> for failure to do so.';
                    break;
                }

                case GOAL_CATEGORY_TIMED: {

                    goalHtml = 'Do <b>' + info + '</b> by <b>' + GoalsViewUtils.fromSecondsToTime(duration) + '</b> or a penalty of <b class="c-red">$ ' + penalty + '</b> for failure to do so.';
                    break;
                }
            }

            
            var divValue = document.createElement("div");
            'text-justify pr-2'.split(' ').forEach((v, i, a) => divValue.classList.add(v)); 
            divValue.innerHTML = goalHtml;

            var deleteButton = document.createElement('a');
            deleteButton.innerHTML = '<i class="fa fa-trash fs-pt8r c-red cursor-pointer"></i>';
            deleteButton.setAttribute('onclick', 'GoalsViewUtils.deleteGoal(this, ' + goalsType + ', ' + id + ')');

            var editButton = document.createElement('a');
            editButton.innerHTML = '<i class="fa fa-edit mr-2 fs-pt8r cursor-pointer"></i>';
            editButton.setAttribute('onclick', 'GoalsViewUtils.editGoal(this, ' + goalsType + ', ' + id + ', ' + type + ', ' + date + ', ' + category + ', ' + duration + ', ' + maxDuration + ', ' + unit + ', \'' + info + '\', ' + penalty + ', ' + stepReward + ')');

            var submitEditButton = document.createElement('a');
            submitEditButton.innerHTML = '<i class="fa fa-check c-blue fs-pt8r d-none cursor-pointer"></i>';
            submitEditButton.setAttribute('onclick', 'GoalsViewUtils.submitGoal(this, ' + goalsType + ', ' + id + ', ' + category + ')');

            var cancelEditButton = document.createElement('a');
            cancelEditButton.innerHTML = '<i class="fa fa-times-circle mr-2 c-light-gray fs-pt8r d-none cursor-pointer"></i>';
            cancelEditButton.setAttribute('onclick', 'GoalsViewUtils.cancelEdit(this, ' + goalsType + ', ' + id + ', ' + type + ', ' + date + ', ' + category + ', ' + duration + ', ' + maxDuration + ', ' + unit + ', \'' + info + '\', ' + penalty + ')');

            var divButtons = document.createElement("div");
            'd-flex flex-row ml-1'.split(' ').forEach((v, i, a) => divButtons.classList.add(v)); 
            divButtons.appendChild(editButton);
            divButtons.appendChild(cancelEditButton);       // not displayed initially
            divButtons.appendChild(submitEditButton);       // not displayed initially
            divButtons.appendChild(deleteButton);

            // appends divs to the list element
            var goalDiv = document.createElement('div');
            'd-flex flex-row justify-content-between'.split(' ').forEach((v, i, a) => goalDiv.classList.add(v)); 
            goalDiv.appendChild(divValue);
            goalDiv.appendChild(divButtons);

            var goal = document.createElement("li");
            goal.innerHTML = goalDiv.outerHTML;
            goal.setAttribute('data-category', category);
            goal.setAttribute('data-goal-id', id);

            return goal;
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

        // returns true if no goals are left
        self.areNoGoalsLeft = function () {
            switch (self.goalsType) {
                case GOAL_TYPE_DAILY: {

                    var goalList = document.getElementById('dailyGoals');
                    return goalList.children.length == 0;
                }

                case GOAL_TYPE_WEEKLY: {

                    var goalList = document.getElementById('weeklyGoals');
                    return goalList.children.length == 0;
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

    $(document).on('focus', '.time-picker', function () {

        $(this).datetimepicker({
            format: 'h:mm:ss A',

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
});