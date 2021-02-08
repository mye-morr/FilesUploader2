using FilesUploader.Constants;
using FilesUploader.DAO;
using FilesUploader.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;

namespace FilesUploader.Utilities
{
    /// <summary>
    /// This is where the logic to retrieve data from DB 
    /// and building the Grid happens for Plans
    /// </summary>
    public class PlansGridBuilder
    {
        // Reference to our DAOs
        #region DAOs
        readonly TablePlansDAO tablePlansDAO = null;
        readonly TableChargesDAO tableChargesDAO = null;
        readonly TableChargesAndRefundsDetailDAO tableChargesAndRefundsDetailsDAO = null;
        readonly TableUserBankAccountsDetailDAO tableUserBankAccountsDetailDAO = null;
        readonly TableUserTimezoneDAO tableUserTimezoneDAO;
        #endregion

        #region CTOR
        /// <summary>
        /// Just a constructor
        /// </summary>
        public PlansGridBuilder(TablePlansDAO tablePlansDAO, TableChargesDAO tableChargesDAO,
                                TableChargesAndRefundsDetailDAO tableChargesAndRefundsDetailsDAO,
                                TableUserBankAccountsDetailDAO tableUserBankAccountsDetailDAO,
                                TableUserTimezoneDAO tableUserTimezoneDAO)
        {
            this.tablePlansDAO = tablePlansDAO;
            this.tableChargesDAO = tableChargesDAO;
            this.tableChargesAndRefundsDetailsDAO = tableChargesAndRefundsDetailsDAO;
            this.tableUserBankAccountsDetailDAO = tableUserBankAccountsDetailDAO;
            this.tableUserTimezoneDAO = tableUserTimezoneDAO;
        }
        #endregion

        /// <summary>
        /// Builds a Plan in Tabular Form containing below columns
        /// Id, Name, DtDue
        /// These columns are stored in Plan Object
        /// </summary>
        /// <returns>Collection of Plan Objects</returns>
        public List<Plan> RetrieveData(long userId)
        {
            // Placeholder where plan rows will be populated
            var plans = new Dictionary<long, Plan>();

            // get all plans for this user
            List<string[]> dbRows = tablePlansDAO.SelectAll(userId);
            // and get all the plans which were charged
            List<string[]> chargedPlans = tableChargesDAO.Select(userId, 
                                                Enum.GetName(typeof(PaymentConstants.ChargeFor), PaymentConstants.ChargeFor.Plan));
            
            // and also get details for these charges / refunds
            var chargeOrRefundDetails = new Dictionary<string, string[]>();
            if (chargedPlans != null)
            {
                chargedPlans.ForEach(plan => chargeOrRefundDetails.Add(plan[TableChargesDAO.TBL_COL_CHARGE_ID], null));
                tableChargesAndRefundsDetailsDAO.GetAll(chargeOrRefundDetails.Keys.ToList())
                                                .ForEach(charge =>
                                                            chargeOrRefundDetails[charge[TableChargesAndRefundsDetailDAO.TBL_COL_ID]] = charge);
            }

            // if we got any rows
            if (dbRows != null)
            {
                // get timezone for this user
                var timezoneName = tableUserTimezoneDAO.Select(userId);

                // and go over each row returned
                for (int rowInx = 0; rowInx < dbRows.Count; rowInx++)
                {
                    // Retrieve a row at this index
                    string[] dbRow = dbRows[rowInx];

                    // convert time in UTC to time in user's time zone
                    var zoneDateTime = DateTimeUtilities.GetDateTime(DateTime.ParseExact(dbRow[TablePlansDAO.TBL_COL_DT_DUE], GeneralConstants.DATE_FORMAT, CultureInfo.InvariantCulture), timezoneName);

                    // and build a plan object
                    Plan plan = new Plan()
                    {
                        Id = Int64.Parse(dbRow[TablePlansDAO.TBL_COL_ID]),
                        Name = dbRow[TablePlansDAO.TBL_COL_NAME],
                        DtDue = zoneDateTime.ToString(GeneralConstants.DATE_FORMAT_PLANS_GUI, CultureInfo.InvariantCulture),
                        Amount = dbRow[TablePlansDAO.TBL_COL_AMT] != null ? Int64.Parse(dbRow[TablePlansDAO.TBL_COL_AMT]) / 100f : 0,
                        Outcome = dbRow[TablePlansDAO.TBL_COL_OUTCOME],
                        NumTimesPlanned = Int32.Parse(dbRow[TablePlansDAO.TBL_COL_TIMES_PLANNED]),
                        NumTimesAchieved = Int32.Parse(dbRow[TablePlansDAO.TBL_COL_TIMES_ACHIEVED]),
                        IsCharged = false
                    };

                    // and add to our list
                    plans.Add(plan.Id, plan);
                }

                // If we got any plans for which charges were made
                if(chargedPlans != null && chargedPlans.Count > 0)
                {
                    // placeholder for bank details
                    string[] bankDetails = null;

                    // and go over each charged plans row to populate change information
                    for (int rowInx = 0; rowInx < chargedPlans.Count; rowInx++)
                    {
                        // Get a plan we previously created for the current charged plan
                        Plan plan = plans[Int64.Parse(chargedPlans[rowInx][TableChargesDAO.TBL_COL_FOR_ID])];

                        // Get details of the charge
                        var chargeDetails = chargeOrRefundDetails[chargedPlans[rowInx][TableChargesDAO.TBL_COL_CHARGE_ID]];

                        // Get details for the bank charged (only if we already don't have it)
                        if (bankDetails == null || bankDetails[TableUserBankAccountsDetailDAO.TBL_COL_BANK_TOKEN] != chargedPlans[rowInx][TableChargesDAO.TBL_COL_SOURCE_TOKEN])
                            bankDetails = tableUserBankAccountsDetailDAO.GetDetails(chargedPlans[rowInx][TableChargesDAO.TBL_COL_SOURCE_TOKEN]);

                        // and updates charges on plan
                        plan.IsCharged = true;
                        plan.ChargeId = chargedPlans[rowInx][TableChargesDAO.TBL_COL_CHARGE_ID];
                        plan.ChargedBank = $" { bankDetails[TableUserBankAccountsDetailDAO.TBL_COL_BANK_NAME] } - XXXX{ bankDetails[TableUserBankAccountsDetailDAO.TBL_COL_ACCOUNT_NUM_LAST4] }";
                        // Set charge status
                        switch ((PaymentConstants.ChargeStatus)Enum.Parse(typeof(PaymentConstants.ChargeStatus), chargeDetails[TableChargesAndRefundsDetailDAO.TBL_COL_STATUS], ignoreCase: true))
                        {
                            case PaymentConstants.ChargeStatus.Succeeded: plan.ChargeStatus = "Received"; plan.ChargeDescription = $"We have received this amount from { plan.ChargedBank }."; break;
                            case PaymentConstants.ChargeStatus.Pending: plan.ChargeStatus = "Requested"; plan.ChargeDescription = $"We have requested this amount from { plan.ChargedBank }."; break;
                            case PaymentConstants.ChargeStatus.Failed: plan.ChargeStatus = "Failed"; plan.ChargeDescription = $"[{ plan.ChargedBank }] { chargeDetails[TableChargesAndRefundsDetailDAO.TBL_COL_FAILURE_REASON] }."; break;
                        }
                    }
                }
            }

            // return what we built
            return plans.Values.ToList();
        }
    }
}