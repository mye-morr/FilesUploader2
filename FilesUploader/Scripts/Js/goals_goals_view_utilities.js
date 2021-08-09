$(document).ready(function () {

    /**********************************************************************/
    /*                                GOALS                               */
    /**********************************************************************/

    var GoalsViewUtilities = function () {

        var self = this;

        // Backend API URLs
        self.UPDATE_GOAL = document.baseURI + '/Goals/UpdateGoal?';
        self.DELETE_GOAL = document.baseURI + '/Goals/DeleteGoal?';

        // deletes a goal
        self.deleteGoal = function (goalRef, goalsType, id) {
           
            // remove goal in backend and on UI
            self._deleteGoal(id)
                .then(function () {
                    // remove the goal from UI
                    self._removeGoalFromUi(goalRef);

                    // show message for success
                    showGlobalMessage('Goal deleted successfully');

                    // if no goals are left, show no goals message
                    if (self.areNoGoalsLeft(goalsType))
                        self.showNoGoalsMessage(goalsType);
                });
        };

        // edits a goal
        self.editGoal = function (goalRef, goalsType, id, type, date, category, duration, maxDuration, unit, info, penalty, stepReward) {

            // get edit goal
            var goal = self._getEditGoalUi(goalsType, category);

            // show goal on UI
            var div = self._getGoalDisplayDiv(goalRef)
            div.innerHTML = goal.outerHTML;

            // set values for input
            self._setValues(div, goalsType, id, type, date, category, duration, maxDuration, unit, info, penalty, stepReward);

            // get reference to buttons
            var buttons = self._getGoalButtonsDiv(goalRef).querySelectorAll('i');

            // show relevant buttons
            buttons[0].classList.add('d-none');     // edit
            buttons[1].classList.remove('d-none');  // cancel
            buttons[2].classList.remove('d-none');  // submit
            buttons[3].classList.add('d-none');     // delete
        }; 

        // cancels editing a goal on UI
        self.cancelEdit = function (goalRef, goalsType, id, type, date, category, duration, maxDuration, unit, info, penalty, stepReward) {

            // get html for the goal
            var goal = self._getGoalForUi(goalsType, id, type, date, category, duration, maxDuration, unit, info, penalty, stepReward);

            // get reference to buttons
            var buttons = self._getGoalButtonsDiv(goalRef).querySelectorAll('i');

            // show goal on UI
            self._getGoalDisplayDiv(goalRef).innerHTML = goal.querySelector('div div').innerHTML;

            // show relevant buttons
            buttons[0].classList.remove('d-none');      // edit
            buttons[1].classList.add('d-none');         // cancel
            buttons[2].classList.add('d-none');         // submit
            buttons[3].classList.remove('d-none');      // delete
        };

        // submits goal to server which is edited
        self.submitGoal = function (goalRef, goalsType, id, category) {

            // get values from form
            var goalData = self._getValues(self._getGoalDisplayDiv(goalRef), goalsType, id, category);

            // if we got the data
            if (goalData != undefined) {

                // get reference to buttons
                var buttons = self._getGoalButtonsDiv(goalRef).querySelectorAll('i');

                // Post to server
                self._updateGoal(goalData)
                    .then(function (response) {

                        // once goal is submitted, show on  UI
                        var goal = self._getGoalForUi(goalsType, response.Id, response.Type, response.Date, response.Category, response.Duration, response.MaxDuration,
                                                                 response.Unit, response.Info, response.Penalty, response.StepReward);

                        // show goal on UI
                        self._getGoalDisplayDiv(goalRef).innerHTML = goal.querySelector('div div').innerHTML;

                        // show relevant buttons
                        buttons[0].classList.remove('d-none');      // edit
                        buttons[1].classList.add('d-none');         // cancel
                        buttons[2].classList.add('d-none');         // submit
                        buttons[3].classList.remove('d-none');      // delete

                        // show message for success
                        showGlobalMessage('Goal updated successfully');
                    });
            }
        };

        // Submits data to server for goal update
        self._updateGoal = function (goalData) {

            let options = {
                method: 'POST',
                headers: {
                    'Content-Type':
                        'application/json;charset=utf-8'
                },
                body: JSON.stringify(goalData)
            }

            // Post to server
            return fetch(self.UPDATE_GOAL, options)
                .then(function (response) {

                    if (response.url && response.url.includes('/Account/Login'))
                        // send user to login
                        redirectToLoginPage();

                    return response.json();
                });
        };

        // Submits data to server for goal delete
        self._deleteGoal = function (goalId) {

            let options = {
                method: 'POST',
                headers: {
                    'Content-Type':
                        'application/json;charset=utf-8'
                }
            }

            // Post to server
            return fetch(self.DELETE_GOAL + new URLSearchParams({
                "goalId": parseInt(goalId)
            }), options)
                .then(function (response) {

                    if (response.url && response.url.includes('/Account/Login'))
                        // send user to login
                        redirectToLoginPage();

                    return response.json();
                });
        };

        // get goal html to be put on UI
        self._getGoalForUi = function (goalsType, id, type, date, category, duration, maxDuration, unit, info, penalty, stepReward) {
            switch (goalsType) {
                case GOAL_TYPE_DAILY: {
                    return DGoals.getGoalForUi(id, type, date, category, duration, maxDuration, unit, info, penalty, stepReward);
                }
                case GOAL_TYPE_WEEKLY: {
                    return WGoals.getGoalForUi(id, type, date, category, duration, maxDuration, unit, info, penalty, stepReward);
                }
            }
        };

        // removes the goal from UI
        self._removeGoalFromUi = function (goalRef) {
            self._getGoalParent(goalRef).remove();
        }

        // gets goal parent till 'li'
        self._getGoalParent = function (goalRef) {
            return goalRef.parentElement.parentElement.parentElement;
        }

        // get reference to goal display div
        self._getGoalDisplayDiv = function(goalRef) {
            return self._getGoalParent(goalRef).querySelectorAll('div')[1];
        };

        // get the reference to goal buttons div
        self._getGoalButtonsDiv = function(goalRef) {
            return self._getGoalParent(goalRef).querySelectorAll('div')[3];
        };

        // get the edit goal view for UI
        self._getEditGoalUi = function (goalsType, category) {

            var goalModal = undefined;

            // get reference to goal modal
            if (goalsType == GOAL_TYPE_DAILY)
                goalModal = document.getElementById('addDailyGoalModal');
            if (goalsType == GOAL_TYPE_WEEKLY)
                goalModal = document.getElementById('addWeeklyGoalModal');

            // get li in the modal
            listItems = goalModal.getElementsByTagName('li');

            var div = document.createElement('div');
            'd-flex flex-column mb-2'.split(' ').forEach((v, i, a) => div.classList.add(v)); 

            // get div based on category
            switch (category) {

                case GOAL_CATEGORY_HABITS: {
                    div.innerHTML = listItems[0].querySelector('div.flex-column').innerHTML;
                    break;
                }

                case GOAL_CATEGORY_SCHEDULE: {
                    div.innerHTML = listItems[1].querySelector('div.flex-column').innerHTML;
                    break;
                }

                case GOAL_CATEGORY_CATEGORY: {
                    div.innerHTML = listItems[2].querySelector('div.flex-column').innerHTML;
                    break;
                }

                case GOAL_CATEGORY_TIMED: {
                    div.innerHTML = listItems[3].querySelector('div.flex-column').innerHTML;
                    break;
                }

                case GOAL_CATEGORY_ERRAND: {
                    div.innerHTML = listItems[4].querySelector('div.flex-column').innerHTML;
                    break;
                }
            }

            return div;
        }

        // shows no goals message in list in case there are no goals
        self.showNoGoalsMessage = function (goalsType) {
            // get reference to goal modal
            if (goalsType == GOAL_TYPE_DAILY)
                DGoals.showNoGoalsMessage();
            if (goalsType == GOAL_TYPE_WEEKLY)
                WGoals.showNoGoalsMessage();
        };

        // checks if no goals are left in goal list
        self.areNoGoalsLeft = function (goalsType) {
            // get reference to goal modal
            if (goalsType == GOAL_TYPE_DAILY)
                return DGoals.areNoGoalsLeft();
            if (goalsType == GOAL_TYPE_WEEKLY)
                return WGoals.areNoGoalsLeft();
        };

        // set values in the input boxes
        self._setValues = function (ref, goalsType, id, type, date, category, duration, maxDuration, unit, info, penalty, stepReward) {

            // get inputs
            var inputs = ref.querySelectorAll('input');
            for (var i = 0; i < inputs.length; i++) {
                inputs[i].removeAttribute('disabled');
            }

            switch (category) {
                case GOAL_CATEGORY_HABITS: {

                    // and set values
                    inputs[0].value = duration;     // minPoints
                    inputs[1].value = maxDuration;  // maxPoints
                    inputs[2].value = penalty;      // penalty

                    // get selects
                    var select = ref.querySelector('select');
                    select.value = info;            // habits category
                    select.removeAttribute('disabled');

                    break;
                }

                case GOAL_CATEGORY_SCHEDULE: {

                    // and set values
                    inputs[0].value = duration; // minutes
                    inputs[1].value = penalty; // penalty

                    break;
                }

                case GOAL_CATEGORY_CATEGORY: {

                    // get selects
                    var selects = ref.querySelectorAll('select');
                    selects[0].value = info; // category
                    selects[0].removeAttribute('disabled');

                    // and set values
                    inputs[0].value = duration; // minutes
                    inputs[1].value = penalty; // penalty

                    break;
                }

                case GOAL_CATEGORY_TIMED: {

                    // and set values
                    inputs[0].value = info; // times
                    inputs[1].value = self.fromSecondsToTime(duration); // by
                    inputs[1].classList.add('time-picker');
                    inputs[2].value = penalty; // penalty

                    break;
                }

                case GOAL_CATEGORY_ERRAND: {

                    // and set values
                    inputs[0].value = duration;     // min times
                    inputs[1].value = maxDuration;  // max times
                    inputs[2].value = info;         // errand
                    inputs[3].value = stepReward;   // credit
                    inputs[4].value = penalty;      // penalty

                    break;
                }
            }
        }

        // get values from the input boxes
        self._getValues = function (ref, goalsType, id, category) {

            // get inputs
            var inputs = ref.querySelectorAll('input');
            var select = ref.querySelector('select');

            // palceholder for goal data
            var goalData = undefined;

            switch (category) {
                case GOAL_CATEGORY_HABITS: {

                    // get reference to points
                    var elMinPoints = inputs[0];
                    var elMaxPoints = inputs[1];
                    var penalty = inputs[2];
                    var elCategory = select;

                    // indicator if form has error
                    var hasError = false

                    // if value for points/penalty is not defined
                    if (elMinPoints.value == '' || elMaxPoints.value == '' ||
                        parseInt(elMaxPoints.value) <= parseInt(elMinPoints.value) ||
                        penalty.value == '' || elCategory.value == 'None') {
                        hasError = true;
                        self.showError(ref);
                    }

                    // move ahead if all good
                    if (!hasError) {

                        // add goal to list
                        goalData = {
                            Id: id,
                            Type: goalsType,
                            Category: GOAL_CATEGORY_HABITS,
                            Unit: GOAL_UNIT_POINTS,
                            Duration: parseInt(elMinPoints.value),          // Min Habit Points
                            MaxDuration: parseInt(elMaxPoints.value),       // Max Habit Points
                            Info: elCategory.value,                         // Habits Category
                            Date: self.currentWk(),
                            Penalty: parseFloat(penalty.value)
                        };

                    }

                    break;
                }

                case GOAL_CATEGORY_SCHEDULE: {

                    // get reference to inputs
                    var minutes = inputs[0];
                    var penalty = inputs[1];

                    // indicator if form has error
                    var hasError = false

                    // if value for points/penalty is not defined
                    if (minutes.value == '' || penalty.value == '') {
                        hasError = true;
                        self.showError(ref);
                    }

                    // move ahead if all good
                    if (!hasError) {

                        // add goal to list
                        goalData = {
                            Id: id,
                            Type: goalsType,
                            Category: GOAL_CATEGORY_SCHEDULE,
                            Unit: GOAL_UNIT_MINS,
                            Duration: parseInt(minutes.value),
                            Info: undefined,
                            Date: self.currentWk(),
                            Penalty: parseFloat(penalty.value)
                        };

                    }

                    break;
                }

                case GOAL_CATEGORY_CATEGORY: {

                    // get selects
                    var category = select;

                    // get reference to inputs
                    var minutes = inputs[0];
                    var penalty = inputs[1];

                    // indicator if form has error
                    var hasError = false

                    // if value for minutes/penalty is not defined or category is not selected
                    if (minutes.value == '' || penalty.value == '' || category.value == 'None') {
                        hasError = true;
                        self.showError(ref);
                        ref.checked = false;
                    }

                    // move ahead if all good
                    if (!hasError) {

                        // add goal to list
                        goalData = {
                            Id: id,
                            Type: goalsType,
                            Category: GOAL_CATEGORY_CATEGORY,
                            Unit: GOAL_UNIT_MINS,
                            Duration: parseInt(minutes.value),
                            Info: category.value,
                            Date: self.currentWk(),
                            Penalty: parseFloat(penalty.value)
                        };
                    }

                    break;
                }

                case GOAL_CATEGORY_ERRAND: {

                    // and set values
                    var elMinTimes = inputs[0];     // min times
                    var elMaxTimes = inputs[1];     // max times
                    var elErrand = inputs[2];       // errand
                    var elStepReward = inputs[3];   // step reward
                    var elPenalty = inputs[4];      // penalty

                    // indicator if form has error
                    var hasError = false

                    // if value for points/penalty is not defined
                    if (elMinTimes.value == '' || elMaxTimes.value == '' ||
                        parseInt(elMaxTimes.value) <= parseInt(elMinTimes.value) ||
                        elPenalty.value == '' || elErrand.value == '' || elStepReward.value == '') {
                        hasError = true;
                        self.showError(ref);
                    }

                    if (!hasError) {
                        goalData = {
                            Id: id,
                            Type: goalsType,
                            Category: GOAL_CATEGORY_ERRAND,
                            Unit: GOAL_UNIT_TIMES,
                            Duration: parseInt(elMinTimes.value),
                            MaxDuration: parseInt(elMaxTimes.value),
                            Info: elErrand.value,
                            Date: self.currentWk(),
                            Penalty: parseFloat(elPenalty.value),
                            StepReward: parseFloat(elStepReward.value)
                        };
                    }

                    break;
                }

                case GOAL_CATEGORY_TIMED: {

                    // and set values
                    var elErrand = inputs[0].value; // errand
                    var by = inputs[1].value; // by
                    var penalty = inputs[2].value; // penalty

                    goalData = {
                        Id: id,
                        Type: goalsType,
                        Category: GOAL_CATEGORY_TIMED,
                        Unit: GOAL_UNIT_SECS_FROM_MIDNIGHT,
                        Duration: self.fromTimeToSeconds(by),
                        Info: elErrand,
                        Date: self.currentWk(),
                        Penalty: parseFloat(penalty)
                    };

                    break;
                }
            }

            // return goal data
            return goalData;
        }

        // shows error message
        self.showError = function (ref) {
            ref.getElementsByClassName('error')[0].classList.remove('d-none');
        };

        // Converts given time string to seconds since midnight
        self.fromTimeToSeconds = function (timeVal) {

            m1 = moment(timeVal, "h:mm:ss A");
            m2 = moment().startOf('day');
            return m1.diff(m2, 'seconds');
        };

        // Converts given seconds since midnight to the absolute time
        self.fromSecondsToTime = function (secs) {

            return moment().startOf('day').add(secs, 'seconds').format("h:mm:ss A");
        };

        // converts moment date to given format
        self.currentWk = function () {
            return Week.getCurrWkStart().format('MM/DD/YYYY');
        };

    };

    window.GoalsViewUtils = new GoalsViewUtilities();

});