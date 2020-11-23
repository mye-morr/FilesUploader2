using FilesUploader.Constants;
using FilesUploader.DAO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Utilities
{
    /// <summary>
    /// Builds an array of JSON result
    /// for events which is requried by FullCalendar
    /// </summary>
    public class ScheduleGridBuilder
    {
        // reference to DAO
        TableScheduleDAO tableScheduleDAO;

        // Just a constructor
        public ScheduleGridBuilder(TableScheduleDAO tableScheduleDAO)
        {
            this.tableScheduleDAO = tableScheduleDAO;
        }

        /// <summary>
        /// Gets all events for the given userId
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="start">date on which events are to be fetched</param>
        /// <returns></returns>
        public string RetrieveData(long userId, DateTime start)
        {
            // get all events for this user
            List<string[]> dbRows = tableScheduleDAO.SelectAll(userId, start);

            // if we have something
            if (dbRows != null && dbRows.Count > 0)
            {
                // create a new list
                List<ScheduleJson> scheduleList = new List<ScheduleJson>();

                // if we got nay rows
                if (dbRows != null)
                {
                    // and go over each row returned
                    for (int rowInx = 0; rowInx < dbRows.Count; rowInx++)
                    {
                        // Retrieve a row at this index
                        string[] dbRow = dbRows[rowInx];

                        // add event to list
                        scheduleList.Add(new ScheduleJson()
                        {
                            id = Int64.Parse(dbRow[TableScheduleDAO.TBL_COL_ID]),
                            title = GetTitle(dbRow[TableScheduleDAO.TBL_COL_DESC], dbRow[TableScheduleDAO.TBL_COL_CATEGORY]),
                            start = GetStartDate(dbRow[TableScheduleDAO.TBL_COL_DATE], dbRow[TableScheduleDAO.TBL_COL_TIME]),
                            end = GetEndDate(dbRow[TableScheduleDAO.TBL_COL_DATE], dbRow[TableScheduleDAO.TBL_COL_TIME], Int32.Parse(dbRow[TableScheduleDAO.TBL_COL_APPROX_TIME])),
                            classNames = new string[] { "has-menu", "data-schedule-" + dbRow[TableScheduleDAO.TBL_COL_ID] }
                        });
                    }
                }

                // return JSON
                return JsonConvert.SerializeObject(scheduleList);
            }

            return null;
        }

        /// <summary>
        /// Concatenates name with category
        /// </summary>
        /// <param name="name">name of event</param>
        /// <param name="category">catergory of event</param>
        /// <returns></returns>
        public string GetTitle(string name, string category)
        {
            if (string.IsNullOrEmpty(category))
                return name;
            else
                return $"{ name } ({ category })";
        }

        /// <summary>
        /// Forms datetime object from date and time string
        /// </summary>
        /// <param name="date">date in string form</param>
        /// <param name="time">time part of date</param>
        /// <returns></returns>
        private DateTime GetDate(string date, string time)
        {
            return DateTime.Parse(date).AddTicks(TimeSpan.Parse(time).Ticks);
        }

        /// <summary>
        /// Converts date string in format
        /// Format '2020-11-05T12:30:00'
        /// </summary>
        /// <param name="dateStr">date in string form</param>
        /// <param name="timeStr">time part of date</param>
        /// <returns></returns>
        public string GetStartDate(string dateStr, string timeStr)
        {
            return GetDate(dateStr, timeStr).ToString(GeneralConstants.DATE_FORMAT_EVENTS_GUI);
        }

        /// <summary>
        /// Converts date string in format after adding time
        /// Format '2020-11-05T12:30:00'
        /// </summary>
        /// <param name="dateStr">date in string form</param>
        /// <param name="timeStr">time part of date</param>
        /// <param name="approxTime">time in minutes</param>
        /// <returns></returns>
        public string GetEndDate(string dateStr, string timeStr, int approxTime)
        {
            return GetDate(dateStr, timeStr).AddMinutes(approxTime).ToString(GeneralConstants.DATE_FORMAT_EVENTS_GUI);
        }
    }

    /// <summary>
    /// JSON needed by Full Calendar
    /// </summary>
    public class ScheduleJson
    {
        public long id { get; set; }
        public string title { get; set; }
        public string start { get; set; }
        public string end { get; set; }
        public string[] classNames { get; set; }
    }
}
