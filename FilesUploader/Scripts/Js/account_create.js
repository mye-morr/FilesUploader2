/*************************************************************************************
*
*                                   J A V A S C R I P T
*
*                                          F O R
*
*                                      ACCOUNT/CREATE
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

    // Detects local timezone of user and sets value in field
    var detectTimezone = function() {
        $('form #TimezoneName').val(Intl.DateTimeFormat().resolvedOptions().timeZone);
    }.apply();
});