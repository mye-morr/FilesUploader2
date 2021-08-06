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

        if (!selective) {

            // Get habits from backend
            Habits.getHabits()
                .then(function (response) {

                    Habits.clearHabitsUI();

                    // set on UI
                    Habits.setHabits(response);
                });
        }
    };

    // invoked when body load completes
    // this shuld always be last function
    window._onBodyLoad = function () {

        // invoke handler
        bodyLoad();

    }.apply();

});