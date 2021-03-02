using FilesUploader.Constants;
using FilesUploader.DAO;
using FilesUploader.Handlers;
using FilesUploader.Models;
using FilesUploader.Utilities;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace FilesUploader.Controllers
{
    /// <summary>
    /// Handles the request for the ~/Account actions
    /// </summary>

    [AllowAnonymous]
    public class AccountController : Controller
    {
        // names for action for use in query param
        private string ACTION_LOGOUT = "logout";
        private string ACTION_AUTH = "auth";
        private string ACTION_ACCOUNT_CREATED = "acc_created";
        private string QUERY_KEY_R = "r";       // means who referred to this page

        // handler for catering to various actions
        private UserHandler userHandler = null;

        // handler for finding out roles for a specific user
        private RoleHandler roleHandler = null;

        // handling Stripe customer APIs
        private CustomerHandler customerHandler = null;

        // handling Stripe bank APIs
        private BankHandler bankHandler = null;

        // Reference to the DAOs
        private TableLoginInfoDAO tableLoginInfoDAO;
        private TableRoleInfoDAO roleInfoDAO;
        private TableUserDevicesDAO tableUserDevicesDAO;
        private TableUserBankAccountsDAO tableUserBankAccountsDAO;
        private TableUserBankAccountsDetailDAO tableUserBankAccountsDetailDAO;
        private TableUserTimezoneDAO tableUserTimezoneDAO;

        // Reference to stripe client
        private StripeClient stripeClient;

        /// <summary>
        /// Just a constructor
        /// </summary>
        public AccountController()
        {
            // instantiate the DAOs
            tableLoginInfoDAO = new TableLoginInfoDAO();
            roleInfoDAO = new TableRoleInfoDAO();
            tableUserDevicesDAO = new TableUserDevicesDAO();
            tableUserBankAccountsDAO = new TableUserBankAccountsDAO();
            tableUserBankAccountsDetailDAO = new TableUserBankAccountsDetailDAO();
            tableUserTimezoneDAO = new TableUserTimezoneDAO();

            // Instantiate stripe client
            stripeClient = new StripeClient(PaymentConstants.STRIPE_SECRET_KEY);

            // and the handlers
            userHandler = new UserHandler(tableLoginInfoDAO, roleInfoDAO, tableUserDevicesDAO);
            roleHandler = new RoleHandler(tableLoginInfoDAO, roleInfoDAO);
            customerHandler = new CustomerHandler(tableUserBankAccountsDAO);
            bankHandler = new BankHandler(tableUserBankAccountsDAO, tableUserBankAccountsDetailDAO);
        }

        /// <summary>
        /// Returns view for login screen
        /// </summary>
        public ActionResult Login()
        {
            // Set items from TempData to ViewBag for display
            ViewBag.Error = TempData["Error"];                // Message inside center box

            // set appropriate message in view bag
            ViewBag.Message = GetViewBagMessage();

            // and render a view
            return View();
        }

        /// <summary>
        /// Logs in a user so that he/she can access various 
        /// functionalities of application
        /// </summary>
        /// <param name="loginModel"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        //[OutputCache(NoStore = true, Duration = 0, VaryByParam = "None")]
        public ActionResult Login(LoginModel loginModel)
        {
            // If our model has a valid state
            if (ModelState.IsValid)
            {
                // If we got some data in fields
                if (!string.IsNullOrWhiteSpace(loginModel.Username) &&
                    !string.IsNullOrWhiteSpace(loginModel.Password))
                {
                    // placeholder for userId
                    long userId = -1;

                    // Check if this user is a valid user
                    if (userHandler.IsValid(loginModel.Username, loginModel.Password, out userId))
                    {
                        // and then set a authentication cookie
                        FormsAuthentication.SetAuthCookie(loginModel.Username, false);

                        // and set username and userId in session
                        Session.Add(SessionConstants.SESSION_VAR_USERNAME, loginModel.Username);
                        Session.Add(SessionConstants.SESSION_VAR_USERID, userId);
                        // and also add roles to the session 
                        Session.Add(SessionConstants.SESSION_VAR_USERROLES, roleHandler.GetRolesForUser(userId));

                        // Get Bank tokens for this user
                        List<string> bankTokensForUser = tableUserBankAccountsDAO.GetBankTokens(userId);
                        
                        // Initially assume no bank account is verified
                        ViewBag.BankAccountVerified = false;

                        // Go over each token
                        foreach (string bankToken in bankTokensForUser)
                        {
                            // and if its bank account status ia verified, set it in viewbag
                            ViewBag.BankAccountVerified |= tableUserBankAccountsDetailDAO.GetDetails(bankToken)[TableUserBankAccountsDetailDAO.TBL_COL_VERIFICATION_STATUS]
                                == PaymentConstants.BANK_ACCOUNT_STATUS_VERIFIED;
                        }

                        // and set bank verification status in session
                        Session.Add(SessionConstants.SESSION_VAR_BANK_ACCOUNT_VERIFIED, ViewBag.BankAccountVerified);
                        
                        // redirect based on user role
                        switch (GeneralUtilities.GetHighestRole(Session[SessionConstants.SESSION_VAR_USERROLES] as string[]))
                        {
                            // Redirect all users to same page
                            case TableRoleInfoDAO.ROLE_ADMIN    : 
                            case TableRoleInfoDAO.ROLE_SUPERUSER: 
                            case TableRoleInfoDAO.ROLE_USER     : // redirect to the application page
                                                                   return RedirectToAction("Topics", "Home");
                        }
                    }
                }

                // If we reach here then this user isn't valid one
                ViewBag.Error = "Invalid Username or password";
                ModelState.AddModelError("", ViewBag.Error);
            }

            // return the same view as we can't login the user
            return View();
        }

        /// <summary>
        /// Logs out a user from session
        /// </summary>
        /// <returns></returns>
        [Authorize]
        public ActionResult Logout()
        {
            // Sign out the user
            FormsAuthentication.SignOut();

            // Abandon the session
            Session.Abandon();

            // and redirect user to the login screen
            return RedirectToAction("Login", new { r = ACTION_LOGOUT });
        }

        /// <summary>
        /// Returns view for create account screen
        /// </summary>
        /// <returns></returns>
        public ActionResult Create()
        {
            // Set items from TempData to ViewBag for display
            ViewBag.Error = TempData["Error"];                // Message inside center box

            return View();
        }

        /// <summary>
        /// Creates a user account in database
        /// </summary>
        /// <param name="createModel"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CreateModel createModel)
        {
            // If our model has a valid state
            if (ModelState.IsValid)
            {
                // If we got some data in fields
                if (!string.IsNullOrWhiteSpace(createModel.Username) &&
                    !string.IsNullOrWhiteSpace(createModel.Password) &&
                    !string.IsNullOrWhiteSpace(createModel.PasswordRepeat) &&
                    !string.IsNullOrWhiteSpace(createModel.Mobile) &&
                    !string.IsNullOrWhiteSpace(createModel.Email))
                {
                    // Check if the two passwords match
                    if (createModel.Password.Equals(createModel.PasswordRepeat))
                    {
                        bool emailExists = false;
                        // Check if user already exists
                        if (!userHandler.UserExists(createModel.Username) && !userHandler.EmailExists(createModel.Email, ref emailExists))
                        {
                            // since they do, so create user account
                            long userId = userHandler.CreateAccount(createModel.Username, createModel.Password, createModel.Mobile, createModel.Email);

                            // store user's timezone if we have
                            if(!string.IsNullOrEmpty(createModel.TimezoneName))
                                tableUserTimezoneDAO.Insert(userId, createModel.TimezoneName);

                            // If we could create a user account
                            if (userId > 0) {

                                try
                                {
                                    // let us inform Stripe to create a bank account
                                    string bankIntermittentToken = bankHandler.CreateAccount(stripeClient,
                                                                                             createModel.BankAccountForm.BankAccountNumber,
                                                                                             createModel.BankAccountForm.BankRoutingNumber,
                                                                                             createModel.BankAccountForm.BankAccountName,
                                                                                             createModel.BankAccountForm.AccountType);

                                    // now let us proceed to create a Stripe Customer account
                                    // for this user, which is needed for Bank account 
                                    // attachment
                                    string stripeCustomerId = customerHandler.CreateAccount(stripeClient, userId, createModel.Username, createModel.Email);

                                    // Now that a bank accout has been created, attach it to the customer
                                    bankHandler.AttachAccount(stripeClient, userId, stripeCustomerId, bankIntermittentToken);

                                    // Since account is created send user to login screen
                                    return RedirectToAction("Login", new { r = ACTION_ACCOUNT_CREATED });
                                }
                                catch(Exception ex)
                                {
                                    // store in viewbag
                                    ViewBag.Error = ex.Message;
                                }
                            }
                        }
                        else
                        {
                            // since they don't, throw error
                            if (emailExists)
                                ViewBag.Error = "Email already registered";
                            else
                                ViewBag.Error = "Username already exists";
                        }
                    }
                    else
                    {
                        // since they don't, throw error
                        ViewBag.Error = "Passwords don't match";
                    }
                }
            }

            ModelState.AddModelError("", ViewBag.Error);
            // redirect to same view as there is an error
            return View();
        }

        /// <summary>
        /// Checks if any query paramter action is provided, 
        /// if yes, then appropriate message is set
        /// </summary>
        /// <returns></returns>
        private string GetViewBagMessage()
        {
            // no message initially
            string viewBagMsg = null;

            // We have some valid request with query string
            if (Request != null && Request.QueryString[QUERY_KEY_R] != null)
            {
                // Check if there is any message to be displayed as per query 
                // string 'action'
                if (Request.QueryString[QUERY_KEY_R].Equals(ACTION_LOGOUT))
                {
                    // If so, set appropriate message
                    viewBagMsg = "Logged out successfully. Have a nice day.";
                }
                else
                if (Request.QueryString[QUERY_KEY_R].Equals(ACTION_AUTH))
                {
                    // If so, set appropriate message
                    viewBagMsg = "Insufficient Permissions to view this page. Please login to continue.";
                }
                else
                if (Request.QueryString[QUERY_KEY_R].Equals(ACTION_ACCOUNT_CREATED))
                {
                    // If so, set appropriate message
                    viewBagMsg = "Account created successfully. Please login to continue.";
                }
            }
            

            // and return message we built
            return viewBagMsg;
        }
    }
}