using FilesUploader.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using FilesUploader.DAO;
using FilesUploader.Handlers;

namespace FilesUploader.Commands
{
    /// <summary>
    /// Command to know the progress
    /// Syntax: progress
    /// Reply: User's current amount and points values for the day
    /// </summary>
    public class ProgressCommand : ISmsCommand
    {
        // reference to DAOs
        private readonly TablePenaltiesDAO tablePenaltiesDAO;
        private readonly TableScheduleDAO tableScheduleDAO;
        private readonly TableGoalsDAO tableGoalsDAO;
        private readonly TableHabitsDAO tableHabitsDAO;
        private readonly TableGoalsMetaDAO tableGoalsMetaDAO;
        private readonly TableUserTimezoneDAO tableUserTimezoneDAO;

        // reference to handler
        private readonly GoalsHandler goalsHandler;

        // Regular expression for this command
        public const string REGEX = @"progress";

        private string TAG = typeof(ProgressCommand).Name;

        // refernce to logger
        protected readonly ILogger logger;

        /// <summary>
        /// Construtor
        /// </summary>
        public ProgressCommand() : base(SmsCommands.Progress)
        {
            logger = new Logger<ProgressCommand>();

            // instantiate DAOs
            tablePenaltiesDAO = new TablePenaltiesDAO();
            tableScheduleDAO = new TableScheduleDAO();
            tableGoalsDAO = new TableGoalsDAO();
            tableHabitsDAO = new TableHabitsDAO();
            tableGoalsMetaDAO = new TableGoalsMetaDAO();
            tableUserTimezoneDAO = new TableUserTimezoneDAO();

            // instantiate handler
            goalsHandler = new GoalsHandler(tablePenaltiesDAO, tableScheduleDAO, tableGoalsDAO, tableHabitsDAO, tableUserTimezoneDAO);
        }

        #region public override Dictionary<string, object> GetCommandParams(...)
        // These functions are only used for showing parsed command and
        // don't really execute the command
        public override Dictionary<string, object> GetCommandParams(List<DAO.DAO> daos)
        {
            Dictionary<string, object> commandParams = new Dictionary<string, object>();

            try
            {
                var response = Execute(daos);
                commandParams.Add("response", response);
            }
            catch(Exception e)
            {
                commandParams.Add("response", e.Message);
            }

            return commandParams;
        }

        public override Dictionary<string, object> GetCommandParams(DAO.DAO dao)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region public override string Execute(...)
        public override string Execute(DAO.DAO dao)
        {
            throw new NotImplementedException();
        }

        public override string Execute(List<DAO.DAO> dao)
        {
            // get our DAOs
            TableEventsDAO tableEventsDAO = dao[0] as TableEventsDAO;
            TableUserTimezoneDAO tableUserTimezoneDAO = dao[1] as TableUserTimezoneDAO;

            // initialize points and amount
            long totalAmount = 0;
            int totalPoints = 0;

            // get timezone of user
            var usertimezone = tableUserTimezoneDAO.Select(userId);

            // insert log
            logger.Debug(TAG, $"Got timezone for userId={userId} as {usertimezone}");

            // get all events for this user for yesterday and today
            // pick only those which have events or points
            var events = tableEventsDAO.SelectAllWithAmtOrPoints(userId, DateTime.UtcNow.AddDays(-1), DateTime.UtcNow);

            String sCatPts = "";
            var dictCat = new Dictionary<String, int>();

            // if we got something
            if (events?.Count > 0)
            {
                // get time now in user's timezone
                var timeNowInUserTimezone = DateTimeUtilities.GetDateTime(DateTime.UtcNow, usertimezone).ToDateTime();
                var startOfTodayInUserTimezone = timeNowInUserTimezone.Date;

                List<string> listCat = goalsHandler.GetHabitsCategories(userId);
                dictCat = listCat.ToDictionary(x => x, x => 0);

                // go over each one
                foreach (var eventRow in events)
                {
                    var eventName = eventRow[TableEventsDAO.TBL_COL_DESC];
                    var eventTime = eventRow[TableEventsDAO.TBL_COL_TIME];
                    var eventDate = eventRow[TableEventsDAO.TBL_COL_DATE];
                    var eventDateTimeInUtc = DateTimeUtilities.GetStartDate(eventDate, eventTime);
                    var eventDateTimeInUserTimezone = DateTimeUtilities.GetDateTime(eventDateTimeInUtc, usertimezone).ToDateTime();

                    // insert log
                    logger.Debug(TAG, $"Got userId={userId} / eventName={eventName} / eventDateTimeInUtc={eventDateTimeInUtc} / eventDateTimeInUserTimezone={eventDateTimeInUserTimezone}");

                    // if this events falls within bounds
                    if (eventDateTimeInUserTimezone > startOfTodayInUserTimezone &&
                        eventDateTimeInUserTimezone < timeNowInUserTimezone)
                    {
                        // we will process it
                        var eventAmount = eventRow[TableEventsDAO.TBL_COL_AMOUNT];
                        var eventPts = eventRow[TableEventsDAO.TBL_COL_POINTS];
                        var eventCat = eventRow[TableEventsDAO.TBL_COL_CATEGORY];

                        if (eventCat != null && dictCat.ContainsKey(eventCat))
                        {
                            dictCat[eventCat] += int.Parse(eventPts);
                        }

                        // insert log
                        logger.Debug(TAG, $"Got userId={userId} / eventName={eventName} / eventAmount={eventAmount} / eventPts={eventPts}");

                        // if we got amount
                        if (eventAmount != null)
                            // add to total
                            totalAmount += Utils.ToLong(eventAmount);
                        else if (eventPts != null)
                            totalPoints += Utils.ToInt(eventPts);
                    }
                }
            }

            foreach (var e in dictCat)
            {
                sCatPts = sCatPts + "\n" + e.Key + ": " + e.Value;
            }

            // return what we found out
            return String.Format(Strings.SmsOutboundAmtPoints, Utils.ToDollar(totalAmount), totalPoints, sCatPts);
        }
        #endregion
    }
}