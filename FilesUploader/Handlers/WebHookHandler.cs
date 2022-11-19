using FilesUploader.Constants;
using FilesUploader.DAO;
using FilesUploader.Models;
using FilesUploader.Utilities;
using Newtonsoft.Json;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using static FilesUploader.Constants.LoggingConstants;
using static FilesUploader.Constants.PlanConstants;
using FilesUploader.Models.WebHook;
using FilesUploader.Models.Goals;
using System.Reflection;
using FilesUploader.Models.ComputeEngine;

namespace FilesUploader.Handlers
{
    public class WebHookHandler
    {
        #region DAOs
        // reference to DAO
        private readonly TableChargesAndRefundsDetailDAO tableChargesAndRefundsDetailDAO;
        private readonly TablePlansDAO tablePlansDAO;
        private readonly UserTablesDAO userTablesDAO;
        private readonly TableScheduleDAO tableScheduleDAO;
        private readonly TableUserTimezoneDAO tableUserTimezoneDAO;
        private readonly TableLoginInfoDAO tableLoginInfoDAO;
        private readonly TableUserCommunicationDAO tableUserCommunicationDAO;
        private readonly TableHabitsDAO tableHabitsDAO;
        private readonly TableEventsDAO tableEventsDAO;
        private readonly TableGoalsMetaDAO tableGoalsMetaDAO;
        private readonly TablePenaltiesDAO tablePenaltiesDAO;
        private readonly TableUserDevicesDAO tableUserDevicesDAO;
        private readonly TablePlansAppealsDAO tablePlansAppealsDAO;
        private readonly TableUsersStateDAO tableUsersStateDAO;
        #endregion

        // reference to Logger
        private readonly ILogger logger;

        #region CTOR
        // Constructor
        public WebHookHandler(TableChargesAndRefundsDetailDAO tableChargesAndRefundsDetailDAO, TablePlansDAO tablePlansDAO, TablePlansAppealsDAO tablePlansAppealsDAO,
                              UserTablesDAO userTablesDAO, TableScheduleDAO tableScheduleDAO, TableUserTimezoneDAO tableUserTimezoneDAO,
                              TableUserCommunicationDAO tableUserCommunicationDAO, TableLoginInfoDAO tableLoginInfoDAO, TableUserDevicesDAO tableUserDevicesDAO,
                              TableHabitsDAO tableHabitsDAO, TableEventsDAO tableEventsDAO, TablePenaltiesDAO tablePenaltiesDAO, TableGoalsMetaDAO tableGoalsMetaDAO,
                              TableUsersStateDAO tableUsersStateDAO)
        {
            this.tableChargesAndRefundsDetailDAO = tableChargesAndRefundsDetailDAO;
            this.tablePlansDAO = tablePlansDAO;
            this.tablePlansAppealsDAO = tablePlansAppealsDAO;
            this.userTablesDAO = userTablesDAO;
            this.tableScheduleDAO = tableScheduleDAO;
            this.tableUserTimezoneDAO = tableUserTimezoneDAO;
            this.tableUserCommunicationDAO = tableUserCommunicationDAO;
            this.tableLoginInfoDAO = tableLoginInfoDAO;
            this.tableUserDevicesDAO = tableUserDevicesDAO;
            this.tableHabitsDAO = tableHabitsDAO;
            this.tableEventsDAO = tableEventsDAO;
            this.tablePenaltiesDAO = tablePenaltiesDAO;
            this.tableGoalsMetaDAO = tableGoalsMetaDAO;
            this.tableUsersStateDAO = tableUsersStateDAO;

            logger = new Logger<WebHookHandler>();
        }
        #endregion

        #region public void HandleChargeNotification(Charge charge)
        /// <summary>
        /// Handles charge notification from Stripe
        /// </summary>
        public void HandleChargeNotification(Charge charge) 
        {
            if(charge != null)
            {
                tableChargesAndRefundsDetailDAO.UpdateStatus(charge.Id, charge.Status, charge.ToJson(), $"[{charge.FailureCode}] {charge.FailureMessage}");
            }
        }
        #endregion

        #region public void HandleRefundNotification(Refund refund)
        /// <summary>
        /// Handles refund notification from Stripe
        /// </summary>
        public void HandleRefundNotification(Refund refund)
        {
            if (refund != null)
            {
                tableChargesAndRefundsDetailDAO.UpdateStatus(refund.Id, refund.Status, refund.ToJson(), refund.FailureReason);
            }
        }
        #endregion

        //
        // Plans WebHooks Handlers
        //

        #region public void PlansInProgressToFlagged()
        /// <summary>
        /// Schedule:   Runs daily
        /// It checks what plans are expired and flags them
        ///     Plans which are IN PROGRESS and due date has crossed => FLAGGED
        /// </summary>
        /// <returns></returns>
        public void PlansInProgressToFlagged()
        {
            // Get all expired plans as per UTC time
            List<string[]> expiredPlans = tablePlansDAO.SelectByOutcome(DateTime.UtcNow.ToString(GeneralConstants.DATE_FORMAT), 
                                                                        PlanOutcomes.IN_PROGRESS);

            // Go over each one
            if (expiredPlans != null && expiredPlans.Count > 0)
            {
                // add log
                logger.Debug(nameof(LogCategories.Plan), $"PlansInProgressToFlagged: Found { expiredPlans.Count } expired plans ");

                foreach (string[] expiredPlan in expiredPlans)
                {
                    // Pick fields from this row
                    var userId = Int64.Parse(expiredPlan[TablePlansDAO.TBL_COL_USER_ID]);
                    var planId = Int64.Parse(expiredPlan[TablePlansDAO.TBL_COL_ID]);
                    var planName = expiredPlan[TablePlansDAO.TBL_COL_NAME];
                    Int64.TryParse(expiredPlan[TablePlansDAO.TBL_COL_AMT], out long amountCommitted);
                    var userMobile = tableUserDevicesDAO.Select(userId);

                    try
                    {
                        // If user had committed some amount for this plan
                        if (amountCommitted > 0)
                        {
                            // and update status of the plan as FLAGGED
                            UpdateOutcomeOfPlan(planId, PlanOutcomes.FLAGGED);

                            // Send SMS to user
                            if(!string.IsNullOrEmpty(userMobile))
                            {
                                CommunicationUtilities.SendMessage(userMobile, CommunicationUtilities.GetDefaultPhoneNumber(),
                                                                   String.Format(Strings.SmsOutboundPlanExpired, planName));
                            }

                            // add log
                            logger.Debug(nameof(LogCategories.Plan), $"PlansInProgressToFlagged: Updated outcome to '{PlanOutcomes.FLAGGED}' for userId={userId} for planId={planId}/planName={planName}");
                        }
                        else
                        {
                            // and update status of the plan as NOT ACHIEVED
                            UpdateOutcomeOfPlan(planId, PlanOutcomes.NOT_ACHIEVED);

                            // add log
                            logger.Debug(nameof(LogCategories.Plan), $"PlansInProgressToFlagged: Updated outcome to '{PlanOutcomes.NOT_ACHIEVED}' for userId={userId} for planId={planId}/planName={planName}");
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
        }
        #endregion

        #region public void PlansFlaggedOrAppealedSms(int days)
        /// <summary>
        /// Schedule:   Runs hourly
        /// Send SMS to user for plans which are in flagged status or appealed status since X days
        /// </summary>
        /// <param name="days">days = 3 as default</param>
        /// <returns></returns>
        public void PlansFlaggedOrAppealedSms(int days)
        {
            // get all plans which are in flagged or appealed status since X days
            var plans = tablePlansDAO.SelectAppealedOrFlagged(days);

            // if we got something
            if (plans?.Count > 0)
            {
                // add log
                logger.Debug(nameof(LogCategories.Plan), $"PlansFlaggedOrAppealedSms: Found { plans.Count } plans in Appealed | Flagged status");

                foreach (string[] plan in plans)
                {
                    // Pick fields from this row
                    var userId = Int64.Parse(plan[TablePlansDAO.TBL_COL_USER_ID]);
                    var planId = Int64.Parse(plan[TablePlansDAO.TBL_COL_ID]);
                    var planName = plan[TablePlansDAO.TBL_COL_NAME];
                    var planOutcome = plan[TablePlansDAO.TBL_COL_OUTCOME];
                    Int64.TryParse(plan[TablePlansDAO.TBL_COL_AMT], out long amountCommitted);
                    var userMobile = tableUserDevicesDAO.Select(userId);

                    // if we have user's mobile number
                    if (!string.IsNullOrEmpty(userMobile))
                    {
                        try
                        {
                            // if the plan is in APPEALED status
                            if (PlanOutcomes.APPEALED.Equals(planOutcome))
                            {
                                // Send SMS
                                if (!string.IsNullOrEmpty(userMobile))
                                {
                                    CommunicationUtilities.SendMessage(userMobile, CommunicationUtilities.GetDefaultPhoneNumber(),
                                        String.Format(Strings.SmsOutboundPlanAppealExpired, planName));

                                    // add log
                                    logger.Debug(nameof(LogCategories.Plan), $"PlansFlaggedOrAppealedSms: Send SMS '{PlanOutcomes.APPEALED}' plan for userId={userId} for planId={planId}/planName={planName}");
                                }
                            }
                            // or if it is in FLAGGED status
                            else if (PlanOutcomes.FLAGGED.Equals(planOutcome))
                            {
                                // Most likely we won't come here as previous webhook would have run
                                // Send SMS
                                if (!string.IsNullOrEmpty(userMobile))
                                {
                                    CommunicationUtilities.SendMessage(userMobile, CommunicationUtilities.GetDefaultPhoneNumber(),
                                    String.Format(Strings.SmsOutboundPlanAppeal, planName));

                                    // add log
                                    logger.Debug(nameof(LogCategories.Plan), $"PlansFlaggedOrAppealedSms: Send SMS '{PlanOutcomes.FLAGGED}' plan for userId={userId} for planId={planId}/planName={planName}");
                                }
                            }

                        }
                        catch (Exception ex)
                        {
                            #region Log error
                            System.Diagnostics.StackTrace trace = new System.Diagnostics.StackTrace(ex, true);
                            logger.Error(nameof(LogCategories.Plan),
                                         $"PlansFlaggedOrAppealedSms: Exception occured {ex.Message}",
                                         clob: ex.StackTrace,
                                         extraInfo: $"line={trace.GetFrame(0).GetFileLineNumber()} /" +
                                                    $"{ MethodBase.GetCurrentMethod().DeclaringType.Name } { MethodBase.GetCurrentMethod().Name }: userId={ userId }, planId={ planId }, planName={ planName }, amountCommitted={ amountCommitted }");
                            #endregion
                        }
                    }
                }

            }
        }
        #endregion

        #region public void PlansAppealedOrAppealRejectedToFlagged(int days)
        /// <summary>
        /// Schedule:   Runs hourly after PlansFlaggedOrAppealedSms
        /// Plans which are in appealed or appeal rejected status since X days, are changed to Flagged status
        /// </summary>
        /// <param name="days">days = 3 as default</param>
        /// <returns></returns>
        public void PlansAppealedOrAppealRejectedToFlagged(int days)
        {
            // get all plans which are in appealed or appeal rejected status since X days
            var plans = tablePlansDAO.SelectAppealedOrAppealRejected(days);

            // if we got something
            if (plans?.Count > 0)
            {
                // add log
                logger.Debug(nameof(LogCategories.Plan), $"PlansAppealedOrAppealRejectedToFlagged: Found { plans.Count } plans in Appealed | Appealed rejected status");

                foreach (string[] plan in plans)
                {
                    // Pick fields from this row
                    var userId = Int64.Parse(plan[TablePlansDAO.TBL_COL_USER_ID]);
                    var planId = Int64.Parse(plan[TablePlansDAO.TBL_COL_ID]);
                    var planName = plan[TablePlansDAO.TBL_COL_NAME];
                    var planOutcome = plan[TablePlansDAO.TBL_COL_OUTCOME];

                    try
                    {
                        // if appeal was filed for this plan
                        if(PlanOutcomes.APPEALED.Equals(planOutcome))
                        {
                            // delete appeal
                            tablePlansAppealsDAO.DeleteByPlanId(planId);
                        }
                            
                        // and update status of the plan as FLAGGED
                        UpdateOutcomeOfPlan(planId, PlanOutcomes.FLAGGED);

                        // add log
                        logger.Debug(nameof(LogCategories.Plan), $"PlansAppealedOrAppealRejectedToFlagged: Updated outcome to '{PlanOutcomes.FLAGGED}' for userId={userId} for planId={planId}/planName={planName}");
                    }
                    catch (Exception ex)
                    {
                        #region Log error
                        System.Diagnostics.StackTrace trace = new System.Diagnostics.StackTrace(ex, true);
                        logger.Error(nameof(LogCategories.Plan),
                                     $"PlansAppealedOrAppealRejectedToFlagged: Exception occured {ex.Message}",
                                     clob: ex.StackTrace,
                                     extraInfo: $"line={trace.GetFrame(0).GetFileLineNumber()} /" +
                                                $"{ MethodBase.GetCurrentMethod().DeclaringType.Name } { MethodBase.GetCurrentMethod().Name }: userId={ userId }, planId={ planId }, planName={ planName }");
                        #endregion
                    }
                }

            }
        }
        #endregion

        //
        // Plan helpers
        //

        #region public List<string[]> GetFlaggedPlans(int days)
        /// <summary>
        /// Gets plans which are in flagged status
        /// </summary>
        public List<string[]> GetFlaggedPlans(int days)
        {
            // get all flagged plans with pending more than x days
            return tablePlansDAO.SelectFlagged(days);
        }
        #endregion

        #region public void UpdateOutcomeOfPlan(long planId, string outcome)
        /// <summary>
        /// Updates outcome of a plan
        /// </summary>
        /// <param name="planId">Id of plan whose status is to be updated</param>
        /// <param name="outcome">outcome value to be updated with</param>
        public void UpdateOutcomeOfPlan(long planId, string outcome)
        {
            // update in database
            tablePlansDAO.UpdateOutcome(planId, updateTimesAchieved: false, outcome);
        }
        #endregion

        #region public int UploadSessions(long userId, List<string> sessionsJson)
        /// <summary>
        /// Uploads a session to the database
        /// </summary>
        /// <param name="sessionsJson">JSON for session</param>
        public int UploadSessions(long userId, List<string> sessionsJson)
        {
            // palceholder for sessions uploaded
            int sessionsUploaded = 0;

            for(int inx = 0; inx < sessionsJson.Count; inx++)
            {
                // deserialize the object into session object
                SessionR session = JsonConvert.DeserializeObject<SessionR>(sessionsJson[inx],
                                                                            new JsonSerializerSettings
                                                                            {
                                                                                DateFormatString = GeneralConstants.DATE_FORMAT_EVENTS_GUI
                                                                            });

                var amt = session.amt;
                var pts = session.pts;

                // Only one of amt/pts would be present
                // or both may not be present
                string amtStr = null, ptsStr = null;
                if(amt == 0 && pts == 0)
                {
                    amtStr = ptsStr = null;
                }
                else if(amt == 0 && pts != 0)
                {
                    amtStr = null;
                    ptsStr = pts.ToString();
                }
                else
                {
                    amtStr = amt.ToString();
                    ptsStr = null;
                }

                var sessionDate = session.start.ToUniversalTime().Date.ToString(GeneralConstants.DT_FORMAT);
                var sessionTime = session.start.ToUniversalTime().TimeOfDay.ToString(GeneralConstants.TIME_FORMAT);

                string[] values = new string[] {
                                             session.name,
                                             session.dur.ToString(),
                                             null,             // category
                                             sessionDate,      // to UTC
                                             sessionTime,      // to UTC
                                             amtStr,
                                             ptsStr,
                                            };

                var valuesAsList = new List<string>(values);

                // insert into database
                DbUtils.Insert(userTablesDAO, userId, session.type, TableEventsDAO.TBL_NAME, valuesAsList);

                // get user timezone
                var userTimezone = tableUserTimezoneDAO.Select(userId);

                // form session start date
                var sessionStartDate = DateTimeUtilities.GetStartDate(sessionDate, sessionTime);

                // add extra value as dummy for Id
                valuesAsList.Insert(0, null);

                // update state
                UserStateUtilities.UpdateUserState(tableUsersStateDAO, userId, DateTimeUtilities.GetStartOfTheWeek(sessionStartDate),
                                                   userTimezone, valuesAsList.ToArray<string>());

                // increment uploaded count
                sessionsUploaded++;
            }

            // meaning (n) session uploaded successfully
            return sessionsUploaded;
        }
        #endregion


        //
        // Goals WebHook handlers
        //

        #region public UserState ComputeUserStateForPenalty(long userId, DateTime week, List<Goal> dailyGoals, List<Goal> weeklyGoals)
        /// <summary>
        /// Computes user state for penalty computation
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="week"></param>
        public UserState ComputeUserStateForPenalty(long userId, DateTime week, List<Goal> dailyGoals, List<Goal> weeklyGoals)
        {
            UserState userState = new UserState();

            // get user's scedule for this week - Monday to Sunday
            var eventsRows = tableEventsDAO.SelectAll(userId,
                                                        // Monday
                                                        week,
                                                        // Sunday
                                                        week.AddDays(6));

            Dictionary<DateTime, List<(DateTime Date, string Desc, int Minutes, string Category) >> eventsRowsDict = new Dictionary<DateTime, List<(DateTime Date, string Desc, int Minutes, string Category)>>();

            // Total Number of minutes user has logged in Events in a week (selected above)
            int minutesLoggedWeekly = 0;
            // Total Number of minutes user has logged in Events on da date basis
            Dictionary<DateTime, int> minutesLoggedDayWise = new Dictionary<DateTime, int>();

            #region Initialize date data
            minutesLoggedDayWise.Add(week.Date, 0);
            minutesLoggedDayWise.Add(week.AddDays(1).Date, 0);
            minutesLoggedDayWise.Add(week.AddDays(2).Date, 0);
            minutesLoggedDayWise.Add(week.AddDays(3).Date, 0);
            minutesLoggedDayWise.Add(week.AddDays(4).Date, 0);
            minutesLoggedDayWise.Add(week.AddDays(5).Date, 0);
            minutesLoggedDayWise.Add(week.AddDays(6).Date, 0);
            #endregion

            // Total Number of minutes user has logged on date basis summed up by category
            Dictionary<DateTime, Dictionary<string, int>> minutesLoggedCategoryWiseDaily = new Dictionary<DateTime, Dictionary<string, int>>();

            #region Initialize date data
            minutesLoggedCategoryWiseDaily.Add(week.Date, new Dictionary<string, int>());
            minutesLoggedCategoryWiseDaily.Add(week.AddDays(1).Date, new Dictionary<string, int>());
            minutesLoggedCategoryWiseDaily.Add(week.AddDays(2).Date, new Dictionary<string, int>());
            minutesLoggedCategoryWiseDaily.Add(week.AddDays(3).Date, new Dictionary<string, int>());
            minutesLoggedCategoryWiseDaily.Add(week.AddDays(4).Date, new Dictionary<string, int>());
            minutesLoggedCategoryWiseDaily.Add(week.AddDays(5).Date, new Dictionary<string, int>());
            minutesLoggedCategoryWiseDaily.Add(week.AddDays(6).Date, new Dictionary<string, int>());
            #endregion

            // Total Number of minutes user has logged in a week summed up by category
            Dictionary<string, int> minutesLoggedCategoryWiseWeekly = new Dictionary<string, int>();

            // Total Number of points user has logged in Events, which are habits, in a week (selected above)
            int pointsLoggedInHabitsWeekly = 0;
            // Total Number of points user has logged in Events, which are habits, on date basis
            Dictionary<DateTime, int> pointsLoggedInHabitsDayWise = new Dictionary<DateTime, int>();

            #region Initialize date data
            pointsLoggedInHabitsDayWise.Add(week.Date, 0);
            pointsLoggedInHabitsDayWise.Add(week.AddDays(1).Date, 0);
            pointsLoggedInHabitsDayWise.Add(week.AddDays(2).Date, 0);
            pointsLoggedInHabitsDayWise.Add(week.AddDays(3).Date, 0);
            pointsLoggedInHabitsDayWise.Add(week.AddDays(4).Date, 0);
            pointsLoggedInHabitsDayWise.Add(week.AddDays(5).Date, 0);
            pointsLoggedInHabitsDayWise.Add(week.AddDays(6).Date, 0);
            #endregion

            // Total number of errands logged by user
            Dictionary<DateTime, Dictionary<string, int>> errandsLoggedDayWise = new Dictionary<DateTime, Dictionary<string, int>>();
            Dictionary<string, int> errandsLoggedWeekly = new Dictionary<string, int>();

            #region Initialize date data
            errandsLoggedDayWise.Add(week.Date, new Dictionary<string, int>());
            errandsLoggedDayWise.Add(week.AddDays(1).Date, new Dictionary<string, int>());
            errandsLoggedDayWise.Add(week.AddDays(2).Date, new Dictionary<string, int>());
            errandsLoggedDayWise.Add(week.AddDays(3).Date, new Dictionary<string, int>());
            errandsLoggedDayWise.Add(week.AddDays(4).Date, new Dictionary<string, int>());
            errandsLoggedDayWise.Add(week.AddDays(5).Date, new Dictionary<string, int>());
            errandsLoggedDayWise.Add(week.AddDays(6).Date, new Dictionary<string, int>());
            #endregion

            // Wheteher user logged less than five events
            Dictionary<DateTime, bool> lessThanFiveEvents = new Dictionary<DateTime, bool>();
            #region Initialize logged less than five events data
            lessThanFiveEvents.Add(week.Date, false);
            lessThanFiveEvents.Add(week.AddDays(1).Date, true);
            lessThanFiveEvents.Add(week.AddDays(2).Date, true);
            lessThanFiveEvents.Add(week.AddDays(3).Date, true);
            lessThanFiveEvents.Add(week.AddDays(4).Date, true);
            lessThanFiveEvents.Add(week.AddDays(5).Date, true);
            lessThanFiveEvents.Add(week.AddDays(6).Date, true);
            #endregion

            // Habits as stored by user
            Dictionary<string, int> habits = new Dictionary<string, int>();

            // if we got something
            if (eventsRows != null)
            {
                #region Populate Data from Events in a dictionary
                // go over each row
                foreach (var eventsRow in eventsRows)
                {
                    var desc = eventsRow[TableEventsDAO.TBL_COL_DESC];
                    var category = eventsRow[TableEventsDAO.TBL_COL_CATEGORY];
                    var date = DateTimeUtilities.GetDateUtc(eventsRow[TableEventsDAO.TBL_COL_DATE], eventsRow[TableEventsDAO.TBL_COL_TIME]).Date;
                    var minutes = Utils.ToInt(eventsRow[TableEventsDAO.TBL_COL_APPROX_TIME]);

                    if (eventsRowsDict.ContainsKey(date))
                    {
                        var eventsInDict = eventsRowsDict[date];
                        eventsInDict.Add((Date: date, Desc: desc, Minutes: minutes, Category: category));
                    }
                    else
                    {
                        eventsRowsDict.Add(date, new List<(DateTime Date, string Desc, int Minutes, string Category)>() { (Date: date, Desc: desc, Minutes: minutes, Category: category) });
                    }
                }
                #endregion

                // get habit acronyms and form dictionary
                var habitsRows = tableHabitsDAO.SelectByUserId(userId);
                foreach (var habitRow in habitsRows)
                    habits.Add(habitRow[TableHabitsDAO.TBL_COL_ACRONYM], Utils.ToInt(habitRow[TableHabitsDAO.TBL_COL_PLUSPOINTS]));

                foreach (var date in eventsRowsDict.Keys)
                {
                    // get events on this date
                    var events = eventsRowsDict[date];

                    // set true false as per events for the day
                    lessThanFiveEvents[date] = events?.Count < 5 ? true : false;

                    Dictionary<string, int> minutesLoggedCategoryWise = new Dictionary<string, int>();
                    int minutesLoggedDaily = 0, pointsLoggedInHabitsDaily = 0;
                    if (events != null && events.Count > 0)
                    {
                        // Go over all events of this date
                        foreach (var evt in events)
                        {
                            minutesLoggedDaily += evt.Minutes;

                            #region Accumulate minutes spent in this category
                            if (!string.IsNullOrEmpty(evt.Category))
                            {
                                if (minutesLoggedCategoryWise.ContainsKey(evt.Category))
                                {
                                    int totalMins = minutesLoggedCategoryWise[evt.Category];
                                    minutesLoggedCategoryWise[evt.Category] = totalMins + evt.Minutes;
                                }
                                else
                                {
                                    minutesLoggedCategoryWise.Add(evt.Category, evt.Minutes);
                                }
                            }
                            #endregion

                            #region Add to habit points, if this event is a habit
                            if (habits.ContainsKey(evt.Desc))
                            {
                                pointsLoggedInHabitsDaily += habits[evt.Desc];
                            }
                            #endregion

                            #region Find matching errands

                            #region Daily Goals
                            // if we got daily goals
                            if (dailyGoals != null && dailyGoals.Count > 0)
                            {
                                // go over daily goals
                                foreach (var goal in dailyGoals)
                                {
                                    // if this event is an errand
                                    if((goal.Category == GoalCategories.Errand || goal.Category == GoalCategories.Timed) && 
                                        // and this event is for errand
                                        evt.Desc.Equals(goal.Info, StringComparison.OrdinalIgnoreCase))
                                    {
                                        if(errandsLoggedDayWise[date].ContainsKey(evt.Desc.ToLower()))
                                        {
                                            errandsLoggedDayWise[date][evt.Desc.ToLower()] += 1;
                                        }
                                        else
                                        {
                                            errandsLoggedDayWise[date].Add(evt.Desc.ToLower(), 1);
                                        }
                                    }
                                }
                            }
                            #endregion

                            #region Weekly Goals
                            // if we got weekly goals
                            if (weeklyGoals != null && weeklyGoals.Count > 0)
                            {
                                // go over weekly goal
                                foreach (var goal in weeklyGoals)
                                {
                                    // if this event is an errand
                                    if (goal.Category == GoalCategories.Errand &&
                                        // and this event is for errand
                                        evt.Desc.Equals(goal.Info, StringComparison.OrdinalIgnoreCase))
                                    {
                                        if (errandsLoggedWeekly.ContainsKey(evt.Desc.ToLower()))
                                        {
                                            errandsLoggedWeekly[evt.Desc.ToLower()] += 1;
                                        }
                                        else
                                        {
                                            errandsLoggedWeekly.Add(evt.Desc.ToLower(), 1);
                                        }
                                    }
                                }
                            }
                            #endregion

                            #endregion
                        }

                        #region Sum up the minutes category wise and day wise
                        // Category Wise sum up
                        minutesLoggedCategoryWiseDaily[date] = minutesLoggedCategoryWise;
                        minutesLoggedDayWise[date] = minutesLoggedDaily;
                        minutesLoggedWeekly += minutesLoggedDaily;
                        #endregion

                        #region Sum up the points for habits day wise and for a week
                        // Habits sum up
                        pointsLoggedInHabitsDayWise[date] = pointsLoggedInHabitsDaily;
                        pointsLoggedInHabitsWeekly += pointsLoggedInHabitsDaily;
                        #endregion

                        // Go over each category logged today and find weekly totals
                        foreach (var category in minutesLoggedCategoryWise.Keys)
                        {
                            if (minutesLoggedCategoryWiseWeekly.ContainsKey(category))
                            {
                                int totalMins = minutesLoggedCategoryWiseWeekly[category];
                                minutesLoggedCategoryWiseWeekly[category] = totalMins + minutesLoggedCategoryWise[category];
                            }
                            else
                            {
                                minutesLoggedCategoryWiseWeekly.Add(category, minutesLoggedCategoryWise[category]);
                            }
                        }
                    }
                }

            }
            else
            {
                // indicate that we found no logged events on any day
                lessThanFiveEvents.Keys.Select(d => lessThanFiveEvents[d] = true);
            }

            // set data in model
            userState.MinutesLoggedDayWise = minutesLoggedDayWise;
            userState.MinutesLoggedWeekly = minutesLoggedWeekly;
            userState.MinutesLoggedCategoryWiseDaily = minutesLoggedCategoryWiseDaily;
            userState.PointsLoggedInHabitsWeekly = pointsLoggedInHabitsWeekly;
            userState.PointsLoggedInHabitsDayWise = pointsLoggedInHabitsDayWise;
            userState.MinutesLoggedCategoryWiseWeekly = minutesLoggedCategoryWiseWeekly;
            userState.ErrandsLoggedDayWise = errandsLoggedDayWise;
            userState.ErrandsLoggedWeekly = errandsLoggedWeekly;
            userState.LessThanFiveEvents = lessThanFiveEvents;

            return userState;
        }
        #endregion

        #region public List<(long Amount, string Reason)> ComputeDailyPenalty
        /// <summary>
        /// Computes penalty for user for not meeting daily goals
        /// </summary>
        /// <param name="goals">daily goals of user</param>
        /// <param name="pointsLoggedInHabitsDayWise">points logged in habits categorized by date</param>
        /// <param name="minutesLoggedCategoryWiseDaily">minutes logged category wise as per date</param>
        /// <param name="minutesLoggedDayWise">total minutes logged categorized by date</param>
        /// <returns></returns>
        public List<(long Amount, string Reason)> ComputeDailyPenalty(List<Goal> goals, 
                                                                      Dictionary<DateTime, int> pointsLoggedInHabitsDayWise, 
                                                                      Dictionary<DateTime, Dictionary<string, int>> minutesLoggedCategoryWiseDaily,
                                                                      Dictionary<DateTime, int> minutesLoggedDayWise,
                                                                      Dictionary<DateTime, Dictionary<string, int>> errandsLoggedDayWise)
        {
            // Placehodler for penalty charges
            List<(long Amount, string Reason)> penaltyCharges = new List<(long amount, string reason)>();

            // If we got daily goals
            if (goals != null && goals.Count > 0)
            {
                foreach (var goal in goals)
                {
                    switch (goal.Category)
                    {
                        case GoalCategories.Habits:
                            {
                                if (pointsLoggedInHabitsDayWise != null)
                                {
                                    // Go over each day for points logged
                                    foreach (var date in pointsLoggedInHabitsDayWise.Keys)
                                    {
                                        // if data is less than goal insert date time
                                        if (date < goal.InsertDtTime) 
                                            continue; // move to next date

                                        // if less points are accumiulated than what was committed
                                        if (pointsLoggedInHabitsDayWise[date] < goal.Duration)
                                        {
                                            // add to penalty charges
                                            penaltyCharges.Add((Amount: Utils.ToCents(goal.Penalty), Reason: $"{ DateTimeUtilities.ToDate(date) }: Minimum of { goal.Duration } points were requried, but found { pointsLoggedInHabitsDayWise[date] } points."));
                                        }
                                    }
                                }

                                break;
                            }

                        case GoalCategories.Category:
                            {
                                if (minutesLoggedCategoryWiseDaily != null)
                                {
                                    // get category for the goal
                                    var goalCategory = goal.Info;

                                    // Go over each day for category wise minutes logged
                                    foreach (var date in minutesLoggedCategoryWiseDaily.Keys)
                                    {
                                        // if data is less than goal insert date time
                                        if (date < goal.InsertDtTime)
                                            continue; // move to next date

                                        // if user didn't log this category
                                        if (!minutesLoggedCategoryWiseDaily[date].ContainsKey(goalCategory) ||
                                            // or if the user logged this category but didn't meet duration
                                            minutesLoggedCategoryWiseDaily[date][goalCategory] < goal.Duration)
                                        {
                                            // add to penalty charges
                                            penaltyCharges.Add((Amount: Utils.ToCents(goal.Penalty), Reason: $"{ DateTimeUtilities.ToDate(date) }: Minimum of { goal.Duration } minutes were requried in category { goalCategory }, but found " +
                                                                                                             $"{ (minutesLoggedCategoryWiseDaily[date].ContainsKey(goalCategory) ? minutesLoggedCategoryWiseDaily[date][goalCategory] : 0) } minutes."));
                                        }
                                    }
                                }

                                break;
                            }

                        case GoalCategories.Schedule:
                            {
                                if (minutesLoggedDayWise != null)
                                {
                                    // Go over each day for points logged
                                    foreach (var date in minutesLoggedDayWise.Keys)
                                    {
                                        // if data is less than goal insert date time
                                        if (date < goal.InsertDtTime)
                                            continue; // move to next date

                                        // if less minutes are accumiulated than what was committed
                                        if (minutesLoggedDayWise[date] < goal.Duration)
                                        {
                                            // add to penalty charges
                                            penaltyCharges.Add((Amount: Utils.ToCents(goal.Penalty), Reason: $"{ DateTimeUtilities.ToDate(date) }: Minimum of { goal.Duration } minutes were requried, but found { minutesLoggedDayWise[date] } minutes."));
                                        }
                                    }
                                }

                                break;
                            }

                        case GoalCategories.Errand:
                            {
                                // if we got errands
                                if(errandsLoggedDayWise != null)
                                {
                                    // go over each one
                                    foreach(var date in errandsLoggedDayWise.Keys)
                                    {
                                        // if data is less than goal insert date time
                                        if (date < goal.InsertDtTime)
                                            continue; // move to next date

                                        // if goal errand is not present
                                        if (!errandsLoggedDayWise[date].ContainsKey(goal.Info?.ToLower()) ||
                                            // or duration is less than commitred
                                            errandsLoggedDayWise[date][goal.Info?.ToLower()] < goal.Duration)
                                        {
                                            // add to penalty charges
                                            penaltyCharges.Add((Amount: Utils.ToCents(goal.Penalty), Reason: $"{ DateTimeUtilities.ToDate(date) }: Minimum of { goal.Duration } times were requried for { goal.Info }, " +
                                                                                                             $"but found { (errandsLoggedDayWise[date].ContainsKey(goal.Info?.ToLower()) ? errandsLoggedDayWise[date][goal.Info?.ToLower()] : 0) } times."));
                                        }
                                    }
                                }

                                break;
                            }
                    }
                }
            }

            // return the cahrges calculated
            return penaltyCharges;
        }
        #endregion

        #region public List<(long Amount, string Reason)> ComputeGeneralPenalties(...)
        /// <summary>
        /// Computes charges due to general penalties
        /// </summary>
        /// <param name="penalties">general penalty information</param>
        /// <param name="lessThanFiveEventsLogged">true, if user logged less than five events</param>
        /// <param name="noPointsLogged">true, if no points logged by user in a week</param>
        /// <param name="noWeeklyGoals">true, if user did't set any goals</param>
        /// <returns></returns>
        public List<(long Amount, string Reason)> ComputeGeneralPenalties(List<Penalty> penalties, Dictionary<DateTime, bool> lessThanFiveEventsLogged, bool noPointsLogged, bool noWeeklyGoals)
        {
            // Placehodler for penalty charges
            List<(long Amount, string Reason)> penaltyCharges = new List<(long amount, string reason)>();

            // Find penalty for penalties set by user
            foreach (var penalty in penalties)
            {
                switch (penalty.PenaltyType)
                {
                    case PenaltyTypes.LessThanFiveEventsLogged:
                        {
                            // go over each day
                            foreach(var date in lessThanFiveEventsLogged.Keys)
                            {
                                // if less than 5 events are logged on this date
                                if (lessThanFiveEventsLogged[date])
                                {
                                    // penalize user
                                    penaltyCharges.Add((Amount: Utils.ToCents(penalty.Amount), Reason: $"{ DateTimeUtilities.ToDate(date.Date) }: { penalty.PenaltyTypeStr }"));
                                }
                            }

                            break;
                        }

                    case PenaltyTypes.NoPointsLogged:
                        {
                            // In points logged in a week
                            if (noPointsLogged)
                            {
                                // penalize user
                                penaltyCharges.Add((Amount: Utils.ToCents(penalty.Amount), Reason: $"Charging { penalty.Amount } as user has { penalty.PenaltyTypeStr }"));
                            }

                            break;
                        }

                    case PenaltyTypes.NoWeeklyGoals:
                        {
                            // if user has no weekly goals
                            if (noWeeklyGoals)
                            {
                                // penalize user
                                penaltyCharges.Add((Amount: Utils.ToCents(penalty.Amount), Reason: $"Charging { penalty.Amount } as user has { penalty.PenaltyTypeStr }"));
                            }

                            break;
                        }
                }
            }

            // return penalty charges incurred
            return penaltyCharges;
        }
        #endregion

        #region public List<(long Amount, string Reason)> ComputePenalties(...)
        /// <summary>
        /// Computes penalty given the inputs
        /// </summary>
        /// <param name="dailGoals"></param>
        /// <param name="weeklyGoals"></param>
        /// <param name="penalties"></param>
        /// <param name="pointsLoggedInHabitsDayWise"></param>
        /// <param name="minutesLoggedCategoryWiseDaily"></param>
        /// <param name="minutesLoggedDayWise"></param>
        /// <param name="pointsLoggedInHabitsWeekly"></param>
        /// <param name="minutesLoggedCategoryWiseWeekly">Total minutes logged weekly grouped by category</param>
        /// <param name="minutesLoggedWeekly">Total minutes logged in a week</param>
        /// <param name="errandsLoggedDayWise">Dictionary of errands with count, grouped day wise</param>
        /// <param name="errandsLoggedWeekly">Dictionary of errands with count</param>
        /// <param name="lessThanFiveEvents">Dictionary containing information date wise indiciating true if a date has less than 5 events</param>
        /// <returns></returns>
        public List<(long Amount, string Reason)> ComputePenalties(List<Goal> dailGoals, List<Goal> weeklyGoals, List<Penalty> penalties,
                                                                  Dictionary<DateTime, int> pointsLoggedInHabitsDayWise,
                                                                  Dictionary<DateTime, Dictionary<string, int>> minutesLoggedCategoryWiseDaily,
                                                                  Dictionary<DateTime, int> minutesLoggedDayWise,
                                                                  int pointsLoggedInHabitsWeekly,
                                                                  Dictionary<string, int> minutesLoggedCategoryWiseWeekly,
                                                                  int minutesLoggedWeekly,
                                                                  Dictionary<DateTime, Dictionary<string, int>> errandsLoggedDayWise, 
                                                                  Dictionary<string, int> errandsLoggedWeekly,
                                                                  Dictionary<DateTime, bool> lessThanFiveEvents)
        {
            // Placehodler for penalty charges
            List<(long Amount, string Reason)> penaltyCharges = new List<(long amount, string reason)>();

            // Find penalty for user on daily goals
            var dailyPenalty = ComputeDailyPenalty(dailGoals,
                                                   pointsLoggedInHabitsDayWise,
                                                   minutesLoggedCategoryWiseDaily,
                                                   minutesLoggedDayWise,
                                                   errandsLoggedDayWise);

            // Find penalty for user on weekly goals
            var weeklyPenalty = ComputeWeeklyPenalty(weeklyGoals,
                                                     pointsLoggedInHabitsWeekly,
                                                     minutesLoggedCategoryWiseWeekly,
                                                     minutesLoggedWeekly,
                                                     errandsLoggedWeekly);

            // Find penalties for user due to general penalties
            var generalPenalties = ComputeGeneralPenalties(penalties,
                                                           lessThanFiveEvents,
                                                           pointsLoggedInHabitsWeekly == 0,
                                                           weeklyGoals == null || weeklyGoals.Count == 0);

            // add all penalties
            penaltyCharges.AddRange(dailyPenalty);
            penaltyCharges.AddRange(weeklyPenalty);
            penaltyCharges.AddRange(generalPenalties);

            // and return the total penalty charges
            return penaltyCharges;
        }
        #endregion

        #region public List<(long Amount, string Reason)> ComputeWeeklyPenalty(...)
        /// <summary>
        /// Computes penalty for user for not meeting weekly goals
        /// </summary>
        /// <param name="goals">weekly goals of user</param>
        /// <param name="pointsLoggedInHabitsWeekly">total points logged in a week</param>
        /// <param name="minutesLoggedCategoryWiseWeekly">minutes logged as per categories in a week</param>
        /// <param name="minutesLoggedWeekly">total minutes logged in events in a week</param>
        /// <returns></returns>
        public List<(long Amount, string Reason)> ComputeWeeklyPenalty(List<Goal> goals,
                                                                      int pointsLoggedInHabitsWeekly,
                                                                      Dictionary<string, int> minutesLoggedCategoryWiseWeekly,
                                                                      int minutesLoggedWeekly,
                                                                      Dictionary<string, int> errandsLoggedWeekly)
        {
            // Placehodler for penalty charges
            List<(long Amount, string Reason)> penaltyCharges = new List<(long amount, string reason)>();

            // If we got daily goals
            if (goals != null && goals.Count > 0)
            {
                foreach (var goal in goals)
                {
                    switch (goal.Category)
                    {
                        case GoalCategories.Habits:
                            {
                                // if less points are accumiulated than what was committed
                                if (pointsLoggedInHabitsWeekly < goal.Duration)
                                {
                                    // add to penalty charges
                                    penaltyCharges.Add((Amount: Utils.ToCents(goal.Penalty), Reason: $"Week of { DateTimeUtilities.ToDate(goal.Dt)}: Minimum of { goal.Duration } points were requried, but found { pointsLoggedInHabitsWeekly } points."));
                                }

                                break;
                            }

                        case GoalCategories.Category:
                            {
                                if (minutesLoggedCategoryWiseWeekly != null)
                                {
                                    // get category for the goal
                                    var goalCategory = goal.Info;

                                    // if user didn't log this category
                                    if (!minutesLoggedCategoryWiseWeekly.ContainsKey(goalCategory) ||
                                        // or if the user logged this category but didn't meet duration
                                        minutesLoggedCategoryWiseWeekly[goalCategory] < goal.Duration)
                                    {
                                        // add to penalty charges
                                        penaltyCharges.Add((Amount: Utils.ToCents(goal.Penalty), Reason: $"Week of { DateTimeUtilities.ToDate(goal.Dt) }: Minimum of { goal.Duration } minutes were requried in category { goalCategory }, but found " +
                                                                                                         $"{ (minutesLoggedCategoryWiseWeekly.ContainsKey(goalCategory) ? minutesLoggedCategoryWiseWeekly[goalCategory] : 0) } minutes."));
                                    }
                                }

                                break;
                            }

                        case GoalCategories.Schedule:
                            {
                                // if less minutes are accumiulated than what was committed
                                if (minutesLoggedWeekly < goal.Duration)
                                {
                                    // add to penalty charges
                                    penaltyCharges.Add((Amount: Utils.ToCents(goal.Penalty), Reason: $"Week of { DateTimeUtilities.ToDate(goal.Dt) }: Minimum of { goal.Duration } minutes were requried, but found { minutesLoggedWeekly } minutes."));
                                }

                                break;
                            }

                        case GoalCategories.Errand:
                            {
                                // if this errand is not present
                                if(!errandsLoggedWeekly.ContainsKey(goal.Info?.ToLower()) ||
                                    // or the duration is less than committed
                                    errandsLoggedWeekly[goal.Info?.ToLower()] < goal.Duration)
                                {
                                    // add to penalty charges
                                    penaltyCharges.Add((Amount: Utils.ToCents(goal.Penalty), Reason: $"Week of { DateTimeUtilities.ToDate(goal.Dt) }: Minimum of { goal.Duration } times were requried for { goal.Info }, " +
                                                                                                     $"but found { (errandsLoggedWeekly.ContainsKey(goal.Info?.ToLower()) ? errandsLoggedWeekly[goal.Info?.ToLower()] : 0) } times."));
                                }

                                break;
                            }
                    }
                }
            }

            // return the cahrges calculated
            return penaltyCharges;
        }
        #endregion

        #region public List<(long Amount, string Reason)> ComputePenaltyGoalsNotViewedWrapper(...)
        /// <summary>
        /// Computes penalty for the given user for given week
        ///     P.S. This function is only for calling from TestController
        /// </summary>
        /// <param name="userId">id of the user</param>
        /// <param name="week">week start date</param>
        /// <returns></returns>
        public List<(long Amount, string Reason)> ComputePenaltyGoalsNotViewedWrapper(long userId, DateTime week)
        {
            // Placehodler for penalty charges
            List<(long Amount, string Reason)> penaltyCharges = new List<(long amount, string reason)>();

            // get the infor for user who about if he/she viewed goals during these dates
            var userViewedGoalsInfo = tableGoalsMetaDAO.SelectAllByDatesForUser(userId, week, week.AddDays(6));

            // find penalty for this user
            var penaltyInfo = tablePenaltiesDAO.Select(userId, PenaltyTypes.GoalsNotViewed);

            // get the penalty amount
            long amountInCents = 0;

            if (penaltyInfo != null)
                amountInCents = Utils.ToLong(penaltyInfo[TablePenaltiesDAO.TBL_COL_AMOUNT]);

            // If user has defined the penalty amount, then only move ahead
            // to compute charges
            if (amountInCents > 0)
            {
                // Total Number of minutes user has logged in Events on da date basis
                List<DateTime> goalsViewedOnDates = new List<DateTime>();

                #region Initialize date data
                goalsViewedOnDates.Add(week.Date);
                goalsViewedOnDates.Add(week.AddDays(1).Date);
                goalsViewedOnDates.Add(week.AddDays(2).Date);
                goalsViewedOnDates.Add(week.AddDays(3).Date);
                goalsViewedOnDates.Add(week.AddDays(4).Date);
                goalsViewedOnDates.Add(week.AddDays(5).Date);
                goalsViewedOnDates.Add(week.AddDays(6).Date);
                #endregion

                foreach (var date in goalsViewedOnDates)
                {
                    // if this user viewed his/her goal yesterday
                    if (userViewedGoalsInfo != null &&
                        userViewedGoalsInfo.Find(row => DateTimeUtilities.ToDateTime(row[TableGoalsMetaDAO.TBL_COL_DATE]) == date) != null)
                        continue; // move to next

                    penaltyCharges.Add((amountInCents, $"{ DateTimeUtilities.ToDate(date.Date) }: Goals not viewed"));
                }

            }

            // return what we populated
            return penaltyCharges;
        }
        #endregion

        #region public List<(long Amount, string Reason)> ComputePenaltyTimedGoalsWrapper(...)
        /// <summary>
        /// Computes penalty for the given user for given week
        ///     P.S. This function is only for calling from TestController
        /// </summary>
        /// <param name="userId">id of the user</param>
        /// <param name="week">week start date</param>
        /// <returns></returns>
        public List<(long Amount, string Reason)> ComputePenaltyTimedGoalsWrapper(long userId, DateTime week, string userTimezone, List<Goal> timeBasedGoals)
        {
            // Placehodler for penalty charges
            List<(long Amount, string Reason)> penaltyCharges = new List<(long amount, string reason)>();

            // placeholder for dates
            List<DateTime> dates = new List<DateTime>();

            #region Initialize date data
            dates.Add(week.Date);
            dates.Add(week.AddDays(1).Date);
            dates.Add(week.AddDays(2).Date);
            dates.Add(week.AddDays(3).Date);
            dates.Add(week.AddDays(4).Date);
            dates.Add(week.AddDays(5).Date);
            dates.Add(week.AddDays(6).Date);
            #endregion

            // go over each date
            foreach (var date in dates)
            {
                var penaltyChargesForDay = ComputePenaltyTimedGoals(userId, userTimezone, date, timeBasedGoals);
                penaltyChargesForDay?.ForEach(p => penaltyCharges.Add((p.Amount, p.Reason)));
            }

            // return what we populated
            return penaltyCharges;
        }
        #endregion

        //
        // Single user 'Daily' penalty calculators
        //

        #region public List<(long Amount, string Reason)> ComputePenaltyTimedGoals(...)
        /// <summary>
        /// Computes penalty for timed goals for a given user
        /// </summary>
        /// <param name="userId">user for whom penalty is to be computed</param>
        /// <param name="userTimezone">timezone of user</param>
        /// <param name="yesterday"></param>
        /// <returns></returns>
        public List<(long Amount, string Reason)> 
            ComputePenaltyTimedGoals(long userId, string userTimezone, DateTime yesterday, List<Goal> timedBasedGoals)
        {
            // placeholder for penalties
            List<(long Amount, string Reason)> penalties = new List<(long Amount, string Reason)>();

            // if we got any goals
            if(timedBasedGoals?.Count > 0)
            {
                foreach (var goal in timedBasedGoals)
                {
                    // if this goal was added on later date
                    if (yesterday < goal.InsertDtTime)
                        continue; // move to next

                    // get events for this goal
                    //var goalEvents = tableEventsDAO.SelectAll(userId, yesterday, goal.Info);
                    // get events of a day before and after to filter as per timezone
                    var goalEvents = tableEventsDAO.SelectAll(userId, yesterday.AddDays(-1), yesterday.AddDays(1), goal.Info);

                    // get time in user timezone
                    var yesterdayInUserTimezone = DateTimeUtilities.GetDateTime(yesterday.Date, userTimezone).ToDateTime();
                    // and deadline for the goal
                    var goalDeadlineInUserTimezone = yesterdayInUserTimezone.Date.AddSeconds(goal.Duration);

                    // if we could not find any events for this goal
                    if (goalEvents == null)
                    {
                        // add penalty
                        penalties.Add((Utils.ToCents(goal.Penalty), $"{ DateTimeUtilities.ToDate(yesterday) }: Failed to achieve {goal.Info} by {DateTimeUtilities.ToTime(goalDeadlineInUserTimezone)}"));
                        continue; // move to next goal
                    }

                    var startOfDay = yesterdayInUserTimezone.Date;
                    var endOfDay = startOfDay.EndOfDay();

                    // placeholder indicating we found the goal events
                    bool goalEventsFound = false;

                    foreach (var goalEvent in goalEvents)
                    {
                        // Compute time at which this goal was achieved
                        var _goalEventDate = goalEvent[TableEventsDAO.TBL_COL_DATE];
                        var _goalEventTime = goalEvent[TableEventsDAO.TBL_COL_TIME];
                        var _goalEventDateTime = DateTimeUtilities.GetStartDate(_goalEventDate, _goalEventTime);
                        var _goalAchieveDateTimeInUserTimezone = DateTimeUtilities.GetDateTime(_goalEventDateTime, userTimezone).ToDateTime();

                        if(_goalAchieveDateTimeInUserTimezone >= startOfDay &&
                            _goalAchieveDateTimeInUserTimezone <= endOfDay)
                        {
                            goalEventsFound = true;

                            // if goal was achieved after deadline
                            if (_goalAchieveDateTimeInUserTimezone > goalDeadlineInUserTimezone)
                            {
                                penalties.Add((Utils.ToCents(goal.Penalty), $"{ DateTimeUtilities.ToDate(yesterday) }: Failed to achieve {goal.Info} by {DateTimeUtilities.ToTime(goalDeadlineInUserTimezone)}"));
                                continue; // move to next goal
                            }
                        }

                    }

                    // this means no events were found for time range we wanted
                    if(!goalEventsFound)
                    {
                        // so charge user
                        penalties.Add((Utils.ToCents(goal.Penalty), $"{ DateTimeUtilities.ToDate(yesterday) }: Failed to achieve {goal.Info} by {DateTimeUtilities.ToTime(goalDeadlineInUserTimezone)}"));
                        continue;
                    }

                    /*
                    // Compute time at which this goal was achieved
                    var goalEventDate = goalEvents[0][TableEventsDAO.TBL_COL_DATE];
                    var goalEventTime = goalEvents[0][TableEventsDAO.TBL_COL_TIME];
                    var goalEventDateTime = DateTimeUtilities.GetStartDate(goalEventDate, goalEventTime);
                    var goalAchieveDateTimeInUserTimezone = DateTimeUtilities.GetDateTime(goalEventDateTime, userTimezone).ToDateTime();

                    // if goal was achieved after deadline
                    if (goalAchieveDateTimeInUserTimezone > goalDeadlineInUserTimezone)
                    {
                        // add penalty
                        penalties.Add((Utils.ToCents(goal.Penalty), $"{ DateTimeUtilities.ToDate(yesterday) }: Failed to achieve {goal.Info} by {DateTimeUtilities.ToTime(goalDeadlineInUserTimezone)}"));
                        continue; // move to next goal
                    }
                    */
                }
            }

            // return penalties computed
            return penalties;
        }
        #endregion

        #region public List<(long Amount, string Reason)> ComputePenaltyGoalsNotViewed(...)
        /// <summary>
        /// Computes penalty for a user who didn't view his/her goals yesterday
        /// This WebHook must run daily at End of the Day
        /// </summary>
        /// <param name="userId">user for whom penalty is to be calculated</param>
        /// <param name="dateToComputePenaltyFor">date for which penalty is to be computed</param>
        /// <returns></returns>
        public List<(long Amount, string Reason)> ComputePenaltyGoalsNotViewed(long userId, DateTime dateToComputePenaltyFor)
        {
            // Placehodler for penalty charges
            List<(long Amount, string Reason)> penaltyCharges = new List<(long amount, string reason)>();

            // get all the users who viewed their goals yesterday
            var userViewedGoalsInfo = tableGoalsMetaDAO.SelectByUserIdDate(userId, dateToComputePenaltyFor);

            // if this user didnt view his/her goals yesterday
            if (userViewedGoalsInfo == null)
            {
                // find penalty for this user
                var penaltyInfo = tablePenaltiesDAO.Select(userId, PenaltyTypes.GoalsNotViewed);

                // if user has set some penalty
                if (penaltyInfo != null)
                {
                    // get the penalty amount
                    var amountInCents = Utils.ToLong(penaltyInfo[TablePenaltiesDAO.TBL_COL_AMOUNT]);
                    penaltyCharges.Add((amountInCents, $"{ DateTimeUtilities.ToDate(dateToComputePenaltyFor.Date) } : Goals not viewed"));
                }
            }

            // return what we computed
            return penaltyCharges;
        }
        #endregion

        //
        // Daily Schedule Mail
        //

        #region public void SendDailyScheduleMail_v2(string scheduleTemplateFilePath, string noScheduleTemplateFilePath)
        /// <summary>
        /// Sends daily schedule summary mail of previous day to the user
        /// if it is just past midnight in user's timezone
        /// </summary>
        /// <param name="dateYesterday">date for which scheule is to be sent</param>
        /// <param name="scheduleTemplateFilePath">name and path of email template file if user has schedule</param>
        /// <param name="noScheduleTemplateFilePath">name and path of email template file if user has no schedule</param>
        public void SendDailyScheduleMail_v2(DateTime dateYesterday, string scheduleTemplateFilePath, string noScheduleTemplateFilePath)
        {
            // get week for the date
            var currentWeek = DateTimeUtilities.GetStartOfTheWeek(dateYesterday);
            // get all users
            var usersInfo = tableLoginInfoDAO.SelectAll();

            // go over each user
            foreach (var userInfo in usersInfo)
            {
                // get details of user
                var userId = Utils.ToLong(userInfo[TableLoginInfoDAO.TBL_COL_ID]);
                var userDetails = tableLoginInfoDAO.Select(userId);
                var username = userDetails[TableLoginInfoDAO.TBL_COL_USERNAME];
                var userEmail = userDetails[TableLoginInfoDAO.TBL_COL_EMAIL];

                // set the date which is in user's timezone a day before
                string dateInUserTimezone = DateTimeUtilities.ToDate(dateYesterday);

                // get user state
                var userState = UserStateUtilities.GetUserState(tableUsersStateDAO, userId, currentWeek);

                // get entries for the yesterday
                var entriesYesterday = userState.Entries.ContainsKey(dateYesterday)
                                        ? userState.Entries[dateYesterday] : null;

                // placeholder for entries that have amount or points or minutes
                List<IUserEntry> filteredEntries = new List<IUserEntry>();

                if(entriesYesterday != null && entriesYesterday.Count > 0)
                {
                    // go over the entreis we need to filter
                    foreach (var entry in entriesYesterday)
                    {
                        // if it is an event
                        if(entry is UserEvent)
                        {
                            var evt = (entry as UserEvent);
                            
                            // if it has either amount or points
                            if(evt.Amount > 0 || evt.Points > 0 || evt.ApproxTime > 0)
                                filteredEntries.Add(evt);   // add to list
                        }
                    }
                }

                // placeholder for email body and the subject
                string scheduleSummaryInHtml, emailSubject;

                // if we got any entries for the user
                if (filteredEntries.Count > 0)
                {
                    // Schedule mail
                    // Write in HTML form the category wise totals
                    (scheduleSummaryInHtml, emailSubject) = CommunicationUtilities.DraftScheduleSummaryMail_v2(scheduleTemplateFilePath, 
                                                                dateInUserTimezone, username, filteredEntries);

                }
                else
                {
                    // No schedule mail
                    (scheduleSummaryInHtml, emailSubject) = CommunicationUtilities.DraftScheduleSummaryMail_v2(noScheduleTemplateFilePath, 
                                                                dateInUserTimezone, username, null);
                }

                try
                {
                    // Email this summary to user
                    CommunicationUtilities.SendEmail(username, userEmail,
                                                     emailSubject,
                                                     scheduleSummaryInHtml);

                    // now that summary is sent, insert an entry for this user
                    // we only store first 5000 chars of email to save space
                    tableUserCommunicationDAO.InsertOrUpdate(userId, DateTime.UtcNow, scheduleSummaryInHtml.Length > 5000 ? 
                                                                scheduleSummaryInHtml.Substring(0, 5000) : scheduleSummaryInHtml, 
                                                                CommunicationConstants.COMMUNICATION_MODE_EMAIL, 
                                                                CommunicationConstants.COMMUNICATION_TYPE_DAILY_SCHEDULE);

                }
                catch (Exception e)
                {
                    // add log
                    logger.Debug(nameof(LogCategories.SendDailyScheduleMail), $"[userId = { userId }] Failed to send email to user. Error occured : { e.Message }");
                }

            }

            
        }
        #endregion

        #region public List<string> SendDailyScheduleMail(string scheduleTemplateFilePath, string noScheduleTemplateFilePath)
        /// <summary>
        /// Sends daily schedule summary mail of previous day to the user
        /// if it is just past midnight in user's timezone
        /// </summary>
        /// <param name="scheduleTemplateFilePath">name and path of email template file if user has schedule</param>
        /// <param name="noScheduleTemplateFilePath">name and path of email template file if user has no schedule</param>
        public List<string> SendDailyScheduleMail(string scheduleTemplateFilePath, string noScheduleTemplateFilePath)
        {
            // get current date at Utc
            var utcNow = DateTime.UtcNow;
            var yesterday = utcNow.AddDays(-1);
            var tomorrow = utcNow.AddDays(1);

            // palceholder for response
            List<string> response = new List<string>();

            //------------------------------------------------------------------
            // STEP-2 : Get all schedule from one day before and after Utc Now
            //          and build a dictionary which would contain userIds of only
            //          those users to whom communication has not been sent today
            //------------------------------------------------------------------

            // Get all schedule from one day before and after Utc Now
            // returns a list of string arrays, aka all rows and columns
            var usersSchedule = tableScheduleDAO.SelectAll(yesterday, tomorrow);

            // Placeholder to keep user schedule grouped by userIds
            Dictionary<long, List<ScheduleOrEvent>> userScheduleDictionary = new Dictionary<long, List<ScheduleOrEvent>>();

            if (usersSchedule != null)
            {
                // add log
                logger.Debug(nameof(LogCategories.SendDailyScheduleMail), $"All users schedule from { yesterday } to { tomorrow } : { usersSchedule.Count }");

                // Build the dictionary which will contain all userIds for whom daily schedule has not been sent today
                // list of string-arrays, aha so the dictionary will contain all schedule rows indexed by user-id
                usersSchedule.ForEach(element => AddScheduleOrEvent(ref userScheduleDictionary,
                                                                Int64.Parse(element[TableScheduleDAO.TBL_COL_USER_ID]),
                                                                element));
            }

            // get all users present in the application database
            var allUsers = tableLoginInfoDAO.SelectAll();
            var allUserIds = new List<long>();

            // if we got something
            if(allUsers != null)
            {
                // go over each user
                foreach(var user in allUsers)
                {
                    // get id of this user
                    var userId = Int64.Parse(user[TableLoginInfoDAO.TBL_COL_ID]);

                    // add to our list
                    allUserIds.Add(userId);

                    // and if this user isn't already present in the dictionary
                    // and this is where the bug is, 
                    // b /c users already in the dictionary (which have schedules)
                    // won't have events added i.e. add events either way
                    // uncommenting if-statement
                    //if (!userScheduleDictionary.ContainsKey(userId))
                    //{
                    // select events which have amount or points
                    // yet again another faux-pax b/c why limit here
                    // when we are potentially categorizing by aggregate time :)
                    // so switching to SelectAll
                    //var events = tableEventsDAO.SelectAllWithAmtOrPoints(userId, yesterday, tomorrow);
                    var events = tableEventsDAO.SelectAll(userId, yesterday, tomorrow);

                    // as user doesn't have any schedule
                    // add events for this user rather than schedule
                    // here would be a good time to try parsing prefix time in minutes
                    events?.ForEach(element => AddScheduleOrEvent(ref userScheduleDictionary,
                                                                        userId,
                                                                        element, false));

                        // add log
                        logger.Debug(nameof(LogCategories.SendDailyScheduleMail), $"Added [userId = { userId }] without any schedule to user schedule dictionary but potential events={events?.Count}");
                    //}
                }
            }

            // add log
            logger.Debug(nameof(LogCategories.SendDailyScheduleMail), $"We finally have to potentially send schedule mail to { userScheduleDictionary.Count } users");

            // response text placeholder
            string responseTxt = string.Empty;

            // Go over each user id for whom schedule is potentially to be sent
            foreach (var userId in allUserIds)
            {
                // reset response text
                responseTxt = string.Empty;

                //------------------------------------------------------------------
                // STEP-3 : Get user's timezone and find if there is a midnight there
                //------------------------------------------------------------------

                // get user's timezone
                var userTimeZoneName = tableUserTimezoneDAO.Select(userId);

                // if user has not defined timezone as a boundary case
                if (string.IsNullOrEmpty(userTimeZoneName))
                {
                    // then consider user time zone as server time zone
                    userTimeZoneName = DateTimeUtilities.GetServerTimezone().ToString();
                }

                // add log
                logger.Debug(nameof(LogCategories.SendDailyScheduleMail), $"[userId = { userId }] is in timezone { userTimeZoneName }");

                // get schedule for this user
                var userSchedule = userScheduleDictionary != null && userScheduleDictionary.ContainsKey(userId) ? userScheduleDictionary[userId] : null;
                var userDetails = tableLoginInfoDAO.Select(userId);
                var username = userDetails[TableLoginInfoDAO.TBL_COL_USERNAME];
                var userEmail = userDetails[TableLoginInfoDAO.TBL_COL_EMAIL];
                string scheduleSummaryInHtml = null;

                logger.Debug(System.Reflection.MethodBase.GetCurrentMethod().Name, $"[userId = { userId }] picked for yesterday={yesterday}");

                // set the date which is in user's timezone a day before
                string dateInUserTimezone = DateTimeUtilities.ToDate(yesterday); //  DateTimeUtilities.GetDateTime(aDayPrevious, userTimeZoneName). .Date.ToString(GeneralConstants.DT_FORMAT2, CultureInfo.InvariantCulture);

                // add log
                logger.Debug(nameof(LogCategories.SendDailyScheduleMail), $"[userId = { userId }] we get a schedule mail for { dateInUserTimezone }");

                // placeholer for filtered scheduled based on date in user's timezone
                List<ScheduleOrEvent> filteredSchedules;

                // placeholder to decide if user has schedule
                bool userHasSchedule = true;

                // placeholder for email subject
                string emailSubject = string.Empty;

                // has a schedule
                if (userSchedule != null &&
                    //------------------------------------------------------------------
                    // STEP-4 : Filter schedules which lie in user's timezone and form a 
                    //          summary of these schedules containing category wise totals
                    //------------------------------------------------------------------

                    // Filter the schedules based on user time zone, so that only the schedules of yesterday
                    // remain in the list
                    (filteredSchedules = FilterSchedules(utcNow, userSchedule, userTimeZoneName, yesterday)) != null)
                {
                    // add log
                    logger.Debug(System.Reflection.MethodBase.GetCurrentMethod().Name, $"[userId = { userId }] has { filteredSchedules.Count } schedule items for { dateInUserTimezone }.");

                    // if we got them
                    if (filteredSchedules != null && filteredSchedules.Count > 0)
                    {
                        // since user has one (be it events)
                        userHasSchedule = true;

                        // add log
                        logger.Debug(nameof(LogCategories.SendDailyScheduleMail), $"[userId = { userId }] has schedule items for { dateInUserTimezone }.");

                        //------------------------------------------------------------------
                        // STEP-5 : Read email template and populate it with user data
                        //          and send the mail
                        //------------------------------------------------------------------

                        // Write in HTML form the category wise totals
                        (scheduleSummaryInHtml, emailSubject) = CommunicationUtilities.DraftScheduleSummaryMail(scheduleTemplateFilePath, dateInUserTimezone, username, filteredSchedules);

                        // add log
                        logger.Debug(nameof(LogCategories.SendDailyScheduleMail), $"[userId = { userId }] Schedule summary created for { dateInUserTimezone }.");
                        responseTxt += $"[userId = { userId }] Schedule summary created for { dateInUserTimezone }.";
                    }
                    else
                    {
                        // as we got none for this user
                        userHasSchedule = false;
                    }
                }
                else
                {
                    // as we got none for this user
                    userHasSchedule = false;
                }
                
                if(!userHasSchedule)
                {
                    //------------------------------------------------------------------
                    // STEP-4/5: Since this user doesn't have any schedule, so send
                    //          a stinker message to this user. Read email template and 
                    //          populate it with user data and send the mail
                    //------------------------------------------------------------------

                    // add log
                    logger.Debug(nameof(LogCategories.SendDailyScheduleMail), $"[userId = { userId }] has no logged schedule items for { dateInUserTimezone }");

                    // Write in HTML form the category wise totals
                    (scheduleSummaryInHtml, emailSubject) = CommunicationUtilities.DraftScheduleSummaryMail(noScheduleTemplateFilePath, dateInUserTimezone, username, null);

                    // add log
                    logger.Debug(nameof(LogCategories.SendDailyScheduleMail), $"[userId = { userId }] Schedule summary stinker created for { dateInUserTimezone }.");
                    responseTxt += $"[userId = { userId }] Schedule summary stinker created for { dateInUserTimezone }.";
                }

                // then send the daily schedule summary / no summary
                if (!string.IsNullOrEmpty(scheduleSummaryInHtml))
                {
                    try
                    {
                        // Email this summary to user
                        CommunicationUtilities.SendEmail(username, userEmail,
                                                         emailSubject,
                                                         scheduleSummaryInHtml);

                        // add log
                        logger.Debug(nameof(LogCategories.SendDailyScheduleMail), $"[userId = { userId }] Email sent to {username} having email { userEmail } / emailSubject={emailSubject} for date { dateInUserTimezone }.");
                        responseTxt += $", [userId = { userId }] Email sent to {username} having email { userEmail } for date { dateInUserTimezone }.";

                        //------------------------------------------------------------------
                        // STEP-6 : Store in communication table that we have sent communication
                        //          to this user for today
                        //------------------------------------------------------------------

                        // now that summary is sent, insert an entry for this user
                        // we only store first 5000 chars of email to save space
                        tableUserCommunicationDAO.InsertOrUpdate(userId, utcNow, scheduleSummaryInHtml.Length > 5000 ? scheduleSummaryInHtml.Substring(0, 5000) : scheduleSummaryInHtml, CommunicationConstants.COMMUNICATION_MODE_EMAIL, CommunicationConstants.COMMUNICATION_TYPE_DAILY_SCHEDULE);

                        // add log
                        logger.Debug(nameof(LogCategories.SendDailyScheduleMail), $"[userId = { userId }] Communication table updated.");
                        responseTxt += $", [userId = { userId }] Communication table updated.";
                    }
                    catch (Exception e)
                    {
                        // add log
                        logger.Debug(nameof(LogCategories.SendDailyScheduleMail), $"[userId = { userId }] Failed to send email to user. Error occured : { e.Message }");
                        responseTxt += $", [userId = { userId }] Failed to send email to user. Error occured : { e.Message }";
                    }
                }

                // add to response
                response.Add(responseTxt);
            }

            // return the response
            return response;
        }
        #endregion

        #region private List<string[]> FilterSchedules(...)
        /// <summary>
        /// Filters schedules which occur on a day before today in user's timezone
        /// </summary>
        /// <param name="utcNow">date time in utc</param>
        /// <param name="userSchedules">list containing user schedule rows +/- 1 UTC</param>
        /// <param name="userTimeZoneName">time zone name of user timezone</param>
        /// <param name="aDayPrevious">a date before current day in user's timezone</param>
        /// <returns>date and filtered schedules</returns>
        private List<ScheduleOrEvent> FilterSchedules(DateTime utcNow, List<ScheduleOrEvent> userSchedules, string userTimeZoneName, DateTime aDayPrevious)
        {
            // palceholder for filtered schedules
            List<ScheduleOrEvent> filteredSchedules = new List<ScheduleOrEvent>();

            // go over each schedule
            foreach(var userSchedule in userSchedules)
            {
                // get schedule date time in UTC
                var utcDateTimeOfSchedule = DateTimeUtilities.GetDateUtc(userSchedule.Date, userSchedule.Time);

                // get this date time in user's timezone
                var dateTimeOfSchedule = DateTimeUtilities.GetDateTime(utcDateTimeOfSchedule, userTimeZoneName);

                // if this schedule lies a day previous
                if(dateTimeOfSchedule.Day == aDayPrevious.Day &&
                    dateTimeOfSchedule.Month == aDayPrevious.Month &&
                    dateTimeOfSchedule.Year == aDayPrevious.Year)
                {
                    // add it in filtered list
                    filteredSchedules.Add(userSchedule);
                }
            }

            // return what we populated
            return filteredSchedules;
        }
        #endregion

        #region private void AddToDictionary(...)
        /// <summary>
        /// Adds element to dictionary
        /// </summary>
        /// <param name="userScheduleDictionary">dictionary ref where element is to be added</param>
        /// <param name="userId">id of user</param>
        /// <param name="element">element to add</param>
        private void AddToDictionary(ref Dictionary<long, List<ScheduleOrEvent>>  userScheduleDictionary, long userId, string[] element, bool isSchedule = true)
        {
            // add to dictionary
            AddScheduleOrEvent(ref userScheduleDictionary, userId, element, true);

            // add log
            logger.Debug(nameof(LogCategories.SendDailyScheduleMail), $"Added [userId = { userId } | { element } to ] user schedule dictionary");
        }
        #endregion

        #region private void AddScheduleOrEvent(ref Dictionary<long, List<ScheduleOrEvent>> userScheduleDictionary, long userId, string[] element, bool isSchedule = true)
        private void AddScheduleOrEvent(ref Dictionary<long, List<ScheduleOrEvent>> userScheduleDictionary, long userId, string[] element, bool isSchedule = true)
        {
            // get list against this key
            var listRef = userScheduleDictionary.ContainsKey(userId) ? userScheduleDictionary[userId] : null;

            // if not found
            if (listRef == null)
            {
                // then create a new list
                listRef = new List<ScheduleOrEvent>();
                userScheduleDictionary.Add(userId, listRef);
            }

            var scheduleOrEvent = new ScheduleOrEvent();

            // if this is a schedule
            if (isSchedule)
            {
                scheduleOrEvent.Date = element[TableScheduleDAO.TBL_COL_DATE];
                scheduleOrEvent.Time = element[TableScheduleDAO.TBL_COL_TIME];
                scheduleOrEvent.Category = element[TableScheduleDAO.TBL_COL_CATEGORY] ?? "uncat";
                scheduleOrEvent.Desc = element[TableScheduleDAO.TBL_COL_DESC];
                scheduleOrEvent.Mins = Utils.ToInt(element[TableScheduleDAO.TBL_COL_APPROX_TIME]);
            }
            // otherrwise it is an event
            else
            {
                scheduleOrEvent.Date = element[TableEventsDAO.TBL_COL_DATE];
                scheduleOrEvent.Time = element[TableEventsDAO.TBL_COL_TIME];
                scheduleOrEvent.Desc = element[TableEventsDAO.TBL_COL_DESC];
                scheduleOrEvent.Amount = Utils.ToDollar(Utils.ToLong(element[TableEventsDAO.TBL_COL_AMOUNT]));
                scheduleOrEvent.HasAmount = string.IsNullOrEmpty(element[TableEventsDAO.TBL_COL_AMOUNT]) ? false : true;
                scheduleOrEvent.Points = Utils.ToInt(element[TableEventsDAO.TBL_COL_POINTS]);

                var sxDescSplit = element[TableEventsDAO.TBL_COL_DESC].Split(' ');

                // yes, business logic shouldn't be here
                // but this is what happens when you're down a programmer
                string sCheckCategory = sxDescSplit.Last();
                if(sCheckCategory.Substring(0,1).Equals("."))
                {
                    if (sCheckCategory.Length > 1)
                    {
                        scheduleOrEvent.Category = sCheckCategory.Substring(1);
                    }
                    else
                    {
                        scheduleOrEvent.Category = "l0st";
                    }
                }
                else
                {
                    scheduleOrEvent.Category = element[TableEventsDAO.TBL_COL_CATEGORY] ?? "uncat";
                }

                string sCheckMinPrefix = sxDescSplit[0];
                if (sCheckMinPrefix.All(char.IsNumber))
                {
                    scheduleOrEvent.Mins = Utils.ToInt(sCheckMinPrefix);
                }
                else
                {
                    scheduleOrEvent.Mins = Utils.ToInt(element[TableEventsDAO.TBL_COL_APPROX_TIME]);
                }

            }

            // and add an item
            listRef.Add(scheduleOrEvent);
        }
        #endregion

        #region private SortedDictionary<string, int> GetCategoryWiseTotals(...)
        /// <summary>
        /// Builds summary from user schedules
        /// where summary contains category wise mins totals
        /// </summary>
        /// <param name="userSchedules">list of user schedules</param>
        /// <returns></returns>
        private SortedDictionary<string, int> GetCategoryWiseTotals(List<string[]> userSchedules, out int totalMinsLogged)
        {
            string CATEGORY_UNCATEGORIZED = "Uncategorized";

            // placeholder for category wise minutes totals
            SortedDictionary<string, int> categoryWiseMinTotals = null;

            // initially assume nothing is logged
            totalMinsLogged = 0;

            if (userSchedules != null && userSchedules.Count > 0)
            {
                // instantiate out placeholder
                categoryWiseMinTotals = new SortedDictionary<string, int>();

                // go over each schedule
                foreach (var userSchedule in userSchedules)
                {
                    // get categpry for this schefule
                    var category = userSchedule[TableScheduleDAO.TBL_COL_CATEGORY];

                    // if no category is defined
                    if (category == null)
                        // then consider it uncategorized
                        category = CATEGORY_UNCATEGORIZED;

                    // get minutes logged for this schedule
                    var minsLogged = Int32.Parse(userSchedule[TableScheduleDAO.TBL_COL_APPROX_TIME]);

                    // get total for this category so far
                    var categoryMinsTotal = 0;
                    if (categoryWiseMinTotals.ContainsKey(category))
                        categoryMinsTotal = categoryWiseMinTotals[category];

                    // and add the minutes of the schedule we are iterating
                    categoryWiseMinTotals[category] = categoryMinsTotal + minsLogged;

                    // increment total mins
                    totalMinsLogged += minsLogged;
                }
            }

            // return what we populated
            return categoryWiseMinTotals;
        }
        #endregion

    }
}