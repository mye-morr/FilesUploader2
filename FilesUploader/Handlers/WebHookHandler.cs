using FilesUploader.Constants;
using FilesUploader.DAO;
using FilesUploader.Models;
using Newtonsoft.Json;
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
        private TableEventsDAO tableEventsDAO;
        private UserTablesDAO userTablesDAO;

        // Constructor
        public WebHookHandler(TableChargesAndRefundsDetailDAO tableChargesAndRefundsDetailDAO, TablePlansDAO tablePlansDAO, TableEventsDAO tableEventsDAO, UserTablesDAO userTablesDAO)
        {
            this.tableChargesAndRefundsDetailDAO = tableChargesAndRefundsDetailDAO;
            this.tablePlansDAO = tablePlansDAO;
            this.tableEventsDAO = tableEventsDAO;
            this.userTablesDAO = userTablesDAO;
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

        /// <summary>
        /// Uploads a session to the database
        /// </summary>
        /// <param name="sessionJson"></param>
        public int UploadSession(long userId, string sessionJson)
        {
            // deserialize the object into session object
            SessionR session = JsonConvert.DeserializeObject<SessionR>(sessionJson, 
                                                                        new JsonSerializerSettings { 
                                                                            DateFormatString = GeneralConstants.DATE_FORMAT_EVENTS_GUI 
                                                                        });

            string[] values = new string[] { 
                                             session.name, 
                                             session.dur.ToString(), 
                                             null,                                                          // category
                                             session.start.ToUniversalTime().Date.ToString(GeneralConstants.DT_FORMAT),          // to UTC
                                             session.start.ToUniversalTime().TimeOfDay.ToString(GeneralConstants.TIME_FORMAT),   // to UTC
                                            };

            InsertEventCommand insertEventCommand = new InsertEventCommand(values);
            insertEventCommand.SetUserId(userId);
            insertEventCommand.Execute(userTablesDAO);

            // meaning (1) session uploaded successfully
            return 1;
        }
    }
}