using FilesUploader.Handlers;
using FilesUploader.DAO;
using Stripe;
using System;
using System.Web.Mvc;
using System.IO;
using FilesUploader.Constants;
using System.Collections.Generic;
using FilesUploader.Utilities;
using System.Reflection;
using System.Net;
using System.Web.Helpers;
using Newtonsoft.Json;
using System.Linq;
using System.Globalization;
using static FilesUploader.Constants.LoggingConstants;
using static FilesUploader.Constants.PlanConstants;
using FilesUploader.Models.Goals;

namespace FilesUploader.Controllers
{
    /// <summary>
    /// This controller class handles the WebHooks 
    /// for the application
    /// </summary>
    [AllowAnonymous]
    public class WebHookController : Controller
    {
        #region Handlers
        // reference to handler
        private readonly WebHookHandler webHookHandler;
        private readonly PaymentHandler paymentHandler;
        private readonly GoalsHandler goalsHandler;
        #endregion

        #region DAOs
        // reference to DAO
        private readonly TableUserBankAccountsDAO tableUserBankAccountsDAO;
        private readonly TableUserBankAccountsDetailDAO tableUserBankAccountsDetailDAO;
        private readonly TablePlansDAO tablePlansDAO;
        private readonly TableChargesDAO tableChargesDAO;
        private readonly TableScheduleDAO tableScheduleDAO;
        private readonly UserTablesDAO userTablesDAO;
        private readonly TableUserTimezoneDAO tableUserTimezoneDAO;
        private readonly TableUserCommunicationDAO tableUserCommunicationDAO;
        private readonly TableLoginInfoDAO tableLoginInfoDAO;
        private readonly TableChargesAndRefundsDetailDAO tableChargesAndRefundsDetailsDAO;
        private readonly TableHabitsDAO tableHabitsDAO;
        private readonly TableEventsDAO tableEventsDAO;
        private readonly TablePenaltiesDAO tablePenaltiesDAO;
        private readonly TableGoalsDAO tableGoalsDAO;
        private readonly TableGoalsMetaDAO tableGoalsMetaDAO;
        private readonly TableUserDevicesDAO tableUserDevicesDAO;
        private readonly TablePlansAppealsDAO tablePlansAppealsDAO;
        private readonly TableUsersWalletDAO tableUsersWalletDAO;
        #endregion

        #region Stripe
        // Stripe client needed for Stripe related operations
        private readonly StripeClient stripeClient;
        #endregion

        // reference to Logger
        private readonly ILogger logger;

        #region CTOR
        // Constructor
        public WebHookController()
        {
            // Instantiate Stripe client
            stripeClient = new StripeClient(PaymentConstants.STRIPE_SECRET_KEY);

            // instantiate DAOs
            tableUserBankAccountsDAO = new TableUserBankAccountsDAO();
            tableUserBankAccountsDetailDAO = new TableUserBankAccountsDetailDAO();
            tableChargesAndRefundsDetailsDAO = new TableChargesAndRefundsDetailDAO();
            tablePlansDAO = new TablePlansDAO();
            tablePlansAppealsDAO = new TablePlansAppealsDAO();
            tableChargesDAO = new TableChargesDAO();
            tableScheduleDAO = new TableScheduleDAO();
            userTablesDAO = new UserTablesDAO();
            tableUserTimezoneDAO = new TableUserTimezoneDAO();
            tableUserCommunicationDAO = new TableUserCommunicationDAO();
            tableLoginInfoDAO = new TableLoginInfoDAO();
            tableHabitsDAO = new TableHabitsDAO();
            tableEventsDAO = new TableEventsDAO();
            tablePenaltiesDAO = new TablePenaltiesDAO();
            tableGoalsDAO = new TableGoalsDAO();
            tableGoalsMetaDAO = new TableGoalsMetaDAO();
            tableUserDevicesDAO = new TableUserDevicesDAO();
            tableUsersWalletDAO = new TableUsersWalletDAO();

            // instantitate handler
            paymentHandler = new PaymentHandler(tableUserBankAccountsDAO, tableUserBankAccountsDetailDAO, tableChargesDAO, tableChargesAndRefundsDetailsDAO, tableUsersWalletDAO, stripeClient);
            webHookHandler = new WebHookHandler(tableChargesAndRefundsDetailsDAO, tablePlansDAO, tablePlansAppealsDAO, 
                                                userTablesDAO, tableScheduleDAO, tableUserTimezoneDAO, 
                                                tableUserCommunicationDAO, tableLoginInfoDAO, tableUserDevicesDAO, 
                                                tableHabitsDAO, tableEventsDAO, tablePenaltiesDAO, tableGoalsMetaDAO);
            goalsHandler = new GoalsHandler(tableHabitsDAO, tablePenaltiesDAO, tableScheduleDAO, tableGoalsDAO, tableUserTimezoneDAO);

            // instantitate logger
            logger = new Logger<WebHookController>();
        }
        #endregion

        #region public ActionResult ChargeNotification()
        /// <summary>
        /// Receives charge notification from Stripe
        /// </summary>
        /// <returns></returns>
        public ActionResult ChargeNotification()
        {
            // Read what er got from Stripe
            var json = new StreamReader(HttpContext.Request.InputStream).ReadToEnd();

            try
            {
                // Convert this json to event of stripe
                var stripeEvent = EventUtility.ParseEvent(json);

                // Do based on event type
                switch (stripeEvent.Type)
                {
                    // Just do same for all events
                    case Events.ChargeSucceeded:
                    case Events.ChargePending:
                    case Events.ChargeFailed:
                        // Handle it via webhook handler
                        webHookHandler.HandleChargeNotification(stripeEvent.Data.Object as Charge);
                        break;
                    case Events.ChargeRefunded:
                        webHookHandler.HandleRefundNotification(stripeEvent.Data.Object as Refund);
                        break;
                }
            }
            catch (StripeException ex)
            {
                // return to Stripe that we faced error
                return Error(ex.Message);
            }
            catch(Exception)
            {
                // This occured because of problem in our code
                // Stripe is not responsible for this. 
            }

            return Ok();
        }
        #endregion

        #region public ActionResult Charge(long userId, long amountInCents, string reason, string sessionJson, string authKey)
        /// <summary>
        /// Charges a given user a specified amount for stated reason
        /// </summary>
        /// <param name="userId">If of user to be charged</param>
        /// <param name="amountInCents">Amount in cents to be charged</param>
        /// <param name="reason">reason for charge</param>
        /// <param name="sessionJson">JSON for the object to be stored in charge</param>
        /// <param name="authKey">authorization key for invocation</param>
        /// <returns>amount charged from user</returns>
        public ActionResult Charge(long userId, long amountInCents, string reason, string extraTxt, string chargeFor, long forId, string authKey)
        {
            // Check for correct auth key
            if (GeneralConstants.API_AUTH_KEY.Equals(authKey))
            {
                try
                {
                    // query database to find out if user has mobile registered with us
                    var userMobile = tableUserDevicesDAO.Select(userId);

                    // invoke handler
                    paymentHandler.Charge(userId, userMobile, 
                                          // amount to charge and textual reason
                                          amountInCents, reason, 
                                          // any extra information to put like JSON of object
                                          extraTxt, 
                                          // charge for (like due to plan, chill pill.. etc) and the Id of entity linked to it
                                          (PaymentConstants.ChargeFor)Enum.Parse(typeof(PaymentConstants.ChargeFor), chargeFor), forId);

                    // all good so return amount indicating user was charged
                    return Json(new { response = amountInCents });
                }
                catch (Exception e)
                {
                    logger.Error(typeof(WebHookController).Name, "Charge: Exception occured: " + e.Message, e.StackTrace);

                    // return zero (amount) in case of failure
                    return Json(new { response = 0, error = e.Message });
                }
            }

            // return 0 indicating no one was charged due to incorrect authorization
            return Json(new { response = 0, error = HttpStatusCode.Unauthorized });
        }
        #endregion


        //
        // Plans 
        //

        // I. Plan created                 :    In Progress
        // II. Plan Expired                :    Flagged                     [DtLastAction is updated to now]        (WebHook => PlansInProgressToFlagged)
        //      a. User appeales           :       Appealed                 [DtLastAction is updated to now]
        //           i. Appeal considered  :           Appeal Considered    [DtLastAction is updated to now]        [No Charges]    
        //          ii. Appeal rejected    :           Appeal Rejected      [DtLastAction is updated to now]
        //          ii. No action          :           Appealed                    
        //      b. User does nothing       :       Flagged
        //
        //     +4th day:                        [DtLastAction - Now] > 3 && Status IN ('Appealed', 'Flagged')   => SMS          [DtLastAction is updated to now]
        //                                                                                 a.i.       II
        //        For Plans in Flagged/Appealed Status => SMS Sent to User that only two days are left or you will be charged
        //                  (WebHook => PlansFlaggedOrAppealedSms) = > 00:30
        //
        //                                      [DtLastAction - Now] > 3 && Status IN ('Appealed', 'Appeal Rejected')  => 'Flagged'     [DtLastAction is updated to now]
        //                                                                               a.i.           a.ii.
        //                  (WebHook => PlansAppealedOrAppealRejectedToFlagged)  => 01:00
        //
        //     +6th day:                        [DtLastAction - Now] > 2 && Status IN ('Flagged') => 'Charged'
        //                  (WebHook => PlansFlaggedToCharged)      => 00:30
        //
        //                  User is charged for Plans which are in Flagged status

        #region public ActionResult PlansInProgressToFlagged(string authKey)
        /// <summary>
        /// Schedule:   Runs daily
        /// It checks what plans are expired and flags them
        ///     Plans which are IN PROGRESS and due date has crossed => FLAGGED
        /// </summary>
        /// <returns></returns>
        public ActionResult PlansInProgressToFlagged(string authKey)
        {
            // Check for correct auth key
            if (GeneralConstants.API_AUTH_KEY.Equals(authKey))
            {
                // process via handler
                webHookHandler.PlansInProgressToFlagged();

                return Ok();
            }

            return Unauthorized();
        }
        #endregion

        #region public ActionResult PlansFlaggedOrAppealedSms(string authKey, int days)
        /// <summary>
        /// Schedule:   Runs hourly
        /// Send SMS to user for plans which are in flagged status or appealed status since X days
        /// </summary>
        /// <param name="authKey">authorization key</param>
        /// <param name="days">days = 3 as default</param>
        /// <returns></returns>
        public ActionResult PlansFlaggedOrAppealedSms(string authKey, int days)
        {
            if (GeneralConstants.API_AUTH_KEY.Equals(authKey))
            {
                // process via handler
                webHookHandler.PlansFlaggedOrAppealedSms(days);
                return Ok();
            }
            else
            {
                return Unauthorized();
            }
        }
        #endregion

        #region public ActionResult PlansAppealedOrAppealRejectedToFlagged(string authKey, int days)
        /// <summary>
        /// Schedule:   Runs hourly after PlansFlaggedOrAppealedSms
        /// Plans which are in appealed or appeal rejected status since X days, are changed to Flagged status
        /// </summary>
        /// <param name="authKey">authorization key</param>
        /// <param name="days">days = 3 as default</param>
        /// <returns></returns>
        public ActionResult PlansAppealedOrAppealRejectedToFlagged(string authKey, int days)
        {
            if (GeneralConstants.API_AUTH_KEY.Equals(authKey))
            {
                // process via handler
                webHookHandler.PlansAppealedOrAppealRejectedToFlagged(days);
                return Ok();
            }
            else
            {
                return Unauthorized();
            }
        }
        #endregion

        #region public ActionResult PlansFlaggedToCharged(string authKey, int days)
        /// <summary>
        /// Runs daily
        /// It checks plans which are flagged charges user the amount
        ///     Plans which are FLAGGED => NOT ACHIEVED
        ///     Amount committed is charged to users
        /// </summary>
        /// <returns></returns>
        public ActionResult PlansFlaggedToCharged(string authKey, int days)
        {
            // Check for correct auth key
            if (GeneralConstants.API_AUTH_KEY.Equals(authKey))
            {
                // Get plans which are in Flagged status
                List<string[]> plans = webHookHandler.GetFlaggedPlans(days);

                // Go over each one
                if (plans != null && plans.Count > 0)
                {
                    foreach (string[] plan in plans)
                    {
                        // Pick fields from this row
                        var userId = Utils.ToLong(plan[TablePlansDAO.TBL_COL_USER_ID]);
                        var planId = Int64.Parse(plan[TablePlansDAO.TBL_COL_ID]);
                        var planName = plan[TablePlansDAO.TBL_COL_NAME];
                        Int64.TryParse(plan[TablePlansDAO.TBL_COL_AMT], out long amountCommitted);

                        try
                        {
                            // If user had committed some amount for this plan
                            if (amountCommitted > 0)
                            {
                                // charge user
                                Charge(userId, amountCommitted, $"Non commitment of { planName } (Id={ planId } charged post appealed/flagged)", 
                                       string.Empty, nameof(PaymentConstants.ChargeFor.Plan), planId, authKey);

                                // add log
                                logger.Debug(nameof(LogCategories.Plan), $"PlansFlaggedToCharged: Charged userId={userId} for planId={planId}/planName={planName} and amount={amountCommitted} due to flagged");
                            }

                            // and update status of the plan
                            webHookHandler.UpdateOutcomeOfPlan(planId, PlanOutcomes.NOT_ACHIEVED);

                            // add log
                            logger.Debug(nameof(LogCategories.Plan), $"PlansFlaggedToCharged: Updated outcome to '{PlanOutcomes.NOT_ACHIEVED}' for userId={userId} for planId={planId}/planName={planName} due to flagged");
                        }
                        catch (Exception ex)
                        {
                            #region Log error
                            System.Diagnostics.StackTrace trace = new System.Diagnostics.StackTrace(ex, true);
                            logger.Error(nameof(LogCategories.Plan),
                                         $"PlansFlaggedToCharged: Exception occured: {ex.Message}",
                                         clob: ex.StackTrace,
                                         extraInfo: $"line={trace.GetFrame(0).GetFileLineNumber()} /" +
                                                    $"{ MethodBase.GetCurrentMethod().DeclaringType.Name } { MethodBase.GetCurrentMethod().Name }: userId={ userId }, planId={ planId }, planName={ planName }, amountCommitted={ amountCommitted }");
                            #endregion
                        }
                    }
                }

                return Ok();
            }

            return Unauthorized();
        }
        #endregion


        #region public ActionResult UploadSessions(long userId, List<string> sessionsJson, string authKey)
        /// <summary>
        /// Invoked on request to WebHook/UploadSession
        /// and is used for uploading session from android application 
        /// to WebApp. Session is expected to be in JSON string
        /// </summary>
        /// <param name="sessionJson"></param>
        /// <returns></returns>
        public ActionResult UploadSessions(long userId, List<string> sessionsJson, string authKey)
        {
            // Check for correct auth key
            if (GeneralConstants.API_AUTH_KEY.Equals(authKey))
            {
                try
                {
                    // process via handler
                    return Json(new { response = webHookHandler.UploadSessions(userId, sessionsJson) });
                }
                catch (Exception ex)
                {
                    #region Log error
                    System.Diagnostics.StackTrace trace = new System.Diagnostics.StackTrace(ex, true);
                    logger.Error(nameof(LoggingConstants.LogCategories.UploadSession),
                                 ex.Message,
                                 clob: ex.StackTrace,
                                 extraInfo: $"line={trace.GetFrame(0).GetFileLineNumber()} /" +
                                            $"{ MethodBase.GetCurrentMethod().DeclaringType.Name } { MethodBase.GetCurrentMethod().Name }: userId={ userId }, sessionsJson={ sessionsJson }");
                    #endregion

                    return Error(ex.Message);
                }
            }

            return Unauthorized();
        }
        #endregion

        #region public ActionResult SendDailyScheduleMail(string authKey)
        /// <summary>
        /// Invoked by Plesk periodically as per configuration
        /// in admin panel.
        /// Invoked on request to WebHook/SendDailyScheduleMail
        /// and it sends daily schedule summary mail to the user
        /// </summary>
        /// <param name="authKey">Authorization key needed for invoking this API</param>
        /// <returns></returns>
        public ActionResult SendDailyScheduleMail(string authKey)
        {
            // Check for correct auth key
            if (GeneralConstants.API_AUTH_KEY.Equals(authKey))
            {
                try
                {
                    // Send daily schedule mail to users
                    // by providing a template file path
                    var response = webHookHandler.SendDailyScheduleMail(scheduleTemplateFilePath: Path
                                                                                     .Combine(Server
                                                                                     .MapPath(CommunicationConstants.TEMPLATE_DIR_RELATIVE_SERVER),
                                                                                               CommunicationConstants.TemplateFiles.DAILY_SCHEDULE_SUMMARY_EMAIL),
                                                                        noScheduleTemplateFilePath: Path
                                                                                       .Combine(Server
                                                                                       .MapPath(CommunicationConstants.TEMPLATE_DIR_RELATIVE_SERVER),
                                                                                                CommunicationConstants.TemplateFiles.DAILY_NO_SCHEDULE_SUMMARY_EMAIL));

                    // all good
                    return View(response);
                }
                catch (Exception e)
                {
                    return Error(e.Message);
                }
            }

            return Unauthorized();
        }
        #endregion

        #region public ActionResult ComputePenalty(string authKey)
        /// <summary>
        /// Computes penalty for the user for non achievement of goals 
        /// </summary>
        /// <param name="authKey">API Authorization key</param>
        /// <returns></returns>
        public ActionResult ComputePenalty(string authKey)
        {
            // we key is valid, move ahead
            if(GeneralConstants.API_AUTH_KEY.Equals(authKey))
            {
                // get current week
                var currentWeek = DateTime.Now.StartOfWeek(DayOfWeek.Monday);

                // get all users
                var usersInfo = tableLoginInfoDAO.SelectAll();

                // if we got any
                if(usersInfo != null)
                {
                    // go over each user
                    foreach(var userInfo in usersInfo)
                    {
                        // get id of user
                        var userId = Utils.ToLong(userInfo[TableLoginInfoDAO.TBL_COL_ID]);

                        // get timezone of user
                        var userTimezone = tableUserTimezoneDAO.Select(userId);

                        // get goals and penalties for user
                        var dailyGoals = goalsHandler.GetGoals(userId, GoalTypes.Daily, currentWeek);
                        var weeklyGoals = goalsHandler.GetGoals(userId, GoalTypes.Weekly, currentWeek);
                        var penalties = goalsHandler.GetPenalties(userId);

                        // get state of user in the current week
                        var userStateData = webHookHandler.ComputeUserStateForPenalty(userId, currentWeek, dailyGoals, weeklyGoals);

                        // Compute penalty charges
                        var penaltyCharges = webHookHandler.ComputePenalties(dailyGoals, weeklyGoals, penalties,
                                                                             userStateData.PointsLoggedInHabitsDayWise,
                                                                             userStateData.MinutesLoggedCategoryWiseDaily,
                                                                             userStateData.MinutesLoggedDayWise,
                                                                             userStateData.PointsLoggedInHabitsWeekly,
                                                                             userStateData.MinutesLoggedCategoryWiseWeekly,
                                                                             userStateData.MinutesLoggedWeekly,
                                                                             userStateData.ErrandsLoggedDayWise,
                                                                             userStateData.ErrandsLoggedWeekly,
                                                                             userStateData.LessThanFiveEvents);

                        #region Charging
                        // go over each charge
                        foreach (var penaltyCharge in penaltyCharges)
                        {
                            // Charge this user
                            Charge(userId, penaltyCharge.Amount, penaltyCharge.Reason, 
                                   string.Empty, nameof(PaymentConstants.ChargeFor.Penalty), forId: -1, authKey);

                            // Insert in log
                            logger.Debug(nameof(PaymentConstants.ChargeFor.Penalty), $"userId={userId}/{penaltyCharge.Reason}");
                        }
                        #endregion
                    }
                }

                // all good
                return Ok();
            }

            return Unauthorized();
        }
        #endregion

        #region public ActionResult ComputeDailyPenalty(string authKey, string date)
        /// <summary>
        /// Computes daily penalty for users 
        ///     - who didn't view their goals yesterday
        ///     - who didn't meet timed goals yesterday
        /// This WebHook must run daily at End of the Day
        /// </summary>
        /// <param name="authKey">authorization key to run the API</param>
        /// <param name="date">date for which penalty is to be computed, defaults to yesterday</param>
        /// <returns></returns>
        public ActionResult ComputeDailyPenalty(string authKey, string date)
        {
            // if auth key is valid
            if (GeneralConstants.API_AUTH_KEY.Equals(authKey))
            {
                try
                {
                    // get the date for yesterday if date argument not provided
                    var dateYesterday = !string.IsNullOrEmpty(date) ?
                                            DateTime.ParseExact(date, GeneralConstants.DT_FORMAT3, CultureInfo.InvariantCulture).Date :
                                            DateTime.UtcNow.AddDays(-1);

                    // get week for the date
                    var currentWeek = dateYesterday.StartOfWeek(DayOfWeek.Monday);

                    // get all users
                    var usersInfo = tableLoginInfoDAO.SelectAll();

                    // placeholder for penalty charges
                    var penaltyCharges = new List<(long UserId, long Amount, string Reason)>();

                    // go over each user
                    foreach (var userInfo in usersInfo)
                    {
                        // get id of user
                        var userId = Utils.ToLong(userInfo[TableLoginInfoDAO.TBL_COL_ID]);

                        // get timezone of user
                        var userTimezone = tableUserTimezoneDAO.Select(userId);
                        
                        #region Compute penalty for Goals not viewed
                        var goalsNotViewedPenalty = webHookHandler.ComputePenaltyGoalsNotViewed(userId, dateYesterday);
                        goalsNotViewedPenalty?.ForEach((p) => penaltyCharges.Add((userId, p.Amount, p.Reason)));
                        #endregion

                        #region Compute charges for yesterday using handler
                        // get goals for this user
                        var userGoals = goalsHandler.GetGoals(userId, GoalTypes.Daily, currentWeek);
                        List<Goal> timedGoals = (List<Goal>)(userGoals?.Where(goal => goal.Category == GoalCategories.Timed)).ToList<Goal>();

                        var timedBasedPenalty = webHookHandler.ComputePenaltyTimedGoals(userId, userTimezone, dateYesterday, timedGoals);
                        timedBasedPenalty?.ForEach((p) => penaltyCharges.Add((userId, p.Amount, p.Reason)));
                        #endregion
                    }

                    #region Charging
                    // go over each charge
                    foreach (var (UserId, Amount, Reason) in penaltyCharges)
                    {
                        // Charge this user
                        Charge(UserId, Amount, Reason, string.Empty, nameof(PaymentConstants.ChargeFor.Penalty), forId: -1, authKey);

                        // Insert in log
                        logger.Debug(nameof(PaymentConstants.ChargeFor.Penalty), $"userId={UserId}/{Reason}");
                    }
                    #endregion
                }
                catch (Exception e)
                {
                    // show error
                    return Json(new { Error = e.Message }, JsonRequestBehavior.AllowGet);
                }

                // all good
                return Ok();
            }

            return Unauthorized();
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