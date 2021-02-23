using FilesUploader.Constants;
using FilesUploader.DAO;
using FilesUploader.Utilities;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using static FilesUploader.Constants.LoggingConstants;
using static FilesUploader.Constants.PlanConstants;

namespace FilesUploader.Handlers
{
    /// <summary>
    /// This class is a handler for doing operations in the database
    /// by making use of DAO for the purpose of creating plans
    /// </summary>
    public class PlanHandler
    {
        // Reference to the DAO
        private readonly TablePlansDAO tablePlansDAO;

        // reference to logger
        private readonly ILogger logger;

        /// <summary>
        /// Just a constructor
        /// </summary>
        public PlanHandler(TablePlansDAO tablePlansDAO)
        {
            // hold dao for future
            this.tablePlansDAO = tablePlansDAO;

            // instantiate logger
            logger = new Logger<PlanHandler>();
        }

        /// <summary>
        /// Creates a plan in database
        /// </summary>
        /// <param name="userId">ID of the user</param>
        /// <param name="name">name of plan</param>
        /// <param name="datetimeStr">due date time of plan - DD-MM-YYYY h:mm:ss A</param>
        /// <param name="timesPlanned">times a task is planned to be done before deadline</param>
        /// <param name="amount">amount to be committed for this plan</param>
        public void CreatePlan(long userId, string name, string datetimeStr, int timesPlanned, float amount)
        {
            // if we have some name / userId provided
            if (!string.IsNullOrWhiteSpace(name) && userId > 0)
            {
                // parse date time to UTC
                DateTime dateTime = DateTimeUtilities.TimeZoneToUtc(datetimeStr, GeneralConstants.DATE_FORMAT_PLANS_GUI);
                //DateTime dateTime = DateTime.ParseExact(datetimeStr, GeneralConstants.DATE_FORMAT_GUI, CultureInfo.InvariantCulture);
                tablePlansDAO.InsertRow(name, dateTime, timesPlanned, userId, PlanOutcomes.IN_PROGRESS, Int64.Parse((amount * 100).ToString()));

                // insert log
                logger.Debug(nameof(LogCategories.Plan), $"Plan Created userId={ userId }, name={ name }, datetimeStr={ datetimeStr } / utc={ dateTime }, timesPlanned={ timesPlanned }, amount={ amount }");
            }
        }

    }
}