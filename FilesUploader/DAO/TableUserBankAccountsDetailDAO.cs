using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.DAO
{
    /// <summary>
    /// Representation of database table
    /// TblUserBankAccountsDetail
    /// </summary>
    public class TableUserBankAccountsDetailDAO : DAO
    {
        // Database Table column numbers
        public const int TBL_COL_BANK_TOKEN = 0;
        public const int TBL_COL_BANK_NAME = 1;
        public const int TBL_COL_ACCOUNT_NAME = 2;
        public const int TBL_COL_ACCOUNT_NUM_LAST4 = 3;
        public const int TBL_COL_VERIFICATION_STATUS = 4;
        public const int TBL_MAX_COLS = 5;

        // Name of table in database
        public const string TBL_NAME = "TblUserBankAccountsDetail";

        /// <summary>
        /// Gets details for given bank token
        /// </summary>
        /// <param name="bankToken">bank token given by stripe</param>
        /// <returns></returns>
        public string[] GetDetails(string bankToken)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@BankToken", bankToken);

            // fire via base
            List<string[]> row = Select("SELECT * FROM " + TBL_NAME + " WHERE BankToken = @BankToken", sqlParams);

            // return what we found
            return row[0];
        }

        /// <summary>
        /// Inserts a row in this table
        /// </summary>
        /// <param name="bankToken">bank token id given by stripe</param>
        /// <param name="bankName">bank name provided by stripe</param>
        /// <param name="accNumLast4">last four digits of account number</param>
        /// <param name="bankToken">bank token returned by stripe</param>
        /// <param name="status">status - verified / unverified</param>
        public void Insert(string bankToken, string bankName, string accName, string accNumLast4, string status)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@BankToken", bankToken);
            sqlParams.Add("@BankName", bankName);
            sqlParams.Add("@AccountName", accName);
            sqlParams.Add("@AccountNumLast4", accNumLast4);            
            sqlParams.Add("@VerificationStatus", status);

            // fire the query
            InsertUpdateRow("INSERT INTO " + TBL_NAME + " (BankToken, BankName, AccountName, AccountNumLast4, VerificationStatus) VALUES (@BankToken, @BankName, @AccountName, @AccountNumLast4, @VerificationStatus)", sqlParams);
        }

        /// <summary>
        /// Updates status for given bank token
        /// </summary>
        /// <param name="bankToken">bank token of the bank</param>
        /// <param name="status">status to be updated</param>
        public void UpdateStatus(string bankToken, string status)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@BankToken", bankToken);
            sqlParams.Add("@VerificationStatus", status);

            // fire the query
            InsertUpdateRow("UPDATE " + TBL_NAME + " SET VerificationStatus = @VerificationStatus WHERE BankToken = @BankToken", sqlParams);
        }

        /// <summary>
        /// Deletes a row in this table
        /// </summary>
        /// <param name="bankToken">bank token id given by stripe</param>
        public void Delete(string bankToken)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@BankToken", bankToken);

            // fire the query
            InsertUpdateRow("DELETE FROM " + TBL_NAME + " WHERE BankToken = @BankToken", sqlParams);
        }
    }
}