using FilesUploader.DAO;
using FilesUploader.Utilities;
using NodaTime;
using NodaTime.Text;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using static FilesUploader.Constants.LoggingConstants;

namespace FilesUploader.Controllers
{
    /// <summary>
    /// Controller for logs
    /// </summary>
    [Authorize(Roles = TableRoleInfoDAO.ROLE_ADMIN)]
    public class LogsController : Controller
    {
        // reference to DAO
        private readonly TblLogsDAO tblLogsDAO;
        private readonly TableLoginInfoDAO tableLoginInfoDAO;
        private readonly TableScheduleDAO tableScheduleDAO;
        private readonly TableUserTimezoneDAO tableUserTimezoneDAO;

        // Constructor
        public LogsController()
        {
            tblLogsDAO = new TblLogsDAO();
            tableLoginInfoDAO = new TableLoginInfoDAO();
            tableScheduleDAO = new TableScheduleDAO();
            tableUserTimezoneDAO = new TableUserTimezoneDAO();
        }

        /// <summary>
        /// Shows all logs present in table
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            ViewBag.Message = TempData["Message"];
            ViewBag.Error = TempData["Error"];

            // get all rows in logs
            var rows = tblLogsDAO.SelectAll();
            
            // provide model to view
            return View(rows);
        }

        // GET: Plans
        public ActionResult Plans()
        {
            ViewBag.Message = TempData["Message"];
            ViewBag.Error = TempData["Error"];

            // get all rows for debug
            var rows = tblLogsDAO.SelectByCategory(nameof(LogCategories.Plan));

            // provide model to view
            return View(rows);
        }

        /// <summary>
        /// Checks if it is midnight at user's timezone
        /// </summary>
        /// <param name="datetime"></param>
        /// <returns></returns>
        public ActionResult IsMidnight(string timezone)
        {
            TempData["Message"] = DateTimeUtilities.IsMidnight(DateTime.UtcNow, timezone) ? $"Yes it is midnight in { timezone }" : $"No it isn't midnight { timezone }";

            return RedirectToAction("Index");
        }

        /// <summary>
        /// Gets category wise totals
        /// </summary>
        /// <param name="username"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        public ActionResult GetCategoryTotals(string username, string date)
        {
            var DATETIME_FORMAT = "dd/MM/yyyy";

            var row = tableLoginInfoDAO.Select(username);

            if(row != null)
            {
                // get user id
                var userId = Int64.Parse(row[TableLoginInfoDAO.TBL_COL_ID]);
                // get time zone
                var timezone = tableUserTimezoneDAO.Select(userId);

                var userTimeZone = DateTimeZoneProviders.Tzdb[timezone];
                var instant = InstantPattern.CreateWithInvariantCulture(DATETIME_FORMAT);
                var timeInstant = instant.Parse(date).Value;
                var utc = timeInstant.InUtc();

                // entered time as user timezone
                var timeZoneTime = userTimeZone.AtStrictly(new LocalDateTime(utc.Year, utc.Month, utc.Day, utc.Hour, utc.Minute, utc.Millisecond));
                // as UTC
                var timezoneTimeInUtc = timeZoneTime.ToDateTimeUtc();

                // Get events from between timezoneTimeInUtc-1 and +1 day
                var schedule = tableScheduleDAO.SelectAll(userId, timezoneTimeInUtc.AddDays(-1), timezoneTimeInUtc.AddDays(1));

                string catTotals = $"Date considered: { timeZoneTime } >> ";

                if (schedule != null)
                {
                    var filteredSchedules = FilterSchedules(timezoneTimeInUtc, schedule, timezone, timeZoneTime);

                    // Build category wise totals
                    int totalMinsLogged;
                    var categoryWiseTotals = GetCategoryWiseTotals(filteredSchedules, out totalMinsLogged);

                    if (categoryWiseTotals != null)
                    {
                        foreach (var item in categoryWiseTotals)
                        {
                            catTotals += $"[{item.Key} ==> {item.Value}] ";
                        }
                    }
                    else
                    {
                        catTotals += "No schedule";
                    }
                }
                else
                {
                    catTotals += "No schedule";
                }

                TempData["Message"] = catTotals;
            }
            else
            {
                TempData["Error"] = $"username { username } not found.";
            }

            return RedirectToAction("Index");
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

        private List<string[]> FilterSchedules(DateTime utcNow, List<string[]> userSchedules, string userTimeZoneName, ZonedDateTime aDayPrevious)
        {
            // palceholder for filtered schedules
            List<string[]> filteredSchedules = new List<string[]>();

            // go over each schedule
            foreach (var userSchedule in userSchedules)
            {
                // get schedule date time in UTC
                var utcDateTimeOfSchedule = DateTimeUtilities.GetDateUtc(userSchedule[TableScheduleDAO.TBL_COL_DATE], userSchedule[TableScheduleDAO.TBL_COL_TIME]);

                // get this date time in user's timezone
                var dateTimeOfSchedule = DateTimeUtilities.GetDateTime(utcDateTimeOfSchedule, userTimeZoneName);

                // if this schedule lies a day previous
                if (dateTimeOfSchedule.Day == aDayPrevious.Day &&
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
    }
}