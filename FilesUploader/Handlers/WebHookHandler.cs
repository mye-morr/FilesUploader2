using FilesUploader.Constants;
using FilesUploader.DAO;
using FilesUploader.Models;
using FilesUploader.Utilities;
using Newtonsoft.Json;
using Stripe;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using System.IO;
using File = System.IO.File;
using HtmlAgilityPack;
using NodaTime;

namespace FilesUploader.Handlers
{
    public class WebHookHandler
    {
        // reference to DAO
        private TableChargesAndRefundsDetailDAO tableChargesAndRefundsDetailDAO;
        private TablePlansDAO tablePlansDAO;
        private UserTablesDAO userTablesDAO;
        private TableScheduleDAO tableScheduleDAO;
        private TableUserTimezoneDAO tableUserTimezoneDAO;
        private TableLoginInfoDAO tableLoginInfoDAO;
        private TableUserCommunicationDAO tableUserCommunicationDAO;

        // Constructor
        public WebHookHandler(TableChargesAndRefundsDetailDAO tableChargesAndRefundsDetailDAO, TablePlansDAO tablePlansDAO, 
                              UserTablesDAO userTablesDAO, TableScheduleDAO tableScheduleDAO, TableUserTimezoneDAO tableUserTimezoneDAO,
                              TableUserCommunicationDAO tableUserCommunicationDAO, TableLoginInfoDAO tableLoginInfoDAO)
        {
            this.tableChargesAndRefundsDetailDAO = tableChargesAndRefundsDetailDAO;
            this.tablePlansDAO = tablePlansDAO;
            this.userTablesDAO = userTablesDAO;
            this.tableScheduleDAO = tableScheduleDAO;
            this.tableUserTimezoneDAO = tableUserTimezoneDAO;
            this.tableUserCommunicationDAO = tableUserCommunicationDAO;
            this.tableLoginInfoDAO = tableLoginInfoDAO;
        }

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

        /// <summary>
        /// Checks for expired plans
        /// </summary>
        public List<string[]> GetExpiredPlans() {

            // get all expired plans
            return tablePlansDAO.SelectAllExpired(DateTime.UtcNow.ToString(GeneralConstants.DATE_FORMAT));
        }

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

        /// <summary>
        /// Uploads a session to the database
        /// </summary>
        /// <param name="sessionJson"></param>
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

                string[] values = new string[] {
                                             session.name,
                                             session.dur.ToString(),
                                             null,                                                          // category
                                             session.start.ToUniversalTime().Date.ToString(GeneralConstants.DT_FORMAT),          // to UTC
                                             session.start.ToUniversalTime().TimeOfDay.ToString(GeneralConstants.TIME_FORMAT),   // to UTC
                                            };

                InsertEventCommand insertEventCommand = new InsertEventCommand(values);
                insertEventCommand.SetUserId(userId);
                insertEventCommand.Execute(userTablesDAO);

                // increment uploaded count
                sessionsUploaded++;
            }

            // meaning (n) session uploaded successfully
            return sessionsUploaded;
        }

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

            // palceholder for response
            List<string> response = new List<string>();

            //------------------------------------------------------------------
            // STEP-1 : Select users to whom we have sent communication today
            //          and build list of userIds to whom communication has been 
            //          sent
            //------------------------------------------------------------------

            // Select users to whom we have sent communication today
            var communicationSentForUsers = tableUserCommunicationDAO.Select(utcNow, DbConstants.COMMUNICATION_MODE_EMAIL, DbConstants.COMMUNICATION_TYPE_DAILY_SCHEDULE);

            // placholder to store userIds for whom daily schedule has been sent
            List<long> userIdForWhomDailyScheduleSent = new List<long>();

            // Build list of userIds for whom daily schedule has been sent
            if (communicationSentForUsers != null)
            {
                communicationSentForUsers.ForEach(row => userIdForWhomDailyScheduleSent.Add(Int64.Parse(row[TableUserCommunicationDAO.TBL_COL_USER_ID])));

                Log($"Count of users to whom we have already sent communication today : { userIdForWhomDailyScheduleSent.Count }");

                response.Add($"Count of users to whom we have already sent communication today : { userIdForWhomDailyScheduleSent.Count }");
            }

            //------------------------------------------------------------------
            // STEP-2 : Get all schedule from one day before and after Utc Now
            //          and build a dictionary which would contain userIds of only
            //          those users to whom communication has not been sent today
            //------------------------------------------------------------------

            // Get all schedule from one day before and after Utc Now
            var usersSchedule = tableScheduleDAO.SelectAll(DateTime.UtcNow.AddDays(-1), DateTime.UtcNow.AddDays(1));

            // Placeholder to keep user schedule grouped by userIds
            Dictionary<long, List<string[]>> userScheduleDictionary = new Dictionary<long, List<string[]>>();

            if (usersSchedule != null)
            {
                Log($"All users schedule from { DateTime.UtcNow.AddDays(-1) } to { DateTime.UtcNow.AddDays(1) } : { usersSchedule.Count }");

                // Build the dictionary which will contain all userIds for whom daily schedule has not been sent today
                usersSchedule.ForEach(element => AddToDictionary(userIdForWhomDailyScheduleSent, ref userScheduleDictionary,
                                                                Int64.Parse(element[TableScheduleDAO.TBL_COL_USER_ID]),
                                                                element));
            }

            // get all users present in the application database
            var allUsers = tableLoginInfoDAO.SelectAll();

            // if we got something
            if(allUsers != null)
            {
                // go over each user
                foreach(var user in allUsers)
                {
                    // get id of this user
                    var userId = Int64.Parse(user[TableLoginInfoDAO.TBL_COL_ID]);

                    // and if this user isn't already present in the dictionay
                    if(!userScheduleDictionary.ContainsKey(userId) && 
                        // and schedule hasn't already been sent
                        !userIdForWhomDailyScheduleSent.Contains(userId))
                    {
                        // add with null schedule as user doesn't have any schedule
                        userScheduleDictionary.Add(userId, null);

                        Log($"Added [userId = { userId }] without any schedule to user schedule dictionary");
                    }
                }
            }

            // If we got any schedule summary to send
            if (userScheduleDictionary != null && userScheduleDictionary.Count > 0)
            {
                Log($"We finally have to potentially send schedule mail to { userScheduleDictionary.Count } users");

                // response text placeholder
                string responseTxt = string.Empty;

                // Go over each user id for whom schedule is potentially to be sent
                foreach(var userId in userScheduleDictionary.Keys)
                {
                    // reset response text
                    responseTxt = string.Empty;

                    //------------------------------------------------------------------
                    // STEP-3 : Get user's timezone and find if there is a midnight there
                    //------------------------------------------------------------------

                    // get user's timezone
                    var userTimeZoneName = tableUserTimezoneDAO.Select(userId);

                    // if user has not defined timezone as a boundary case
                    if(string.IsNullOrEmpty(userTimeZoneName))
                    {
                        // then consider user time zone as server time zone
                        userTimeZoneName = DateTimeUtilities.GetServerTimezone().ToString();
                    }

                    Log($"[userId = { userId }] is in timezone { userTimeZoneName }");

                    // If we have midnight in user's time zone
                    if (DateTimeUtilities.IsMidnight(utcNow, userTimeZoneName))
                    {
                        // get schedule for this user
                        var userSchedule = userScheduleDictionary[userId];
                        var userDetails = tableLoginInfoDAO.Select(userId);
                        var username = userDetails[TableLoginInfoDAO.TBL_COL_USERNAME];
                        var userEmail = userDetails[TableLoginInfoDAO.TBL_COL_EMAIL];
                        string scheduleSummaryInHtml = null;

                        // Get time in user timezone
                        var usersDay = DateTimeUtilities.GetDateTime(utcNow, userTimeZoneName);

                        Log($"[userId = { userId }] has midnight and time there is { usersDay }/{userTimeZoneName}");

                        // Move three hours back from midnight (as midnight is till 2:55am)
                        var aDayPrevious = usersDay.PlusHours(-3);

                        // set the date which is in user's timezone a day before
                        string dateInUserTimezone = aDayPrevious.Date.ToString(GeneralConstants.DT_FORMAT2, CultureInfo.InvariantCulture);

                        Log($"[userId = { userId }] we get a schedule mail for { dateInUserTimezone }");

                        // placeholer for filtered scheduled based on date in user's timezone
                        List<string[]> filteredSchedules;

                        // has a schedule
                        if (userSchedule != null &&
                            //------------------------------------------------------------------
                            // STEP-4 : Filter schedules which lie in user's timezone and form a 
                            //          summary of these schedules containing category wise totals
                            //------------------------------------------------------------------

                            // Filter the schedules based on user time zone, so that only the schedules of yesterday
                            // remain in the list
                            (filteredSchedules = FilterSchedules(utcNow, userSchedule, userTimeZoneName, aDayPrevious)) != null)
                        {

                            Log($"[userId = { userId }] has { filteredSchedules.Count } schedule items for { dateInUserTimezone }.");

                            // Build category wise totals
                            int totalMinsLogged;
                            var categoryWiseTotals = GetCategoryWiseTotals(filteredSchedules, out totalMinsLogged);

                            // if we got them
                            if (categoryWiseTotals != null && categoryWiseTotals.Count > 0)
                            {
                                Log($"[userId = { userId }] has schedule items for { dateInUserTimezone }.");

                                //------------------------------------------------------------------
                                // STEP-5 : Read email template and populate it with user data
                                //          and send the mail
                                //------------------------------------------------------------------

                                // Write in HTML form the category wise totals
                                scheduleSummaryInHtml = BuildScheduleSummary(scheduleTemplateFilePath, username, totalMinsLogged, categoryWiseTotals);

                                Log($"[userId = { userId }] Schedule summary created for { dateInUserTimezone }.");
                                responseTxt += $"[userId = { userId }] Schedule summary created for { dateInUserTimezone }.";
                            }
                        }
                        else
                        {
                            //------------------------------------------------------------------
                            // STEP-4/5: Since this user doesn't have any schedule, so send
                            //          a stinker message to this user. Read email template and 
                            //          populate it with user data and send the mail
                            //------------------------------------------------------------------

                            Log($"[userId = { userId }] has no logged schedule items for { dateInUserTimezone }");

                            // Write in HTML form the category wise totals
                            scheduleSummaryInHtml = BuildScheduleSummary(noScheduleTemplateFilePath, username, 0, null);

                            Log($"[userId = { userId }] Schedule summary stinker created for { dateInUserTimezone }.");
                            responseTxt += $"[userId = { userId }] Schedule summary stinker created for { dateInUserTimezone }.";
                        }

                        // then send the daily schedule summary
                        if (!string.IsNullOrEmpty(scheduleSummaryInHtml))
                        {
                            try
                            {
                                // Email this summary to user
                                GeneralUtilities.SendEmail(username, userEmail,
                                                            String.Format(GeneralConstants.DAILY_SCHEDULE_EMAIL_SUBJECT, dateInUserTimezone),
                                                            scheduleSummaryInHtml);

                                Log($"[userId = { userId }] Email sent to {username} having email { userEmail } for date { dateInUserTimezone }.");
                                responseTxt += $", [userId = { userId }] Email sent to {username} having email { userEmail } for date { dateInUserTimezone }.";

                                //------------------------------------------------------------------
                                // STEP-6 : Store in communication table that we have sent communication
                                //          to this user for today
                                //------------------------------------------------------------------

                                // now that summary is sent, insert an entry for this user
                                // we only store first 5000 chars of email to save space
                                tableUserCommunicationDAO.InsertOrUpdate(userId, utcNow, scheduleSummaryInHtml.Length > 5000 ? scheduleSummaryInHtml.Substring(0, 5000) : scheduleSummaryInHtml, DbConstants.COMMUNICATION_MODE_EMAIL, DbConstants.COMMUNICATION_TYPE_DAILY_SCHEDULE);

                                Log($"[userId = { userId }] Communication table updated.");
                                responseTxt += $", [userId = { userId }] Communication table updated.";
                            }
                            catch(Exception e)
                            {
                                Log($"[userId = { userId }] Failed to send email to user. Error occured : { e.Message }");
                                responseTxt += $", [userId = { userId }] Failed to send email to user. Error occured : { e.Message }";
                            }
                        }
                    }
                    else
                    {
                        Log($"[userId = { userId }] it isn't midnight. It is { DateTimeUtilities.GetDateTime(utcNow, userTimeZoneName) }");
                    }

                    // add to response
                    response.Add(responseTxt);
                }
            }
            else
            {
                response.Add($"No users left to whom schedule mail is to be sent");
            }

            // return the response
            return response;
        }

        /// <summary>
        /// Filters schedules which occur on a day before today in user's timezone
        /// </summary>
        /// <param name="utcNow">date time in utc</param>
        /// <param name="userSchedules">list containing user schedule rows +/- 1 UTC</param>
        /// <param name="userTimeZoneName">time zone name of user timezone</param>
        /// <param name="aDayPrevious">a date before current day in user's timezone</param>
        /// <returns>date and filtered schedules</returns>
        private List<string[]> FilterSchedules(DateTime utcNow, List<string[]> userSchedules, string userTimeZoneName, ZonedDateTime aDayPrevious)
        {
            // palceholder for filtered schedules
            List<string[]> filteredSchedules = new List<string[]>();

            // go over each schedule
            foreach(var userSchedule in userSchedules)
            {
                // get schedule date time in UTC
                var utcDateTimeOfSchedule = DateTimeUtilities.GetDateUtc(userSchedule[TableScheduleDAO.TBL_COL_DATE], userSchedule[TableScheduleDAO.TBL_COL_TIME]);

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

        /// <summary>
        /// Adds element to dictionary
        /// </summary>
        /// <param name="userScheduleDictionary">dictionary ref where element is to be added</param>
        /// <param name="userId">id of user</param>
        /// <param name="element">element to add</param>
        private void AddToDictionary(List<long> userIdForWhomDailyScheduleSent, ref Dictionary<long, List<string[]>>  userScheduleDictionary, long userId, string[] element)
        {
            // if communication has already been sent
            if (userIdForWhomDailyScheduleSent.Contains(userId))
            {
                Log($"Skipped adding [userId = { userId } | { element } to ] user schedule dictionary");
                return; // just return
            }

            // get list against this key
            var listRef = userScheduleDictionary.ContainsKey(userId) ? userScheduleDictionary[userId] : null;

            // if not found
            if(listRef == null)
            {
                // then create a new list
                listRef = new List<string[]>();
                userScheduleDictionary.Add(userId, listRef);
            }

            // and add an item
            listRef.Add(element);

            Log($"Added [userId = { userId } | { element } to ] user schedule dictionary");
        }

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

        /// <summary>
        /// Builds summary of user schedules
        /// </summary>
        /// <param name="templateFilePath">path of the email template file</param>
        /// <param name="username">user name of user</param>
        /// <param name="totalMinsLogged">totals minutes logged for a day</param>
        /// <param name="categoryWiseMinTotals">dictionary of totals as per category</param>
        /// <returns></returns>
        private string BuildScheduleSummary(string templateFilePath, string username, int totalMinsLogged, SortedDictionary<string, int> categoryWiseMinTotals)
        {
            // placeholder for summary
            string schedulesSummary = null;

            // Load Html Email Template file
            var htmlTemplate = new HtmlDocument();
            htmlTemplate.Load(templateFilePath);

            // Populate value in username placeholder
            var usernameNode = htmlTemplate.DocumentNode.SelectSingleNode("//strong[contains(@class, 'user-name')]");
            usernameNode.InnerHtml = String.Format(usernameNode.InnerHtml, username);

            // if user has logged some time
            if (totalMinsLogged > 0 && categoryWiseMinTotals != null && categoryWiseMinTotals.Count > 0)
            {
                // Populate value in total minutes placeholder
                var totalMinsLoggedNode = htmlTemplate.DocumentNode.SelectSingleNode("//p[contains(@class, 'total-minutes-logged')]");
                totalMinsLoggedNode.InnerHtml = String.Format(totalMinsLoggedNode.InnerHtml, totalMinsLogged);

                // Get the category wise row template
                var categoryWiseSummaryNode = htmlTemplate.DocumentNode.SelectSingleNode("//tr[contains(@class, 'category-wise-details-row')]");

                // remove this template as will be append content populated rows
                var categoryWiseSummaryRowParent = categoryWiseSummaryNode.ParentNode;
                categoryWiseSummaryRowParent.RemoveChild(categoryWiseSummaryNode);

                // Go over the categories stored
                foreach (var _category in categoryWiseMinTotals)
                {
                    var category = _category.Key;
                    var totalMins = _category.Value;
                    var percentage = Math.Round((float)((float)totalMins / (float)totalMinsLogged) * 100, 0);

                    // Place in HTML
                    // Populate row with data
                    var categoryWiseSummaryIthNode = categoryWiseSummaryNode.CloneNode(true);
                    categoryWiseSummaryIthNode.InnerHtml = String.Format(categoryWiseSummaryIthNode.InnerHtml, category, totalMins, percentage);

                    // and append to the parent
                    categoryWiseSummaryRowParent.AppendChild(categoryWiseSummaryIthNode);
                }
            }

            // Get the copyright year
            var copyrightYearNode = htmlTemplate.DocumentNode.SelectSingleNode("//span[contains(@class, 'copyright-year')]");
            var copyRightYear = $"{ DateTime.UtcNow.Year }-{ Int32.Parse(DateTime.UtcNow.Date.ToString("yy")) + 1 }";
            copyrightYearNode.InnerHtml = String.Format(copyrightYearNode.InnerHtml, copyRightYear);

            // Finally set the html as summary
            schedulesSummary = htmlTemplate.DocumentNode.OuterHtml;

            // return the summary we created
            return schedulesSummary;
        }

        private void Log(string msg) => Logger.GetInstance().Debug(msg); 
    }
}