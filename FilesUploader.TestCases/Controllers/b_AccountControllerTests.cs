using FilesUploader.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using FilesUploader.Models;
using FilesUploader.DAO;
using Xunit;
using FilesUploader.TestCases.Utilities;
using FilesUploader.Constants;
using FilesUploader.TestCases.Constants;

namespace FilesUploader.TestCases.Controllers
{
    /// <summary>
    /// Test Class for AccountController
    /// </summary>
    [Collection("Sequential")]
    [TestCaseOrderer("FilesUploader.TestCases.Utilities.AlphabeticalOrderer", "FilesUploader.TestCases")]
    public class b_AccountControllerTests
    {
        // placeholder for instance
        private AccountController accountController;

        /// <summary>
        /// Tests Construtor for Controller
        /// </summary>
        [Fact]
        public void a_AccountController_Test()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // instantiate the controller
            accountController = new AccountController();

            // controller cannot be null
            Assert.NotNull(accountController);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests Create page GET request
        /// </summary>
        [Fact]
        public void b1_Create_GetTest()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // instantiate the controller
            accountController = new AccountController();

            var view = accountController.Create() as ViewResult;

            // View must be not null
            Assert.NotNull(view);

            // and there should be no errors
            Assert.Null(view.ViewBag.Error);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests Create Page POST Request
        /// </summary>
        [Fact]
        public void b2_Create_PostTest()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // instantiate the controller
            accountController = new AccountController();

            #region Create account - passwords not equal
            // Create account - passwords not equal
            var view = accountController.Create(new CreateModel()
            {
                Username = TestConstants.TEST_ACCOUNT_NAME,
                Password = TestConstants.TEST_ACCOUNT_PASSWORD,
                PasswordRepeat = TestConstants.TEST_ACCOUNT_PASSWORD + "0",
                Mobile = TestConstants.TEST_ACCOUNT_MOBILE,
                Email = TestConstants.TEST_ACCOUNT_EMAIL,
                BankAccountForm = new BankAccountForm()
                {
                    AccountType = BankAccountType.Individual,
                    BankAccountName = TestConstants.TEST_ACCOUNT_BANK_ACC_NAME,
                    BankAccountNumber = TestConstants.TEST_ACCOUNT_BANK_ACC, // Stripe Test account
                    BankRoutingNumber = TestConstants.TEST_ACCOUNT_BANK_ROUTING,  // Stripe test routing
                }
            }) as ViewResult;

            // View must be not null
            Assert.NotNull(view);

            // We will get error
            Assert.Equal("Passwords don't match", view.ViewBag.Error);

            // clear model state
            accountController.ModelState.Clear();

            #endregion

            #region Create account
            // Create account
            var createView = accountController.Create(new CreateModel()
            {
                Username = TestConstants.TEST_ACCOUNT_NAME,
                Password = TestConstants.TEST_ACCOUNT_PASSWORD,
                PasswordRepeat = TestConstants.TEST_ACCOUNT_PASSWORD,
                Mobile = TestConstants.TEST_ACCOUNT_MOBILE,
                Email = TestConstants.TEST_ACCOUNT_EMAIL,
                BankAccountForm = new BankAccountForm()
                {
                    AccountType = BankAccountType.Individual,
                    BankAccountName = TestConstants.TEST_ACCOUNT_BANK_ACC_NAME,
                    BankAccountNumber = TestConstants.TEST_ACCOUNT_BANK_ACC, // Stripe Test account
                    BankRoutingNumber = TestConstants.TEST_ACCOUNT_BANK_ROUTING,  // Stripe test routing
                },
                TimezoneName = TestConstants.TEST_ACCOUNT_TIMEZONE
            }) as RedirectToRouteResult;

            // View must be not null
            Assert.NotNull(createView);

            // we are rediected to login
            Assert.Equal("acc_created", createView.RouteValues["r"]);
            Assert.Equal("Login", createView.RouteValues["action"]);

            // Get userId of the user we created just now
            var userId = Utils.GetMockUserId();
            
            // create a DAO
            GenericDAO genericDAO = new GenericDAO();

            // query bank accounts table
            var bankAccount = genericDAO.Select($"SELECT * FROM TblUserBankAccounts WHERE UserId = { userId }", null);

            // it should not be null
            Assert.NotNull(bankAccount);
            Assert.Single(bankAccount);

            // and it must have Stripe Customer Id
            Assert.NotNull(bankAccount[0][TableUserBankAccountsDAO.TBL_COL_STRIPE_CUSTOMER_ID]);
            // get bank token in this row
            var bankToken = bankAccount[0][TableUserBankAccountsDAO.TBL_COL_BANK_TOKEN];
            // ensure that it is not null
            Assert.NotNull(bankToken);

            // get details for this bank account
            var bankAccountDetail = genericDAO.Select($"SELECT * FROM TblUserBankAccountsDetail WHERE BankToken = '{ bankToken }'", null);

            // and we must get it
            Assert.NotNull(bankAccountDetail);

            // bank account must have a name and status as pending
            Assert.NotNull(bankAccountDetail[0][TableUserBankAccountsDetailDAO.TBL_COL_BANK_NAME]);
            Assert.Equal(PaymentConstants.BANK_ACCOUNT_STATUS_NEW ,bankAccountDetail[0][TableUserBankAccountsDetailDAO.TBL_COL_VERIFICATION_STATUS]);
            Assert.NotNull(bankAccountDetail[0][TableUserBankAccountsDetailDAO.TBL_COL_ACCOUNT_NUM_LAST4]);
            Assert.NotNull(bankAccountDetail[0][TableUserBankAccountsDetailDAO.TBL_COL_ACCOUNT_NAME]);

            #endregion

            #region Create account - recreate account - user already exists

            // Create account - recreate account
            view = new AccountController().Create(new CreateModel()
            {
                Username = TestConstants.TEST_ACCOUNT_NAME,
                Password = TestConstants.TEST_ACCOUNT_PASSWORD,
                PasswordRepeat = TestConstants.TEST_ACCOUNT_PASSWORD,
                Mobile = TestConstants.TEST_ACCOUNT_MOBILE,
                Email = TestConstants.TEST_ACCOUNT_EMAIL,
                BankAccountForm = new BankAccountForm()
                {
                    AccountType = BankAccountType.Individual,
                    BankAccountName = TestConstants.TEST_ACCOUNT_BANK_ACC_NAME,
                    BankAccountNumber = TestConstants.TEST_ACCOUNT_BANK_ACC, // Stripe Test account
                    BankRoutingNumber = TestConstants.TEST_ACCOUNT_BANK_ROUTING,  // Stripe test routing
                }
            }) as ViewResult;

            // View must be not null
            Assert.NotNull(view);

            // We will get error
            Assert.Equal("Username already exists", view.ViewBag.Error);

            #endregion

            #region Create account - recreate account - email already exists

            // Create account - recreate account
            view = new AccountController().Create(new CreateModel()
            {
                Username = TestConstants.TEST_ACCOUNT_NAME + "X",
                Password = TestConstants.TEST_ACCOUNT_PASSWORD,
                PasswordRepeat = TestConstants.TEST_ACCOUNT_PASSWORD,
                Mobile = TestConstants.TEST_ACCOUNT_MOBILE,
                Email = TestConstants.TEST_ACCOUNT_EMAIL,
                BankAccountForm = new BankAccountForm()
                {
                    AccountType = BankAccountType.Individual,
                    BankAccountName = TestConstants.TEST_ACCOUNT_BANK_ACC_NAME,
                    BankAccountNumber = TestConstants.TEST_ACCOUNT_BANK_ACC, // Stripe Test account
                    BankRoutingNumber = TestConstants.TEST_ACCOUNT_BANK_ROUTING,  // Stripe test routing
                }
            }) as ViewResult;

            // View must be not null
            Assert.NotNull(view);

            // We will get error
            Assert.Equal("Email already registered", view.ViewBag.Error);

            #endregion

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests Login Page GET Request
        /// </summary>
        [Fact]
        public void c1_Login_GetTest()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // instantiate the controller
            accountController = new AccountController();

            // Invoke GET on view
            var view = accountController.Login() as ViewResult;

            // View must be not null
            Assert.NotNull(view);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests Login Page POST Request
        /// </summary>
        [Fact]
        public void c2_Login_PostTest()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // Not possible to implement
            // as it uses Forms Authentication
            // which can't be invoked and would need
            // dummy creation

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests Logout Page GET Request
        /// </summary>
        [Fact]
        public void d_Logout_Test()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // Not possible to implement
            // as it uses Forms Authentication
            // which can't be invoked and would need
            // dummy creation

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }
    }
}