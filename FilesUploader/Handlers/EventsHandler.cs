using FilesUploader.Constants;
using FilesUploader.DAO;
using FilesUploader.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;

namespace FilesUploader.Handlers
{
    /// <summary>
    /// This class is a handler for doing operations in the database
    /// by making use of DAO for different activities related to events
    /// </summary>
    public class EventsHandler
    {
        // reference to DAO
        TableEventsDAO tableEventsDAO;

        // Just a constructor
        public EventsHandler(TableEventsDAO tableEventsDAO)
        {
            this.tableEventsDAO = tableEventsDAO;
        }

        /// <summary>
        /// Processes events
        /// </summary>
        /// <param name="userId">id of user for whom event belongs to</param>
        /// <param name="events">events to process</param>
        public void ProcessEvents(long userId, List<EventModel> events)
        {
            // go over each event
            foreach(var evt in events) {

                // and based on action, decide what to do
                switch(evt.Action)
                {
                    case GeneralConstants.ACTION_EVENT_ADD       :  ProcessEventAdd(userId, evt);     break;
                    case GeneralConstants.ACTION_EVENT_DELETE    :  ProcessEventDelete(userId, evt);  break;
                    case GeneralConstants.ACTION_EVENT_RENAME:
                    case GeneralConstants.ACTION_EVENT_RESCHEDULE:  ProcessEventUpdate(userId, evt);  break;
                }
            }
        }

        /// <summary>
        /// Adds a new event in table
        /// </summary>
        /// <param name="userId">id of user for whom event belongs to</param>
        /// <param name="evt">event to add</param>
        private void ProcessEventAdd(long userId, EventModel evt) {

            DateTime dateTime = DateTime.ParseExact(evt.StartDateTime, GeneralConstants.DATE_FORMAT_GUI, CultureInfo.InvariantCulture);

            // store event in database
            tableEventsDAO.Insert(userId, GetName(evt.Name), GetDurationInMins(evt.DurationHours, evt.DurationMins), GetCategory(evt.Name), dateTime, dateTime);
        }

        /// <summary>
        /// Updates an event in table
        /// </summary>
        /// <param name="userId">id of user for whom event belongs to</param>
        /// <param name="evt">event to update</param>
        private void ProcessEventUpdate(long userId, EventModel evt)
        {
            DateTime dateTime = DateTime.ParseExact(evt.StartDateTime, GeneralConstants.DATE_FORMAT_GUI, CultureInfo.InvariantCulture);

            // store event in database
            tableEventsDAO.Update(userId, evt.Id, GetName(evt.Name), GetDurationInMins(evt.DurationHours, evt.DurationMins), GetCategory(evt.Name), dateTime, dateTime);
        }

        /// <summary>
        /// Delete an event in table
        /// </summary>
        /// <param name="userId">id of user for whom event belongs to</param>
        /// <param name="evt">event to delete</param>
        private void ProcessEventDelete(long userId, EventModel evt)
        {
            // delete event from database
            tableEventsDAO.Delete(userId, evt.Id);
        }

        /// <summary>
        /// Gets name of event
        /// E.g. Meeting with Mike (Official)
        /// </summary>
        /// <param name="eventNameWithCategory">event name with category</param>
        /// <returns>Meeting with Mike</returns>
        private string GetName(string eventNameWithCategory)
        {
            return eventNameWithCategory.Split('(', ')')[0].Trim();
        }

        /// <summary>
        /// Gets category of event
        /// E.g. Meeting with Mike (Official)
        /// </summary>
        /// <param name="eventNameWithCategory">event name with category</param>
        /// <returns>Official</returns>
        private string GetCategory(string eventNameWithCategory)
        {
            return eventNameWithCategory.Split('(', ')')[1].Trim();
        }

        /// <summary>
        /// Converts duration into minutes only
        /// </summary>
        /// <param name="hours">time in hours</param>
        /// <param name="minutes">time in minutes</param>
        /// <returns>minutes by adding hours in minutes</returns>
        private int GetDurationInMins(int hours, int minutes)
        {
            return hours * 60 + minutes;
        }
    }
}