using FilesUploader.Constants;
using FilesUploader.DAO;
using FilesUploader.Utilities;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using FilesUploader.Commands;
using static FilesUploader.Constants.LoggingConstants;
using static FilesUploader.Constants.PlanConstants;

namespace FilesUploader.Commands
{
    public class AchievePlanCommand : ISmsCommand
    {
        // placeholder for plan to update as achieved
        public string planName;

        // Regular expression for this command
        public const string REGEX = @"(completed)\s[\w\d]+";

        // refernce to logger
        private readonly ILogger logger;

        /// <summary>
        /// Construtor
        /// </summary>
        /// <param name="planName">name of plan to update as achieved</param>
        public AchievePlanCommand(string planName) : base(SmsCommands.AchievePlan)
        {
            this.tablename = TablePlansDAO.TBL_NAME;
            this.planName = planName;
            logger = new Logger<AchievePlanCommand>();
        }

        // Gets command parameters for debugging
        #region public override Dictionary<string, object> GetCommandParams(...)
        public override Dictionary<string, object> GetCommandParams(List<DAO.DAO> daos) { throw new NotImplementedException(); }
        public override Dictionary<string, object> GetCommandParams(DAO.DAO dao)
        {
            Dictionary<string, object> commandParams = new Dictionary<string, object>();
            commandParams.Add("planName", planName);

            try
            {
                // get DAO object
                TablePlansDAO tablePlansDAO = dao as TablePlansDAO;
                string response = null;

                // Select a plan from dao
                var planInDb = tablePlansDAO.Select(userId, planName);

                // If we didnt get a plan for current user with this name
                if (planInDb == null)
                {
                    // then throw
                    throw new Exception(Strings.NonExistentPlan);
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
                        if (plan[TablePlansDAO.TBL_COL_OUTCOME].Equals(PlanOutcomes.IN_PROGRESS))
                        {
                            // choose that
                            choosenPlan = plan;
                        }
                    }
                }

                // If plan is not in progress stage
                if (choosenPlan[TablePlansDAO.TBL_COL_OUTCOME] != PlanOutcomes.IN_PROGRESS)
                {
                    // then outcome can't be set
                    throw new Exception(Strings.PlanStatusNotInProgress);
                }

                // id of the plan being updated
                var planId = Int64.Parse(choosenPlan[TablePlansDAO.TBL_COL_ID]);

                // get plan details
                var timesPlanned = Utils.ToInt(choosenPlan[TablePlansDAO.TBL_COL_TIMES_PLANNED]);
                var timesAchieved = Utils.ToInt(choosenPlan[TablePlansDAO.TBL_COL_TIMES_ACHIEVED]);

                // If the difference between
                // number of times a task was planned 
                // and the number of times is achieved so far
                // is one, this means with this SMS, task would be Achieved
                if (timesPlanned - timesAchieved == 1)
                {
                    // respond to user
                    response = String.Format(Strings.SmsCommandAchievePlanCongratulations);

                    // insert log
                    logger.Debug(nameof(LogCategories.Plan), $"Updating outcome to '{ PlanOutcomes.ACHIEVED }' for userId={ userId }, planId={ planId }, plan={ choosenPlan[TablePlansDAO.TBL_COL_NAME] }");
                }
                // otherwise if the times planned and achieved are same
                else if (timesPlanned == timesAchieved)
                {
                    // then user has already achieved the plan target
                    // respond to user
                    response = String.Format(Strings.SmsCommandAchievePlanAlreadyCompleted, choosenPlan[TablePlansDAO.TBL_COL_NAME]);
                }
                // otherwise user is informing us
                // that he/she has achieved a plan one (more) time
                // so increment the times achieved field
                else
                {
                    // respond to user
                    response = String.Format(Strings.SmsCommandAchievePlanRemainingCongratulations, timesAchieved - 1);
                }

                commandParams.Add("response", response);
            }
            catch(Exception e)
            {
                commandParams.Add("response", e.Message);
            }

            return commandParams;
        }
        #endregion

        /// <summary>
        /// Executes command to mark plan as achieved
        /// </summary>
        /// <param name="dao">reference to dao</param>
        /// <returns></returns>
        public override string Execute(DAO.DAO dao)
        {
            // placeholder for response
            string response = null;

            // get DAO object
            TablePlansDAO tablePlansDAO = dao as TablePlansDAO;

            // Select a plan from dao
            var planInDb = tablePlansDAO.Select(userId, planName);

            // If we didnt get a plan for current user with this name
            if(planInDb == null)
            {
                // then throw
                throw new Exception(Strings.NonExistentPlan);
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
                    if (plan[TablePlansDAO.TBL_COL_OUTCOME].Equals(PlanOutcomes.IN_PROGRESS))
                    {
                        // choose that
                        choosenPlan = plan;
                    }
                }
            }

            // If plan is not in progress stage
            if (choosenPlan[TablePlansDAO.TBL_COL_OUTCOME] != PlanOutcomes.IN_PROGRESS)
            {
                // then outcome can't be set
                throw new Exception(Strings.PlanStatusNotInProgress);
            }

            // placeholder for rows updated in database
            int rowsUpdated;
            // id of the plan being updated
            var planId = Int64.Parse(choosenPlan[TablePlansDAO.TBL_COL_ID]);

            // get plan details
            var timesPlanned = Utils.ToInt(choosenPlan[TablePlansDAO.TBL_COL_TIMES_PLANNED]);
            var timesAchieved = Utils.ToInt(choosenPlan[TablePlansDAO.TBL_COL_TIMES_ACHIEVED]);

            // If the difference between
            // number of times a task was planned 
            // and the number of times is achieved so far
            // is one, this means with this SMS, task would be Achieved
            if (timesPlanned - timesAchieved == 1)
            {

                // Update the outcome if plan is in progress stage
                rowsUpdated = tablePlansDAO.UpdateOutcome(id: planId,
                                                          updateTimesAchieved: true,
                                                          outcome: PlanOutcomes.ACHIEVED,
                                                          existingExpectedOutcome: PlanOutcomes.IN_PROGRESS);
                
                // respond to user
                response = String.Format(Strings.SmsCommandAchievePlanCongratulations);

                // insert log
                logger.Debug(nameof(LogCategories.Plan), $"Updating outcome to '{ PlanOutcomes.ACHIEVED }' for userId={ userId }, planId={ planId }, plan={ choosenPlan[TablePlansDAO.TBL_COL_NAME] }");
            }
            // otherwise if the times planned and achieved are same
            else if(timesPlanned == timesAchieved)
            {
                // then user has already achieved the plan target
                // respond to user
                response = String.Format(Strings.SmsCommandAchievePlanAlreadyCompleted, choosenPlan[TablePlansDAO.TBL_COL_NAME]);

                // to avoid exception
                rowsUpdated = 1;

                // insert log
                logger.Debug(nameof(LogCategories.Plan), $"Doing nothing as timesPlanned={timesPlanned} and timesAchieved={timesAchieved} are same for userId={ userId }, planId={ planId }, plan={ choosenPlan[TablePlansDAO.TBL_COL_NAME] }");
            }
            // otherwise user is informing us
            // that he/she has achieved a plan one (more) time
            // so increment the times achieved field
            else
            {
                rowsUpdated = tablePlansDAO.IncrementTimesAchieved(id: planId, userId);

                // respond to user
                response = String.Format(Strings.SmsCommandAchievePlanRemainingCongratulations, timesAchieved - 1);

                // insert log
                logger.Debug(nameof(LogCategories.Plan), $"Incrementing Times Achieved for userId={ userId }, planId={ planId }, plan={ choosenPlan[TablePlansDAO.TBL_COL_NAME] }");
            }

            // If update didn't happen
            if (rowsUpdated != 1)
            {
                throw new Exception(Strings.UnknownError);
            }

            // return the status
            // No response to be sent on success
            return response;
        }

        public override string Execute(List<DAO.DAO> dao)
        {
            throw new NotImplementedException();
        }
    }
}