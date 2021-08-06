/**********************************************************************/
/*                         GOOD / BAD HABITS                          */
/**********************************************************************/

$(document).ready(function () {

    var GoodBadHabits = function () {

        var self = this;

        // Backend API URLs
        self.ADD_HABIT_URL = document.baseURI + '/Habits/AddHabit?';
        self.UPDATE_HABIT_URL = document.baseURI + '/Habits/UpdateHabit?';
        self.DELETE_HABIT_URL = document.baseURI + '/Habits/DeleteHabit?';
        self.GET_HABITS_URL = document.baseURI + '/Habits/GetHabits';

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
                var category = addHabitIputs[4].value;

                // Post data to server
                self.addHabitPost(name, acronym, plusPoints, minusPoints, category)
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
                            self.addHabitUI(response.Id, response.Name, response.Acronym, response.PlusPoints, response.MinusPoints, response.Category);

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
        self.addHabitPost = function (name, acronym, plusPoints, minusPoints, category) {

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
                "minusPoints": minusPoints,
                "category": category
            }), options)
                .then(function (response) {

                    if (response.url && response.url.includes('/Account/Login'))
                        // send user to login
                        redirectToLoginPage();

                    return response.json();
                });
        };

        // Adds a row to habits table
        self.addHabitUI = function (id, name, acronym, plusPoints, minusPoints, category) {

            var habitsTable = document.getElementById('habits');
            var habitRow = habitsTable.insertRow(habits.rows.length > 0 ? habits.rows.length - 1 : habits.rows.length);

            // set id for the row
            habitRow.setAttribute('data-row-id', id);

            var nameCell = habitRow.insertCell(0);
            nameCell.innerHTML = '<span>' + name + '</span>';
            nameCell.classList.add('text-left');
            nameCell.classList.add('border-right');

            var acronymCell = habitRow.insertCell(1);
            acronymCell.innerHTML = '<span>' + acronym + '</span>';
            acronymCell.classList.add('text-center');
            acronymCell.classList.add('border-right');

            var plusPointsCell = habitRow.insertCell(2);
            plusPointsCell.innerHTML = '<span>' + plusPoints + '</span>';
            plusPointsCell.classList.add('text-center');
            plusPointsCell.classList.add('border-right');

            var minusPointsCell = habitRow.insertCell(3);
            minusPointsCell.innerHTML = '<span>' + minusPoints + '</span>';
            minusPointsCell.classList.add('text-center');
            minusPointsCell.classList.add('border-right');

            var categoryCell = habitRow.insertCell(4);
            categoryCell.innerHTML = '<span>' + category + '</span>';
            categoryCell.classList.add('text-center');
            categoryCell.classList.add('border-right');

            var actionsCell = habitRow.insertCell(5);
            var actionsDiv = document.createElement('div');
            actionsDiv.innerHTML = '<i class="fa c-blue fa-edit link-simple" onclick="Habits.beginEdit(this)"></i>' + 
                                    '<i class="fa c-gray fa-times link-simple d-none" onclick="Habits.cancelEdit(this)"></i>' +
                                    '<i class="fa c-red fa-check link-simple d-none" onclick="Habits.submitEdit(this, ' + id + ')"></i>' +
                                    '<i class="fa c-red fa-trash link-simple" onclick="Habits.delete(this, ' + id + ')"></i>' ;
            actionsCell.classList.add('text-center');
            actionsCell.classList.add('p-2');
            actionsDiv.classList.add('d-flex');
            actionsDiv.classList.add('flex-row');
            actionsDiv.classList.add('justify-content-between');
            actionsCell.innerHTML = actionsDiv.outerHTML;
            
        };

        // palceholder for row edit
        self.lastEditRow = undefined;

        // begins editing a habit
        self.beginEdit = function (ref) {

            // get row
            var row = ref.closest('tr');
            self.lastEditRow = row;

            // get columns
            var cols = row.cells;

            // get reference to spans
            var nameSpan = cols[0].querySelector('span');
            nameSpan.classList.add('d-none');
            var acronymSpan = cols[1].querySelector('span');
            acronymSpan.classList.add('d-none');
            var plusPointsSpan = cols[2].querySelector('span');
            plusPointsSpan.classList.add('d-none');
            var minusPointsSpan = cols[3].querySelector('span');
            minusPointsSpan.classList.add('d-none');
            var categorySpan = cols[4].querySelector('span');
            categorySpan.classList.add('d-none');

            // create inputs
            var nameInput = document.createElement('input');
            nameInput.classList.add('form-control');
            nameInput.classList.add('form-control-sm');
            nameInput.value = nameSpan.innerText.trim();
            var acronymInput = document.createElement('input');
            acronymInput.classList.add('form-control');
            acronymInput.classList.add('form-control-sm');
            acronymInput.value = acronymSpan.innerText.trim();
            var plusPointsInput = document.createElement('input');
            plusPointsInput.classList.add('form-control');
            plusPointsInput.classList.add('form-control-sm');
            plusPointsInput.value = plusPointsSpan.innerText.trim();
            var minusPointsInput = document.createElement('input');
            minusPointsInput.classList.add('form-control');
            minusPointsInput.classList.add('form-control-sm');
            minusPointsInput.value = minusPointsSpan.innerText.trim();
            var categoryInput = document.createElement('input');
            categoryInput.classList.add('form-control');
            categoryInput.classList.add('form-control-sm');
            categoryInput.value = categorySpan.innerText.trim();

            // put inputs 
            cols[0].append(nameInput);
            cols[1].append(acronymInput);
            cols[2].append(plusPointsInput);
            cols[3].append(minusPointsInput);
            cols[4].append(categoryInput);

            // hide / show buttons
            var col = ref.closest('td');
            var btnEdit = col.querySelector('.fa-edit');
            var btnCancel = col.querySelector('.fa-times');
            var btnSubmit = col.querySelector('.fa-check');
            btnEdit.classList.add('d-none');
            btnCancel.classList.remove('d-none');
            btnSubmit.classList.remove('d-none');

        };

        // submits updated habit
        self.submitEdit = function (ref, id) {

            // get row
            var row = ref.closest('tr');
            self.lastEditRow = row;

            // get columns
            var cols = row.cells;

            // get inputs
            var nameInput = cols[0].querySelector('input');
            var acronymInput = cols[1].querySelector('input');
            var plusPointsInput = cols[2].querySelector('input');
            var minusPointsInput = cols[3].querySelector('input');
            var categoryInput = cols[4].querySelector('input');

            // post to server
            self.updateHabitPost(id, nameInput.value, acronymInput.value, plusPointsInput.value, minusPointsInput.value, categoryInput.value)
                .then(function (response) {

                    // if we got error
                    if (response.Error) {
                        // show on UI
                        self.showGlobalError(response.Error);
                    }
                    else {

                        // get spans
                        var nameSpan = cols[0].querySelector('span');
                        var acronymSpan = cols[1].querySelector('span');
                        var plusPointsSpan = cols[2].querySelector('span');
                        var minusPointsSpan = cols[3].querySelector('span');
                        var categorySpan = cols[4].querySelector('span');

                        // set updated value
                        nameSpan.innerText = nameInput.value;
                        acronymSpan.innerText = acronymInput.value;
                        plusPointsSpan.innerText = plusPointsInput.value;
                        minusPointsSpan.innerText = minusPointsInput.value;
                        categorySpan.innerText = categoryInput.value;

                        // remove inputs
                        nameInput.remove();
                        acronymInput.remove();
                        plusPointsInput.remove();
                        minusPointsInput.remove();
                        categoryInput.remove();

                        // show spans
                        nameSpan.classList.remove('d-none');
                        acronymSpan.classList.remove('d-none');
                        plusPointsSpan.classList.remove('d-none');
                        minusPointsSpan.classList.remove('d-none');
                        categorySpan.classList.remove('d-none');

                        // hide / show buttons
                        var col = ref.closest('td');
                        var btnEdit = col.querySelector('.fa-edit');
                        var btnCancel = col.querySelector('.fa-times');
                        var btnSubmit = col.querySelector('.fa-check');
                        btnCancel.classList.add('d-none');
                        btnSubmit.classList.add('d-none');
                        btnEdit.classList.remove('d-none');
                    }
                });
        };

        // cancels editing a habit
        self.cancelEdit = function (ref) {

            // get row
            var row = ref.closest('tr');

            // get columns
            var cols = row.cells;

            // remove inputs
            cols[0].querySelector('input').remove();
            cols[1].querySelector('input').remove();
            cols[2].querySelector('input').remove();
            cols[3].querySelector('input').remove();
            cols[4].querySelector('input').remove();

            // get reference to spans adn show them
            cols[0].querySelector('span').classList.remove('d-none');
            cols[1].querySelector('span').classList.remove('d-none');
            cols[2].querySelector('span').classList.remove('d-none');
            cols[3].querySelector('span').classList.remove('d-none');
            cols[4].querySelector('span').classList.remove('d-none');

            // hide / show buttons
            var col = ref.closest('td');
            var btnEdit = col.querySelector('.fa-edit');
            var btnCancel = col.querySelector('.fa-times');
            var btnSubmit = col.querySelector('.fa-check');
            btnCancel.classList.add('d-none');
            btnSubmit.classList.add('d-none');
            btnEdit.classList.remove('d-none');
        };

        // deletes a habit
        self.delete = function (ref, id) {

            var row = ref.closest('tr');

            // post to server
            self.deleteHabitPost(id)
                .then(function (response) {

                    // if we got error
                    if (response.Error) {
                        // show on UI
                        self.showGlobalError(response.Error);
                    }
                    else {

                        // remove from UI
                        row.remove();
                    }
                });
        };

        // Posts an updated a habit 
        self.updateHabitPost = function (id, name, acronym, plusPoints, minusPoints, category) {

            let options = {
                method: 'POST',
                headers: {
                    'Content-Type':
                        'application/json;charset=utf-8'
                }
            }

            // Post to server
            return fetch(self.UPDATE_HABIT_URL + new URLSearchParams({
                "id" : id,
                "name": name,
                "acronym": acronym,
                "plusPoints": plusPoints,
                "minusPoints": minusPoints,
                "category": category
            }), options)
                .then(function (response) {

                    if (response.url && response.url.includes('/Account/Login'))
                        // send user to login
                        redirectToLoginPage();

                    return response.json();
                });
        };

        // Deletes a habit 
        self.deleteHabitPost = function (id) {

            let options = {
                method: 'POST',
                headers: {
                    'Content-Type':
                        'application/json;charset=utf-8'
                }
            }

            // Post to server
            return fetch(self.DELETE_HABIT_URL + new URLSearchParams({
                "id": id
            }), options)
                .then(function (response) {

                    if (response.url && response.url.includes('/Account/Login'))
                        // send user to login
                        redirectToLoginPage();

                    return response.json();
                });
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
                    self.addHabitUI(response[inx].Id,
                        response[inx].Name,
                        response[inx].Acronym,
                        response[inx].PlusPoints,
                        response[inx].MinusPoints,
                        response[inx].Category);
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