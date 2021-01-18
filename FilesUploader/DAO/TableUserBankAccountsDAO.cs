using FilesUploader.Constants;
using FilesUploader.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.DAO
{
    /// <summary>
    /// Representation of database table
    /// TblUserBankAccounts
    /// </summary>
    public class TableUserBankAccountsDAO : DAO
    {
        // Database Table column numbers
        public const int TBL_COL_USER_ID = 0;
        public const int TBL_COL_STRIPE_CUSTOMER_ID = 1;
        public const int TBL_COL_BANK_TOKEN = 2;
        public const int TBL_MAX_COLS = 3;

        // Name of table in database
        public const string TBL_NAME = "TblUserBankAccounts";

        /// <summary>
        /// Gets Stripe customer id for this user id
        /// </summary>
        /// <param name="userId">id of the user</param>
        /// <returns></returns>
        public string GetStripeCustomerId(long userId)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@UserId", userId);

            List<string[]> row = Select("SELECT * FROM " + TBL_NAME + " WHERE UserId = @UserId", sqlParams);

            // return what we found
            return row == null || row.Count == 0 ? null : row[0][TBL_COL_STRIPE_CUSTOMER_ID];
        }

        /// <summary>
        /// Gets bank tokens for this user id
        /// Doesn't return donation account
        /// </summary>
        /// <param name="userId">id of the user</param>
        /// <returns></returns>
        public List<string> GetBankTokens(long userId)
        {
            // placeholder for result
            List<string> bankTokens = new List<string>();

            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@UserId", userId);

            // fire query
            List<string[]> dbRows = Select("SELECT * FROM " + TBL_NAME + " WHERE UserId = @UserId AND BankToken != '"+ BankUtilities.GetDonationBankAccountToken(userId) +"'", sqlParams);

            // Go over each row
            if(dbRows != null && dbRows.Count > 0)
            {
                foreach (string[] row in dbRows)
                    bankTokens.Add(row[TBL_COL_BANK_TOKEN]);
            }

            // return what we populated
            return bankTokens;
        }

        /// <summary>
        /// Gets bank tokens for this user id
        /// Doesn't return donation account
        /// </summary>
        /// <param name="userId">id of the user</param>
        /// <param name="bankToken">bank token name/id</param>
        /// <returns></returns>
        public List<string> GetBankToken(long userId, string bankToken)
        {
            // placeholder for result
            List<string> bankTokens = new List<string>();

            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@UserId", userId);
            sqlParams.Add("@BankToken", bankToken);

            // fire query
            List<string[]> dbRows = Select("SELECT * FROM " + TBL_NAME + " WHERE UserId = @UserId AND BankToken = @BankToken", sqlParams);

            // Go over each row
            if (dbRows != null && dbRows.Count > 0)
            {
                foreach (string[] row in dbRows)
                    bankTokens.Add(row[TBL_COL_BANK_TOKEN]);
            }

            // return what we populated
            return bankTokens;
        }

        /// <summary>
        /// Inserts a row into the table
        /// </summary>
        /// <param name="userId">id of the user</param>
        /// <param name="stripeCustomerId">customer id given by stripe</param>
        /// <param name="bankToken">bank token given by stripe</param>
        public void Insert(long userId, string stripeCustomerId, string bankToken)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@UserId", userId);
            sqlParams.Add("@StripeCustomerId", stripeCustomerId);
            sqlParams.Add("@BankToken", bankToken);

            // fire the query
            InsertUpdateRow("INSERT INTO " + TBL_NAME + " (UserId, StripeCustomerId, BankToken) VALUES (@UserId, @StripeCustomerId, @BankToken)", sqlParams);
        }

        /// <summary>
        /// Deletes a record from this table
        /// </summary>
        /// <param name="userId">id of the user</param>
        /// <param name="bankToken">bank token given by stripe</param>
        public void Delete(long userId, string bankToken)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@UserId", userId);
            sqlParams.Add("@BankToken", bankToken);

            // fire the query
            InsertUpdateRow("DELETE FROM " + TBL_NAME + " WHERE UserId = @UserId AND BankToken = @BankToken", sqlParams);
        }
    }
}