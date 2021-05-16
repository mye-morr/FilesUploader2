using FilesUploader.Constants;
using FilesUploader.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using static FilesUploader.Constants.PlanConstants;

namespace FilesUploader.Commands
{
    /// <summary>
    /// SMS Command to find out remaining details for a plan
    /// remaining [name of plan] => returns due date and [num_times_planned] - [num_times_achieved]
    /// </summary>
    public class RemainingPlanCommand : ISmsCommand
    {
        // placeholder for plan to update as achieved
        public string planName;

        // Regular expression for this command
        public const string REGEX = @"(remaining)\s[\w\d]+";

        /// <summary>
        /// Construtor
        /// </summary>
        /// <param name="planName">name of plan to update as achieved</param>
        public RemainingPlanCommand(string planName) : base(SmsCommands.RemainingPlan)
        {
            this.tablename = TablePlansDAO.TBL_NAME;
            this.planName = planName;
        }

        // Gets command parameters for debugging
        #region public override Dictionary<string, object> GetCommandParams(...)
        public override Dictionary<string, object> GetCommandParams(List<DAO.DAO> dao) { throw new NotImplementedException(); }
        public override Dictionary<string, object> GetCommandParams(DAO.DAO dao)
        {
            Dictionary<string, object> commandParams = new Dictionary<string, object>();
            commandParams.Add("planName", planName);

            try
            {
                // placeholder for what command will return
                var commandReturnTxt = "";

                // get DAO object
                TablePlansDAO tablePlansDAO = dao as TablePlansDAO;

                // Select a plan from dao
                var planInDb = tablePlansDAO.Select(userId, planName);

                // If we didnt get a plan for current user with this name
                if (planInDb == null)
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
                        if (plan[TablePlansDAO.TBL_COL_OUTCOME].Equals(PlanOutcomes.IN_PROGRESS))
                        {
                            // choose that
                            choosenPlan = plan;
                        }
                    }
                }

                // if plan status is in progress
                if (choosenPlan[TablePlansDAO.TBL_COL_OUTCOME].Equals(PlanOutcomes.IN_PROGRESS))
                {
                    // find times remaining
                    var timesRemaining = (Int32.Parse(choosenPlan[TablePlansDAO.TBL_COL_TIMES_PLANNED]) - Int32.Parse(choosenPlan[TablePlansDAO.TBL_COL_TIMES_ACHIEVED]));

                    commandReturnTxt = $"Due { (timesRemaining > 1 ? $"{timesRemaining}" : "") } " +
                                        $"{ (timesRemaining > 1 ? "times" : "once") } until { DateTime.ParseExact(choosenPlan[TablePlansDAO.TBL_COL_DT_DUE], GeneralConstants.DATE_FORMAT, System.Globalization.CultureInfo.InvariantCulture).ToString(GeneralConstants.DATE_FORMAT_GUI) }";
                }
                else
                {
                    commandReturnTxt = $"Achieved { Int32.Parse(choosenPlan[TablePlansDAO.TBL_COL_TIMES_ACHIEVED]) } of { Int32.Parse(choosenPlan[TablePlansDAO.TBL_COL_TIMES_PLANNED]) }" +
                                        $" times until { DateTime.ParseExact(choosenPlan[TablePlansDAO.TBL_COL_DT_DUE], GeneralConstants.DATE_FORMAT, System.Globalization.CultureInfo.InvariantCulture).ToString(GeneralConstants.DATE_FORMAT_GUI) }";
                }

                commandParams.Add("response", commandReturnTxt);
            }
            catch(Exception e)
            {
                commandParams.Add("response", e.Message);
            }

            return commandParams;
        }
        #endregion

        /// <summary>
        /// Executes command to get plan remaining details for a plan
        /// </summary>
        /// <param name="dao">reference to dao</param>
        /// <returns>due date and [num_times_planned] - [num_times_achieved]</returns>
        public override string Execute(DAO.DAO dao)
        {
            // placeholder for what command will return
            var commandReturnTxt = "";

            // get DAO object
            TablePlansDAO tablePlansDAO = dao as TablePlansDAO;

            // Select a plan from dao
            var planInDb = tablePlansDAO.Select(userId, planName);

            // If we didnt get a plan for current user with this name
            if (planInDb == null)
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
                foreach(var plan in planInDb)
                {
                    // and if the plan is in progress
                    if(plan[TablePlansDAO.TBL_COL_OUTCOME].Equals(PlanOutcomes.IN_PROGRESS))
                    {
                        // choose that
                        choosenPlan = plan;
                    }
                }
            }

            // if plan status is in progress
            if (choosenPlan[TablePlansDAO.TBL_COL_OUTCOME].Equals(PlanOutcomes.IN_PROGRESS))
            {
                // find times remaining
                var timesRemaining = (Int32.Parse(choosenPlan[TablePlansDAO.TBL_COL_TIMES_PLANNED]) - Int32.Parse(choosenPlan[TablePlansDAO.TBL_COL_TIMES_ACHIEVED]));

                commandReturnTxt = $"Due { timesRemaining } " +
                                    $"{ (timesRemaining > 1 ? "times" : "once") } until { DateTime.ParseExact(choosenPlan[TablePlansDAO.TBL_COL_DT_DUE], GeneralConstants.DATE_FORMAT, System.Globalization.CultureInfo.InvariantCulture).ToString(GeneralConstants.DATE_FORMAT_GUI) }";
            }
            else
            {
                commandReturnTxt = $"Achieved { Int32.Parse(choosenPlan[TablePlansDAO.TBL_COL_TIMES_ACHIEVED]) } of { Int32.Parse(choosenPlan[TablePlansDAO.TBL_COL_TIMES_PLANNED]) }" +
                                    $" times until { DateTime.ParseExact(choosenPlan[TablePlansDAO.TBL_COL_DT_DUE], GeneralConstants.DATE_FORMAT, System.Globalization.CultureInfo.InvariantCulture).ToString(GeneralConstants.DATE_FORMAT_GUI) }";
            }

            // return what we decided
            return commandReturnTxt;
        }

        public override string Execute(List<DAO.DAO> dao)
        {
            throw new NotImplementedException();
        }
    }
}