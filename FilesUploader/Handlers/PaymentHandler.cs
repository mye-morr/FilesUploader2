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
        private readonly TableUsersWalletDAO tableUsersWalletDAO;
        private readonly StripeClient stripeClient;

        // reference to logger
        private readonly ILogger logger;

        // Constructor
        public PaymentHandler(TableUserBankAccountsDAO tableUserBankAccountsDAO, TableUserBankAccountsDetailDAO tableUserBankAccountsDetailDAO,
                              TableChargesDAO tableChargesDAO, TableChargesAndRefundsDetailDAO tableChargesAndRefundsDetailsDAO, TableUsersWalletDAO tableUsersWalletDAO,
                              StripeClient stripeClient)
        {
            // instantiate our DAOs
            this.tableUserBankAccountsDAO = tableUserBankAccountsDAO;
            this.tableUserBankAccountsDetailDAO = tableUserBankAccountsDetailDAO;
            this.tableChargesDAO = tableChargesDAO;
            this.tableChargesAndRefundsDetailsDAO = tableChargesAndRefundsDetailsDAO;
            this.tableUsersWalletDAO = tableUsersWalletDAO;
            this.stripeClient = stripeClient;

            logger = new Logger<PaymentHandler>();
        }

        #region public ActionResult Charge(long userId, string userMobile, long amountInCents, string reason, string extraTxt, PaymentConstants.ChargeFor chargeFor)
        /// <summary>
        /// Charges a given user a specified amount for stated reason
        /// </summary>
        /// <param name="userId">Id of user to be charged</param>
        /// <param name="userMobile">mobile number of the user who is being charged</param>
        /// <param name="amountInCents">Amount in cents to be charged</param>
        /// <param name="reason">reason for charge</param>
        /// <param name="extraTxt">extra tet like JSON for the object to be stored in charge</param>
        /// <param name="chargeFor">Reason for charge to be stored in charge row</param>
        /// <param name="forId">Id of the entity due to which charge happened like planId</param>
        /// <returns>amount charged from user</returns>
        public void Charge(long userId, string userMobile, long amountInCents, string reason, string extraTxt, 
                            PaymentConstants.ChargeFor chargeFor, long forId)
        {
            // proceed based on the user's bank account verification status
            switch (BankUtilities.HasVerifiedBankAccount(userId, tableUserBankAccountsDAO, tableUserBankAccountsDetailDAO))
            {
                // Has account verified
                case true:
                    {
                        #region Charge from bank account
                        try
                        {
                            // then debit from bank account the amount committed
                            Charge charge = DebitBankAccount(stripeClient,
                                                             userId,
                                                             amountInCents,
                                                             reason);

                            // and insert an entry in database for this charge
                            InsertEntryForCharge(userId,
                                                 chargeFor,
                                                 forId,
                                                 charge);
                        }
                        catch (Exception ex)
                        {
                            #region Log error
                            System.Diagnostics.StackTrace trace = new System.Diagnostics.StackTrace(ex, true);
                            logger.Error(nameof(LogCategories.Charge),
                                         ex.Message,
                                         clob: ex.StackTrace,
                                         extraInfo: $"line={trace.GetFrame(0).GetFileLineNumber()} /" +
                                                    $"{ MethodBase.GetCurrentMethod().DeclaringType.Name } { MethodBase.GetCurrentMethod().Name }: userId={ userId }, chargeReason={ reason }, amountCommitted={ amountInCents }");
                            #endregion

                            throw;
                        }

                        break;
                        #endregion
                    }

                // Has no account / no account verified
                case false:
                    {
                        #region Open and charge from donation account 
                        // if user doesn't have donation account
                        if (!BankUtilities.HasDonationAccount(userId, tableUserBankAccountsDAO))
                            // then open one
                            BankUtilities.OpenDonationAccount(userId, tableUserBankAccountsDAO);


                        // insert an entry in database for this charge
                        InsertEntryForCharge(userId,
                                             PaymentConstants.ChargeFor.ChillPill,
                                             -1,
                                             new Charge()
                                             {
                                                 Id = BankUtilities.GetRandomChargeId(),
                                                 Source = new BankAccount() { Id = BankUtilities.GetDonationBankAccountToken(userId) },
                                                 Description = reason,
                                                 Amount = amountInCents,
                                                 Status = Enum.GetName(typeof(PaymentConstants.ChargeStatus), PaymentConstants.ChargeStatus.Pending).ToLower(),
                                                 Object = Enum.GetName(typeof(PaymentConstants.ChargeType), PaymentConstants.ChargeType.Charge),
                                             },
                                             extraTxt);

                        #endregion

                        // insert in wallet as a negative as any amount charged will be debit only
                        tableUsersWalletDAO.Insert(userId, reason, -amountInCents);

                        // insert log
                        logger.Debug(nameof(LogCategories.Charge), $"Charged amountInCents={amountInCents} in user's(id={userId}) wallet");

                        break;
                    }
            }

            // and if we have
            if (!string.IsNullOrEmpty(userMobile))
            {
                // and get number using which we have to send SMS
                var appDefaultNum = CommunicationUtilities.GetDefaultPhoneNumber();
                // and send SMS to user for this charge that occured
                CommunicationUtilities.SendMessage(to: userMobile,
                                                   from: appDefaultNum,
                                                   message: String.Format(Strings.SmsOutboundCharge, Utils.ToDollar(amountInCents), reason));
            }

        }
        #endregion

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
            if (userBankAccounts == null || userBankAccounts.Count == 0)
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

                    }
                    catch (StripeException se)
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