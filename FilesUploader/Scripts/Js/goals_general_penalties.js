/**********************************************************************/
/*                         GENERAL PENALTIES                          */
/**********************************************************************/

$(document).ready(function () {
    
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
            amountCell.innerHTML = '$ ' + '<input class="form-control form-control-sm" value=' + amountStr + ' style="width: 60px;"/>';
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
});