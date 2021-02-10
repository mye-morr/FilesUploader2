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
        public const string REGEX = @"(completed)\s[\w\d]+";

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
            if(planInDb == null)
            {
                // then throw
                // "Error: Plan with specified name does not exist"
                throw new Exception(UIConstants.SMS_ERRORS[4]);
            }

            // pick first plan
            string[] choosenPlan = planInDb[0];

            // but if we got plans and the count is not just one
            if (planInDb.Count != 1)
            {
                // then go over returned plans
                foreach (var plan in planInDb)
                {
                    // and if the plan is in progress
                    if (plan[TablePlansDAO.TBL_COL_OUTCOME].Equals(DbConstants.PLAN_OUTCOME_IN_PROGRESS))
                    {
                        // choose that
                        choosenPlan = plan;
                    }
                }
            }

            // If plan is not in progress stage
            if (choosenPlan[TablePlansDAO.TBL_COL_OUTCOME] != DbConstants.PLAN_OUTCOME_IN_PROGRESS)
            {
                // then outcome can't be set
                // "Error: Status can be updated for 'In Progress' plans only"
                throw new Exception(UIConstants.SMS_ERRORS[5]);
            }

            // placeholder for rows updated in database
            int rowsUpdated;
            // id of the plan being updated
            var planId = Int64.Parse(choosenPlan[TablePlansDAO.TBL_COL_ID]);

            // If the difference between
            // number of times a task was planned 
            // and the number of times is achieved so far
            // is one, this means with this SMS, task would be Achieved
            if (Int64.Parse(choosenPlan[TablePlansDAO.TBL_COL_TIMES_PLANNED]) -
                Int64.Parse(choosenPlan[TablePlansDAO.TBL_COL_TIMES_ACHIEVED]) == 1)
            {

                // Update the outcome if plan is in progress stage
                rowsUpdated = tablePlansDAO.UpdateOutcome(id: planId,
                                                          updateTimesAchieved: true,
                                                          outcome: DbConstants.PLAN_OUTCOME_ACHIEVED,
                                                          existingExpectedOutcome: DbConstants.PLAN_OUTCOME_IN_PROGRESS);
            }
            // otherwise user is informing us
            // that he/she has achieved a plan one (more) time
            // so increment the times achieved field
            else
            {
                rowsUpdated = tablePlansDAO.IncrementTimesAchieved(id: planId);
            }

            // If update didn't happen
            if (rowsUpdated != 1)
            {
                // "Error: Unknown error has occured, please try again."
                throw new Exception(UIConstants.SMS_ERRORS[6]);
            }

            // return the status
            // No response to be sent on success
            return null;
        }
    }
}