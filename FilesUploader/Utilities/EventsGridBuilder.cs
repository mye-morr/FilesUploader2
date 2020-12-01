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
        public string RetrieveData(long userId, DateTime start, DateTime end)
        {
            // get all events for this user
            List<string[]> dbRows = tableEventsDAO.SelectAll(userId, start, end);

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
                            start = DateTimeUtilities.GetStartDate(dbRow[TableEventsDAO.TBL_COL_DATE], dbRow[TableEventsDAO.TBL_COL_TIME]),
                            end = DateTimeUtilities.GetEndDate(dbRow[TableEventsDAO.TBL_COL_DATE], dbRow[TableEventsDAO.TBL_COL_TIME], Int32.Parse(dbRow[TableEventsDAO.TBL_COL_APPROX_TIME]))
                        });
                    }
                }

                // return list that we built
                return JsonConvert.SerializeObject(eventsList, 
                                                    new JsonSerializerSettings 
                                                    {
                                                        DateFormatString = GeneralConstants.DATE_FORMAT_UTC
                                                    });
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
    }

    /// <summary>
    /// JSON representation of event
    /// </summary>
    public class EventJson
    {
        public long id { get; set; }
        public string title { get; set; }
        public string startStr { get { return start.ToString(GeneralConstants.DATE_FORMAT_UTC); }}
        public string endStr { get { return end.ToString(GeneralConstants.DATE_FORMAT_UTC); }}
        public DateTime start { get; set; }
        public DateTime end { get; set; }
    }
}