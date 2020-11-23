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
    /// by making use of DAO for different activities related to schedule
    /// </summary>
    public class ScheduleHandler
    {
        // reference to DAO
        TableScheduleDAO tableScheduleDAO;

        // Just a constructor
        public ScheduleHandler(TableScheduleDAO tableScheduleDAO)
        {
            this.tableScheduleDAO = tableScheduleDAO;
        }

        /// <summary>
        /// Processes schedule
        /// </summary>
        /// <param name="userId">id of user for whom event belongs to</param>
        /// <param name="schedule">schedule to process</param>
        public void ProcessSchedule(long userId, List<ScheduleEventModel> schedule)
        {
            // go over each event
            foreach(var sch in schedule) {

                // and based on action, decide what to do
                switch(sch.Action)
                {
                    case GeneralConstants.ACTION_SCHEDULE_ADD       : ProcessScheduleAdd(userId, sch);     break;
                    case GeneralConstants.ACTION_SCHEDULE_DELETE    : ProcessScheduleDelete(userId, sch);  break;
                    case GeneralConstants.ACTION_SCHEDULE_RENAME:
                    case GeneralConstants.ACTION_SCHEDULE_RESCHEDULE: ProcessScheduleUpdate(userId, sch);  break;
                }
            }
        }

        /// <summary>
        /// Adds a new schedule in table
        /// </summary>
        /// <param name="userId">id of user for whom schedule belongs to</param>
        /// <param name="sch">schedule to add</param>
        private void ProcessScheduleAdd(long userId, ScheduleEventModel sch) {

            // parse date time considering offset
            DateTime dateTime = DateTimeOffset.ParseExact(sch.StartDateTime, GeneralConstants.DATE_FORMAT_EVENTS_GUI, 
                                                          CultureInfo.InvariantCulture).DateTime;

            // store schedule in database
            tableScheduleDAO.Insert(userId, GetName(sch.Name), GetDurationInMins(sch.DurationHours, sch.DurationMins), GetCategory(sch.Name), dateTime, dateTime);
        }

        /// <summary>
        /// Updates an schedule in table
        /// </summary>
        /// <param name="userId">id of user for whom schedule belongs to</param>
        /// <param name="sch">schedule to update</param>
        private void ProcessScheduleUpdate(long userId, ScheduleEventModel sch)
        {
            // parse date time considering offset
            DateTime dateTime = DateTimeOffset.ParseExact(sch.StartDateTime, GeneralConstants.DATE_FORMAT_EVENTS_GUI,
                                                          CultureInfo.InvariantCulture).DateTime;

            // store event in database
            tableScheduleDAO.Update(userId, sch.Id, GetName(sch.Name), GetDurationInMins(sch.DurationHours, sch.DurationMins), GetCategory(sch.Name), dateTime, dateTime);
        }

        /// <summary>
        /// Delete an schedule in table
        /// </summary>
        /// <param name="userId">id of user for whom schedule belongs to</param>
        /// <param name="sch">schedule to delete</param>
        private void ProcessScheduleDelete(long userId, ScheduleEventModel sch)
        {
            // delete schedule from database
            tableScheduleDAO.Delete(userId, sch.Id);
        }

        /// <summary>
        /// Gets name of schedule
        /// E.g. Meeting with Mike (Official)
        /// </summary>
        /// <param name="scheduleNameWithCategory">schedule name with category</param>
        /// <returns>Meeting with Mike</returns>
        private string GetName(string scheduleNameWithCategory)
        {
            return scheduleNameWithCategory.Split('(', ')')[0].Trim();
        }

        /// <summary>
        /// Gets category of schedule
        /// E.g. Meeting with Mike (Official)
        /// </summary>
        /// <param name="scheduleNameWithCategory">schedule name with category</param>
        /// <returns>Official</returns>
        private string GetCategory(string scheduleNameWithCategory)
        {
            var splits = scheduleNameWithCategory.Split('(', ')');
            if (splits != null && splits.Length > 1)
            {
                return scheduleNameWithCategory.Split('(', ')')[1].Trim();
            }
            else
            {
                return null;
            }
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