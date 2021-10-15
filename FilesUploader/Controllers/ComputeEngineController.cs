using FilesUploader.Constants;
using FilesUploader.DAO;
using FilesUploader.Handlers;
using FilesUploader.Models.ComputeEngine;
using FilesUploader.Models.Goals;
using FilesUploader.Utilities;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;
using System.Net;
using Newtonsoft.Json;
using System.IO;
using Stripe;
using static FilesUploader.Constants.PaymentConstants;

namespace FilesUploader.Controllers
{
    /// <summary>
    /// Controller for the Compute Engine Feature
    /// </summary>
    [AllowAnonymous]
    public class ComputeEngineController : Controller
    {
        #region DAOs
        private readonly TableUserTimezoneDAO tableUserTimezoneDAO;
        private readonly TableUsersStateDAO tableUsersStateDAO;
        private readonly TableLoginInfoDAO tableLoginInfoDAO;
        private readonly TablePenaltiesDAO tablePenaltiesDAO;
        private readonly TableScheduleDAO tableScheduleDAO;
        private readonly TableGoalsMetaDAO tableGoalsMetaDAO;
        private readonly TableGoalsDAO tableGoalsDAO;
        private readonly TableHabitsDAO tableHabitsDAO;
        private readonly TableUserBankAccountsDAO tableUserBankAccountsDAO;
        private readonly TableUserBankAccountsDetailDAO tableUserBankAccountsDetailDAO;
        private readonly TableChargesDAO tableChargesDAO;
        private readonly TableChargesAndRefundsDetailDAO tableChargesAndRefundsDetailsDAO;
        private readonly TableUsersWalletDAO tableUsersWalletDAO;
        private readonly TableUserDevicesDAO tableUserDevicesDAO;
        #endregion

        #region Stripe
        // Stripe client needed for Stripe related operations
        private readonly StripeClient stripeClient;
        #endregion

        // reference to handlers
        private readonly GoalsHandler goalsHandler;
        private readonly ComputeEngineHandler handler;
        private readonly PaymentHandler paymentHandler;
        
        #region CTOR
        public ComputeEngineController()
        {
            // Instantiate Stripe client
            stripeClient = new StripeClient(PaymentConstants.STRIPE_SECRET_KEY);

            tableUserTimezoneDAO = new TableUserTimezoneDAO();
            tableUsersStateDAO = new TableUsersStateDAO();
            tableLoginInfoDAO = new TableLoginInfoDAO();
            tablePenaltiesDAO = new TablePenaltiesDAO();
            tableGoalsMetaDAO = new TableGoalsMetaDAO();
            tableScheduleDAO = new TableScheduleDAO();
            tableGoalsDAO = new TableGoalsDAO();
            tableHabitsDAO = new TableHabitsDAO();
            tableUserBankAccountsDAO = new TableUserBankAccountsDAO();
            tableUserBankAccountsDetailDAO = new TableUserBankAccountsDetailDAO();
            tableChargesDAO = new TableChargesDAO();
            tableChargesAndRefundsDetailsDAO = new TableChargesAndRefundsDetailDAO();
            tableUsersWalletDAO = new TableUsersWalletDAO();
            tableUserDevicesDAO = new TableUserDevicesDAO();

            // instantiate handlers
            goalsHandler = new GoalsHandler(tablePenaltiesDAO, tableScheduleDAO, tableGoalsDAO, tableHabitsDAO, tableUserTimezoneDAO);
            handler = new ComputeEngineHandler(tableUserTimezoneDAO, tableUsersStateDAO, tablePenaltiesDAO, tableGoalsMetaDAO);
            paymentHandler = new PaymentHandler(tableUserBankAccountsDAO, tableUserBankAccountsDetailDAO, tableChargesDAO, tableChargesAndRefundsDetailsDAO, tableUsersWalletDAO, stripeClient);
        }
        #endregion

        //
        // APIs
        //

        #region public ActionResult ComputeDailyPenalties(string authKey, string date)
        /// <summary>
        /// Computes Daily Penalty for all the users
        /// </summary>
        /// <param name="authKey">API Authorization key</param>
        /// <param name="date">(optional) date for which penalty is to be calculated, defaults to yesterday</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult ComputeDailyPenalties(string authKey, string date)
        {
            if (GeneralConstants.API_AUTH_KEY.Equals(authKey))
            {
                try
                {
                    // read debug options
                    ComputeEngineDebugOptions debugOptions = GetDebugOptions();

                    // placeholder for penalty charges
                    var penaltyCharges = new List<(long UserId, long Amount, string Reason)>();

                    // get the date for yesterday if date argument not provided
                    var dateYesterday = !string.IsNullOrEmpty(date) ?
                                            DateTime.ParseExact(date, GeneralConstants.DT_FORMAT3, CultureInfo.InvariantCulture).Date :
                                            DateTime.UtcNow.AddDays(-1).Date;

                    // get week for the date
                    var currentWeek = DateTimeUtilities.GetStartOfTheWeek(dateYesterday);

                    // get all users
                    var usersInfo = tableLoginInfoDAO.SelectAll();

                    // go over each user
                    foreach (var userInfo in usersInfo)
                    {
                        // get id of user
                        var userId = Utils.ToLong(userInfo[TableLoginInfoDAO.TBL_COL_ID]);

                        // if this isn't the user we supposed to debug
                        if (debugOptions != null && debugOptions.UserId != userId)
                            continue; // move to next

                        // get timezone of user
                        var userTimezone = tableUserTimezoneDAO.Select(userId);

                        // default to server timezone if the timezone is empty
                        if (string.IsNullOrEmpty(userTimezone))
                            userTimezone = DateTimeUtilities.GetServerTimezone().ToString();

                        // get yesterday in user timezone
                        var yesterdayInUserTimezone = DateTimeUtilities.GetDateTime(dateYesterday, userTimezone)
                                                                       .ToDateTime();
                                                
                        // get goals for this user
                        var userGoals = goalsHandler.GetGoals(userId, GoalTypes.Daily, currentWeek);

                        // get user state
                        var userState = UserStateUtilities.GetUserState(tableUsersStateDAO, userId, currentWeek);

                        // if we should ignore entries already stored 
                        // and use the ones we have been provided with
                        if (debugOptions != null && debugOptions.UserId == userId)
                        {
                            if (debugOptions.IgnoreStoredEntries)
                                #region Empty existing entries
                                if (userState.Entries[dateYesterday] != null)
                                {
                                    // clear the entries
                                    userState.Entries[dateYesterday].Clear();
                                    // clear amount and points
                                    userState.Amount[dateYesterday] = 0;
                                    userState.Points[dateYesterday] = 0;
                                }
                            #endregion

                            // add the entries to user state
                            if (debugOptions.UserEntries != null)
                            {
                                var dateInUserTimezone = DateTimeUtilities.GetDateTime(dateYesterday, userTimezone).ToDateTime();
                                foreach (var entry in debugOptions.UserEntries)
                                {
                                    #region Set UTC Time in entry and update state
                                    // and set time in UTC
                                    if (entry is UserEvent)
                                    {
                                        var evt = entry as UserEvent;
                                        if (string.IsNullOrEmpty(evt.Time))
                                            evt.Time = DateTimeUtilities.ToTime(DateTimeUtilities.ToUtc(evt.DateTime, userTimezone),
                                                                            DateTimeConstants.HH_MM_SS);

                                        // update state
                                        UserStateUtilities.AddEntry(userState, dateInUserTimezone, evt);
                                        UserStateUtilities.AddPoints(userState, dateInUserTimezone, evt.Points);
                                        UserStateUtilities.AddAmount(userState, dateInUserTimezone, evt.Amount);
                                    }
                                    else if (entry is UserSchedule)
                                    {
                                        var schd = entry as UserSchedule;
                                        if (string.IsNullOrEmpty(schd.Time))
                                            schd.Time = DateTimeUtilities.ToTime(DateTimeUtilities.ToUtc(schd.DateTime, userTimezone),
                                                                            DateTimeConstants.HH_MM_SS);

                                        // update state
                                        UserStateUtilities.AddEntry(userState, dateInUserTimezone, schd);
                                    }
                                    #endregion
                                }
                            }
                        }

                        // get entries for the yesterday
                        var entriesYesterday = userState.Entries.ContainsKey(dateYesterday)
                                                ? userState.Entries[dateYesterday] : null;


                        // get points for the yesterday
                        var pointsYesterday = userState.Points.ContainsKey(dateYesterday)
                                                ? userState.Points[dateYesterday] : 0;

                        // -----------------------------------
                        // 1. Compute general penalties
                        // -----------------------------------
                        var generalPenalties = handler.ComputeGeneralPenalties(userId, dateYesterday, 
                                                                                entriesYesterday, pointsYesterday);

                        // -----------------------------------
                        // 2. Compute Timed Goal penalties
                        // -----------------------------------

                        // filter timed goals
                        List<Goal> timedGoals = (userGoals?.Where(goal => goal.Category == GoalCategories.Timed)).ToList();

                        // compute penalty
                        var timedGoalPenalties = handler.ComputePenaltyTimedBasedGoals(dateYesterday, 
                                                                                        timedGoals, 
                                                                                        entriesYesterday);
                        
                        // -----------------------------------
                        // 3. Compute Step Goal penalties
                        // -----------------------------------
                        
                        // filter step goals
                        List<Goal> stepGoals = (userGoals?.Where(goal => goal.Category == GoalCategories.Errand)).ToList();

                        // compute penalty
                        var stepGoalPenalties = handler.ComputePenaltyStepBasedGoals(dateYesterday,
                                                                                      stepGoals,
                                                                                      entriesYesterday);

                        // -----------------------------------
                        // 4. Compute Habit Goal penalties
                        // -----------------------------------

                        // filter habit goals
                        List<Goal> habitGoals = (userGoals?.Where(goal => goal.Category == GoalCategories.Habits)).ToList();

                        // compute penalty
                        var habitGoalPenalties = handler.ComputePenaltyForHabitBasedGoals(dateYesterday,
                                                                                          habitGoals,
                                                                                          entriesYesterday);

                        // -----------------------------------
                        // 5. Compute Schedule Goal penalties
                        // -----------------------------------

                        // filter schedule goals
                        List<Goal> scheduleGoals = (userGoals?.Where(goal => goal.Category == GoalCategories.Category || goal.Category == GoalCategories.Schedule)).ToList();

                        // compute penalty
                        var scheduleGoalPenalties = handler.ComputePenaltyForScheduleBasedGoals(dateYesterday,
                                                                                                scheduleGoals,
                                                                                                entriesYesterday);

                        // if debug options were provided
                        if (debugOptions != null && debugOptions.UserId == userId)
                        {
                            // read the user state again
                            // to avoid any contamination due to debug options
                            userState = UserStateUtilities.GetUserState(tableUsersStateDAO, userId, currentWeek);
                        }

                        // add penalties to the state
                        UserStateUtilities.AddPenalties(userState, dateYesterday, generalPenalties);
                        UserStateUtilities.AddPenalties(userState, dateYesterday, timedGoalPenalties);
                        UserStateUtilities.AddPenalties(userState, dateYesterday, stepGoalPenalties);
                        UserStateUtilities.AddPenalties(userState, dateYesterday, habitGoalPenalties);
                        UserStateUtilities.AddPenalties(userState, dateYesterday, scheduleGoalPenalties);

                        // return if we were just debugging
                        if(debugOptions != null && debugOptions.UserId == userId)
                            return Content(JsonConvert.SerializeObject(userState));
                        
                        // and save updated state in database
                        UserStateUtilities.UpdateUserState(tableUsersStateDAO, currentWeek, userId, userState);

                        // add to penalties for the purpose of charging
                        userState.Penalties[dateYesterday]?
                            .ForEach(g => penaltyCharges.Add((userId, g.Amount, g.Reason)));

                    }

                    // Charges the penalties
                    foreach(var (userId, amountInCents, reason) in penaltyCharges)
                    {
                        // query database to find out if user has mobile registered with us
                        var userMobile = tableUserDevicesDAO.Select(userId);

                        // invoke handler
                        paymentHandler.Charge(userId, userMobile,
                                              // amount to charge and textual reason
                                              amountInCents, reason,
                                              string.Empty,
                                              ChargeFor.Penalty, -1);
                    }

                }
                catch (Exception e)
                {
                    // error
                    return Error(e.Message);
                }
            }

            return Unauthorized();
        }
        #endregion

        #region public string GetUserState(long userId)
        /// <summary>
        /// Returns the State of the given user for a given date (week)
        /// If the date is not provided as input, then the current week's
        /// user state is returned
        /// </summary>
        /// <param name="userId">If of the user whose state is to be returned</param>
        /// <param name="date">(optional) date within a week whose state is to be returned</param>
        /// <returns></returns>
        public string GetUserState(long userId, string date)
        {
            // get the date for start of the week if date argument not provided
            var week = !string.IsNullOrEmpty(date) ?
                                    DateTimeUtilities.GetStartOfTheWeek(DateTime.ParseExact(date, GeneralConstants.DT_FORMAT3, CultureInfo.InvariantCulture).Date) :
                                    DateTimeUtilities.GetCurrentWeekStart();

            // get user state
            var userState = UserStateUtilities.GetUserState(tableUsersStateDAO,
                                                            userId,
                                                            week);

            return JsonConvert.SerializeObject(userState);
        }
        #endregion

        //
        // Helpers
        //

        #region private ComputeEngineDebugOptions GetDebugOptions()
        /// <summary>
        /// Gets the debug options as set in API
        /// </summary>
        /// <returns></returns>
        private ComputeEngineDebugOptions GetDebugOptions()
        {
            ComputeEngineDebugOptions debugOptions = null;

            // get debug options, if any
            var bodyStream = new StreamReader(Request.InputStream);
            bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
            var bodyText = bodyStream.ReadToEnd();
            if (!string.IsNullOrEmpty(bodyText))
                debugOptions = JsonConvert.DeserializeObject<ComputeEngineDebugOptions>(bodyText);

            return debugOptions;
        }
        #endregion

        #region HTTP Status Codes
        /// <summary>
        /// Status Code for Okay
        /// </summary>
        /// <returns></returns>
        public ActionResult Ok()
        {
            return new HttpStatusCodeResult(System.Net.HttpStatusCode.OK);
        }

        /// <summary>
        /// Status Code for Error
        /// </summary>
        /// <returns></returns>
        public ActionResult Error(string errorDescription)
        {
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, errorDescription);
        }

        /// <summary>
        /// Status for informing that authorization is needed
        /// </summary>
        /// <returns></returns>
        public ActionResult Unauthorized()
        {
            return new HttpStatusCodeResult(HttpStatusCode.Unauthorized);
        }
        #endregion
    }
}