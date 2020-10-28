using FilesUploader.DAO;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Handlers
{
    public class WebHookHandler
    {
        // reference to DAO
        private TableChargesAndRefundsDetailDAO tableChargesAndRefundsDetailDAO;
        private TablePlansDAO tablePlansDAO;

        // Constructor
        public WebHookHandler(TableChargesAndRefundsDetailDAO tableChargesAndRefundsDetailDAO, TablePlansDAO tablePlansDAO)
        {
            this.tableChargesAndRefundsDetailDAO = tableChargesAndRefundsDetailDAO;
            this.tablePlansDAO = tablePlansDAO;
        }

        /// <summary>
        /// Handles charge notification from Stripe
        /// </summary>
        public void HandleChargeNotification(Charge charge) 
        {
            if(charge != null)
            {
                tableChargesAndRefundsDetailDAO.UpdateStatus(charge.Id, charge.Status, charge.ToJson(), $"[{charge.FailureCode}] {charge.FailureMessage}");
            }
        }

        /// <summary>
        /// Handles refund notification from Stripe
        /// </summary>
        public void HandleRefundNotification(Refund refund)
        {
            if (refund != null)
            {
                tableChargesAndRefundsDetailDAO.UpdateStatus(refund.Id, refund.Status, refund.ToJson(), refund.FailureReason);
            }
        }

        /// <summary>
        /// Checks for expired plans
        /// </summary>
        public List<string[]> GetExpiredPlans() {

            // get all expired plans
            return tablePlansDAO.SelectAllExpired();
        }

        /// <summary>
        /// Updates outcome of a plan
        /// </summary>
        /// <param name="planId">Id of plan whose status is to be updated</param>
        /// <param name="outcome">outcome value to be updated with</param>
        public void UpdateOutcomeOfPlan(long planId, string outcome)
        {
            // update in database
            tablePlansDAO.UpdateOutcome(planId, updateTimesAchieved: false, outcome);
        }
    }
}