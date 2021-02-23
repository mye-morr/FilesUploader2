using FilesUploader.DAO;
using FilesUploader.TestCases.Constants;
using FilesUploader.TestCases.Utilities;
using System;
using System.Collections.Generic;
using Xunit;
using System.IO;
using FilesUploader.Utilities;
using Utils = FilesUploader.TestCases.Utilities.Utils;

namespace FilesUploader.TestCases.Controllers
{
    /// <summary>
    /// Contains test cases which are to be run 
    /// at the end of the all test cases
    /// </summary>
    [Collection("Sequential")]
    [TestCaseOrderer("FilesUploader.TestCases.Utilities.AlphabeticalOrderer", "FilesUploader.TestCases")]
    public class y_TestsCleanup
    {
        /// <summary>
        /// Deletes files in Physical Storage
        /// </summary>
        [Fact]
        public void a_DeleteData_Files()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // get path to storage
            var storagePath = Utils.GetStorageDirectory();
            DirectoryInfo di = new DirectoryInfo($"{ storagePath }\\Temp");
            // and delete files in temp
            foreach (FileInfo file in di.GetFiles())
                file.Delete();
            foreach (DirectoryInfo dir in di.GetDirectories())
                dir.Delete(true);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Deletes all TblFiles data which was created in test cases
        /// </summary>
        [Fact]
        public void b_DeleteData_TblFiles()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // Instantitate DAO
            GenericDAO genericDAO = new GenericDAO();

            // Delete files for user
            var deleted = genericDAO.InsertUpdateRow($"DELETE FROM { TestConstants.TBL_FILES }", null);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Deletes all TblSchedule data which was created in test cases
        /// </summary>
        [Fact]
        public void c_DeleteData_TblSchedule()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // Instantitate DAO
            GenericDAO genericDAO = new GenericDAO();

            // Get Id For this user
            List<string[]> account = genericDAO.Select($"SELECT * FROM { TestConstants.TBL_LOGIN_INFO } WHERE Username = '{ TestConstants.TEST_ACCOUNT_NAME }'", null);

            // We must get account
            Assert.NotNull(account);

            // and only one account
            Assert.Single(account);

            // Get Id of this account
            var accountId = account[0][TableLoginInfoDAO.TBL_COL_ID];

            // Delete schedule for user
            var deleted = genericDAO.InsertUpdateRow($"DELETE FROM { TestConstants.TBL_SCHEDULE } WHERE UserId = { accountId }", null);

            // nothing will be deleted as we already deleted schedule
            Assert.Equal(0, deleted);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Deletes all TblEvents data which was created in test cases
        /// </summary>
        [Fact]
        public void d_DeleteData_TblEvents()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // Instantitate DAO
            GenericDAO genericDAO = new GenericDAO();
            // Delete events for user
            var deleted = genericDAO.InsertUpdateRow($"DELETE FROM { TestConstants.TBL_EVENTS } ", null);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Deletes table created by user which was created in test cases
        /// </summary>
        [Fact]
        public void f_DeleteData_Tables()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // Instantitate DAO
            GenericDAO genericDAO = new GenericDAO();

            // Get Id For this user
            List<string[]> account = genericDAO.Select($"SELECT * FROM { TestConstants.TBL_LOGIN_INFO } WHERE Username = '{ TestConstants.TEST_ACCOUNT_NAME }'", null);

            // We must get account
            Assert.NotNull(account);

            // and only one account
            Assert.Single(account);

            // Get Id of this account
            var username = account[0][TableLoginInfoDAO.TBL_COL_USERNAME];

            // Delete table for user
            var deleted = genericDAO.InsertUpdateRow($"DROP TABLE { username }_{ TestConstants.TEST_TABLE_NAME }", null);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Deletes all TblChargesAndRefundsDetail data which was created in test cases
        /// </summary>
        [Fact]
        public void g_DeleteData_TblChargesAndRefundsDetail()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // Instantitate DAO
            GenericDAO genericDAO = new GenericDAO();

            // Delete charge details
            var deleted = genericDAO.InsertUpdateRow($"DELETE FROM { TestConstants.TBL_CHARGES_REFUNDS_DETAIL }", null);

            // Delete charge details
            deleted = genericDAO.InsertUpdateRow($"DELETE FROM { TestConstants.TBL_CHARGES_REFUNDS_DETAIL }", null);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Deletes all TblCharges data which was created in test cases
        /// </summary>
        [Fact]
        public void h_DeleteData_TblCharges()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // Instantitate DAO
            GenericDAO genericDAO = new GenericDAO();
            // Delete charges for user
            var deleted = genericDAO.InsertUpdateRow($"DELETE FROM { TestConstants.TBL_CHARGES }", null);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Deletes all TblOverseerInfo and related data which was created in test cases
        /// </summary>
        [Fact]
        public void i_DeleteData_TblOverseerData()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // Instantitate DAO
            GenericDAO genericDAO = new GenericDAO();

            // Delete over seer info for user
            genericDAO.InsertUpdateRow($"DELETE FROM { TestConstants.TBL_OVERSEER_ACCESS_CODES }", null);
            genericDAO.InsertUpdateRow($"DELETE FROM { TestConstants.TBL_PLANS_APPEALS }", null);
            genericDAO.InsertUpdateRow($"DELETE FROM { TestConstants.TBL_OVERSEER_INFO }", null);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Deletes all TblPlans data which was created in test cases
        /// </summary>
        [Fact]
        public void j_DeleteData_TblPlans()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // Instantitate DAO
            GenericDAO genericDAO = new GenericDAO();

            // Delete plans for user
            var deleted = genericDAO.InsertUpdateRow($"DELETE FROM { TestConstants.TBL_PLANS }", null);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        [Fact]
        public void p_DeleteData_TblUserBankAccountsDetail()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // Instantitate DAO
            GenericDAO genericDAO = new GenericDAO();

            // Delete details of this bank account
            var deleted = genericDAO.InsertUpdateRow($"DELETE FROM { TestConstants.TBL_USER_BANK_ACCOUNTS_DETAIL }", null);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        [Fact]
        public void q_DeleteData_TblUserBankAccounts()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // Instantitate DAO
            GenericDAO genericDAO = new GenericDAO();

            // Delete bank account of user
            var deleted = genericDAO.InsertUpdateRow($"DELETE FROM { TestConstants.TBL_USER_BANK_ACCOUNTS }", null);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Deletes all the TblUserTimezone data which was created in test cases
        /// </summary>
        [Fact]
        public void r_DeleteData_TblUserTimezone()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // Instantitate DAO
            GenericDAO genericDAO = new GenericDAO();

            // Delete Roles for user
            var deleted = genericDAO.InsertUpdateRow($"DELETE FROM { TestConstants.TBL_USER_TIMEZONE }", null);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Deletes all the TblLoginInfo data which was created in test cases
        /// </summary>
        [Fact]
        public void z_DeleteData_TblLoginInfo()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // Instantitate DAO
            GenericDAO genericDAO = new GenericDAO();

            // Get Id For this user
            List<string[]> account = genericDAO.Select($"SELECT * FROM { TestConstants.TBL_LOGIN_INFO } WHERE Username = '{ TestConstants.TEST_ACCOUNT_NAME }'", null);

            // We must get account
            Assert.NotNull(account);

            // and only one account
            Assert.Single(account);

            // Get Id of this account
            var accountId = account[0][TableLoginInfoDAO.TBL_COL_ID];

            // Delete Roles for user
            var deleted = genericDAO.InsertUpdateRow($"DELETE FROM { TestConstants.TBL_ROLE_INFO } WHERE UserId = { accountId }", null);

            // must be deleted
            Assert.Equal(1, deleted);

            // Delete transaction settings for user
            deleted = genericDAO.InsertUpdateRow($"DELETE FROM { TestConstants.TBL_TRANSACTIONS_MANAGEMENT } WHERE UserId = { accountId }", null);

            // must be deleted
            Assert.Equal(CommunicationUtilities.GetPhoneNumbers().Count, deleted);

            // Delete devices of user
            deleted = genericDAO.InsertUpdateRow($"DELETE FROM { TestConstants.TBL_USER_DEVICES } WHERE UserId = { accountId }", null);

            // must be deleted
            Assert.Equal(1, deleted);

            // Delete user
            deleted = genericDAO.InsertUpdateRow($"DELETE FROM { TestConstants.TBL_LOGIN_INFO } WHERE Id = { accountId }", null);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }
    }
}
