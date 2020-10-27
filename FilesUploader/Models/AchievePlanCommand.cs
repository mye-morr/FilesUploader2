using FilesUploader.Constants;
using FilesUploader.DAO;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;

namespace FilesUploader.Models
{
    public class AchievePlanCommand : SmsCommand
    {
        // placeholder for plan to update as achieved
        public string planName;

        // Regular expression for this command
        public const string REGEX = @"#{1}([A-za-z])+\s+(([A-zA-z0-9,\s*])+([;])*)+";

        /// <summary>
        /// Construtor
        /// </summary>
        /// <param name="planName">name of plan to update as achieved</param>
        public AchievePlanCommand(string planName) : base(TYPE_ACHIEVE_PLAN)
        {
            this.tablename = TablePlansDAO.TBL_NAME;
            this.planName = planName;
        }

        /// <summary>
        /// Executes command to mark plan as achieved
        /// </summary>
        /// <param name="dao">reference to dao</param>
        /// <returns></returns>
        public override string Execute(DAO.DAO dao)
        {
            // get DAO object
            TablePlansDAO tablePlansDAO = dao as TablePlansDAO;

            // Select a plan from dao
            var planInDb = tablePlansDAO.Select(userId, planName);

            // If we didnt get a plan for current user with this name
            // or if we got it, but the count is not just one
            if(planInDb == null || planInDb.Count != 1)
            {
                // then throw
                // "Error: Plan with specified name does not exist"
                throw new Exception(UIConstants.SMS_ERRORS[4]);
            }
            // If plan is not in progress stage
            else 
            if(planInDb[0][TablePlansDAO.TBL_COL_OUTCOME] != DbConstants.PLAN_OUTCOME_IN_PROGRESS)
            {
                // then outcome can't be set
                // "Error: Status can be updated for 'In Progress' plans only"
                throw new Exception(UIConstants.SMS_ERRORS[5]);
            }
            
            // Update the outcome if plan is in progress stage
            var rowsUpdated = tablePlansDAO.UpdateOutcome(Int64.Parse(planInDb[0][TablePlansDAO.TBL_COL_ID]), 
                                                            outcome: DbConstants.PLAN_OUTCOME_ACHIEVED, 
                                                            existingExpectedOutcome: DbConstants.PLAN_OUTCOME_IN_PROGRESS);

            // If update didn't happen
            if(rowsUpdated != 1)
            {
                // "Error: Unknown error has occured, please try again."
                throw new Exception(UIConstants.SMS_ERRORS[6]);
            }

            // return the status
            return "Congratulations on achieving " + planName;
        }
    }
}