using FilesUploader.Constants;
using FilesUploader.DAO;
using FilesUploader.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Utilities
{
    /// <summary>
    /// Builds a list of events stored in database
    /// </summary>
    public class EventsGridBuilder
    {
        // reference to DAO
        TableEventsDAO tableEventsDAO;

        // Just a constructor
        public EventsGridBuilder(TableEventsDAO tableEventsDAO)
        {
            this.tableEventsDAO = tableEventsDAO;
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
            List<string[]> dbRows = tableEventsDAO.SelectAll(userId, start);

            // if we have something
            if (dbRows != null && dbRows.Count > 0)
            {
                // create a new list
                List<EventJson> eventsList = new List<EventJson>();

                // if we got nay rows
                if (dbRows != null)
                {
                    // and go over each row returned
                    for (int rowInx = 0; rowInx < dbRows.Count; rowInx++)
                    {
                        // Retrieve a row at this index
                        string[] dbRow = dbRows[rowInx];
                        eventsList.Add(new EventJson() { 
                            id = Int64.Parse(dbRow[TableEventsDAO.TBL_COL_ID]),
                            title = GetTitle(dbRow[TableEventsDAO.TBL_COL_DESC], dbRow[TableEventsDAO.TBL_COL_CATEGORY]),
                            start = GetStartDate(dbRow[TableEventsDAO.TBL_COL_DATE], dbRow[TableEventsDAO.TBL_COL_TIME]),
                            end = GetEndDate(dbRow[TableEventsDAO.TBL_COL_DATE], dbRow[TableEventsDAO.TBL_COL_TIME], Int32.Parse(dbRow[TableEventsDAO.TBL_COL_APPROX_TIME]))
                        });
                    }
                }

                // return list that we built
                return JsonConvert.SerializeObject(eventsList);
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
        /// Gets start date from date and time
        /// </summary>
        /// <param name="dateStr">date in string form</param>
        /// <param name="timeStr">time part of date</param>
        /// <returns></returns>
        public DateTime GetStartDate(string dateStr, string timeStr)
        {
            return GetDate(dateStr, timeStr);
        }

        /// <summary>
        /// Gets end date from date and time and approx time
        /// </summary>
        /// <param name="dateStr">date in string form</param>
        /// <param name="timeStr">time part of date</param>
        /// <param name="approxTime">time in minutes</param>
        /// <returns></returns>
        public DateTime GetEndDate(string dateStr, string timeStr, int approxTime)
        {
            return GetDate(dateStr, timeStr).AddMinutes(approxTime);
        }

        /// <summary>
        /// Get integer hours from the minutes
        /// </summary>
        /// <param name="approxTime">time in minutes</param>
        /// <returns></returns>
        public int GetHours(int approxTime)
        {
            return approxTime % 60;
        }

        /// <summary>
        /// Get integer minutes from the minutes
        /// </summary>
        /// <param name="approxTime">time in minutes</param>
        /// <returns></returns>
        public int GetMins(int approxTime)
        {
            return approxTime - ((approxTime % 60)*60);
        }
    }

    /// <summary>
    /// JSON representation of event
    /// </summary>
    public class EventJson
    {
        public long id { get; set; }
        public string title { get; set; }
        public string startStr { get { return start.ToString(); }}
        public string endStr { get { return end.ToString(); }}
        public DateTime start { get; set; }
        public DateTime end { get; set; }
    }
}