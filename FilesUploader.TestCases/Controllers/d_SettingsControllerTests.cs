using FilesUploader.Constants;
using FilesUploader.Controllers;
using FilesUploader.Models;
using FilesUploader.TestCases.Constants;
using FilesUploader.TestCases.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using Xunit;

namespace FilesUploader.TestCases.Controllers
{
    /// <summary>
    /// Test Class for SettingsController
    /// </summary>
    [Collection("Sequential")]
    [TestCaseOrderer("FilesUploader.TestCases.Utilities.AlphabeticalOrderer", "FilesUploader.TestCases")]
    public class d_SettingsControllerTests
    {
        /// <summary>
        /// Tests call to GET /Settings/All
        /// </summary>
        [Fact]
        public void a_All_GetTest()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // instantiate the controller as if user is logged in
            var settingsController = Utils.GetMockControllerPostLogin(new SettingsController()) as SettingsController;

            // it should not be null
            Assert.NotNull(settingsController);

            // invoke settings/all action
            var view = settingsController.All(string.Empty) as ViewResult;

            // view should not be null
            Assert.NotNull(view);

            // get model for view
            var model = view.Model as SettingsModel;

            // model should not be null
            Assert.NotNull(model);

            // match mobile number with what we stored
            Assert.Equal(TestConstants.TEST_ACCOUNT_MOBILE, model.MobileNumber);

            // theer should be single bank account
            Assert.Single(model.BankAccounts);

            // Verify Bank account details
            Assert.Equal(PaymentConstants.BANK_ACCOUNT_STATUS_NEW, model.BankAccounts[0].BankVerificationStatus);
            Assert.NotNull(model.BankAccounts[0].BankAccountToken);
            Assert.NotNull(model.BankAccounts[0].BankName);
            Assert.Equal(TestConstants.TEST_ACCOUNT_BANK_ACC_NAME, model.BankAccounts[0].BankAccountName);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests call to POST /Settings/VerifyBankAccount
        /// </summary>
        [Fact]
        public void b_VerifyBankAccount_PostTest()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // instantiate the controller as if user is logged in
            var settingsController = Utils.GetMockControllerPostLogin(new SettingsController()) as SettingsController;

            // it should not be null
            Assert.NotNull(settingsController);

            // invoke settings/all action
            var view = settingsController.All(string.Empty) as ViewResult;

            // view should not be null
            Assert.NotNull(view);

            // get model for view
            var model = view.Model as SettingsModel;

            // model should not be null
            Assert.NotNull(model);

            // invoke settings/all action
            view = settingsController.VerifyBankAccount(new VerifyBankAccountForm()
            {
                BankAccount = model.BankAccounts[0],
                Microdeposit1 = TestConstants.TEST_ACCOUNT_BANK_MICRO_DEP_1,
                Microdeposit2 = TestConstants.TEST_ACCOUNT_BANK_MICRO_DEP_2,
            }) as ViewResult;

            // view should not be null
            Assert.NotNull(view);

            // account should be verified
            Assert.Equal("Account verified successfully", view.ViewBag.Message);

            // get model for view
            model = view.Model as SettingsModel;

            // model should not be null
            Assert.NotNull(model);

            // theer should be single bank account
            Assert.Single(model.BankAccounts);

            // Verify Bank account details
            Assert.Equal(PaymentConstants.BANK_ACCOUNT_STATUS_VERIFIED, model.BankAccounts[0].BankVerificationStatus);
            Assert.NotNull(model.BankAccounts[0].BankAccountToken);
            Assert.NotNull(model.BankAccounts[0].BankName);
            Assert.Equal(TestConstants.TEST_ACCOUNT_BANK_ACC_NAME, model.BankAccounts[0].BankAccountName);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests call to POST /Settings/UpdateMobile
        /// </summary>
        [Fact]
        public void c_UpdateMobile_PostTest()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // instantiate the controller as if user is logged in
            var settingsController = Utils.GetMockControllerPostLogin(new SettingsController()) as SettingsController;

            // it should not be null
            Assert.NotNull(settingsController);

            // invoke settings/all action
            var view = settingsController.All(string.Empty) as ViewResult;

            // view should not be null
            Assert.NotNull(view);

            // get model for view
            var model = view.Model as SettingsModel;

            // model should not be null
            Assert.NotNull(model);

            // invoke settings/update mobile action
            view = settingsController.UpdateCommunication(TestConstants.TEST_ACCOUNT_MOBILE.Substring(0, TestConstants.TEST_ACCOUNT_MOBILE.Length - 2), TestConstants.TEST_ACCOUNT_EMAIL) as ViewResult;

            // view should not be null
            Assert.NotNull(view);

            // mobile number should be updated
            Assert.Equal("Communication details updated successfully", view.ViewBag.Message);

            // get model for view
            model = view.Model as SettingsModel;

            // model should not be null
            Assert.NotNull(model);

            // match mobile number with what we updated
            Assert.Equal(TestConstants.TEST_ACCOUNT_MOBILE.Substring(0, TestConstants.TEST_ACCOUNT_MOBILE.Length - 2), model.MobileNumber);

            // update mobile number again otherwise future tests will fail
            view = settingsController.UpdateCommunication(TestConstants.TEST_ACCOUNT_MOBILE, TestConstants.TEST_ACCOUNT_EMAIL) as ViewResult;

            // view should not be null
            Assert.NotNull(view);

            // mobile number should be updated
            Assert.Equal("Communication details updated successfully", view.ViewBag.Message);

            // get model for view
            model = view.Model as SettingsModel;

            // model should not be null
            Assert.NotNull(model);

            // match mobile number with what we updated
            Assert.Equal(TestConstants.TEST_ACCOUNT_MOBILE, model.MobileNumber);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        // 

        /// <summary>
        /// Tests call to POST /Settings/UpdateTransactionManagement
        /// </summary>
        [Fact]
        public void d_UpdateTransactionManagement_PostTest()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // instantiate the controller as if user is logged in
            var settingsController = Utils.GetMockControllerPostLogin(new SettingsController()) as SettingsController;

            // it should not be null
            Assert.NotNull(settingsController);

            // invoke settings/all action
            var view = settingsController.All(string.Empty) as ViewResult;

            // view should not be null
            Assert.NotNull(view);

            // get model for view
            var model = view.Model as SettingsModel;

            // model should not be null
            Assert.NotNull(model);

            // modify model to change table name to custom table
            model.PhoneNumbersToCustomTable[0].TableName = TestConstants.TEST_TABLE_NAME;

            // invoke settings/update transaction settings action
            view = settingsController.UpdateTransactionManagement(model.PhoneNumbersToCustomTable) as ViewResult;

            // view should not be null
            Assert.NotNull(view);

            // settings r should be updated
            Assert.Equal("Transaction managament settings updated successfully", view.ViewBag.Message);

            // get model for view
            model = view.Model as SettingsModel;

            // model should not be null
            Assert.NotNull(model);

            // match tablename with what we updated
            Assert.Equal(TestConstants.TEST_TABLE_NAME, model.PhoneNumbersToCustomTable[0].TableName);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }
    }
}
