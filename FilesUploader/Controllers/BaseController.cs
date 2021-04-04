using FilesUploader.Constants;
using FilesUploader.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace FilesUploader.Controllers
{
    /// <summary>
    /// Root of all controller
    /// </summary>
    public class BaseController : Controller
    {
        #region DAOs
        protected readonly TableFilesDAO tableFilesDAO = null;
        protected readonly UserTablesDAO userTablesDAO = null;
        #endregion

        #region public long UserId
        public long UserId
        {
            get
            {
                if (Session == null || Session[SessionConstants.SESSION_VAR_USERID] == null)
                    return -1;

                return Int64.Parse(Session[SessionConstants.SESSION_VAR_USERID].ToString());
            }
        }
        #endregion

        #region public string Username
        public string Username
        {
            get
            {
                if (Session == null || Session[SessionConstants.SESSION_VAR_USERNAME] == null)
                    return null;

                return Session[SessionConstants.SESSION_VAR_USERNAME].ToString();
            }
        }
        #endregion

        #region public bool HasValidUserId
        public bool HasValidUserId
        {
            get
            {
                return Session[SessionConstants.SESSION_VAR_USERID] != null;
            }
        }
        #endregion

        #region public string BaseUrl
        public string BaseUrl
        {
            get => Request.Url.Scheme + "://" + Request.Url.Authority + Request.ApplicationPath?.TrimEnd('/') + "/";
        }
        #endregion

        public BaseController()
        {
            Initialize();

            // instantitate DAOs
            tableFilesDAO = new TableFilesDAO();
            userTablesDAO = new UserTablesDAO();
        }

        /// <summary>
        /// Initialized common values across app
        /// </summary>
        protected void Initialize()
        {
            
        }

        #region protected ActionResult RedirectToLoginPage()
        protected ActionResult RedirectToLoginPage()
        {
            return RedirectToAction("Login", "Account", new { r = "auth" });
        }
        #endregion

        #region protected virtual void PopulateViewBag(string type)
        /// <summary>
        /// Populates items in ViewBag which are common for many views
        /// </summary>
        protected virtual void PopulateViewBag(string type)
        {
            // Set type for this page
            ViewBag.PageType = type;

            // All topics for a user
            ViewBag.Topics = tableFilesDAO.SelectAllTopics(UserId);

            // Set table in viewbag for display in menu
            ViewBag.Tables = userTablesDAO.GetTables(Username);
        }
        #endregion
    }
}