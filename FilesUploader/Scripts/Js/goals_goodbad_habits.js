/**********************************************************************/
/*                         GOOD / BAD HABITS                          */
/**********************************************************************/

$(document).ready(function () {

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
                for (var inx = habitsTable.rows.length - 2; inx >= 1; inx--) {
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

});