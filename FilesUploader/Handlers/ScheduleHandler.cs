using FilesUploader.Constants;
using FilesUploader.DAO;
using FilesUploader.Models;
using FilesUploader.Utilities;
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
        private readonly TableScheduleDAO tableScheduleDAO;
        private readonly TableUsersStateDAO tableUsersStateDAO;
        private readonly TableUserTimezoneDAO tableUserTimezoneDAO;

        // Just a constructor
        public ScheduleHandler(TableScheduleDAO tableScheduleDAO, TableUsersStateDAO tableUsersStateDAO,
                                TableUserTimezoneDAO tableUserTimezoneDAO)
        {
            this.tableScheduleDAO = tableScheduleDAO;
            this.tableUsersStateDAO = tableUsersStateDAO;
            this.tableUserTimezoneDAO = tableUserTimezoneDAO;
        }

        /// <summary>
        /// Processes schedule
        /// </summary>
        /// <param name="userId">id of user for whom event belongs to</param>
        /// <param name="schedule">schedule to process</param>
        public void ProcessSchedule(long userId, List<ScheduleEventModel> schedule)
        {
            // get user's timezone
            string userTimezone = tableUserTimezoneDAO.Select(userId);

            // go over each event
            foreach (var sch in schedule) {

                // and based on action, decide what to do
                switch(sch.Action)
                {
                    case GeneralConstants.ACTION_SCHEDULE_ADD       : ProcessScheduleAdd(userId, sch, tableUsersStateDAO, userTimezone);     break;
                    case GeneralConstants.ACTION_SCHEDULE_DELETE    : ProcessScheduleDelete(userId, sch, tableUsersStateDAO);  break;
                    case GeneralConstants.ACTION_SCHEDULE_RENAME:
                    case GeneralConstants.ACTION_SCHEDULE_RESCHEDULE: ProcessScheduleUpdate(userId, sch, tableUsersStateDAO, userTimezone);  break;
                }
            }
        }

        /// <summary>
        /// Adds a new schedule in table
        /// </summary>
        /// <param name="userId">id of user for whom schedule belongs to</param>
        /// <param name="sch">schedule to add</param>
        private void ProcessScheduleAdd(long userId, ScheduleEventModel sch, TableUsersStateDAO tableUsersStateDAO, string userTimezone) {

            // parse date time to UTC
            DateTime dateTime = DateTimeUtilities.TimeZoneToUtc(sch.StartDateTime);

            // get mins of schedule
            var scheduleMins = DateTimeUtilities.ToMins(sch.DurationHours, sch.DurationMins);

            // get category and description
            var scheduleDesc = GetName(sch.Name);
            var scheduleCategory = GetCategory(sch.Name);

            // store schedule in database
            var schedId = tableScheduleDAO.Insert(userId, scheduleDesc, scheduleMins,
                                                  scheduleCategory, dateTime, dateTime);

            // update user's state
            UserStateUtilities.UpdateUserStateForSchedule(tableUsersStateDAO, userId, DateTimeUtilities.GetCurrentWeekStart(), userTimezone,
                                                          schedId, scheduleDesc,
                                                          scheduleMins, scheduleCategory, dateTime, dateTime);
        }

        /// <summary>
        /// Updates an schedule in table
        /// </summary>
        /// <param name="userId">id of user for whom schedule belongs to</param>
        /// <param name="sch">schedule to update</param>
        private void ProcessScheduleUpdate(long userId, ScheduleEventModel sch, TableUsersStateDAO tableUsersStateDAO, string userTimezone)
        {
            // parse date time to UTC
            DateTime dateTime = DateTimeUtilities.TimeZoneToUtc(sch.StartDateTime);

            // get schedule mins
            var scheduleMins = DateTimeUtilities.ToMins(sch.DurationHours, sch.DurationMins);

            // get category and description
            var scheduleDesc = GetName(sch.Name);
            var scheduleCategory = GetCategory(sch.Name);

            // store event in database
            tableScheduleDAO.Update(userId, sch.Id, scheduleDesc, scheduleMins,
                                    scheduleCategory, dateTime, dateTime);

            // update user's state
            UserStateUtilities.UpdateUserStateForSchedule(tableUsersStateDAO, userId, DateTimeUtilities.GetCurrentWeekStart(), userTimezone,
                                                          sch.Id, scheduleDesc,
                                                          scheduleMins, scheduleCategory, dateTime, dateTime);
        }

        /// <summary>
        /// Delete an schedule in table
        /// </summary>
        /// <param name="userId">id of user for whom schedule belongs to</param>
        /// <param name="sch">schedule to delete</param>
        private void ProcessScheduleDelete(long userId, ScheduleEventModel sch, TableUsersStateDAO tableUsersStateDAO)
        {
            // delete schedule from database
            tableScheduleDAO.Delete(userId, sch.Id);

            // update user's state
            UserStateUtilities.UpdateUserStateForSchedule(tableUsersStateDAO, userId, DateTimeUtilities.GetCurrentWeekStart(), sch.Id);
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
    }
}