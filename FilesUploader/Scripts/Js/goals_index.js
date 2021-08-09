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

        }

        // Get Daily Goals
        DGoals.getGoals(GoalsViewUtils.currentWk())
            .then(function (response) {

                DGoals.clearGoalsUI();

                // if we got goals
                if (response.length > 0) {

                    // add to UI
                    for (var inx = 0; inx < response.length; inx++) {
                        DGoals.addGoalToUi(response[inx].Id, response[inx].Type, response[inx].Date,
                                           response[inx].Category, response[inx].Duration, response[inx].MaxDuration,
                                           response[inx].Unit, response[inx].Info, response[inx].Penalty, response[inx].StepReward);
                    }
                }
                else {
                    // else show no goals
                    DGoals.showNoGoalsMessage();
                }

            });

        // Get Weekly Goals
        WGoals.getGoals(GoalsViewUtils.currentWk())
            .then(function (response) {

                WGoals.clearGoalsUI();

                // if we got goals
                if (response.length > 0) {

                    // add to UI
                    for (var inx = 0; inx < response.length; inx++) {
                        WGoals.addGoalToUi(response[inx].Id, response[inx].Type, response[inx].Date,
                                           response[inx].Category, response[inx].Duration, response[inx].MaxDuration,
                                           response[inx].Unit, response[inx].Info, response[inx].Penalty, response[inx].StepReward);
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