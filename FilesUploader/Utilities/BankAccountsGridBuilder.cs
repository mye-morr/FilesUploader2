using FilesUploader.DAO;
using FilesUploader.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Utilities
{
    public class BankAccountsGridBuilder
    {
        // Reference to the DAOs
        private TableUserBankAccountsDAO tableUserBankAccountsDAO;
        private TableUserBankAccountsDetailDAO tableUserBankAccountsDetailDAO;

        //Constructor
        public BankAccountsGridBuilder(TableUserBankAccountsDAO tableUserBankAccountsDAO, 
                                        TableUserBankAccountsDetailDAO tableUserBankAccountsDetailDAO)
        {
            this.tableUserBankAccountsDAO = tableUserBankAccountsDAO;
            this.tableUserBankAccountsDetailDAO = tableUserBankAccountsDetailDAO;
        }

        /// <summary>
        /// Gets all banks accounts for the user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public List<BankAccount> RetrieveData(long userId)
        {
            // bank accounts to be populated
            List<BankAccount> bankAccounts = new List<BankAccount>();

            // go over each bank token
            foreach(string bankToken in tableUserBankAccountsDAO.GetBankTokens(userId))
            {
                // and populate its details
                var row = tableUserBankAccountsDetailDAO.GetDetails(bankToken);
                bankAccounts.Add(new BankAccount()
                {
                    BankName = row[TableUserBankAccountsDetailDAO.TBL_COL_BANK_NAME],
                    BankAccountLast4 = row[TableUserBankAccountsDetailDAO.TBL_COL_ACCOUNT_NUM_LAST4],
                    BankAccountName = row[TableUserBankAccountsDetailDAO.TBL_COL_ACCOUNT_NAME],
                    BankAccountToken = row[TableUserBankAccountsDetailDAO.TBL_COL_BANK_TOKEN],
                    BankVerificationStatus = row[TableUserBankAccountsDetailDAO.TBL_COL_VERIFICATION_STATUS],
                });
            }

            // return what we found
            return bankAccounts;
        }
    }
}