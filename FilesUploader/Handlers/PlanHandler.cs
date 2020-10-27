using FilesUploader.Constants;
using FilesUploader.DAO;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;

namespace FilesUploader.Handlers
{
    /// <summary>
    /// This class is a handler for doing operations in the database
    /// by making use of DAO for the purpose of creating plans
    /// </summary>
    public class PlanHandler
    {
        // Reference to the DAO
        private TablePlansDAO tablePlansDAO;

        /// <summary>
        /// Just a constructor
        /// </summary>
        public PlanHandler(TablePlansDAO tablePlansDAO)
        {
            // hold dao for future
            this.tablePlansDAO = tablePlansDAO;
        }

        /// <summary>
        /// Creates a plan in database
        /// </summary>
        /// <param name="userId">ID of the user</param>
        /// <param name="name">name of plan</param>
        /// <param name="datetime">due date time of plan - DD-MM-YYYY h:mm:ss A</param>
        public void CreatePlan(long userId, string name, string datetimeStr, float amount)
        {
            // if we have some name / userId provided
            if (!string.IsNullOrWhiteSpace(name) && userId > 0)
            {
                DateTime dateTime = DateTime.ParseExact(datetimeStr, GeneralConstants.DATE_FORMAT_GUI, CultureInfo.InvariantCulture);
                tablePlansDAO.InsertRow(name, dateTime, userId, DbConstants.PLAN_OUTCOME_IN_PROGRESS, Int64.Parse((amount * 100).ToString()));
            }
        }

    }
}