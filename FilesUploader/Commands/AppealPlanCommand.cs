using FilesUploader.Constants;
using FilesUploader.DAO;
using FilesUploader.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using static FilesUploader.Constants.LoggingConstants;
using static FilesUploader.Constants.PlanConstants;

namespace FilesUploader.Commands
{
    /// <summary>
    /// Executor for Appeal command
    /// </summary>
    public class AppealPlanCommand : ISmsCommand
    {
        // Regular expression for this command
        public const string REGEX = @"(appeal)\s+[\w\d]+[\w\d\s]+(for)\s+[\w\d]+[\w\d\s]+(reason)\s+[\w\d]+[\w\d\s]+";

        // member variables
        private readonly string overseerName = null, planName = null, failureReason = null;

        // refernce to logger
        private readonly ILogger logger;

        #region CTOR
        public AppealPlanCommand(string overseerName, string planName, string failureReason) : base(SmsCommands.AppealCharge)
        {
            this.overseerName = overseerName;
            this.planName = planName;
            this.failureReason = failureReason;
            logger = new Logger<AppealPlanCommand>();
        }
        #endregion

        // Gets command parameters for debugging
        #region public override Dictionary<string, object> GetCommandParams(...)
        public override Dictionary<string, object> GetCommandParams(DAO.DAO dao) { throw new NotImplementedException(); }
        public override Dictionary<string, object> GetCommandParams(List<DAO.DAO> daos)
        {
            Dictionary<string, object> commandParams = new Dictionary<string, object>();
            commandParams.Add("overseerName", overseerName);
            commandParams.Add("planName", planName);
            commandParams.Add("failureReason", failureReason);

            try
            {
                // get DAOs
                TablePlansDAO tablePlansDAO = daos[0] as TablePlansDAO;
                TableOverseerInfoDAO tableOverseerInfoDAO = daos[1] as TableOverseerInfoDAO;
                TablePlansAppealsDAO tablePlansAppealsDAO = daos[2] as TablePlansAppealsDAO;
                TableOverseerAccessCodesDAO tableOverseerAccessCodesDAO = daos[3] as TableOverseerAccessCodesDAO;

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
                        // and if the plan is flagged
                        if (plan[TablePlansDAO.TBL_COL_OUTCOME].Equals(PlanOutcomes.FLAGGED))
                        {
                            // choose that
                            choosenPlan = plan;
                        }
                    }
                }

                // get chosen plan details
                var planOutcome = choosenPlan[TablePlansDAO.TBL_COL_OUTCOME];
                var planId = Utils.ToLong(choosenPlan[TablePlansDAO.TBL_COL_ID]);

                // If plan is not in flagged stage
                if (planOutcome != PlanOutcomes.FLAGGED)
                {
                    // then throw
                    throw new Exception(Strings.UnFlaggedPlanError);
                }

                // get overseer details
                var overseerRow = tableOverseerInfoDAO.SelectByName(userId, overseerName);

                // if we didn't get overseer
                if (overseerRow == null)
                {
                    // then throw
                    throw new Exception(String.Format(Strings.NonExistentOverseer, overseerName));
                }

                // get overseer details
                var overseerId = Utils.ToLong(overseerRow[0][TableOverseerInfoDAO.TBL_COL_ID]);
                var overseerEmail = overseerRow[0][TableOverseerInfoDAO.TBL_COL_EMAIL];
                var overseerMobile = overseerRow[0][TableOverseerInfoDAO.TBL_COL_MOBILE];

                // if there is no mail for overseer, throw
                if (string.IsNullOrEmpty(overseerEmail))
                    throw new Exception(Strings.NoMailForOverseer);

                // reply to user
                commandParams.Add("response", String.Format(Strings.AppealSentSms, overseerName));
            }
            catch(Exception e)
            {
                commandParams.Add("response", e.Message);
            }

            return commandParams;
        }
        #endregion

        public override string Execute(DAO.DAO dao)
        {
            throw new NotImplementedException();
        }

        public override string Execute(List<DAO.DAO> daos)
        {
            // get DAOs
            TablePlansDAO tablePlansDAO = daos[0] as TablePlansDAO;
            TableOverseerInfoDAO tableOverseerInfoDAO = daos[1] as TableOverseerInfoDAO;
            TablePlansAppealsDAO tablePlansAppealsDAO = daos[2] as TablePlansAppealsDAO;
            TableOverseerAccessCodesDAO tableOverseerAccessCodesDAO = daos[3] as TableOverseerAccessCodesDAO;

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
                    // and if the plan is flagged
                    if (plan[TablePlansDAO.TBL_COL_OUTCOME].Equals(PlanOutcomes.FLAGGED))
                    {
                        // choose that
                        choosenPlan = plan;
                    }
                }
            }

            // get chosen plan details
            var planOutcome = choosenPlan[TablePlansDAO.TBL_COL_OUTCOME];
            var planId = Utils.ToLong(choosenPlan[TablePlansDAO.TBL_COL_ID]);

            // If plan is not in flagged stage
            if (planOutcome != PlanOutcomes.FLAGGED)
            {
                // then throw
                throw new Exception(Strings.UnFlaggedPlanError);
            }

            // get overseer details
            var overseerRow = tableOverseerInfoDAO.SelectByName(userId, overseerName);

            // if we didn't get overseer
            if(overseerRow == null)
            {
                // then throw
                throw new Exception(String.Format(Strings.NonExistentOverseer, overseerName));
            }

            // get overseer details
            var overseerId      = Utils.ToLong(overseerRow[0][TableOverseerInfoDAO.TBL_COL_ID]);
            var overseerEmail   = overseerRow[0][TableOverseerInfoDAO.TBL_COL_EMAIL];
            var overseerMobile  = overseerRow[0][TableOverseerInfoDAO.TBL_COL_MOBILE];

            // if there is no mail for overseer, throw
            if (string.IsNullOrEmpty(overseerEmail))
                throw new Exception(Strings.NoMailForOverseer);

            // Insert entry in  appeals
            tablePlansAppealsDAO.InsertRow(userId, planId, overseerId, failureReason, PlanOutcomes.APPEALED);

            // generate new access code and insert in table
            Guid overseerAccessCode = Guid.NewGuid();
            tableOverseerAccessCodesDAO.InsertOrUpdate(overseerId, overseerAccessCode);

            // URL which user can user to view
            var viewUrl = $"{Strings.AppBaseUrl}/Plans/Board?accessCode={ overseerAccessCode }";
            CommunicationUtilities.SendAppealOverseerMail(overseerEmail, overseerName, username, planName, viewUrl);

            // if we have mobile number for overseer
            if(!string.IsNullOrEmpty(overseerMobile))
            {
                // send SMS to user
                CommunicationUtilities.SendMessage(overseerMobile, 
                                                   CommunicationUtilities.GetDefaultPhoneNumber(), 
                                                   String.Format(Strings.AppealSmsBody, username));
            }

            // update plan status
            tablePlansDAO.UpdateOutcome(planId, updateTimesAchieved: false, PlanOutcomes.APPEALED);

            // log it
            logger.Debug(nameof(LogCategories.Plan), $"userId={userId} has appealed to {overseerName} for planId={planId}/planName={planName}");

            // reply to user
            return String.Format(Strings.AppealSentSms, overseerName);
        }
    }
}