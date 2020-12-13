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

namespace FilesUploader.Controllers
{
    /// <summary>
    /// Controller to render and handle user settings page(s)
    /// </summary>
    [Authorize(Roles = TableRoleInfoDAO.ROLE_USER_SUPERUSER_ADMIN)]
    public class SettingsController : Controller
    {
        // Reference to the DAOs
        private TableUserBankAccountsDAO tableUserBankAccountsDAO;
        private TableUserBankAccountsDetailDAO tableUserBankAccountsDetailDAO;
        private TableUserDevicesDAO tableUserDevicesDAO;
        private TableFilesDAO tableFilesDAO = null;
        private TablePlansDAO tablePlansDAO = null;
        private UserTablesDAO userTablesDAO = null;
        private TableUserTimezoneDAO tableUserTimezoneDAO = null;
        private TableLoginInfoDAO tableLoginInfoDAO = null;

        // Builder for bank accounts
        private BankAccountsGridBuilder bankAccountsGridBuilder;

        // Handler for bank verification
        private BankHandler bankHandler;

        // handling Stripe customer APIs
        private CustomerHandler customerHandler = null;

        // Reference to stripe client
        private StripeClient stripeClient;

        //Constructor
        public SettingsController()
        {
            // Instantiate stripe client
            stripeClient = new StripeClient(PaymentConstants.STRIPE_SECRET_KEY);

            // instantiate DAOs
            tableUserBankAccountsDAO = new TableUserBankAccountsDAO();
            tableUserBankAccountsDetailDAO = new TableUserBankAccountsDetailDAO();
            tableUserDevicesDAO = new TableUserDevicesDAO();
            tableFilesDAO = new TableFilesDAO();
            tablePlansDAO = new TablePlansDAO();
            userTablesDAO = new UserTablesDAO();
            tableUserTimezoneDAO = new TableUserTimezoneDAO();
            tableLoginInfoDAO = new TableLoginInfoDAO();

            // instantiate builder
            bankAccountsGridBuilder = new BankAccountsGridBuilder(tableUserBankAccountsDAO, tableUserBankAccountsDetailDAO);

            // instantiate handlers
            bankHandler = new BankHandler(tableUserBankAccountsDAO, tableUserBankAccountsDetailDAO);
            customerHandler = new CustomerHandler(tableUserBankAccountsDAO);
        }

        /// <summary>
        /// Renders All Settings View
        /// </summary>
        /// <returns></returns>
        public ActionResult All(string msg, bool isError = false)
        {
            // Add incoming msg to Viewbag
            if (isError)
                ViewBag.Error = msg;
            else
                ViewBag.Message = msg;

            // If the session is established
            if (Session[GeneralConstants.SESSION_VAR_USERID] != null)
            {
                // Populate view bag for menu items
                PopulateViewBag("Settings");

                // ger current user's id
                long userId = Int64.Parse(Session[GeneralConstants.SESSION_VAR_USERID].ToString());

                SettingsModel settingsModel = new SettingsModel()
                {
                    // Get all bank accounts for this user
                    BankAccounts = bankAccountsGridBuilder.RetrieveData(userId),
                    MobileNumber = tableUserDevicesDAO.Select(userId),
                    Timezone = tableUserTimezoneDAO.Select(userId),
                    Email = tableLoginInfoDAO.Select(userId)?[TableLoginInfoDAO.TBL_COL_EMAIL]
                };

                //  and pass to model view
                return View("All", settingsModel);
            }

            // else redirect user to login page
            return RedirectToAction("Login", "Account", new { r = "auth" });
        }

        /// <summary>
        /// Updates timezone of user
        /// </summary>
        /// <param name="timezone">selected timezone</param>
        /// <returns></returns>
        public ActionResult UpdateTimezone(string timezone)
        {
            // If the session is established
            if (Session[GeneralConstants.SESSION_VAR_USERID] != null)
            {
                try
                {
                    // insert or update user's timezone
                    tableUserTimezoneDAO.InsertOrUpdate(Int64.Parse(Session[GeneralConstants.SESSION_VAR_USERID].ToString()), timezone);
                }
                catch (Exception e)
                {
                    return All(e.Message, true);
                }

                //  and invoke all settings view
                return All("Timezone updated successfully");
            }

            // else redirect user to login page
            return RedirectToAction("Login", "Account", new { r = "auth" });
        }

        /// <summary>
        /// Updates mobile/email number of user
        /// </summary>
        /// <param name="mobileNumber">mobile number to be updated</param>
        /// <param name="email">email address to update</param>
        /// <returns></returns>
        public ActionResult UpdateCommunication(string mobileNumber, string email)
        {
            // If the session is established
            if (Session[GeneralConstants.SESSION_VAR_USERID] != null)
            {
                try
                {
                    // handle via DAOs
                    tableUserDevicesDAO.Update(Int64.Parse(Session[GeneralConstants.SESSION_VAR_USERID].ToString()), mobileNumber);
                    tableLoginInfoDAO.UpdateEmail(Int64.Parse(Session[GeneralConstants.SESSION_VAR_USERID].ToString()), email);
                }
                catch(Exception e)
                {
                    return All(e.Message, true);
                }

                //  and invoke all settings view
                return All("Communication details updated successfully");
            }

            // else redirect user to login page
            return RedirectToAction("Login", "Account", new { r = "auth" });
        }

        /// <summary>
        /// Verifies given bank account
        /// Verify Bank account has following parameters
        /// </summary>
        /// <param name="bankToken">baken token of accoutn to be verified</param>
        /// <param name="microdeposit1">value of micrdeposit 1</param>
        /// <param name="microdeposit2">value of micrdeposit 2</param>
        /// <returns></returns>
        public ActionResult VerifyBankAccount(VerifyBankAccountForm verifyBankAccountForm)
        {
            // If the session is established
            if (Session[GeneralConstants.SESSION_VAR_USERID] != null)
            {
                // and model state is valid
                if(ModelState.IsValid)
                {
                    try
                    {
                        // verify via handler
                        bankHandler.VerifyAccount(stripeClient,
                                              Int64.Parse(Session[GeneralConstants.SESSION_VAR_USERID].ToString()),
                                              verifyBankAccountForm.BankAccount.BankAccountToken,
                                              verifyBankAccountForm.Microdeposit1,
                                              verifyBankAccountForm.Microdeposit2);

                        return All("Account verified successfully");
                    }
                    catch (Exception e)
                    {
                        return All(e.Message, true);
                    }
                }

                // Modal has error
                return View();
            }

            // else redirect user to login page
            return RedirectToAction("Login", "Account", new { r = "auth" });
        }

        /// <summary>
        /// Adds a new bank account for user
        /// </summary>
        /// <param name="bankAccountForm">various fields filled by user</param>
        /// <returns></returns>
        public ActionResult AddBankAccount(BankAccountForm bankAccountForm)
        {
            // If the session is established
            if (Session[GeneralConstants.SESSION_VAR_USERID] != null)
            {
                // and model state is valid
                if (ModelState.IsValid)
                {
                    try
                    {
                        // get userid from session
                        long userId = Int64.Parse(Session[GeneralConstants.SESSION_VAR_USERID].ToString());

                        // fetch user's email
                        var userEmail = tableLoginInfoDAO.Select(userId)[TableLoginInfoDAO.TBL_COL_EMAIL];

                        // let us inform Stripe to create a bank account
                        string bankIntermittentToken = bankHandler.CreateAccount(stripeClient,
                                                                                 bankAccountForm.BankAccountNumber,
                                                                                 bankAccountForm.BankRoutingNumber,
                                                                                 bankAccountForm.BankAccountName,
                                                                                 bankAccountForm.AccountType);

                        // Check if we have stripe customer id for this user already in database
                        string stripeCustomerId = tableUserBankAccountsDAO.GetStripeCustomerId(userId);

                        // and if we dont have
                        if (string.IsNullOrEmpty(stripeCustomerId))
                        {
                            // then let us proceed to create a Stripe Customer account
                            // for this user, which is needed for Bank account 
                            // attachment
                            stripeCustomerId = customerHandler.CreateAccount(stripeClient, userId, Session[GeneralConstants.SESSION_VAR_USERNAME].ToString(), userEmail);

                        }
                        // Now that a bank accout has been created, attach it to the customer
                        bankHandler.AttachAccount(stripeClient, userId, stripeCustomerId, bankIntermittentToken);

                        //  and invoke all settings view
                        return All("Bank account added successfully.");

                    }
                    catch (Exception ex)
                    {
                        // modal has error
                        return All(ex.Message, true);
                    }
                }

                return View();
            }

            // else redirect user to login page
            return RedirectToAction("Login", "Account", new { r = "auth" });
        }

        /// <summary>
        /// Populates items in ViewBag which are common for many views
        /// </summary>
        private void PopulateViewBag(string type)
        {
            // Set type for this page
            ViewBag.PageType = type;

            // All topics for a user
            ViewBag.Topics = tableFilesDAO.SelectAllTopics(Int64.Parse(Session[GeneralConstants.SESSION_VAR_USERID].ToString()));

            // Set table in viewbag for display in menu
            ViewBag.Tables = userTablesDAO.GetTables(Session[GeneralConstants.SESSION_VAR_USERNAME].ToString());
        }
    }
}