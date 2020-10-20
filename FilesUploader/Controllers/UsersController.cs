using FilesUploader.Constants;
using FilesUploader.DAO;
using FilesUploader.Handlers;
using FilesUploader.Models;
using FilesUploader.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace FilesUploader.Controllers
{
    /// <summary>
    /// Controller for User Management Page
    /// Only User with Role Admin can access this page
    /// </summary>
    [Authorize(Roles = TableRoleInfoDAO.ROLE_ADMIN)]
    public class UsersController : Controller
    {
        // Handler to process requests
        private UserManagementHandler userManagementHandler = null;

        // Reference to our DAOs
        TableLoginInfoDAO tableLoginInfoDAO = null;
        TableRoleInfoDAO tableRoleInfoDAO = null;
        TableOverseesInfoDAO tableOverseesInfoDAO = null;
        TableFilesDAO tableFilesDAO = null;
        UserTablesDAO userTablesDAO = null;

        // Refernce to our Grid Builder
        UsersGridBuilder usersGridBuilder = null;

        /// <summary>
        /// Just a contructor
        /// </summary>
        public UsersController()
        {
            // Instantiate our DAOs
            tableLoginInfoDAO       = new TableLoginInfoDAO();
            tableRoleInfoDAO        = new TableRoleInfoDAO();
            tableOverseesInfoDAO    = new TableOverseesInfoDAO();
            tableFilesDAO           = new TableFilesDAO();
            userTablesDAO           = new UserTablesDAO();

            // Instantiate our handler
            this.userManagementHandler = new UserManagementHandler(tableLoginInfoDAO, tableRoleInfoDAO, tableOverseesInfoDAO, tableFilesDAO);

            // Instantiate our grid builder
            usersGridBuilder = new UsersGridBuilder(tableLoginInfoDAO, tableRoleInfoDAO, tableOverseesInfoDAO, tableFilesDAO);
        }

        /// <summary>
        /// Renders the User Management View
        /// </summary>
        /// <returns></returns>
        public ActionResult Management()
        {
            // Populate the view bag for menu items
            PopulateViewBag("management");

            // Model for this controller
            UserManagementModel userManagementModel = new UserManagementModel();
            
            // Populate our users            
            userManagementModel.UserInfo = usersGridBuilder.RetrieveData();

            // return view with model
            return View(userManagementModel);
        }

        /// <summary>
        /// Renders the User Details View
        /// </summary>
        /// <returns></returns>
        public ActionResult Detail(string username)
        {
            // Populate the view bag for menu items
            PopulateViewBag("management");

            // if username came as a param
            if (!string.IsNullOrEmpty(username))
            {

                // Model for this controller
                UserDetailsForm userDetailsForm = new UserDetailsForm();

                // Pick a user from the dictionary
                userDetailsForm.UserInfo = userManagementHandler.BuildUser(username);

                // return view with model
                return View(userDetailsForm);
            }

            // return view without model
            return View();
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