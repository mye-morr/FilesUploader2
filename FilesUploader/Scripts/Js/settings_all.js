/*************************************************************************************
*
*                                   J A V A S C R I P T
*
*                                          F O R
*
*                                      SETTINGS/ALL
*
**************************************************************************************/

$(document).ready(function () {

    // Setup mobile mask
    $('.mobile-mask').keydown(function (e) {

        var key = e.charCode || e.keyCode || 0;

        return (
            key == 8 ||     // backspace / delete
            key == 9 ||     // tab
            key == 13 ||    // enter
            key == 46 ||    // delete
            key == 16 || key == 187 ||   // shift +
            key == 107 ||    // numpad +
            (key >= 35 && key <= 40) ||    // end / home / left / up / right / down
            (key >= 48 && key <= 57) ||    // 0-9
            (key >= 96 && key <= 105));    // Numpad 0-9
    });

    // 
    // Handler for Verify now link click on settings
    // Sets the clicked account to the modal
    //
    $('.verify-now-link').click(function () {

        // fields to copy
        var fieldsToCopy = ['.bank-name', '.bank-acc-last4', '.bank-account-name', '.bank-account-token'];
        var fieldProperties = ['textContent', 'textContent', 'textContent', 'value' ];

        // Get the root of the caller's container
        var bankAccDetails = $(this).parentsUntil('.bankAccountDetails');
        // Get the modal container where this data is to be copied
        var verifyBankAcc = $('#verifyBankAccountModal .modal-body');

        // Go over each field to be copied
        for (var fieldInx = 0; fieldInx < fieldsToCopy.length; fieldInx++) {
            // and copy value
            if (fieldProperties[fieldInx] == "textContent")
                verifyBankAcc[0].querySelector(fieldsToCopy[fieldInx]).textContent = bankAccDetails[4].querySelector(fieldsToCopy[fieldInx]).textContent;
            else if (fieldProperties[fieldInx] == "value")
                verifyBankAcc[0].querySelector(fieldsToCopy[fieldInx]).value = bankAccDetails[4].querySelector(fieldsToCopy[fieldInx]).value;
        }

        // Copy bank account token number also
        //$('#verifyBankAccountModal .modal-body #VerifyBankAccountForm_BankAccount_BankAccountToken').val($(this).attr('data-bank-token'));
    });


    // Invoke when Update button on Transaction Management is pressed
    window.onTransactionManagementUpdate = function () {

        var phoneNumbers = []
        var error = false;

        var inx = 0;
        while (true) {
            // Get reference to phone number dropdown
            var phoneNumDropDown = document.getElementsByName('[' + inx + '].PhoneNumber')[0];

            // and if we could find, then it no more exists
            if (phoneNumDropDown == undefined)
                break;

            // if this phone number is already present
            if (phoneNumbers.includes(phoneNumDropDown.value)) {
                // then it is error
                error = true;
                break;
            }
            else {

                // otherwise push to list
                phoneNumbers.push(phoneNumDropDown.value);
            }

            inx++;
        }

        // if we have error
        if (error) {
            var errorBox = document.getElementsByClassName('transaction-management')[0].getElementsByClassName('error')[0];
            errorBox.innerHTML = "Different phone numbers must be selected in phone number drop-downs";
            return false;
        }

        // all good
        return true;
    };
});