using FilesUploader.Constants;
using FilesUploader.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Utilities
{
    /// <summary>
    /// Contains common utility for bank related operations
    /// </summary>
    public class BankUtilities
    {
        #region public static string GetDonationBankAccountToken(long userId)
        public static string GetDonationBankAccountToken(long userId) {  return $"{PaymentConstants.DONATION_BANK_TOKEN}_{userId}"; }
        #endregion

        #region public static bool HasVerifiedBankAccount(long userId, ...daos)
        /// <summary>
        /// Checks if a user given given Id has atleast one bank account verified
        /// </summary>
        /// <param name="userId">if of user</param>
        /// <returns></returns>
        public static bool HasVerifiedBankAccount(long userId, TableUserBankAccountsDAO tableUserBankAccountsDAO, TableUserBankAccountsDetailDAO tableUserBankAccountsDetailDAO)
        {
            // placeholder for result
            bool hasVerifiedBankAccount = false;

            // get bank tokens for this user
            var bankTokens = tableUserBankAccountsDAO.GetBankTokens(userId);

            // go over each token returned
            foreach (var bankToken in bankTokens)
            {
                // get details for this bank
                var bankDetails = tableUserBankAccountsDetailDAO.GetDetails(bankToken);
                if(bankDetails[TableUserBankAccountsDetailDAO.TBL_COL_VERIFICATION_STATUS] == PaymentConstants.BANK_ACCOUNT_STATUS_VERIFIED)
                {
                    hasVerifiedBankAccount = true;
                    // since we found at east one verified account
                    break;
                }
            }

            // return what we found
            return hasVerifiedBankAccount;
        }
        #endregion

        #region public static bool HasDonationAccount(long userId, ...daos)
        /// <summary>
        /// Gets is a user has a donation bank account
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="tableUserBankAccountsDAO"></param>
        /// <returns></returns>
        public static bool HasDonationAccount(long userId, TableUserBankAccountsDAO tableUserBankAccountsDAO)
        {
            // fire query via DAO to get donation accounts
            var donationAccountRows = tableUserBankAccountsDAO.GetBankToken(userId, GetDonationBankAccountToken(userId));
            // and if we found any, return true
            return donationAccountRows.Count > 0;
        }
        #endregion

        #region public static void OpenDonationAccount(long userId, ...daos)
        /// <summary>
        /// Opens donation account for given user
        /// </summary>
        /// <param name="userId">id of user</param>
        /// <param name="tableUserBankAccountsDAO"></param>
        public static void OpenDonationAccount(long userId, TableUserBankAccountsDAO tableUserBankAccountsDAO)
        {
            // Create donation account
            tableUserBankAccountsDAO.Insert(userId, $"{PaymentConstants.DONATION_STRIPE_ID}_{userId}", GetDonationBankAccountToken(userId));
        }
        #endregion

        #region public static string GetRandomChargeId()
        public static string GetRandomChargeId()
        {
            return $"ch_{Guid.NewGuid().ToString().Replace("-", string.Empty)}".Substring(0, 34);
        }
        #endregion
    }
}