using FilesUploader.Constants;
using FilesUploader.DAO;
using FilesUploader.Models;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Handlers
{
    /// <summary>
    /// Handler for all Bank related activites
    /// like create, attach, verify
    /// </summary>
    public class BankHandler
    {
        // Reference to DAOs
        private TableUserBankAccountsDAO tableUserBankAccountsDAO;
        private TableUserBankAccountsDetailDAO tableUserBankAccountsDetailDAO;

        // Constructor
        public BankHandler(TableUserBankAccountsDAO tableUserBankAccountsDAO, TableUserBankAccountsDetailDAO tableUserBankAccountsDetailDAO) 
        {
            // instantiate our DAOs
            this.tableUserBankAccountsDAO = tableUserBankAccountsDAO;
            this.tableUserBankAccountsDetailDAO = tableUserBankAccountsDetailDAO;
        }

        /// <summary>
        /// Creates a customer 
        /// </summary>
        /// <param name="bankAccountNumber"></param>
        /// <param name="bankRoutingNumber"></param>
        /// <param name="bankAccountHolderName"></param>
        /// <param name="bankAccountType"></param>
        /// <returns>Token for the bank account created [btok_]</returns>
        public string CreateAccount(StripeClient stripeClient, string bankAccountNumber, string bankRoutingNumber, string bankAccountHolderName, BankAccountType bankAccountType)
        {
            // Create data for bank token stripe service
             var options = new TokenCreateOptions
             {
                 BankAccount = new TokenBankAccountOptions
                 {
                     Country = "US",
                     Currency = "usd",
                     AccountHolderName = bankAccountHolderName,
                     AccountHolderType = Enum.GetName(typeof(BankAccountType), bankAccountType),
                     RoutingNumber = bankRoutingNumber,
                     AccountNumber = bankAccountNumber,
                 },
             };
             var service = new TokenService(stripeClient);
             var bankAccount = service.Create(options);

            // return id of bank account created
            return bankAccount.Id;
        }

        /// <summary>
        /// Attaches the bank account to a given user id
        /// </summary>
        /// <param name="userId">user Id of user</param>
        /// <param name="stripeBankCreateAccountToken">bank token returned by call to @CreateAccount function</param>
        /// <returns>Bank token [ba_] after attaching account to customer</returns>
        public string AttachAccount(StripeClient stripeClient, long userId, string stripeBankCreateAccountToken)
        {
            // invoke overloaded function
            return AttachAccount(stripeClient, userId, tableUserBankAccountsDAO.GetStripeCustomerId(userId), stripeBankCreateAccountToken);
        }

        /// <summary>
        /// Attaches the bank account to a given customer id
        /// </summary>
        /// <param name="stripeCustomerId">customer Id returned by Stripe on customer creation</param>
        /// <param name="stripeBankCreateAccountToken">bank token returned by call to @CreateAccount function</param>
        /// <returns>Bank token [ba_] after attaching account to customer</returns>
        public string AttachAccount(StripeClient stripeClient, long userId, string stripeCustomerId, string stripeBankCreateAccountToken)
        {
            // If we got nothing, we can't continue
            if (string.IsNullOrEmpty(stripeCustomerId))
                throw new Exception("Stripe Customer Id is requried to attach account");

            // Attach bank account to customer
            var bankOptions = new BankAccountCreateOptions() { Source = stripeBankCreateAccountToken };
            var bankService = new BankAccountService(stripeClient);
            var bankAccount = bankService.Create(stripeCustomerId, bankOptions);

            // Store entry in customer bank account table
            tableUserBankAccountsDAO.Insert(userId, stripeCustomerId, bankAccount.Id);

            // Store entry in customer bank account details table
            tableUserBankAccountsDetailDAO.Insert(bankAccount.Id, bankAccount.BankName, bankAccount.AccountHolderName, bankAccount.Last4, bankAccount.Status);

            // return id of bank account linked
            return bankAccount.Id;
        }

        /// <summary>
        /// Verifies bank account with Stripe
        /// </summary>
        /// <param name="stripeClient">instance of Stripe Client</param>
        /// <param name="userId">user id of the user</param>
        /// <param name="bankToken">bank token returned by stripe after bank attach</param>
        /// <param name="microdeposit1">value of microdeposit</param>
        /// <param name="microdeposit2">value of microdeposit</param>
        public void VerifyAccount(StripeClient stripeClient, long userId, string bankToken, float microdeposit1, float microdeposit2)
        {
            // Get stripe customer id from database
            string stripeCustomerId = tableUserBankAccountsDAO.GetStripeCustomerId(userId);

            // If we got nothing, we can't continue
            if (string.IsNullOrEmpty(stripeCustomerId))
                throw new Exception("Stripe Customer Id is requried to verify account");

            // invoke Stripe API to verify bank account
            var options = new BankAccountVerifyOptions
            {
                Amounts = new List<long> { 
                                            Convert.ToInt64(microdeposit1 * 100),
                                            Convert.ToInt64(microdeposit2 * 100)
                                         },
            };

            var service = new BankAccountService(stripeClient);

            // Try to verify the microdeposits with Stripe
            var bankVerification = service.Verify(
                                    stripeCustomerId,
                                    bankToken,
                                    options
                                );

            // If we didnt go well - we will not land here if verification fails, as there exception would
            // we thrown by Stripe API, but it is for safety
            if (bankVerification.Status != PaymentConstants.BANK_ACCOUNT_STATUS_VERIFIED)
                throw new Exception("Failed to verify bank account");

            // Now that bank account is verified, store the status in database
            tableUserBankAccountsDetailDAO.UpdateStatus(bankToken, bankVerification.Status);
        }
    }
}