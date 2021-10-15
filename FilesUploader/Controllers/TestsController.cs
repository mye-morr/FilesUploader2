using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using FilesUploader.Commands;
using FilesUploader.Constants;
using FilesUploader.DAO;
using FilesUploader.Handlers;
using FilesUploader.Models.Goals;
using FilesUploader.Models.Tests;
using FilesUploader.Utilities;
using Twilio.AspNet.Common;

namespace FilesUploader.Controllers
{
    [Authorize(Roles = TableRoleInfoDAO.ROLE_ADMIN_SUPERUSER)]
    public class TestsController : BaseController
    {
        // reference to DAOs
        private readonly TableLoginInfoDAO tableLoginInfoDAO;
        private readonly TableGoalsDAO tableGoalsDAO;
        private readonly TableHabitsDAO tableHabitsDAO;
        private readonly TablePenaltiesDAO tablePenaltiesDAO;
        private readonly TableScheduleDAO tableScheduleDAO;
        private readonly TableEventsDAO tableEventsDAO;
        private readonly TableUserTimezoneDAO tableUserTimezoneDAO;
        private readonly TableChargesAndRefundsDetailDAO tableChargesAndRefundsDetailDAO;
        private readonly TablePlansDAO tablePlansDAO;
        private readonly UserTablesDAO userTablesDAO;
        private readonly TableGoalsMetaDAO tableGoalsMetaDAO;
        private readonly TableUserDevicesDAO tableUserDevicesDAO;
        private readonly TableUserCommunicationDAO tableUserCommunicationDAO;
        private readonly TablePlansAppealsDAO tablePlansAppealsDAO;
        private readonly TableTransactionsManagementDAO tableTransactionsManagementDAO;
        private readonly TableOverseerInfoDAO tableOverseerInfoDAO;
        private readonly TableOverseerAccessCodesDAO tableOverseerAccessCodesDAO;
        private readonly TableUsersWalletDAO tableUsersWalletDAO;
        private readonly TableUnplannedEventsDAO tableUnplannedEventsDAO;
        private readonly TableUsersStateDAO tableUsersStateDAO;

        // reference to handler
        private readonly GoalsHandler goalsHandler;
        private readonly WebHookHandler webHookHandler;

        #region CTOR
        public TestsController()
        {
            tableLoginInfoDAO = new TableLoginInfoDAO();
            tableGoalsDAO = new TableGoalsDAO();
            tableHabitsDAO = new TableHabitsDAO();
            tablePenaltiesDAO = new TablePenaltiesDAO();
            tableScheduleDAO = new TableScheduleDAO();
            tableEventsDAO = new TableEventsDAO();
            tableUserTimezoneDAO = new TableUserTimezoneDAO();
            tableChargesAndRefundsDetailDAO = new TableChargesAndRefundsDetailDAO();
            tablePlansDAO = new TablePlansDAO();
            userTablesDAO = new UserTablesDAO();
            tableGoalsMetaDAO = new TableGoalsMetaDAO();
            tableUserCommunicationDAO = new TableUserCommunicationDAO();
            tableUserDevicesDAO = new TableUserDevicesDAO();
            tablePlansAppealsDAO = new TablePlansAppealsDAO();
            tableTransactionsManagementDAO = new TableTransactionsManagementDAO();
            tableOverseerInfoDAO = new TableOverseerInfoDAO();
            tableOverseerAccessCodesDAO = new TableOverseerAccessCodesDAO();
            tableUsersWalletDAO = new TableUsersWalletDAO();
            tableUnplannedEventsDAO = new TableUnplannedEventsDAO();
            tableUsersStateDAO = new TableUsersStateDAO();

            // instantiate handler
            goalsHandler = new GoalsHandler(tablePenaltiesDAO, tableScheduleDAO, tableGoalsDAO, tableHabitsDAO, tableUserTimezoneDAO);
            webHookHandler = new WebHookHandler(tableChargesAndRefundsDetailDAO, tablePlansDAO, tablePlansAppealsDAO, userTablesDAO, tableScheduleDAO,
                                                tableUserTimezoneDAO, tableUserCommunicationDAO, tableLoginInfoDAO, tableUserDevicesDAO, 
                                                tableHabitsDAO, tableEventsDAO, tablePenaltiesDAO, tableGoalsMetaDAO, tableUsersStateDAO);
        }
        #endregion

        #region public ActionResult ComputeEngine()
        public ActionResult ComputeEngine()
        {
            ComputeEngineModel computeEngineModel = new ComputeEngineModel();

            // get all users
            var users = tableLoginInfoDAO.SelectAll();

            // add users
            computeEngineModel.Usernames = new List<string>();
            foreach(var user in users)
                computeEngineModel.Usernames.Add(user[TableLoginInfoDAO.TBL_COL_USERNAME]);

            // Add week dates
            computeEngineModel.Weeks = new List<DateTime>();
            DateTime dateNow = DateTime.Now;
            //computeEngineModel.Weeks.Add(dateNow.Date.AddDays(+7).StartOfWeek(DayOfWeek.Monday).Date);
            computeEngineModel.Weeks.Add(dateNow.Date.StartOfWeek(DayOfWeek.Monday).Date);
            computeEngineModel.Weeks.Add(dateNow.Date.AddDays(-7).StartOfWeek(DayOfWeek.Monday).Date);
            computeEngineModel.Weeks.Add(dateNow.Date.AddDays(-14).StartOfWeek(DayOfWeek.Monday).Date);

            computeEngineModel.ChosenUserId             = TempData["ChosenUserId"] == null ? 0 : (long)TempData["ChosenUserId"];
            computeEngineModel.ChosenUser               = TempData["ChosenUser"] == null ? null : (string)TempData["ChosenUser"];
            computeEngineModel.ChosenWeek               = TempData["ChosenWeek"] == null ? dateNow : (DateTime)TempData["ChosenWeek"];
            computeEngineModel.UserState.DailyGoals     = TempData["DailyGoals"] == null ?  new List<Goal>() : (List<Goal>)TempData["DailyGoals"];
            computeEngineModel.UserState.WeeklyGoals    = TempData["WeeklyGoals"] == null ? new List<Goal>() : (List<Goal>)TempData["WeeklyGoals"];
            computeEngineModel.UserState.Penalties      = TempData["Penalties"] == null ? new List<Penalty>() : (List<Penalty>)TempData["Penalties"];

            computeEngineModel.UserState.MinutesLoggedDayWise               = TempData["MinutesLoggedDayWise"] == null ? new Dictionary<DateTime, int>() : (Dictionary<DateTime, int>)TempData["MinutesLoggedDayWise"];
            computeEngineModel.UserState.MinutesLoggedWeekly                = TempData["MinutesLoggedWeekly"] == null ? 0 : (int)TempData["MinutesLoggedWeekly"];
            computeEngineModel.UserState.MinutesLoggedCategoryWiseDaily     = TempData["MinutesLoggedCategoryWiseDaily"] == null ? new Dictionary<DateTime, Dictionary<string, int>>() : (Dictionary<DateTime, Dictionary<string, int>>)TempData["MinutesLoggedCategoryWiseDaily"];
            computeEngineModel.UserState.MinutesLoggedCategoryWiseWeekly    = TempData["MinutesLoggedCategoryWiseWeekly"] == null ? new Dictionary<string, int>() : (Dictionary<string, int>)TempData["MinutesLoggedCategoryWiseWeekly"];
            computeEngineModel.UserState.PointsLoggedInHabitsDayWise        = TempData["PointsLoggedInHabitsDayWise"] == null ? new Dictionary<DateTime, int>() : (Dictionary<DateTime, int>)TempData["PointsLoggedInHabitsDayWise"];
            computeEngineModel.UserState.PointsLoggedInHabitsWeekly         = TempData["PointsLoggedInHabitsWeekly"] == null ? 0 : (int)TempData["PointsLoggedInHabitsWeekly"];
            computeEngineModel.UserState.ErrandsLoggedDayWise               = TempData["ErrandsLoggedDayWise"] == null ? new Dictionary<DateTime, Dictionary<string, int>>() : (Dictionary<DateTime, Dictionary<string, int>>)TempData["ErrandsLoggedDayWise"];
            computeEngineModel.UserState.ErrandsLoggedWeekly                = TempData["ErrandsLoggedWeekly"] == null ? new Dictionary<string, int>() : (Dictionary<string, int>)TempData["ErrandsLoggedWeekly"];

            computeEngineModel.PenaltyCharges = TempData["PenaltyCharges"] == null ? new List<string>() : (List<string>)TempData["PenaltyCharges"];

            // render view
            return View(computeEngineModel);
        }
        #endregion

        #region public ActionResult GetUserState(ComputeEngineModel computeEngineModel)
        public ActionResult GetUserState(ComputeEngineModel computeEngineModel)
        {
            // get Id of the user
            var userData = tableLoginInfoDAO.Select(computeEngineModel.ChosenUser);
            var userId = Utils.ToLong(userData[TableLoginInfoDAO.TBL_COL_ID]);

            // Get user's goals and penalties
            var dailyGoals = goalsHandler.GetGoals(userId, GoalTypes.Daily, computeEngineModel.ChosenWeek);
            var weeklyGoals = goalsHandler.GetGoals(userId, GoalTypes.Weekly, computeEngineModel.ChosenWeek);
            var penalties = goalsHandler.GetPenalties(userId);

            // get user state data
            var userStateData = webHookHandler.ComputeUserStateForPenalty(userId, computeEngineModel.ChosenWeek, dailyGoals, weeklyGoals);

            // get goals for user
            TempData["DailyGoals"]                      = dailyGoals;
            TempData["WeeklyGoals"]                     = weeklyGoals;
            TempData["Penalties"]                       = penalties;
            TempData["ChosenUser"]                      = computeEngineModel.ChosenUser;
            TempData["ChosenWeek"]                      = computeEngineModel.ChosenWeek;
            TempData["ChosenUserId"]                    = userId;
            TempData["MinutesLoggedDayWise"]            = userStateData.MinutesLoggedDayWise;
            TempData["MinutesLoggedWeekly"]             = userStateData.MinutesLoggedWeekly;
            TempData["MinutesLoggedCategoryWiseDaily"]  = userStateData.MinutesLoggedCategoryWiseDaily;
            TempData["MinutesLoggedCategoryWiseWeekly"] = userStateData.MinutesLoggedCategoryWiseWeekly;
            TempData["PointsLoggedInHabitsDayWise"]     = userStateData.PointsLoggedInHabitsDayWise;
            TempData["PointsLoggedInHabitsWeekly"]      = userStateData.PointsLoggedInHabitsWeekly;
            TempData["ErrandsLoggedDayWise"]            = userStateData.ErrandsLoggedDayWise;
            TempData["ErrandsLoggedWeekly"]             = userStateData.ErrandsLoggedWeekly;

            // render view
            return RedirectToAction("ComputeEngine");
        }
        #endregion

        #region public ActionResult ComputePenalty(string user, DateTime week)
        public ActionResult ComputePenalty(string user, DateTime week)
        {
            // get Id of the user
            var userData = tableLoginInfoDAO.Select(user);
            var userId = Utils.ToLong(userData[TableLoginInfoDAO.TBL_COL_ID]);
            
            // get timezone for this user
            var userTimezone = tableUserTimezoneDAO.Select(userId);

            // get goals and penalties for user
            var dailyGoals = goalsHandler.GetGoals(userId, GoalTypes.Daily, week);
            var weeklyGoals = goalsHandler.GetGoals(userId, GoalTypes.Weekly, week);
            var penalties = goalsHandler.GetPenalties(userId);

            // get user state data
            var userStateData = webHookHandler.ComputeUserStateForPenalty(userId, week, dailyGoals, weeklyGoals);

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

            // process using handler
            var goalsNotViewedCharges = webHookHandler.ComputePenaltyGoalsNotViewedWrapper(userId, week);

            // Add all penalties to the list for showing as summary
            List<string> penaltyChargesStr = new List<string>();
            penaltyCharges.ForEach((p) => penaltyChargesStr.Add($" $ { Utils.ToDollar(p.Amount) } to be charged for '{ p.Reason }'"));
            goalsNotViewedCharges.ForEach((p) => penaltyChargesStr.Add($" $ { Utils.ToDollar(p.Amount) } to be charged for '{ p.Reason }'"));
            
            // penalty for timed goals
            List<Goal> timedGoals = (List<Goal>)(dailyGoals?.Where(goal => goal.Category == GoalCategories.Timed)).ToList<Goal>();
            var timedGoalPenalties = webHookHandler.ComputePenaltyTimedGoalsWrapper(userId, week, userTimezone, timedGoals);
            timedGoalPenalties.ForEach((p) => penaltyChargesStr.Add($" $ { Utils.ToDollar(p.Amount) } to be charged for '{ p.Reason }'"));

            // set in temp data
            TempData["PenaltyCharges"] = penaltyChargesStr;

            return RedirectToAction("GetUserState", new ComputeEngineModel() { ChosenUser = user, ChosenWeek = week });
        }
        #endregion

        #region public ActionResult Charge(string user, DateTime week)
        /// <summary>
        /// Charges a user
        /// </summary>
        /// <param name="user">username</param>
        /// <param name="week">week start date</param>
        /// <returns></returns>
        public ActionResult Charge(string user, DateTime week)
        {
            // get Id of the user
            var userData = tableLoginInfoDAO.Select(user);
            var userId = Utils.ToLong(userData[TableLoginInfoDAO.TBL_COL_ID]);

            // get goals and penalties for user
            var dailyGoals = goalsHandler.GetGoals(userId, GoalTypes.Daily, week);
            var weeklyGoals = goalsHandler.GetGoals(userId, GoalTypes.Weekly, week);
            var penalties = goalsHandler.GetPenalties(userId);

            // get user state data
            var userStateData = webHookHandler.ComputeUserStateForPenalty(userId, week, dailyGoals, weeklyGoals);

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

            // Compute Charges for not viewing goals
            var goalsNotViewedCharges = webHookHandler.ComputePenaltyGoalsNotViewed(userId, week);
            penaltyCharges.AddRange(goalsNotViewedCharges);

            List<string> penaltyChargesStr = new List<string>();
            TempData["PenaltyCharges"] = penaltyChargesStr;

            // create a controller
            var webhookController = new WebHookController();
            foreach(var penalty in penaltyCharges)
            {
                var timestamp = DateTime.Now;

                // Charge this user a penalty amount
                var response = webhookController.Charge(userId, penalty.Amount, penalty.Reason, null, nameof(PaymentConstants.ChargeFor.Penalty), -1, GeneralConstants.API_AUTH_KEY);
                
                // Verify charge data
                dynamic json = (response as JsonResult).Data;
                var amountCharged = json.GetType().GetProperty("response").GetValue(json, null);
                var chargeStatus = PaymentConstants.ChargeStatus.Failed;
                if (amountCharged == penalty.Amount)
                    chargeStatus = PaymentConstants.ChargeStatus.Succeeded;

                // and add to log
                penaltyChargesStr.Add($"[{timestamp}] - { Utils.ToDollar(penalty.Amount) } to be charged for { penalty.Reason } - { chargeStatus }");
            }

            return RedirectToAction("GetUserState", new ComputeEngineModel() { ChosenUser = user, ChosenWeek = week });
        }
        #endregion

        #region public ActionResult MockCharge()
        [HttpGet]
        public ActionResult MockCharge()
        {
            ChargeModel model = new ChargeModel();
            // get all users
            var users = tableLoginInfoDAO.SelectAll();

            // add users
            model.Usernames = new List<string>();
            foreach (var user in users)
                model.Usernames.Add(user[TableLoginInfoDAO.TBL_COL_USERNAME]);

            // set charge status
            ViewBag.ChargeStatus = TempData["ChargeStatus"];

            // render view
            return View(model);
        }
        #endregion

        #region public ActionResult MockCharge(ChargeModel model)
        [HttpPost]
        public ActionResult MockCharge(ChargeModel model)
        {
            // get Id of the user
            var userData = tableLoginInfoDAO.Select(model.ChosenUser);
            var userId = Utils.ToLong(userData[TableLoginInfoDAO.TBL_COL_ID]);

            // Charge this user a penalty amount
            var response = new WebHookController().Charge(userId, Utils.ToCents(model.Amount), $"Test Charge", "", nameof(PaymentConstants.ChargeFor.Testing), -1, GeneralConstants.API_AUTH_KEY);

            // Verify charge data
            dynamic json = (response as JsonResult).Data;
            var amountCharged = json.GetType().GetProperty("response").GetValue(json, null);
            var chargeStatus = PaymentConstants.ChargeStatus.Failed;
            if (amountCharged == Utils.ToCents(model.Amount))
                chargeStatus = PaymentConstants.ChargeStatus.Succeeded;

            // set status of charge
            TempData["ChargeStatus"] = chargeStatus;

            // render view
            return RedirectToAction("MockCharge");
        }
        #endregion


        //
        // Sms
        //

        #region public ActionResult Sms()
        public ActionResult Sms()
        {
            if(HasValidUserId)
            {
                var userMobile = tableUserDevicesDAO.Select(UserId);
                return View(new SmsRequest() { From = userMobile });
            }
            else
            {
                return RedirectToLoginPage();
            }
        }
        #endregion

        #region public ActionResult ParseSms(string to, string from, string sms)
        public ActionResult ParseSms(string to, string from, string sms)
        {
            // placeholder for response
            string response = null;

            ViewBag.Command = "Unknown";
            ViewBag.CommandParams = new Dictionary<string, object>();

            // STEP - 1 : Determine user of this number
            long userId = tableUserDevicesDAO.Select(from);

            // If we could find a user mapped to this number
            if (userId != -1)
            {
                try
                {
                    // STEP - 2: Find username for this userid
                    string username = tableLoginInfoDAO.GetUserName(userId);

                    // STEP - 3: Get custom tables for this user
                    string[] userTables = userTablesDAO.GetTables(username);

                    // STEP - 4: Get default insert table for this user
                    string defaultInsertTable = tableTransactionsManagementDAO.Select(userId, to);

                    // STEP - 4 : Parse a command
                    ISmsCommand command = SmsCommandParser.Parse(sms, userTables, defaultInsertTable, CommunicationUtilities.GetDefaultPhoneNumber().Equals(to));

                    // set in ViewBag
                    ViewBag.Command = command.GetType().Name;

                    // set userId for it
                    command.SetUserId(userId);

                    // set user for it
                    command.SetUser(username);

                    Dictionary<string, object> commandParams = null;

                    if (command is AppealPlanCommand)
                    {
                        // STEP - 5 : and excute it
                        commandParams = command.GetCommandParams(new List<DAO.DAO> { tablePlansDAO, tableOverseerInfoDAO, tablePlansAppealsDAO, tableOverseerAccessCodesDAO });
                    }
                    else if (command is InsertPlanCommand)
                    {
                        // STEP - 5 : and execute it
                        commandParams = command.GetCommandParams(new List<DAO.DAO> { tableUserTimezoneDAO, tablePlansDAO });
                    }
                    else if (command is InsertEventCommand)
                    {
                        // STEP - 5 : and execute it
                        commandParams = command.GetCommandParams(new List<DAO.DAO> { userTablesDAO, tableGoalsDAO, tableEventsDAO, tableUsersWalletDAO, tableHabitsDAO, tableUserTimezoneDAO, tableUsersStateDAO });
                    }
                    else if (command is ProgressCommand)
                    {
                        // STEP - 5 : and execute it
                        commandParams = command.GetCommandParams(new List<DAO.DAO> { tableEventsDAO, tableUserTimezoneDAO });
                    }
                    else
                    {
                        // STEP - 5 : and excute it
                        commandParams = command.GetCommandParams(GetDataSource(command.Type));
                    }

                    // set params in view bag
                    ViewBag.CommandParams = commandParams;
                }
                catch (Exception ex)
                {
                    // so set ex as it is as response
                    response = ex.Message;
                    ViewBag.CommandParams.Add("response", response);
                }
            }
            else
            {
                //  "Unauthorized: This number is not registered"
                response = UIConstants.SMS_ERRORS[0];
                ViewBag.CommandParams.Add("response", response);
            }

            if(ViewBag.CommandParams == null)
            {
                // Set in VieBag
                ViewBag.SmsResponse = "None";
            }
            else
            {
                // Set in VieBag
                ViewBag.SmsResponse = ViewBag.CommandParams?.ContainsKey("response") && !string.IsNullOrEmpty(ViewBag.CommandParams["response"]) ? ViewBag.CommandParams["response"] : "None";
            }

            // Invoke same view
            return View("Sms", new SmsRequest() { To = to, From = from, Body = sms });
        }
        #endregion

        #region private DAO.DAO GetDataSource(SmsCommands commandType)
        /// <summary>
        /// Gets a data source for the command based on type
        /// </summary>
        /// <returns></returns>
        private DAO.DAO GetDataSource(SmsCommands commandType)
        {
            switch (commandType)
            {
                case SmsCommands.Ping: return null;
                case SmsCommands.RemainingPlan:
                case SmsCommands.AchievePlan: return tablePlansDAO;
                case SmsCommands.DidChore:
                case SmsCommands.FailedChore: return tableUsersWalletDAO;
                case SmsCommands.HealthyHabit:
                case SmsCommands.UnhealthyHabit: return tableUnplannedEventsDAO;
                default: return userTablesDAO;
            }
        }
        #endregion
    }

}