using FilesUploader.Constants;
using FilesUploader.DAO;
using FilesUploader.Utilities;
using Stripe;
using Stripe.Checkout;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Web;
using static FilesUploader.Constants.LoggingConstants;

namespace FilesUploader.Handlers
{
    /// <summary>
    /// Handles all the activites related to 
    /// debiting account, charging card of a 
    /// user
    /// </summary>
    public class PaymentHandler
    {
        // Reference to DAOs
        private readonly TableUserBankAccountsDAO tableUserBankAccountsDAO;
        private readonly TableChargesDAO tableChargesDAO;
        private readonly TableUserBankAccountsDetailDAO tableUserBankAccountsDetailDAO;
        private readonly TableChargesAndRefundsDetailDAO tableChargesAndRefundsDetailsDAO;

        // reference to logger
        private readonly ILogger logger;

        // Constructor
        public PaymentHandler(TableUserBankAccountsDAO tableUserBankAccountsDAO, TableUserBankAccountsDetailDAO tableUserBankAccountsDetailDAO, 
                              TableChargesDAO tableChargesDAO, TableChargesAndRefundsDetailDAO tableChargesAndRefundsDetailsDAO)
        {
            // instantiate our DAOs
            this.tableUserBankAccountsDAO = tableUserBankAccountsDAO;
            this.tableUserBankAccountsDetailDAO = tableUserBankAccountsDetailDAO;
            this.tableChargesDAO = tableChargesDAO;
            this.tableChargesAndRefundsDetailsDAO = tableChargesAndRefundsDetailsDAO;

            logger = new Logger<PaymentHandler>();
        }


        /// <summary>
        /// Debits a bank account of user
        /// </summary>
        /// <param name="stripeClient">instance of stripe client which is used for communication</param>
        /// <param name="userId">user id of user</param>
        /// <param name="chargeItemDesc">description of item being charged</param>
        /// <param name="chargeItemPrice">price of item being charged</param>
        public Charge DebitBankAccount(StripeClient stripeClient, long userId, 
                           long chargeItemPrice, string chargeItemDesc)
        {            
            // Fetch bank account(s) for this user
            List<string[]> userBankAccounts = new List<string[]>();
            tableUserBankAccountsDAO.GetBankTokens(userId).ForEach(
                                                            bankToken => userBankAccounts
                                                                            .Add(tableUserBankAccountsDetailDAO
                                                                            .GetDetails(bankToken)));
            
            // If there are no bank accounts with us
            if(userBankAccounts == null || userBankAccounts.Count == 0)
            {
                // add error
                logger.Error(nameof(LogCategories.Payment), $"Failed to charge userId { userId } a sum of { chargeItemPrice } cents due to no bank account registered");

                throw new Exception($"Failed to charge userId { userId } a sum of { chargeItemPrice } cents due to no bank account registered");
            }

            // Get stripe customer Id for creating a charge
            string stripeCustomerId = tableUserBankAccountsDAO.GetStripeCustomerId(userId);

            // Go over each bank account to find verified account
            bool bankVerified = true;
            string bankAccount = string.Empty;
            for (int inx = 0; inx < userBankAccounts.Count; inx++)
            {
                string[] account = userBankAccounts[inx];
                bankVerified = account[TableUserBankAccountsDetailDAO.TBL_COL_VERIFICATION_STATUS]
                                                                    == PaymentConstants.BANK_ACCOUNT_STATUS_VERIFIED;
                if (bankVerified)
                {
                    bankAccount = account[TableUserBankAccountsDetailDAO.TBL_COL_BANK_TOKEN];

                    try
                    {
                        #region Don't charge in reality as of now
                        /*
                         * 
                         * COMMENTED AS WE DO NOT WANT TO CHARGE USER AT THE MOMENT
                         * 
                
                        // Create a charge for the user
                        var options = new ChargeCreateOptions
                        {
                            Amount = chargeItemPrice,            // in cents,
                            Currency = "usd",
                            Customer = stripeCustomerId,
                            Description = chargeItemDesc,
                            Source = bankAccount
                        };
                        var service = new ChargeService(stripeClient);
                        return service.Create(options);
                        
                         *
                         */
                        #endregion

                        // Return mock charge for testing
                        // Charge is created with pending status
                        return new Charge()
                        {
                            Id = $"ch_0000{new Random().Next(1000, 9999)}00000000{new Random().Next(1000, 9999)}0000",
                            Object = Enum.GetName(typeof(PaymentConstants.ChargeType), PaymentConstants.ChargeType.Charge),
                            Amount = chargeItemPrice,
                            Status = Events.ChargePending.Split('.')[1],
                            Source = new BankAccount() { Id = bankAccount },
                            Description = chargeItemDesc
                        };

                    }
                    catch(StripeException se)
                    {
                        // This means we failed. So move on to the next bank account
                        // and charge that one
                        logger.Error(nameof(LogCategories.Payment), se.StripeError.Message,
                                     clob: se.StackTrace,
                                     extraInfo: $"{ MethodBase.GetCurrentMethod().DeclaringType.Name } { MethodBase.GetCurrentMethod().Name }: userId={ userId }, chargeItemPrice={ chargeItemPrice }, chargeItemDesc={ chargeItemDesc }");
                    }
                }
            }

            // If we reach here, it means user could not be charged
            // this might be either due to insufficient balance, or non validated bank account
            // as main reasons considering all other things being normal
            //
            // So throw exception here
            // Log this in database ?

            throw new Exception($"Failed to charge { chargeItemPrice } cents to user { userId } for { chargeItemDesc }");
        }

        /// <summary>
        /// Inserts a charge in database against given userId, forId
        /// </summary>
        /// <param name="userId">user id of the user</param>
        /// <param name="chargeFor">Type whose Id is in forId for which charge is made</param>
        /// <param name="forId">Id of the type for which charge happened</param>
        /// <param name="charge">charge object to be stored in database</param>
        public void InsertEntryForCharge(long userId, PaymentConstants.ChargeFor chargeFor, long forId, Charge charge)
        {
            // Insert in TblChargesAndRefunds
            tableChargesDAO.Insert(userId, Enum.GetName(typeof(PaymentConstants.ChargeFor), chargeFor), forId, charge.Id, charge.Description, charge.Source.Id);

            // Insert in TblChargesAndRefundsDetails
            tableChargesAndRefundsDetailsDAO.Insert(charge.Id, charge.Amount, charge.Status, charge.Object, charge.ToJson());
        }

        /// <summary>
        /// Inserts a charge in database against given userId, forId
        /// </summary>
        /// <param name="userId">user id of the user</param>
        /// <param name="chargeFor">Type whose Id is in forId for which charge is made</param>
        /// <param name="forId">Id of the type for which charge happened</param>
        public void InsertEntryForCharge(long userId, PaymentConstants.ChargeFor chargeFor, long forId, Charge charge, string json)
        {
            // Insert in TblChargesAndRefunds
            tableChargesDAO.Insert(userId, Enum.GetName(typeof(PaymentConstants.ChargeFor), chargeFor), forId, charge.Id, charge.Description, charge.Source.Id);

            // Insert in TblChargesAndRefundsDetails
            tableChargesAndRefundsDetailsDAO.Insert(charge.Id, charge.Amount, charge.Status, charge.Object, json);
        }
    }
}