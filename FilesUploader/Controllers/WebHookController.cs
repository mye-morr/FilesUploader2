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

            // instantitate handler
            paymentHandler = new PaymentHandler(tableUserBankAccountsDAO, tableUserBankAccountsDetailDAO, tableChargesDAO, tableChargesAndRefundsDetailsDAO);
            webHookHandler = new WebHookHandler(tableChargesAndRefundsDetailsDAO, tablePlansDAO, userTablesDAO, tableScheduleDAO, 
                                                tableUserTimezoneDAO, tableUserCommunicationDAO, tableLoginInfoDAO, tableHabitsDAO, 
                                                tableEventsDAO, tablePenaltiesDAO, tableGoalsMetaDAO);
            goalsHandler = new GoalsHandler(tableHabitsDAO, tablePenaltiesDAO, tableScheduleDAO, tableGoalsDAO);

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
        public ActionResult Charge(long userId, long amountInCents, string reason, string sessionJson, string authKey)
        {
            // Check for correct auth key
            if (GeneralConstants.API_AUTH_KEY.Equals(authKey))
            {
                return Charge(userId, amountInCents, reason, sessionJson, PaymentConstants.ChargeFor.ChillPill, forId: -1);
            }

            // return 0 indicating no one was charged
            return Json(new { response = 0 });
        }
        #endregion

        #region public ActionResult DoCharge(long userId, long amountInCents, string reason, PaymentConstants.ChargeFor chargeFor, string sessionJson, string authKey)
        /// <summary>
        /// Charges a given user a specified amount for stated reason
        /// This is generic charge API without a 'forId'
        /// If you want forId, use Charge API
        /// </summary>
        /// <param name="userId">If of user to be charged</param>
        /// <param name="amountInCents">Amount in cents to be charged</param>
        /// <param name="reason">reason for charge</param>
        /// <param name="sessionJson">JSON for the object to be stored in charge</param>
        /// <param name="authKey">authorization key for invocation</param>
        /// <returns>amount charged from user</returns>
        public ActionResult DoCharge(long userId, long amountInCents, string reason, PaymentConstants.ChargeFor chargeFor, string sessionJson, string authKey)
        {
            // Check for correct auth key
            if (GeneralConstants.API_AUTH_KEY.Equals(authKey))
            {
                return Charge(userId, amountInCents, reason, sessionJson, chargeFor, forId: -1);
            }

            // return 0 indicating no one was charged
            return Json(new { response = 0 });
        }
        #endregion

        #region public ActionResult CheckForExpiredPlans(string authKey)
        /// <summary>
        /// Invoked by Plesk periodically as per configuration
        /// in admin panel
        /// It checks what plans are expired and flags them
        /// </summary>
        /// <returns></returns>
        public ActionResult CheckForExpiredPlans(string authKey)
        {
            // Check for correct auth key
            if (GeneralConstants.API_AUTH_KEY.Equals(authKey))
            {
                // Get all expired plans as per UTC time
                List<string[]> expiredPlans = webHookHandler.GetExpiredPlans();

                // Go over each one
                if (expiredPlans != null && expiredPlans.Count > 0)
                {
                    foreach (string[] expiredPlan in expiredPlans)
                    {
                        // Pick fields from this row
                        var userId = Int64.Parse(expiredPlan[TablePlansDAO.TBL_COL_USER_ID]);
                        // get this user's timezone name
                        var userTimezone = tableUserTimezoneDAO.Select(userId);
                        // convert time in UTC to time in user's time zone
                        var planDueDateTime = DateTimeUtilities.GetDateTime(DateTime.ParseExact(expiredPlan[TablePlansDAO.TBL_COL_DT_DUE], GeneralConstants.DATE_FORMAT, CultureInfo.InvariantCulture), userTimezone);
                        // get current time in user's timezone now
                        var userTimeNow = DateTimeUtilities.GetDateTime(DateTime.UtcNow, userTimezone);

                        // If the plan due date time is more than the time now (in user's timezone)
                        // then it means that plan is not yet due
                        if(planDueDateTime.ToInstant().CompareTo(userTimeNow.ToInstant()) > 0 )
                        {
                            // so skip moving ahead
                            continue;
                        }

                        var planId = Int64.Parse(expiredPlan[TablePlansDAO.TBL_COL_ID]);
                        var planName = expiredPlan[TablePlansDAO.TBL_COL_NAME];
                        Int64.TryParse(expiredPlan[TablePlansDAO.TBL_COL_AMT], out long amountCommitted);

                        try
                        {
                            // If user had committed some amount for this plan
                            if (amountCommitted > 0)
                            {
                                // and update status of the plan as flagged
                                webHookHandler.UpdateOutcomeOfPlan(Int64.Parse(expiredPlan[TablePlansDAO.TBL_COL_ID]),
                                                                    PlanOutcomes.FLAGGED);

                                // add log
                                logger.Debug(nameof(LogCategories.Plan), $"Updated outcome to '{PlanOutcomes.FLAGGED}' for userId={userId} for planId={planId}/planName={planName}");
                            }
                            else
                            {
                                // and update status of the plan
                                webHookHandler.UpdateOutcomeOfPlan(Int64.Parse(expiredPlan[TablePlansDAO.TBL_COL_ID]),
                                                                    PlanOutcomes.NOT_ACHIEVED);

                                // add log
                                logger.Debug(nameof(LogCategories.Plan), $"Updated outcome to '{PlanOutcomes.NOT_ACHIEVED}' for userId={userId} for planId={planId}/planName={planName}");
                            }
                        }
                        catch (Exception ex)
                        {
                            #region Log error
                            System.Diagnostics.StackTrace trace = new System.Diagnostics.StackTrace(ex, true);
                            logger.Error(nameof(LogCategories.Plan),
                                         ex.Message,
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

        #region public ActionResult CheckForAppealRejectedPlans(string authKey)
        /// <summary>
        /// Invoked by Plesk periodically as per configuration
        /// in admin panel
        /// It checks plans which are rejected by appeal and charges user the amount
        /// </summary>
        /// <returns></returns>
        public ActionResult CheckForAppealRejectedPlans(string authKey)
        {
            // Check for correct auth key
            if (GeneralConstants.API_AUTH_KEY.Equals(authKey))
            {
                // Get all rejected plans as per UTC time
                List<string[]> appealRejectedPlans = webHookHandler.GetAppealRejectedPlans();

                // Go over each one
                if (appealRejectedPlans != null && appealRejectedPlans.Count > 0)
                {
                    foreach (string[] expiredPlan in appealRejectedPlans)
                    {
                        // Pick fields from this row
                        var userId = Utils.ToLong(expiredPlan[TablePlansDAO.TBL_COL_USER_ID]);
                        
                        var planId = Int64.Parse(expiredPlan[TablePlansDAO.TBL_COL_ID]);
                        var planName = expiredPlan[TablePlansDAO.TBL_COL_NAME];
                        Int64.TryParse(expiredPlan[TablePlansDAO.TBL_COL_AMT], out long amountCommitted);

                        try
                        {
                            // If user had committed some amount for this plan
                            if (amountCommitted > 0)
                            {
                                // charge user
                                Charge(userId, amountCommitted, $"Non commitment of { planName } (Id={ planId })", string.Empty, PaymentConstants.ChargeFor.Plan, planId);

                                // add log
                                logger.Debug(nameof(LogCategories.Plan), $"Charged userId={userId} for planId={planId}/planName={planName} and amount={amountCommitted}");
                            }

                            // and update status of the plan
                            webHookHandler.UpdateOutcomeOfPlan(Int64.Parse(expiredPlan[TablePlansDAO.TBL_COL_ID]),
                                                                PlanOutcomes.NOT_ACHIEVED);

                            // add log
                            logger.Debug(nameof(LogCategories.Plan), $"Updated outcome to '{PlanOutcomes.NOT_ACHIEVED}' for userId={userId} for planId={planId}/planName={planName}");
                        }
                        catch (Exception ex)
                        {
                            #region Log error
                            System.Diagnostics.StackTrace trace = new System.Diagnostics.StackTrace(ex, true);
                            logger.Error(nameof(LogCategories.Plan),
                                         ex.Message,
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

        #region public ActionResult CheckForAppealOrFlaggedPlans(string authKey, int days)
        /// <summary>
        /// Invoked by Plesk periodically as per configuration
        /// in admin panel
        /// It checks plans which are flagged for appeal/flagged and charges user the amount
        /// and appeal is not yet considered / rejected
        /// </summary>
        /// <returns></returns>
        public ActionResult CheckForAppealOrFlaggedPlans(string authKey, int days)
        {
            // Check for correct auth key
            if (GeneralConstants.API_AUTH_KEY.Equals(authKey))
            {
                // Get plans which are in Flagged / Appealed status
                List<string[]> appealedOrFlaggedPlans = webHookHandler.GetAppealedOrFlaggedPlans(days);

                // Go over each one
                if (appealedOrFlaggedPlans != null && appealedOrFlaggedPlans.Count > 0)
                {
                    foreach (string[] appealedOrFlaggedPlan in appealedOrFlaggedPlans)
                    {
                        // Pick fields from this row
                        var userId = Utils.ToLong(appealedOrFlaggedPlan[TablePlansDAO.TBL_COL_USER_ID]);

                        var planId = Int64.Parse(appealedOrFlaggedPlan[TablePlansDAO.TBL_COL_ID]);
                        var planName = appealedOrFlaggedPlan[TablePlansDAO.TBL_COL_NAME];
                        Int64.TryParse(appealedOrFlaggedPlan[TablePlansDAO.TBL_COL_AMT], out long amountCommitted);

                        try
                        {
                            // If user had committed some amount for this plan
                            if (amountCommitted > 0)
                            {
                                // charge user
                                Charge(userId, amountCommitted, $"Non commitment of { planName } (Id={ planId } charged post appealed/flagged)", string.Empty, PaymentConstants.ChargeFor.Plan, planId);

                                // add log
                                logger.Debug(nameof(LogCategories.Plan), $"Charged userId={userId} for planId={planId}/planName={planName} and amount={amountCommitted} due to appealed/flagged");
                            }

                            // and update status of the plan
                            webHookHandler.UpdateOutcomeOfPlan(Int64.Parse(appealedOrFlaggedPlan[TablePlansDAO.TBL_COL_ID]),
                                                                PlanOutcomes.NOT_ACHIEVED);

                            // add log
                            logger.Debug(nameof(LogCategories.Plan), $"Updated outcome to '{PlanOutcomes.NOT_ACHIEVED}' for userId={userId} for planId={planId}/planName={planName} due to appealed/flagged");
                        }
                        catch (Exception ex)
                        {
                            #region Log error
                            System.Diagnostics.StackTrace trace = new System.Diagnostics.StackTrace(ex, true);
                            logger.Error(nameof(LogCategories.Plan),
                                         ex.Message,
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
                                                                             userStateData.NoEvents);

                        // go over each charge
                        foreach (var penaltyCharge in penaltyCharges)
                        {
                            // Charge this user
                            Charge(userId, penaltyCharge.Amount, penaltyCharge.Reason, string.Empty, PaymentConstants.ChargeFor.Penalty, forId: -1);

                            // Insert in log
                            logger.Debug(nameof(PaymentConstants.ChargeFor.Penalty), $"userId={userId}/{penaltyCharge.Reason}");
                        }
                    }
                }

                // all good
                return Ok();
            }

            return Unauthorized();
        }
        #endregion

        #region public ActionResult ComputePenaltyGoalsNotViewed(string authKey, string date)
        /// <summary>
        /// Computes penalty for users who didn't view their goals yesterday
        /// This WebHook must run daily at End of the Day
        /// </summary>
        /// <param name="authKey">authorization key to run the API</param>
        /// <param name="date">date for which penalty is to be computed</param>
        /// <returns></returns>
        public ActionResult ComputePenaltyGoalsNotViewed(string authKey, string date)
        {
            // if auth key is valid
            if(GeneralConstants.API_AUTH_KEY.Equals(authKey))
            {
                try
                {
                    // get the date for yesterday if date argument not provided
                    var dateYesterday = !string.IsNullOrEmpty(date) ? 
                                            DateTime.ParseExact(date, GeneralConstants.DT_FORMAT3, CultureInfo.InvariantCulture).Date : 
                                            DateTime.UtcNow.AddDays(-1);

                    // process using handler
                    var penaltyCharges = webHookHandler.ComputePenaltyGoalsNotViewed(dateYesterday);

                    // go over each charge
                    foreach (var (UserId, Amount, Reason) in penaltyCharges)
                    {
                        // Charge this user
                        Charge(UserId, Amount, Reason, string.Empty, PaymentConstants.ChargeFor.Penalty, forId: -1);

                        // Insert in log
                        logger.Debug(nameof(PaymentConstants.ChargeFor.Penalty), $"userId={UserId}/{Reason}");
                    }
                }
                catch(Exception e)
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

        //
        // Private Helper Methods
        //

        #region private ActionResult Charge(long userId, long amountInCents, string reason, string extraTxt, PaymentConstants.ChargeFor chargeFor)
        /// <summary>
        /// Charges a given user a specified amount for stated reason
        /// </summary>
        /// <param name="userId">Id of user to be charged</param>
        /// <param name="amountInCents">Amount in cents to be charged</param>
        /// <param name="reason">reason for charge</param>
        /// <param name="extraTxt">extra tet like JSON for the object to be stored in charge</param>
        /// <param name="chargeFor">Reason for charge to be stored in charge row</param>
        /// <param name="forId">Id of the entity due to which charge happened like planId</param>
        /// <returns>amount charged from user</returns>
        private ActionResult Charge(long userId, long amountInCents, string reason, string extraTxt, PaymentConstants.ChargeFor chargeFor, long forId)
        {
            // proceed based on the user's bank account verification status
            switch (BankUtilities.HasVerifiedBankAccount(userId, tableUserBankAccountsDAO, tableUserBankAccountsDetailDAO))
            {
                // Has account verified
                case true:
                    {
                        #region Charge from bank account
                        try
                        {
                            // then debit from bank account the amount committed
                            Charge charge = paymentHandler.DebitBankAccount(stripeClient,
                                                                            userId,
                                                                            amountInCents,
                                                                            reason);

                            // and insert an entry in database for this charge
                            paymentHandler.InsertEntryForCharge(userId,
                                                                chargeFor,
                                                                forId,
                                                                charge);
                        }
                        catch (Exception ex)
                        {
                            #region Log error
                            System.Diagnostics.StackTrace trace = new System.Diagnostics.StackTrace(ex, true);
                            logger.Error(nameof(LogCategories.Charge),
                                         ex.Message,
                                         clob: ex.StackTrace,
                                         extraInfo: $"line={trace.GetFrame(0).GetFileLineNumber()} /" +
                                                    $"{ MethodBase.GetCurrentMethod().DeclaringType.Name } { MethodBase.GetCurrentMethod().Name }: userId={ userId }, chargeReason={ reason }, amountCommitted={ amountInCents }");
                            #endregion

                            // return 0 indicating no one was charged
                            return Json(new { response = 0 });
                        }

                        break;
                        #endregion
                    }

                // Has no account / no account verified
                case false:
                    {
                        #region Open and charge from donation account 
                        // if user doesn't have donation account
                        if (!BankUtilities.HasDonationAccount(userId, tableUserBankAccountsDAO))
                            // then open one
                            BankUtilities.OpenDonationAccount(userId, tableUserBankAccountsDAO);


                        // insert an entry in database for this charge
                        paymentHandler.InsertEntryForCharge(userId,
                                                            PaymentConstants.ChargeFor.ChillPill,
                                                            -1,
                                                            new Charge()
                                                            {
                                                                Id = BankUtilities.GetRandomChargeId(),
                                                                Source = new BankAccount() { Id = BankUtilities.GetDonationBankAccountToken(userId) },
                                                                Description = reason,
                                                                Amount = amountInCents,
                                                                Status = Enum.GetName(typeof(PaymentConstants.ChargeStatus), PaymentConstants.ChargeStatus.Pending).ToLower(),
                                                                Object = Enum.GetName(typeof(PaymentConstants.ChargeType), PaymentConstants.ChargeType.Charge),
                                                            },
                                                            extraTxt);

                        break;
                        #endregion
                    }
            }

            // all good so return amount indicating user was charged
            return Json(new { response = amountInCents });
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