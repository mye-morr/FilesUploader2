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

namespace FilesUploader.Controllers
{
    /// <summary>
    /// This controller class handles the WebHooks 
    /// for the application
    /// </summary>
    [AllowAnonymous]
    public class WebHookController : Controller
    {
        // reference to handler
        private WebHookHandler webHookHandler;
        private PaymentHandler paymentHandler;

        // reference to DAO
         private TableUserBankAccountsDAO tableUserBankAccountsDAO;
        private TableUserBankAccountsDetailDAO tableUserBankAccountsDetailDAO;
        private TablePlansDAO tablePlansDAO;
        private TableChargesDAO tableChargesDAO;
        private TableScheduleDAO tableScheduleDAO;
        private UserTablesDAO userTablesDAO;
        private TableUserTimezoneDAO tableUserTimezoneDAO;
        private TableUserCommunicationDAO tableUserCommunicationDAO;
        private TableLoginInfoDAO tableLoginInfoDAO;
        private TableChargesAndRefundsDetailDAO tableChargesAndRefundsDetailsDAO;

        // Stripe client needed for Stripe related operations
        private StripeClient stripeClient;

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

            // instantitate handler
            paymentHandler = new PaymentHandler(tableUserBankAccountsDAO, tableUserBankAccountsDetailDAO, tableChargesDAO, tableChargesAndRefundsDetailsDAO);
            webHookHandler = new WebHookHandler(tableChargesAndRefundsDetailsDAO, tablePlansDAO, userTablesDAO, tableScheduleDAO, 
                                                tableUserTimezoneDAO, tableUserCommunicationDAO, tableLoginInfoDAO);
        }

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

        /// <summary>
        /// Invoked by Plesk periodically as per configuration
        /// in admin panel
        /// </summary>
        /// <returns></returns>
        public ActionResult CheckForExpiredPlans(string authKey)
        {
            // Check for correct auth key
            if (GeneralConstants.API_AUTH_KEY.Equals(authKey))
            {
                // Get all expired plans
                List<string[]> expiredPlans = webHookHandler.GetExpiredPlans();

                // Go over each one
                if (expiredPlans != null && expiredPlans.Count > 0)
                {
                    foreach (string[] expiredPlan in expiredPlans)
                    {
                        // Pick fields from this row
                        var userId = Int64.Parse(expiredPlan[TablePlansDAO.TBL_COL_USER_ID]);
                        var planId = Int64.Parse(expiredPlan[TablePlansDAO.TBL_COL_ID]);
                        var planName = expiredPlan[TablePlansDAO.TBL_COL_NAME];
                        Int64.TryParse(expiredPlan[TablePlansDAO.TBL_COL_AMT], out long amountCommitted);

                        try
                        {
                            // If user had committed some amount for this plan
                            if (amountCommitted > 0)
                            {
                                // then debit from bank account the amount committed
                                Charge charge = paymentHandler.DebitBankAccount(stripeClient,
                                                                                userId,
                                                                                amountCommitted,
                                                                                $"Non commitment of { planName } (Id={ planId })");

                                // and insert an entry in database for this charge
                                paymentHandler.InsertEntryForCharge(userId,
                                                                    PaymentConstants.ChargeFor.Plan,
                                                                    planId,
                                                                    charge);
                            }

                            // and update status of the plan
                            webHookHandler.UpdateOutcomeOfPlan(Int64.Parse(expiredPlan[TablePlansDAO.TBL_COL_ID]),
                                                                DbConstants.PLAN_OUTCOME_NOT_ACHIEVED);
                        }
                        catch (Exception ex)
                        {
                            // Store in database 

                            Logger.GetInstance().Error(Logger.CATEGORY_PAYMENT_FAILURE,
                                                        ex.Message,
                                                        ex.StackTrace,
                                                        $"{ MethodBase.GetCurrentMethod().DeclaringType.Name } { MethodBase.GetCurrentMethod().Name }: userId={ userId }, planId={ planId }, planName={ planName }, amountCommitted={ amountCommitted }");

                        }
                    }
                }

                return Ok();
            }

            return Unauthorized();
        }

        /// <summary>
        /// Invoked on request to WebHook/UploadSession
        /// and is used for uploading session from android application 
        /// to WebApp. Session is expected to be in JSON string
        /// </summary>
        /// <param name="sessionJson"></param>
        /// <returns></returns>
        public ActionResult UploadSession(long userId, string sessionJson, string authKey)
        {
            // Check for correct auth key
            if (GeneralConstants.API_AUTH_KEY.Equals(authKey))
            {
                try
                {
                    // process via handler
                    return Json(new { response = webHookHandler.UploadSession(userId, sessionJson) });
                }
                catch (Exception e)
                {
                    return Error(e.Message);
                }
            }

            return Unauthorized();
        }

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
                    webHookHandler.SendDailyScheduleMail(scheduleTemplateFilePath: Path
                                                                                     .Combine(Server
                                                                                     .MapPath(GeneralConstants.TEMPLATE_DIR_RELATIVE_SERVER),
                                                                                               FileConstants.TemplateFiles.DAILY_SCHEDULE_SUMMARY_EMAIL),
                                                         noScheduleTemplateFilePath: Path
                                                                                       .Combine(Server
                                                                                       .MapPath(GeneralConstants.TEMPLATE_DIR_RELATIVE_SERVER),
                                                                                                FileConstants.TemplateFiles.DAILY_NO_SCHEDULE_SUMMARY_EMAIL));

                    // all good
                    return Ok();
                }
                catch (Exception e)
                {
                    return Error(e.Message);
                }
            }

            return Unauthorized();
        }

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
    }    
}