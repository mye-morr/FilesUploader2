using FilesUploader.Constants;
using FilesUploader.DAO;
using FilesUploader.Models.Goals;
using FilesUploader.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using static FilesUploader.Constants.EventConstants;

namespace FilesUploader.Commands
{
    /// <summary>
    /// Command for inserting planned/unplanned events in TblEvents
    /// If events are timed events, they will be in below syntax
    ///             event, t[timeInMins], category (optional)
    ///     Eg.     abc def, t[45]  <-- 45 minutes        
    /// Unplanned events are freeform events. Format for such events is as below:
    ///             event, amt, points
    ///     Eg.     abc def, 2      <-- Credit $2 to wallet
    ///             abc def, -3     <-- Debit $2 from wallet
    ///             abc def,,78     <-- 78 points
    ///             abc def,,-92    <-- -92 points
    /// </summary>
    public class InsertEventCommand : ISmsCommand
    {
        #region Possible types of this command
        public enum CommandTypes { TimedEvent, PlannedHabit, Errand,
                                   FailedPlannedHabit, FailedUnplannedEventAmt, FailedUnplannedEventPoints,
                                   NeverPlannedHabit, NeverUnplannedEventAmt, NeverUnplannedEventPoints,
                                   TaskAmt, TaskPoints }
        #endregion

        // Regular expression for this command
        #region REGEXes
        public const string TIMED_REGEX = @"[\w|\d|\s|,]*(t[\d]+)";
        public const string FAIL_PLANNED_REGEX = @"fail\s*([\w|\d]*)";
        public const string NEVER_PLANNED_REGEX = @"never\s*([\w|\d]*)";
        public const string FAIL_UNPLANNED_AMT_REGEX = @"fail\s*([\w|\d]*)[,]\s*(-{0,1}\d.*)";
        public const string FAIL_UNPLANNED_POINTS_REGEX = @"fail\s*([\w|\d]*),{2}\s*(-{0,1}\d+)";
        public const string NEVER_UNPLANNED_AMT_REGEX = @"never\s*([\w|\d]*)[,]\s*(-{0,1}\d.*)";
        public const string NEVER_UNPLANNED_POINTS_REGEX = @"never\s*([\w|\d]*),{2}\s*(-{0,1}\d+)";
        public const string TASK_REGEX_AMT_REGEX = @"([\w|\d|\s]+)[,]\s*(-{0,1}\d.*)";
        public const string TASK_REGEX_POINTS_REGEX = @"([\w|\d|\s]+),{2}\s*(-{0,1}\d+)";
        #endregion

        // placeholders
        private List<string> values;
        private string habitAcronym;
        private long amount;
        private int points;
        private readonly ILogger logger;
        private CommandTypes commandType;
        private string TAG = typeof(InsertEventCommand).Name;

        #region CTOR
        /// <summary>
        /// Construtor
        /// </summary>
        public InsertEventCommand(string command) : base(SmsCommands.InsertEvent)
        {
            logger = new Logger<InsertEventCommand>();
            this.tablename = TableEventsDAO.TBL_NAME;
            ParseCommandValues(command);
        }
        #endregion

        #region public void ParseCommandValues(string command)
        public void ParseCommandValues(string command)
        {
            Regex timedRegex = new Regex(TIMED_REGEX);
            Regex failPlannedRegex = new Regex(FAIL_PLANNED_REGEX);
            Regex neverPlannedRegex = new Regex(NEVER_PLANNED_REGEX);
            Regex failUnplannedAmtRegex = new Regex(FAIL_UNPLANNED_AMT_REGEX);
            Regex failUnplannedPointsRegex = new Regex(FAIL_UNPLANNED_POINTS_REGEX);
            Regex neverUnplannedAmtRegex = new Regex(NEVER_UNPLANNED_AMT_REGEX);
            Regex neverUnplannedPointsRegex = new Regex(NEVER_UNPLANNED_POINTS_REGEX);
            Regex taskAmtRegex = new Regex(TASK_REGEX_AMT_REGEX);
            Regex taskPointsRegex = new Regex(TASK_REGEX_POINTS_REGEX);

            // if this is a timed command
            if (timedRegex.IsMatch(command))
            {
                commandType = CommandTypes.TimedEvent;
                // remove 't'
                command = command.Replace(timedRegex.Match(command).Groups[1].Value, timedRegex.Match(command).Groups[1].Value.Substring(1));
                // split values as comma separated
                values = new List<string>(command.Trim().Split(','));
            }
            // if this is a failed unplanned event amount command
            else if (failUnplannedAmtRegex.IsMatch(command))
            {
                commandType = CommandTypes.FailedUnplannedEventAmt;
                this.habitAcronym = failUnplannedAmtRegex.Match(command).Groups[1].Value;
                this.amount = Utils.ToCents(Utils.ToDouble(failUnplannedAmtRegex.Match(command).Groups[2].Value).Value);
            }
            // if this is a failed unplanned event points command
            else if (failUnplannedPointsRegex.IsMatch(command))
            {
                commandType = CommandTypes.FailedUnplannedEventPoints;
                this.habitAcronym = failUnplannedPointsRegex.Match(command).Groups[1].Value;
                this.points = Utils.ToInt(failUnplannedPointsRegex.Match(command).Groups[2].Value);
            }
            // if this is a never unplanned event amount command
            else if (neverUnplannedAmtRegex.IsMatch(command))
            {
                commandType = CommandTypes.NeverUnplannedEventAmt;
                this.habitAcronym = neverUnplannedAmtRegex.Match(command).Groups[1].Value;
                this.amount = Utils.ToCents(Utils.ToDouble(neverUnplannedAmtRegex.Match(command).Groups[2].Value).Value);
            }
            // if this is a never unplanned event points command
            else if (neverUnplannedPointsRegex.IsMatch(command))
            {
                commandType = CommandTypes.NeverUnplannedEventPoints;
                this.habitAcronym = neverUnplannedPointsRegex.Match(command).Groups[1].Value;
                this.points = Utils.ToInt(neverUnplannedPointsRegex.Match(command).Groups[2].Value);
            }
            // if this is a fail planned event command
            else if (failPlannedRegex.IsMatch(command))
            {
                commandType = CommandTypes.FailedPlannedHabit;
                this.habitAcronym = failPlannedRegex.Match(command).Groups[1].Value;
            }
            // if this is a never planned event command
            else if (neverPlannedRegex.IsMatch(command))
            {
                commandType = CommandTypes.NeverPlannedHabit;
                this.habitAcronym = neverPlannedRegex.Match(command).Groups[1].Value;
            }
            // if this is a task amount uplanned event command
            else if (taskAmtRegex.IsMatch(command))
            {
                commandType = CommandTypes.TaskAmt;
                this.habitAcronym = taskAmtRegex.Match(command).Groups[1].Value;
                this.amount = Utils.ToCents(Utils.ToDouble(taskAmtRegex.Match(command).Groups[2].Value).Value);
            }
            // if this is a task points uplanned event command
            else if (taskPointsRegex.IsMatch(command))
            {
                commandType = CommandTypes.TaskPoints;
                this.habitAcronym = taskPointsRegex.Match(command).Groups[1].Value;
                this.points = Utils.ToInt(taskPointsRegex.Match(command).Groups[2].Value);
            }
            // otherwise it may be freeform text or saved habit
            else
            {
                // If this is a single word
                if(command.Split(' ').Length == 1)
                {
                    // it is a potentially a saved habit
                    commandType = CommandTypes.PlannedHabit;
                    this.habitAcronym = command.Trim();
                }
                else
                {
                    // otherwise it is a Errand
                    commandType = CommandTypes.Errand;
                    this.habitAcronym = command.Trim();
                }
            }
        }
        #endregion

        #region public override Dictionary<string, object> GetCommandParams(...)
        // Gets command parameters for debugging
        public override Dictionary<string, object> GetCommandParams(DAO.DAO dao) { throw new NotImplementedException(); }
        public override Dictionary<string, object> GetCommandParams(List<DAO.DAO> daos)
        {
            Dictionary<string, object> commandParams = new Dictionary<string, object>();

            try
            {
                // placeholder for value to return
                string returnValue = null;

                // get DAOs
                #region DAOs
                UserTablesDAO userTablesDAO = daos[0] as UserTablesDAO;
                TableGoalsDAO tableGoalsDAO = daos[1] as TableGoalsDAO;
                TableEventsDAO tableEventsDAO = daos[2] as TableEventsDAO;
                TableUsersWalletDAO tableUsersWalletDAO = daos[3] as TableUsersWalletDAO;
                TableHabitsDAO tableHabitsDAO = daos[4] as TableHabitsDAO;
                TableUserTimezoneDAO tableUserTimezoneDAO = daos[5] as TableUserTimezoneDAO;
                #endregion

                // get timezone of user
                var userTimezone = tableUserTimezoneDAO.Select(userId);

                commandParams.Add("type", commandType);

                // process on the basis of type of command
                switch (commandType)
                {
                    case CommandTypes.TimedEvent:
                        {
                            // add values
                            for (int i = 0; i < values.Count; i++)
                                commandParams.Add($"value[{i}]", values[i]);
                            commandParams.Add("response", null);
                            
                            break;
                        }

                    case CommandTypes.FailedUnplannedEventAmt:
                        {
                            commandParams.Add("habitAcronym", habitAcronym);
                            commandParams.Add("amount", Utils.ToDollar(amount));

                            if (amount < 0)
                            {
                                // return info about charge
                                commandParams.Add("response", String.Format(Strings.SmsOutboundChargeWallet, Utils.ToDollar(Math.Abs(amount)), habitAcronym));
                            }
                            else
                            {
                                // no info to be returned about credit
                                commandParams.Add("response", null);
                            }

                            break;
                        }

                    case CommandTypes.FailedUnplannedEventPoints:
                        {
                            commandParams.Add("habitAcronym", habitAcronym);
                            commandParams.Add("points", points);
                            commandParams.Add("response", null);

                            break;
                        }

                    case CommandTypes.NeverUnplannedEventAmt:
                        {
                            commandParams.Add("habitAcronym", habitAcronym);
                            commandParams.Add("amount", Utils.ToDollar(amount));

                            if (amount < 0)
                            {
                                // return info about charge
                                commandParams.Add("response", String.Format(Strings.SmsOutboundChargeWallet, Utils.ToDollar(Math.Abs(amount)), habitAcronym));
                            }
                            else
                            {
                                // no info to be returned about credit
                                commandParams.Add("response", null);
                            }

                            break;
                        }

                    case CommandTypes.NeverUnplannedEventPoints:
                        {
                            commandParams.Add("habitAcronym", habitAcronym);
                            commandParams.Add("points", points);
                            commandParams.Add("response", null);
                            break;
                        }

                    case CommandTypes.TaskAmt:
                        {

                            commandParams.Add("habitAcronym", habitAcronym);
                            commandParams.Add("amount", Utils.ToDollar(amount));

                            if (amount < 0)
                            {
                                // return info about charge
                                commandParams.Add("response", String.Format(Strings.SmsOutboundChargeWallet, Utils.ToDollar(Math.Abs(amount)), habitAcronym));
                            }
                            else
                            {
                                // no info to be returned about credit
                                commandParams.Add("response", null);
                            }

                            break;
                        }

                    case CommandTypes.TaskPoints:
                        {

                            commandParams.Add("habitAcronym", habitAcronym);
                            commandParams.Add("points", points);
                            commandParams.Add("response", null);

                            break;
                        }

                    default:
                        {
                            // if this is a saved habit
                            if (commandType == CommandTypes.PlannedHabit ||
                                commandType == CommandTypes.FailedPlannedHabit ||
                                commandType == CommandTypes.NeverPlannedHabit)
                            {
                                // search for a habit in database
                                var habitData = tableHabitsDAO.SelectByUserIdAcronym(userId, habitAcronym);

                                // if we didn't get anything
                                if (habitData == null)
                                {
                                    // if this is not a planned habit
                                    if (commandType != CommandTypes.PlannedHabit)
                                    {
                                        commandParams.Add("habitAcronym", habitAcronym);
                                        commandParams.Add("response", String.Format(Strings.SmsOutboundHabitNotFound, habitAcronym));
                                    }
                                    else
                                    {
                                        // this might be an (one-word) errand that user is informing us that he did
                                        // so set command type as errand
                                        commandType = CommandTypes.Errand;
                                        commandParams["type"] = commandType;
                                    }
                                }
                                else
                                {
                                    // get points for the habit
                                    var habitPlusPoints = Utils.ToInt(habitData[0][TableHabitsDAO.TBL_COL_PLUSPOINTS]);

                                    // decide based on type
                                    switch (commandType)
                                    {
                                        case CommandTypes.PlannedHabit: {

                                                commandParams.Add("habitAcronym", habitAcronym);
                                                commandParams.Add("points", habitPlusPoints);
                                                commandParams.Add("response", null);
                                                break; 
                                            }
                                        case CommandTypes.FailedPlannedHabit: {

                                                commandParams.Add("habitAcronym", habitAcronym);
                                                commandParams.Add("response", Strings.SmsOutboundHabitFailNotSupported);
                                                break; 
                                            }
                                        case CommandTypes.NeverPlannedHabit: {

                                                commandParams.Add("habitAcronym", habitAcronym);
                                                commandParams.Add("points", habitPlusPoints);
                                                commandParams.Add("response", null);
                                                break; 
                                            }
                                    }

                                }
                            }

                            // if command type is errand
                            if (commandType == CommandTypes.Errand)
                            {
                                var eventType = EventTypes.Unplanned;   // holds type if event
                                var eventProcessed = false;             // this decides if event should be stored

                                // find if user has any daily errands
                                var errands = tableGoalsDAO.Select(userId,
                                                GoalTypes.Daily,
                                                DateTimeUtilities.GetCurrentWeekStart(),
                                                new List<GoalCategories>() { GoalCategories.Errand, GoalCategories.Timed },
                                                goalTxt: habitAcronym);

                                // if we got any daily errand goal for this errand
                                if (errands != null)
                                {
                                    // get category for errand
                                    var errandCategory = (GoalCategories)Enum.Parse(typeof(GoalCategories), errands[0][TableGoalsDAO.TBL_COL_CATEGORY]);
                                    // get penalty and step reward for the goal
                                    var penalty = Utils.ToLong(errands[0][TableGoalsDAO.TBL_COL_PENALTY]);
                                    var stepReward = Utils.ToLong(errands[0][TableGoalsDAO.TBL_COL_STEP_REWARD]);
                                    
                                    // set type as category
                                    commandParams["type"] = errandCategory;

                                    switch(errandCategory)
                                    {
                                        case GoalCategories.Errand:
                                            {
                                                // since this errand found, so it is planned
                                                eventType = EventTypes.Planned;

                                                // query database to find this errand entry for today
                                                var errandToday = tableEventsDAO.SelectAll(userId, DateTime.UtcNow, habitAcronym);

                                                var errandGoalCommittedMinCount = Utils.ToInt(errands[0][TableGoalsDAO.TBL_COL_DURATION]);
                                                var errandGoalCommittedMaxCount = Utils.ToInt(errands[0][TableGoalsDAO.TBL_COL_MAX_DURATION]);
                                                var errandSoFarInADay = errandToday != null ? errandToday?.Count : 0;
                                                var minTimesRemaining = errandGoalCommittedMinCount - errandSoFarInADay - 1;
                                                var maxTimesRemaning = errandGoalCommittedMaxCount - errandSoFarInADay - 1;

                                                // if errand is remaining at min count
                                                if (minTimesRemaining > 0)
                                                {
                                                    // send reply
                                                    returnValue = String.Format(Strings.SmsOutboundEventInsertErrandRemaining, minTimesRemaining);
                                                }
                                                // user has completed even the max count
                                                else if (maxTimesRemaning == 0)
                                                {
                                                    // this means user ahs achieved the maximum times as well
                                                    // so goal is achieved
                                                    returnValue = Strings.SmsOutboundEventInsertErrandAchieved;
                                                }
                                                // user has completed max count and is still pursuing the goal
                                                else if(maxTimesRemaning <= 0)
                                                {
                                                    // inform to user has he has already achieved the goal
                                                    returnValue = Strings.SmsOutboundEventInsertErrandAlreadyAchieved;
                                                }
                                                // user just completed min count
                                                else if (minTimesRemaining == 0)
                                                {
                                                    // send reply
                                                    returnValue = String.Format(Strings.SmsOutboundEventInsertErrandMinAchieved, maxTimesRemaning);
                                                }
                                                // user has crossed min count and moving near to max count
                                                else
                                                {
                                                    // send reply
                                                    returnValue = String.Format(Strings.SmsOutboundEventInsertErrandRemaining, maxTimesRemaning);
                                                }

                                                // since we decided on the event
                                                eventProcessed = true;
                                                break;
                                            }

                                        case GoalCategories.Timed:
                                            {
                                                // as this is timed event
                                                eventType = EventTypes.Timed;

                                                // get secs from midnight
                                                var secsFromMidnight = Utils.ToInt(errands[0][TableGoalsDAO.TBL_COL_DURATION]);
                                                var goalDeadlineUserTimezone = DateTimeUtilities.GetDateTime(DateTime.UtcNow, userTimezone)
                                                                                .ToDateTime().Date
                                                                                .AddSeconds(secsFromMidnight);

                                                var timeUserTimezone = DateTimeUtilities.GetDateTime(DateTime.UtcNow, userTimezone).ToDateTime();

                                                // if deadline is less than now, 
                                                // means deadline passed
                                                if (goalDeadlineUserTimezone < timeUserTimezone)
                                                {
                                                    // respond that we can't credit
                                                    // return user information about passed time
                                                    returnValue = String.Format(Strings.SmsOutboundGoalTimedOut, habitAcronym);
                                                }
                                                else
                                                {
                                                    // respond with Kudos
                                                    returnValue = Strings.SmsOutboundEventInsertErrandAchieved;
                                                }

                                                // since we decided on the event
                                                eventProcessed = true;
                                                break;
                                            }
                                    }
                                }

                                // A errand may be set for daily as well as weeky
                                // hence if we didn't reach to conclusion above, then 
                                // query weekly data
                                if (!eventProcessed)
                                {
                                    // query if we have any weekly errand goal for this errand
                                    errands = tableGoalsDAO.Select(userId,
                                                GoalTypes.Weekly,
                                                DateTimeUtilities.GetCurrentWeekStart(),
                                                GoalCategories.Errand,
                                                goalTxt: habitAcronym);

                                    // if we got any goal for week for this errand
                                    if (errands != null)
                                    {
                                        // since we couldn find it
                                        eventType = EventTypes.Planned;

                                        // get penalty for the goal
                                        var penalty = Utils.ToLong(errands[0][TableGoalsDAO.TBL_COL_PENALTY]);

                                        // get week start / end
                                        var weekStart = DateTimeUtilities.GetCurrentWeekStart();
                                        var weekEnd = DateTimeUtilities.GetEndofTheWeek(weekStart);

                                        // query database to find this errand entry for this week
                                        var errandWeekly = tableEventsDAO.SelectAll(userId, weekStart, weekEnd, habitAcronym);

                                        var errandGoalCommittedCount = Utils.ToInt(errands[0][TableGoalsDAO.TBL_COL_DURATION]);
                                        var errandSoFarInADay = errandWeekly != null ? errandWeekly?.Count : 0;
                                        var timesRemaining = (errandGoalCommittedCount - errandSoFarInADay) - 1;

                                        // if errand is remaining
                                        if (timesRemaining > 0)
                                        {
                                            // send reply
                                            returnValue = String.Format(Strings.SmsOutboundEventInsertErrandRemaining, timesRemaining);
                                        }
                                        else
                                        {
                                            // send reply
                                            returnValue = Strings.SmsOutboundEventInsertErrandAchieved;
                                        }

                                        // since we decide on this tat it is not found
                                        eventProcessed = true;
                                    }
                                    else
                                    {
                                        // since we couldn not find it stored
                                        eventType = EventTypes.Unplanned;
                                        // since we decide on this tat it is not found
                                        eventProcessed = true;
                                        returnValue = null;
                                    }
                                }

                                commandParams.Add("eventType", eventType);
                                commandParams.Add("errand", habitAcronym);
                                commandParams.Add("response", returnValue);
                            }
                            break;
                        }
                }
            }
            catch (Exception e)
            {
                commandParams.Add("response", e.Message);
            }

            return commandParams;
        }
        #endregion

        #region public override string Execute(...)
        public override string Execute(List<DAO.DAO> daos)
        {
            // placeholder for value to return
            string returnValue = null;

            // get DAOs
            #region DAOs
            UserTablesDAO userTablesDAO             = daos[0] as UserTablesDAO;
            TableGoalsDAO tableGoalsDAO             = daos[1] as TableGoalsDAO;
            TableEventsDAO tableEventsDAO           = daos[2] as TableEventsDAO;
            TableUsersWalletDAO tableUsersWalletDAO = daos[3] as TableUsersWalletDAO;
            TableHabitsDAO tableHabitsDAO           = daos[4] as TableHabitsDAO;
            TableUserTimezoneDAO tableUserTimezoneDAO = daos[5] as TableUserTimezoneDAO;
            TableUsersStateDAO tableUsersStateDAO = daos[6] as TableUsersStateDAO;
            #endregion

            // get timezone of user
            var userTimezone = tableUserTimezoneDAO.Select(userId);

            // process on the basis of type of command
            switch (commandType)
            {
                case CommandTypes.TimedEvent: {

                        // process via handler
                        returnValue = ProcessTimedEvent(userTablesDAO, tableUsersStateDAO, userTimezone, userId, tablename, values);

                        break;
                    }

                case CommandTypes.FailedUnplannedEventAmt: {

                        // process via handler
                        returnValue = ProcessFailedUnplannedEventWithAmount(tableEventsDAO, tableUsersWalletDAO, tableUsersStateDAO, userTimezone,
                                                                            userId, habitAcronym, amount);

                        break;
                    }

                case CommandTypes.FailedUnplannedEventPoints: {

                        // process via handler
                        returnValue = ProcessFailedUnplannedEventWithPoints(tableEventsDAO, tableUsersStateDAO, userTimezone,
                                                                            userId, habitAcronym, points);

                        break;
                    }

                case CommandTypes.NeverUnplannedEventAmt: {

                        // process via handler
                        returnValue = ProcessNeverUnplannedEventWithAmount(tableEventsDAO, tableUsersWalletDAO, tableUsersStateDAO, userTimezone,
                                                                            userId, habitAcronym, amount);

                        break;
                    }

                case CommandTypes.NeverUnplannedEventPoints: {

                        // process via handler
                        returnValue = ProcessNeverUnplannedEventWithPoints(tableEventsDAO, tableUsersStateDAO, userTimezone, userId, habitAcronym, points);

                        break;
                    }

                case CommandTypes.TaskAmt:
                    {
                        // process via handler
                        returnValue = ProcessTaskAmt(tableEventsDAO, tableUsersWalletDAO, tableUsersStateDAO, userTimezone,
                                                      userId, habitAcronym, amount);
                        break;
                    }

                case CommandTypes.TaskPoints:
                    {
                        // process via handler
                        returnValue = ProcessTaskPoints(tableEventsDAO, tableGoalsDAO, tableUsersStateDAO, userTimezone,
                                                         userId, habitAcronym, points);
                        break;
                    }

                default:
                    {
                        // if this is a saved habit
                        if(commandType == CommandTypes.PlannedHabit || 
                            commandType == CommandTypes.FailedPlannedHabit ||
                            commandType == CommandTypes.NeverPlannedHabit)
                        {
                            // search for a habit in database
                            var habitData = tableHabitsDAO.SelectByUserIdAcronym(userId, habitAcronym);
                            
                            // if we didn't get anything
                            if(habitData == null)
                            {
                                // if this is not a planned habit
                                if (commandType != CommandTypes.PlannedHabit)
                                {
                                    // respond with error to user
                                    returnValue = String.Format(Strings.SmsOutboundHabitNotFound, habitAcronym);

                                    // log it
                                    logger.Debug(TAG, $"Could not find habitAcronym={habitAcronym}.");
                                }
                                else
                                {
                                    // this might be an (one-word) errand that user is informing us that he did
                                    // so set command type as errand
                                    commandType = CommandTypes.Errand;

                                    // log it
                                    logger.Debug(TAG, $"Could not find habitAcronym={habitAcronym}, will check for Errand.");
                                }
                            }
                            else
                            {
                                // get points for the habit
                                var habitPlusPoints = Utils.ToInt(habitData[0][TableHabitsDAO.TBL_COL_PLUSPOINTS]);
                                // get category for the habit
                                var habitCategory = habitData[0][TableHabitsDAO.TBL_COL_CATEGORY];

                                // log it
                                logger.Debug(TAG, $"Found points for habitAcronym={habitAcronym} plus={habitPlusPoints}");

                                // decide based on type
                                switch(commandType)
                                {
                                    case CommandTypes.PlannedHabit: { returnValue = ProcessPlannedHabit(tableEventsDAO, tableUsersStateDAO, userTimezone, userId, habitAcronym, habitPlusPoints, habitCategory); break; }
                                    case CommandTypes.FailedPlannedHabit: { returnValue = Strings.SmsOutboundHabitFailNotSupported; break; }
                                    case CommandTypes.NeverPlannedHabit: { returnValue = ProcessNeverPlannedHabit(tableEventsDAO, tableUsersStateDAO, userTimezone, userId, habitAcronym, habitPlusPoints, habitCategory); break; }
                                }
                                
                            }
                        }

                        // if command type is errand
                        if(commandType == CommandTypes.Errand)
                        {
                            // process via handler
                            returnValue = ProcessErrand(tableGoalsDAO, tableEventsDAO, tableUsersWalletDAO, tableUsersStateDAO,
                                                            userTimezone, userId, habitAcronym);
                        }
                        break;
                    }
            }

            // return what we found
            return returnValue;
        }

        public override string Execute(DAO.DAO dao)
        {
            // If we have a valid table name 
            if (!string.IsNullOrEmpty(tablename) &&
                // and values
                (values != null && values.Count > 0))
            {
                // insert in database
                var rowsInserted = DbUtils.Insert(dao as UserTablesDAO, userId, EventTypes.Timed, tablename, values);

                // If row could not be inserted
                if (rowsInserted != 1)
                {
                    // then set appropriate code
                    // "Error: Failed to insert row"
                    throw new Exception(UIConstants.SMS_ERRORS[3]);
                }
            }

            return null;
        }
        #endregion

        protected string ProcessTimedEvent(UserTablesDAO userTablesDAO, TableUsersStateDAO tableUsersStateDAO, string userTimezone, long userId, string tablename, List<string> values)
        {
            // insert using util
            DbUtils.Insert(userTablesDAO, userId, EventTypes.Timed, tablename, values);

            // update user state
            UserStateUtilities.UpdateUserState(tableUsersStateDAO, userId, DateTimeUtilities.GetCurrentWeekStart(), userTimezone, 
                                                values.ToArray<string>());

            // insert log
            logger.Debug(TAG, $"Inserted event={EventTypes.Timed} with values={Utils.ToString(values)}");

            return null;
        }

        protected string ProcessFailedUnplannedEventWithAmount(TableEventsDAO tableEventsDAO, TableUsersWalletDAO tableUsersWalletDAO, TableUsersStateDAO tableUsersStateDAO, string userTimezone,
                                                                long userId, string habitAcronym, long amount)
        {
            // insert the event
            tableEventsDAO.Insert(userId, habitAcronym, EventTypes.Unplanned, amount);

            // Charge in wallet
            tableUsersWalletDAO.Insert(userId, habitAcronym, amount);

            // update event in user state
            UserStateUtilities.UpdateUserState(tableUsersStateDAO, userId, DateTimeUtilities.GetCurrentWeekStart(),
                                               userTimezone,
                                               habitAcronym, EventTypes.Unplanned, amount);

            // insert log
            logger.Debug(TAG, $"Inserted event={EventTypes.Unplanned} {habitAcronym} with amount={amount}");

            if (amount < 0)
            {
                // return info about charge
                return String.Format(Strings.SmsOutboundChargeWallet, Utils.ToDollar(Math.Abs(amount)), habitAcronym);
            }
            else
            {
                // no info to be returned about credit
                return null;
            }
        }

        protected string ProcessFailedUnplannedEventWithPoints(TableEventsDAO tableEventsDAO, TableUsersStateDAO tableUsersStateDAO, string userTimezone,
                                                                long userId, string habitAcronym, int points)
        {
            // insert the event
            tableEventsDAO.Insert(userId, habitAcronym, EventTypes.Unplanned, points);

            // update event in user state
            UserStateUtilities.UpdateUserState(tableUsersStateDAO, userId, DateTimeUtilities.GetCurrentWeekStart(),
                                               userTimezone,
                                               habitAcronym, EventTypes.Unplanned, points);

            // insert log
            logger.Debug(TAG, $"Inserted event={EventTypes.Unplanned} {habitAcronym} with points={points}");
            
            return null;
        }

        protected string ProcessNeverUnplannedEventWithAmount(TableEventsDAO tableEventsDAO, TableUsersWalletDAO tableUsersWalletDAO, TableUsersStateDAO tableUsersStateDAO, string userTimezone,
                                                                long userId, string habitAcronym, long amount)
        {
            // insert the event
            tableEventsDAO.Insert(userId, habitAcronym, EventTypes.Unplanned, amount);

            // Credit in wallet
            tableUsersWalletDAO.Insert(userId, habitAcronym, amount);

            // update event in user state
            UserStateUtilities.UpdateUserState(tableUsersStateDAO, userId, DateTimeUtilities.GetCurrentWeekStart(),
                                               userTimezone,
                                               habitAcronym, EventTypes.Unplanned, amount);

            // insert log
            logger.Debug(TAG, $"Inserted event={EventTypes.Unplanned} {habitAcronym} with amount={amount}");

            if (amount < 0)
            {
                // return info about charge
                return String.Format(Strings.SmsOutboundChargeWallet, Utils.ToDollar(Math.Abs(amount)), habitAcronym);
            }
            else
            {
                // no info to be returned about credit
                return null;
            }
        }

        protected string ProcessNeverUnplannedEventWithPoints(TableEventsDAO tableEventsDAO, TableUsersStateDAO tableUsersStateDAO, string userTimezone,
                                                                long userId, string habitAcronym, int points)
        {
            // insert the event
            tableEventsDAO.Insert(userId, habitAcronym, EventTypes.Unplanned, points);

            // update event in user state
            UserStateUtilities.UpdateUserState(tableUsersStateDAO, userId, DateTimeUtilities.GetCurrentWeekStart(),
                                               userTimezone,
                                               habitAcronym, EventTypes.Unplanned, points);

            // insert log
            logger.Debug(TAG, $"Inserted event={EventTypes.Unplanned} {habitAcronym} with points={points}");

            // return nothing
            return null;
        }

        protected string ProcessPlannedHabit(TableEventsDAO tableEventsDAO, TableUsersStateDAO tableUsersStateDAO, string userTimezone,
                                              long userId, string habitAcronym, int points, string habitCategory)
        {
            // insert the event
            tableEventsDAO.Insert(userId, habitAcronym, EventTypes.Habit, points, habitCategory);

            // update event in user state
            UserStateUtilities.UpdateUserState(tableUsersStateDAO, userId, DateTimeUtilities.GetCurrentWeekStart(),
                                               userTimezone,
                                               habitAcronym, EventTypes.Habit, points, habitCategory);

            // insert log
            logger.Debug(TAG, $"Inserted event=Planned|{EventTypes.Habit} {habitAcronym} with points={points}");

            return null;
        }

        protected string ProcessFailedPlannedHabit(TableEventsDAO tableEventsDAO, TableUsersStateDAO tableUsersStateDAO, string userTimezone,
                                                    long userId, string habitAcronym, int points)
        {
            // insert negative points
            points = -points;

            // insert the event
            tableEventsDAO.Insert(userId, habitAcronym, EventTypes.Habit, points);

            // update event in user state
            UserStateUtilities.UpdateUserState(tableUsersStateDAO, userId, DateTimeUtilities.GetCurrentWeekStart(),
                                               userTimezone,
                                               habitAcronym, EventTypes.Habit, points);

            // insert log
            logger.Debug(TAG, $"Inserted event=Planned|{EventTypes.Habit} {habitAcronym} with points={points}");

            return null;
        }

        protected string ProcessNeverPlannedHabit(TableEventsDAO tableEventsDAO, TableUsersStateDAO tableUsersStateDAO, string userTimezone,
                                                    long userId, string habitAcronym, int points, string habitCategory)
        {
            // insert the event
            tableEventsDAO.Insert(userId, habitAcronym, EventTypes.Habit, points, habitCategory);

            // update event in user state
            UserStateUtilities.UpdateUserState(tableUsersStateDAO, userId, DateTimeUtilities.GetCurrentWeekStart(),
                                               userTimezone,
                                               habitAcronym, EventTypes.Habit, points, habitCategory);

            // insert log
            logger.Debug(TAG, $"Inserted event={EventTypes.Habit} {habitAcronym} with points={points}");

            return null;
        }

        protected string ProcessTaskAmt(TableEventsDAO tableEventsDAO, TableUsersWalletDAO tableUsersWalletDAO, TableUsersStateDAO tableUsersStateDAO, string userTimezone,
                                        long userId, string habitAcronym, long amount)
        {

            // insert the event
            tableEventsDAO.Insert(userId, habitAcronym, EventTypes.Unplanned, amount);

            // Credit in wallet
            tableUsersWalletDAO.Insert(userId, habitAcronym, amount);

            // update event in user state
            UserStateUtilities.UpdateUserState(tableUsersStateDAO, userId, DateTimeUtilities.GetCurrentWeekStart(),
                                               userTimezone,
                                               habitAcronym, EventTypes.Unplanned, amount);

            // insert log
            logger.Debug(TAG, $"Inserted event={EventTypes.Unplanned} {habitAcronym} with amount={amount}");

            if (amount > 0)
            {
                // return user information about the credit
                return null;
            }
            else
            {
                // return user informatino about charge
                return String.Format(Strings.SmsOutboundChargeWallet, Utils.ToDollar(Math.Abs(amount)), habitAcronym);
            }
        }

        protected string ProcessTaskPoints(TableEventsDAO tableEventsDAO, TableGoalsDAO tableGoalsDAO, TableUsersStateDAO tableUsersStateDAO, string userTimezone,
                                           long userId, string habitAcronym, int points)
        {

            // insert the event
            tableEventsDAO.Insert(userId, habitAcronym, EventTypes.Unplanned, points);

            // update event in user state
            UserStateUtilities.UpdateUserState(tableUsersStateDAO, userId, DateTimeUtilities.GetCurrentWeekStart(),
                                               userTimezone,
                                               habitAcronym, EventTypes.Unplanned, points);

            // insert log
            logger.Debug(TAG, $"Inserted event={EventTypes.Unplanned} {habitAcronym} with points={points}");
            return null;
        }

        protected string ProcessErrand(TableGoalsDAO tableGoalsDAO, TableEventsDAO tableEventsDAO, TableUsersWalletDAO tableUsersWalletDAO, TableUsersStateDAO tableUsersStateDAO,
                                        string userTimezone, long userId, string habitAcronym)
        {
            string returnValue = null;              // return SMS to the user
            var eventType = EventTypes.Unplanned;   // holds type if event
            var eventProcessed = false;             // this decides if event should be stored

            // assume no amount
            amount = -1;

            // find if user has any daily errands
            var errands = tableGoalsDAO.Select(userId,
                                                GoalTypes.Daily,
                                                DateTimeUtilities.GetCurrentWeekStart(),
                                                new List<GoalCategories>() { GoalCategories.Errand, GoalCategories.Timed },
                                                goalTxt: habitAcronym);

            // if we got any daily errand goal for this errand
            if (errands?.Count > 0)
            {
                // get category for errand
                var errandCategory = (GoalCategories)Enum.Parse(typeof(GoalCategories), errands[0][TableGoalsDAO.TBL_COL_CATEGORY]);
                // get penalty and step reward for the goal
                var penalty = Utils.ToLong(errands[0][TableGoalsDAO.TBL_COL_PENALTY]);
                var stepReward = Utils.ToLong(errands[0][TableGoalsDAO.TBL_COL_STEP_REWARD]);

                // decide based on goal category
                switch (errandCategory)
                {
                    // which can be errand
                    case GoalCategories.Errand:
                        {
                            // since this errand found, so it is planned
                            eventType = EventTypes.Planned;

                            // query database to find this errand entry for today
                            var errandToday = tableEventsDAO.SelectAll(userId, DateTime.UtcNow, habitAcronym);

                            var errandGoalCommittedMinCount = Utils.ToInt(errands[0][TableGoalsDAO.TBL_COL_DURATION]);
                            var errandGoalCommittedMaxCount = Utils.ToInt(errands[0][TableGoalsDAO.TBL_COL_MAX_DURATION]);
                            int errandSoFarInADay = errandToday != null ? errandToday.Count : 0;
                            var minTimesRemaining = errandGoalCommittedMinCount - errandSoFarInADay - 1;
                            var maxTimesRemaning = errandGoalCommittedMaxCount - errandSoFarInADay - 1;

                            // as long as steps are within range, credit the step amount
                            if (errandSoFarInADay < errandGoalCommittedMaxCount)
                            {
                                // set amount as step reward
                                amount = stepReward;

                                // since a step has been completed, credit wallet with step reward
                                tableUsersWalletDAO.Insert(userId, habitAcronym, stepReward);
                            }

                            // if errand is remaining at min count
                            if (minTimesRemaining > 0)
                            {
                                // send reply
                                returnValue = String.Format(Strings.SmsOutboundEventInsertErrandRemaining, minTimesRemaining);
                                logger.Debug(typeof(InsertEventCommand).Name, $"Sending response={returnValue} as found daily errand");
                            }
                            // user has completed even the max count
                            else if (maxTimesRemaning == 0)
                            {
                                // this means user ahs achieved the maximum times as well
                                // so goal is achieved
                                returnValue = Strings.SmsOutboundEventInsertErrandAchieved;
                                logger.Debug(typeof(InsertEventCommand).Name, $"Sending response={returnValue} as found daily errand");
                            }
                            // user has completed max count and is still pursuing the goal
                            else if (maxTimesRemaning <= 0)
                            {
                                // inform to user has he has already achieved the goal
                                returnValue = Strings.SmsOutboundEventInsertErrandAlreadyAchieved;
                                logger.Debug(typeof(InsertEventCommand).Name, $"Sending response={returnValue} as found daily errand");
                            }
                            // user just completed min count
                            else if (minTimesRemaining == 0)
                            {
                                // send reply
                                returnValue = String.Format(Strings.SmsOutboundEventInsertErrandMinAchieved, maxTimesRemaning);
                                logger.Debug(typeof(InsertEventCommand).Name, $"Sending response={returnValue} as found daily errand");
                            }
                            // user has crossed min count and moving near to max count
                            else
                            {
                                // send reply
                                returnValue = String.Format(Strings.SmsOutboundEventInsertErrandRemaining, maxTimesRemaning);
                                logger.Debug(typeof(InsertEventCommand).Name, $"Sending response={returnValue} as found daily errand");
                            }

                            // since we deicded on the event
                            eventProcessed = true;
                            break;
                        }

                    // or can be a timed goal
                    case GoalCategories.Timed:
                        {
                            // as this is timed event
                            eventType = EventTypes.Timed;

                            // get secs from midnight
                            var secsFromMidnight = Utils.ToInt(errands[0][TableGoalsDAO.TBL_COL_DURATION]);
                            var goalDeadlineUserTimezone = DateTimeUtilities.GetDateTime(DateTime.UtcNow, userTimezone)
                                                            .ToDateTime().Date
                                                            .AddSeconds(secsFromMidnight);

                            var timeUserTimezone = DateTimeUtilities.GetDateTime(DateTime.UtcNow, userTimezone).ToDateTime();

                            logger.Debug(TAG, $"Event={habitAcronym} goalDeadlineUserTimezone={goalDeadlineUserTimezone} while timeUserTimezone={timeUserTimezone}");

                            // if deadline is less than now, 
                            // means deadline passed
                            if (goalDeadlineUserTimezone < timeUserTimezone)
                            {
                                // respond that we can't credit
                                // insert log
                                logger.Debug(TAG, $"Event={habitAcronym} not credited as it timed out");

                                // return user information about passed time
                                returnValue = String.Format(Strings.SmsOutboundGoalTimedOut, habitAcronym);
                            }
                            else
                            {
                                // set amount as penalty
                                amount = penalty;

                                // Credit in wallet with penalty amount
                                tableUsersWalletDAO.Insert(userId, habitAcronym, penalty);

                                // insert log
                                logger.Debug(TAG, $"Credited for timedGoal={habitAcronym} with amount={penalty} cents");

                                // respond with Kudos
                                returnValue = Strings.SmsOutboundEventInsertErrandAchieved;
                            }

                            // since we decided on the event
                            eventProcessed = true;

                            break;
                        }
                }
            }

            // A errand may be set for daily as well as weeky
            // hence if we didn't reach to conclusion above, then 
            // query weekly data
            // this means we could not yet decide on the event
            if (!eventProcessed)
            {
                // query if we have any weekly errand goal for this errand
                errands = tableGoalsDAO.Select(userId,
                            GoalTypes.Weekly,
                            DateTimeUtilities.GetCurrentWeekStart(),
                            GoalCategories.Errand,
                            goalTxt: habitAcronym);

                // if we got any goal for week for this errand
                if (errands?.Count > 0)
                {
                    // since it is found to be stored
                    eventType = EventTypes.Planned;

                    // get penalty for the goal
                    var penalty = Utils.ToLong(errands[0][TableGoalsDAO.TBL_COL_PENALTY]);

                    // get week start / end
                    var weekStart = DateTimeUtilities.GetCurrentWeekStart();
                    var weekEnd = DateTimeUtilities.GetEndofTheWeek(weekStart);

                    // query database to find this errand entry for this week
                    var errandWeekly = tableEventsDAO.SelectAll(userId, weekStart, weekEnd, habitAcronym);

                    var errandGoalCommittedCount = Utils.ToInt(errands[0][TableGoalsDAO.TBL_COL_DURATION]);
                    int errandSoFarInADay = errandWeekly != null ? errandWeekly.Count : 0;
                    var timesRemaining = errandGoalCommittedCount - errandSoFarInADay - 1;

                    // if errand is remaining
                    if (timesRemaining > 0)
                    {
                        // send reply
                        returnValue = String.Format(Strings.SmsOutboundEventInsertErrandRemaining, timesRemaining);
                        logger.Debug(typeof(InsertEventCommand).Name, $"Sending response={returnValue} as found weekly errand");
                    }
                    else
                    {
                        // set amount as penalty
                        amount = penalty;

                        // Credit in wallet with penalty amount
                        tableUsersWalletDAO.Insert(userId, habitAcronym, penalty);

                        // send reply
                        returnValue = Strings.SmsOutboundEventInsertErrandAchieved;
                        logger.Debug(typeof(InsertEventCommand).Name, $"Sending response={returnValue} as found daily errand");
                    }

                    // since we decide on this
                    eventProcessed = true;
                }
                else
                {
                    // since we couldn not find it stored
                    eventType = EventTypes.Unplanned;
                    // since we decide on this tat it is not found
                    eventProcessed = true;
                }
            }

            // if event was processed
            if (eventProcessed)
            {
                // insert the event with amount if we got one
                if (amount > 0)
                {
                    tableEventsDAO.Insert(userId, habitAcronym, eventType, amount);

                    // update user state
                    UserStateUtilities.UpdateUserState(tableUsersStateDAO, userId, DateTimeUtilities.GetCurrentWeekStart(), userTimezone,
                                                        habitAcronym, eventType, amount);

                }
                // otherwise without it 
                else { 
                    tableEventsDAO.Insert(userId, habitAcronym, eventType);

                    // update user state
                    UserStateUtilities.UpdateUserState(tableUsersStateDAO, userId, DateTimeUtilities.GetCurrentWeekStart(), userTimezone,
                                                        habitAcronym, eventType);
                }
            }

            // respond to user
            return returnValue;
        }
    }
}