using FilesUploader.DAO;
using FilesUploader.Models.ComputeEngine;
using FilesUploader.Models.ComputeEngine.PenaltyInfo;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using static FilesUploader.Constants.EventConstants;

namespace FilesUploader.Utilities
{
    /// <summary>
    /// Utility functions for UserState
    /// </summary>
    public class UserStateUtilities
    {
        //
        // State Getters and Setters
        //

        #region public static UserState_v2 GetUserState(long userId, DateTime wkStartDate)
        /// <summary>
        /// Gets user state object for the given user and given week
        /// </summary>
        /// <param name="userId">Id of user whose state is to be retrieved</param>
        /// <param name="wkStartDate">Date of the start of the week</param>
        /// <returns></returns>
        public static UserState_v2 GetUserState(TableUsersStateDAO tableUsersStateDAO, long userId, DateTime wkStartDate)
        {
            return GetUserState(tableUsersStateDAO.Select(userId, wkStartDate));
        }
        #endregion

        #region public static UserState_v2 GetUserState(string[] stateData)
        /// <summary>
        /// Gets user state object from the state data stored in table
        /// </summary>
        /// <param name="stateData">user state data row</param>
        /// <returns></returns>
        public static UserState_v2 GetUserState(string[] stateData)
        {
            // if the state data is well formed
            if (stateData != null &&
                stateData.Length == TableUsersStateDAO.TBL_MAX_COLS &&
                !string.IsNullOrEmpty(stateData[TableUsersStateDAO.TBL_COL_JSON]))
            {
                // deserialize the object
                return JsonConvert.DeserializeObject<UserState_v2>(stateData[TableUsersStateDAO.TBL_COL_JSON]);
            }

            // return empty state
            return new UserState_v2();
        }
        #endregion

        #region public static string GetUserStateJson(UserState_v2 state)
        /// <summary>
        /// Gets the user state object as a JSON string
        /// </summary>
        /// <param name="state">Obejct representing the state of the user</param>
        /// <returns></returns>
        public static string GetUserStateJson(UserState_v2 state)
        {
            // if state exists
            if (state != null)
                // serialize
                return JsonConvert.SerializeObject(state);

            // return null as state is null
            return null;
        }
        #endregion

        #region public static void UpdateUserState(DateTime wkStartDate, long userId, UserState_v2 state)
        /// <summary>
        /// Updates the user state in table
        /// </summary>
        /// <param name="tableUsersStateDAO">DAO instance</param>
        /// <param name="wkStartDate">start of the week date</param>
        /// <param name="userId">Id of user whose state is to be updated</param>
        /// <param name="state">User state object</param>
        public static void UpdateUserState(TableUsersStateDAO tableUsersStateDAO, DateTime wkStartDate, long userId, UserState_v2 state)
        {
            // save in table
            tableUsersStateDAO.InsertOrUpdate(userId, wkStartDate, GetUserStateJson(state));
        }
        #endregion


        //
        // Events Updation in state
        //

        #region public static void UpdateUserState(string description, EventTypes eventType, int points, string category)
        /// <summary>
        /// Updates the state of given user based on inputs
        /// </summary>
        /// <param name="tableUsersStateDAO">DAO object</param>
        /// <param name="userId">Id of user whose state is to be updated</param>
        /// <param name="wkStartDate">date of start of the week</param>
        /// <param name="userTimezone">timezone of user whose state is to be updated</param>
        /// <param name="description">description of event</param>
        /// <param name="eventType">type of event</param>
        /// <param name="points">points for event</param>
        /// <param name="category">category for event</param>
        public static void UpdateUserState(TableUsersStateDAO tableUsersStateDAO, long userId, DateTime wkStartDate,
                                            string userTimezone,
                                            string description, EventTypes eventType, int points, string category)
        {
            // create event object
            var eventObj = GetUserEventObject(userTimezone, description, 0, category, DateTime.UtcNow, DateTime.UtcNow, 0, points, eventType);
            // update state
            UpdateUserState(tableUsersStateDAO, userId, wkStartDate, userTimezone, eventObj);
        }
        #endregion

        #region public static void UpdateUserState(string description, EventTypes eventType, int points)
        /// <summary>
        /// Updates the state of given user based on inputs
        /// </summary>
        /// <param name="tableUsersStateDAO">DAO object</param>
        /// <param name="userId">Id of user whose state is to be updated</param>
        /// <param name="wkStartDate">date of start of the week</param>
        /// <param name="userTimezone">timezone of user whose state is to be updated</param>
        /// <param name="description">description of event</param>
        /// <param name="eventType">type of event</param>
        /// <param name="points">points for event</param>
        public static void UpdateUserState(TableUsersStateDAO tableUsersStateDAO, long userId, DateTime wkStartDate,
                                            string userTimezone,
                                            string description, EventTypes eventType, int points)
        {
            // create event object
            var eventObj = GetUserEventObject(userTimezone, description, 0, null, DateTime.UtcNow, DateTime.UtcNow, 0, points, eventType);
            // update state
            UpdateUserState(tableUsersStateDAO, userId, wkStartDate, userTimezone, eventObj);
        }
        #endregion

        #region public static void UpdateUserState(string description, EventTypes eventType, long amount)
        /// <summary>
        /// Updates the state of given user based on inputs
        /// </summary>
        /// <param name="tableUsersStateDAO">DAO object</param>
        /// <param name="userId">Id of user whose state is to be updated</param>
        /// <param name="wkStartDate">date of start of the week</param>
        /// <param name="userTimezone">timezone of user whose state is to be updated</param>
        /// <param name="description">description of event</param>
        /// <param name="eventType">type of event</param>
        /// <param name="amount">amount for event</param>
        public static void UpdateUserState(TableUsersStateDAO tableUsersStateDAO, long userId, DateTime wkStartDate,
                                            string userTimezone,
                                            string description, EventTypes eventType, long amount)
        {
            // create event object
            var eventObj = GetUserEventObject(userTimezone, description, 0, null, DateTime.UtcNow, DateTime.UtcNow, amount, 0, eventType);
            // update state
            UpdateUserState(tableUsersStateDAO, userId, wkStartDate, userTimezone, eventObj);
        }
        #endregion

        #region public static void UpdateUserState(string description, EventTypes eventType)
        /// <summary>
        /// Updates the state of given user based on inputs
        /// </summary>
        /// <param name="tableUsersStateDAO">DAO object</param>
        /// <param name="userId">Id of user whose state is to be updated</param>
        /// <param name="wkStartDate">date of start of the week</param>
        /// <param name="userTimezone">timezone of user whose state is to be updated</param>
        /// <param name="description">description of event</param>
        /// <param name="eventType">type of event</param>
        public static void UpdateUserState(TableUsersStateDAO tableUsersStateDAO, long userId, DateTime wkStartDate,
                                            string userTimezone,
                                            string description, EventTypes eventType)
        {
            // create event object
            var eventObj = GetUserEventObject(userTimezone, description, 0, null, DateTime.UtcNow, DateTime.UtcNow, 0, 0, eventType);
            // update state
            UpdateUserState(tableUsersStateDAO, userId, wkStartDate, userTimezone, eventObj);
        }
        #endregion

        #region public static void UpdateUserState(string[] eventRow, string userTimezone)
        /// <summary>
        /// Updates the state of given user based on inputs 
        /// </summary>
        /// <param name="tableUsersStateDAO">DAO object</param>
        /// <param name="userId">Id of user whose state is to be updated</param>
        /// <param name="wkStartDate">date of start of the week</param>
        /// <param name="eventRow">row as in format of TblEvents columns</param>
        /// <param name="userTimezone">timezone of user whose state is to be updated</param>
        public static void UpdateUserState(TableUsersStateDAO tableUsersStateDAO, long userId, DateTime wkStartDate,
                                            string userTimezone, string[] eventRow)
        {
            // create event object
            var eventObj = GetUserEventObject(eventRow, userTimezone);
            // update state
            UpdateUserState(tableUsersStateDAO, userId, wkStartDate, userTimezone, eventObj);
        }
        #endregion

        #region public static UserState_v2 UpdateUserState(UserEvent eventObj)
        /// <summary>
        /// Updates and saves the state in database 
        /// </summary>
        /// <param name="tableUsersStateDAO">DAO for the table</param>
        /// <param name="userId">id of user to whom state belongs to</param>
        /// <param name="wkStartDate">date of start of the week</param>
        /// <param name="userTimezone">timezone of user whose state is to be updated</param>
        /// <param name="eventObj">object containing event</param>
        public static void UpdateUserState(TableUsersStateDAO tableUsersStateDAO, long userId, DateTime wkStartDate,
                                            string userTimezone, UserEvent eventObj)
        {
            // get date
            var utcNow = DateTime.UtcNow;
            var dateInUserTimezone = DateTimeUtilities.GetDateTime(utcNow, userTimezone).ToDateTime();

            // get state and create event object
            var userState = GetUserState(tableUsersStateDAO, userId, wkStartDate);

            // update state
            AddEntry(userState, dateInUserTimezone, eventObj);
            AddPoints(userState, dateInUserTimezone, eventObj.Points);
            AddAmount(userState, dateInUserTimezone, eventObj.Amount);

            // save in database
            UpdateUserState(tableUsersStateDAO, wkStartDate, userId, userState);
        }
        #endregion

        #region public static UserEvent GetUserEventObject(.. Raw Inputs ..)
        /// <summary>
        /// Gets a User event state object based on the inputs
        /// </summary>
        /// <param name="userTimezone">timezone of the user</param>
        /// <param name="description">Description of event</param>
        /// <param name="approxDuration">approx duration in minutes of event</param>
        /// <param name="category">category of event</param>
        /// <param name="date">date of event</param>
        /// <param name="time">time of event</param>
        /// <param name="amount">amount for an event</param>
        /// <param name="points">points for an event</param>
        /// <param name="eventType">type of event</param>
        /// <returns></returns>
        public static UserEvent GetUserEventObject(string userTimezone,
                                                    string description, int approxDuration, string category,
                                                    DateTime date, DateTime time, long amount, int points,
                                                    EventTypes eventType)
        {
            // create event row
            string[] eventRow = new string[TableEventsDAO.TBL_MAX_COLS];
            eventRow[TableEventsDAO.TBL_COL_DESC] = description;
            eventRow[TableEventsDAO.TBL_COL_CATEGORY] = category;
            eventRow[TableEventsDAO.TBL_COL_APPROX_TIME] = approxDuration.ToString();
            eventRow[TableEventsDAO.TBL_COL_AMOUNT] = amount.ToString();
            eventRow[TableEventsDAO.TBL_COL_POINTS] = points.ToString();
            eventRow[TableEventsDAO.TBL_COL_TYPE] = eventType.ToString();
            eventRow[TableEventsDAO.TBL_COL_DATE] = date.Date.ToString();
            eventRow[TableEventsDAO.TBL_COL_TIME] = time.TimeOfDay.ToString();

            return GetUserEventObject(eventRow, userTimezone);
        }
        #endregion

        #region public static UserEvent GetUserEventObject(string[] eventRow, string userTimezone)
        /// <summary>
        /// Gets the inputted row as a User Event Object
        /// </summary>
        /// <param name="eventRow">row from TblEvents table</param>
        /// <returns></returns>
        public static UserEvent GetUserEventObject(string[] eventRow, string userTimezone)
        {
            // assume event to be null
            UserEvent userEvent = null;

            // if we got something valid
            if (eventRow != null &&
                eventRow.Length == TableEventsDAO.TBL_MAX_COLS)
            {
                // form an object
                userEvent = new UserEvent();
                userEvent.Description = eventRow[TableEventsDAO.TBL_COL_DESC];
                userEvent.Category = eventRow[TableEventsDAO.TBL_COL_CATEGORY];
                userEvent.ApproxTime = Utils.ToInt(eventRow[TableEventsDAO.TBL_COL_APPROX_TIME]);
                userEvent.Time = eventRow[TableEventsDAO.TBL_COL_TIME];
                userEvent.Amount = Utils.ToLong(eventRow[TableEventsDAO.TBL_COL_AMOUNT]);
                userEvent.Points = Utils.ToInt(eventRow[TableEventsDAO.TBL_COL_POINTS]);
                userEvent.Type = (EventTypes)Enum.Parse(typeof(EventTypes), eventRow[TableEventsDAO.TBL_COL_TYPE]);
                userEvent.Date = eventRow[TableEventsDAO.TBL_COL_DATE];
                userEvent.DateTime = GetDateTime(userEvent.Date, userEvent.Time, userTimezone);
            }

            return userEvent;
        }
        #endregion

        //
        // Schedule Updation in state
        //

        #region public static void UpdateUserStateForSchedule(long scheduleId, string description, int approxDuration, string category, DateTime date, DateTime time)
        /// <summary>
        /// Updates and saves the user state as per inputs
        /// </summary>
        /// <param name="tableUsersStateDAO">DAO</param>
        /// <param name="userId">Id of user whose state is to be updated</param>
        /// <param name="wkStartDate">date of start of the week</param>
        /// <param name="userTimezone">timezone of the user</param>
        /// <param name="scheduleId">Id of the schedule</param>
        /// <param name="description">Description of schedule</param>
        /// <param name="approxDuration">approx duration in minutes of schedule</param>
        /// <param name="category">category of schedule</param>
        /// <param name="date">date of schedule</param>
        /// <param name="time">time of schedule</param>
        public static void UpdateUserStateForSchedule(TableUsersStateDAO tableUsersStateDAO, long userId, DateTime wkStartDate, string userTimezone,
                                                      long scheduleId, string description, int approxDuration, string category,
                                                      DateTime date, DateTime time)
        {
            // get date
            var utcNow = DateTime.UtcNow;
            var dateInUserTimezone = DateTimeUtilities.GetDateTime(utcNow, userTimezone).ToDateTime();

            // get user state
            var userState = GetUserState(tableUsersStateDAO, userId, wkStartDate);

            // get schedule object
            var schedObj = GetUserScheduleObject(userTimezone, scheduleId, description, approxDuration, category, date, time);

            // update state 
            AddEntry(userState, dateInUserTimezone, schedObj);

            // save in database
            UpdateUserState(tableUsersStateDAO, wkStartDate, userId, userState);
        }
        #endregion

        #region public static void UpdateUserStateForSchedule(long scheduleId, string description, int approxDuration, string category, DateTime date, DateTime time)
        /// <summary>
        /// Deletes the schedule from the user state
        /// Updates and saves the user state as per inputs
        /// </summary>
        /// <param name="tableUsersStateDAO">DAO</param>
        /// <param name="userId">Id of user whose state is to be updated</param>
        /// <param name="wkStartDate">date of start of the week</param>
        /// <param name="scheduleId">Id of the schedule</param>
        public static void UpdateUserStateForSchedule(TableUsersStateDAO tableUsersStateDAO, long userId, DateTime wkStartDate, long scheduleId)
        {
            // get user state
            var userState = GetUserState(tableUsersStateDAO, userId, wkStartDate);

            // update state 
            UserStateUtilities.RemoveScheduleEntry(userState, scheduleId);

            // save in database
            UpdateUserState(tableUsersStateDAO, wkStartDate, userId, userState);
        }
        #endregion

        #region public static void UpdateUserStateForSchedule(UserSchedule schedObj)
        /// <summary>
        /// Updates and saves the state in database 
        /// </summary>
        /// <param name="tableUsersStateDAO">DAO for the table</param>
        /// <param name="userId">id of user to whom state belongs to</param>
        /// <param name="wkStartDate">date of start of the week</param>
        /// <param name="userTimezone">timezone of user whose state is to be updated</param>
        /// <param name="schedObj">object containing schedule</param>
        public static void UpdateUserStateForSchedule(TableUsersStateDAO tableUsersStateDAO, long userId, DateTime wkStartDate,
                                                      string userTimezone, UserSchedule schedObj)
        {
            // get date
            var utcNow = DateTime.UtcNow;
            var dateInUserTimezone = DateTimeUtilities.GetDateTime(utcNow, userTimezone).ToDateTime();

            // get state
            var userState = GetUserState(tableUsersStateDAO, userId, wkStartDate);

            // add schedule to it
            AddEntry(userState, dateInUserTimezone, schedObj);

            // save in database
            UpdateUserState(tableUsersStateDAO, wkStartDate, userId, userState);
        }
        #endregion

        #region public static UserSchedule GetUserScheduleObject(.. Raw Inputs ..)
        /// <summary>
        /// Gets a User schedule state object based on the inputs
        /// </summary>
        /// <param name="userTimezone">timezone of the user</param>
        /// <param name="scheduleId">Id of the schedule</param>
        /// <param name="description">Description of schedule</param>
        /// <param name="approxDuration">approx duration in minutes of schedule</param>
        /// <param name="category">category of schedule</param>
        /// <param name="date">date of schedule</param>
        /// <param name="time">time of schedule</param>
        public static UserSchedule GetUserScheduleObject(string userTimezone, long scheduleId,
                                                         string description, int approxDuration, string category,
                                                         DateTime date, DateTime time)
        {
            // create schedule row
            string[] scheduleRow = new string[TableScheduleDAO.TBL_MAX_COLS];
            scheduleRow[TableScheduleDAO.TBL_COL_ID] = scheduleId.ToString();
            scheduleRow[TableScheduleDAO.TBL_COL_DESC] = description;
            scheduleRow[TableScheduleDAO.TBL_COL_CATEGORY] = category;
            scheduleRow[TableScheduleDAO.TBL_COL_APPROX_TIME] = approxDuration.ToString();
            scheduleRow[TableScheduleDAO.TBL_COL_DATE] = date.Date.ToString();
            scheduleRow[TableScheduleDAO.TBL_COL_TIME] = time.TimeOfDay.ToString();
            return GetUserScheduleObject(scheduleRow, userTimezone);
        }
        #endregion

        #region public static UserSchedule GetUserScheduleObject(string[] scheduleRow, string userTimezone)
        /// <summary>
        /// Gets the inputted row as a User Schedule Object
        /// </summary>
        /// <param name="scheduleRow">row from Tblchedule table</param>
        /// <returns></returns>
        public static UserSchedule GetUserScheduleObject(string[] scheduleRow, string userTimezone)
        {
            // assume schedule to be null
            UserSchedule userSchedule = null;

            // if we got something valid
            if (scheduleRow != null &&
                scheduleRow.Length == TableScheduleDAO.TBL_MAX_COLS)
            {
                // form an object
                userSchedule = new UserSchedule();
                userSchedule.Id = Utils.ToLong(scheduleRow[TableScheduleDAO.TBL_COL_ID]);
                userSchedule.Description = scheduleRow[TableScheduleDAO.TBL_COL_DESC];
                userSchedule.Category = scheduleRow[TableScheduleDAO.TBL_COL_CATEGORY];
                userSchedule.ApproxTime = Utils.ToInt(scheduleRow[TableScheduleDAO.TBL_COL_APPROX_TIME]);
                userSchedule.Date = scheduleRow[TableScheduleDAO.TBL_COL_DATE];
                userSchedule.Time = scheduleRow[TableScheduleDAO.TBL_COL_TIME];
                userSchedule.DateTime = GetDateTime(userSchedule.Date, userSchedule.Time, userTimezone);
            }

            return userSchedule;
        }
        #endregion


        //
        // General Utils
        // 

        #region public static DateTime GetDateTime(string date, string time, string userTimezone)
        /// <summary>
        /// Gets the date time in user's timezone and is a wrapper of DateTimeUtils
        /// </summary>
        /// <param name="date">date of the event</param>
        /// <param name="time">time of the user</param>
        /// <param name="userTimezone">timezone of the user</param>
        /// <returns></returns>
        public static DateTime GetDateTime(string date, string time, string userTimezone)
        {
            return DateTimeUtilities.GetDateTime(DateTimeUtilities.GetStartDate(date, time),
                                                 userTimezone)
                                    .ToDateTime();
        }
        #endregion

        #region public static void AddAmount(DateTime dateInUserTimezone, long amount)
        public static void AddAmount(UserState_v2 userState, DateTime dateInUserTimezone, long amount)
        {
            var date = dateInUserTimezone.Date;
            if (userState.Amount.ContainsKey(date))
                userState.Amount[date] += amount;
            else
                userState.Amount.Add(date, amount);
        }
        #endregion

        #region public static void AddPoints(UserState_v2 userState, DateTime dateInUserTimezone, int points)
        public static void AddPoints(UserState_v2 userState, DateTime dateInUserTimezone, int points)
        {
            var date = dateInUserTimezone.Date;
            if (userState.Amount.ContainsKey(date))
                userState.Points[date] += points;
            else
                userState.Points.Add(date, points);
        }
        #endregion

        #region public static void AddEntry(UserState_v2 userState, DateTime dateInUserTimezone, IUserEntry entry)
        public static void AddEntry(UserState_v2 userState, DateTime dateInUserTimezone, IUserEntry entry)
        {
            #region Remove existing Entry if it is Schedule
            // if this is a schedule entry
            if (entry is UserSchedule)
            {
                // remove the entry
                RemoveScheduleEntry(userState, (entry as UserSchedule).Id);
            }
            #endregion

            var date = dateInUserTimezone.Date;
            if (userState.Entries.ContainsKey(date))
            {
                // add to existing list
                userState.Entries[date].Add(entry);
            }
            else
            {
                // create new list
                userState.Entries.Add(date, new List<IUserEntry>() { entry });
            }
        }
        #endregion

        #region public static void RemoveScheduleEntry(UserState_v2 userState, long entryId)
        /// <summary>
        /// Removes a schedule with given Id, if exists in enteries
        /// </summary>
        /// <param name="entryId">Id of the schedule to be removed</param>
        public static void RemoveScheduleEntry(UserState_v2 userState, long entryId)
        {
            // Go over and delete existing entry
            foreach (var _dateKey in userState.Entries.Keys)
            {
                // go over enteries of this date
                for (var inx = 0; inx < userState.Entries[_dateKey].Count; inx++)
                {
                    // get current entry
                    var _entry = userState.Entries[_dateKey][inx];

                    // if this entry is schedule
                    if (_entry is UserSchedule &&
                        // and it is the one we are looking for
                        (_entry as UserSchedule).Id == entryId)
                    {
                        // remove it
                        userState.Entries[_dateKey].Remove(_entry);
                        break;
                    }
                }
            }
        }
        #endregion

        #region public static void AddPenalty(UserState_v2 userState, DateTime dateInUserTimezone, IPenaltyInfo penaltyInfo)
        public static void AddPenalty(UserState_v2 userState, DateTime dateInUserTimezone, IPenaltyInfo penaltyInfo)
        {
            var date = dateInUserTimezone.Date;
            if (userState.Penalties.ContainsKey(date))
            {
                // add to existing list
                userState.Penalties[date].Add(penaltyInfo);
            }
            else
            {
                // create new list
                userState.Penalties.Add(date, new List<IPenaltyInfo>() { penaltyInfo });
            }
        }
        #endregion

        #region public static void AddPenalties(UserState_v2 userState, DateTime dateInUserTimezone, List<IPenaltyInfo> penaltiesInfo)
        public static void AddPenalties(UserState_v2 userState, DateTime dateInUserTimezone, List<IPenaltyInfo> penaltiesInfo)
        {
            // add penalty if list not null
            if(penaltiesInfo != null)
                penaltiesInfo.ForEach(penaltyInfo => AddPenalty(userState, dateInUserTimezone, penaltyInfo));
        }
        #endregion
    }
}