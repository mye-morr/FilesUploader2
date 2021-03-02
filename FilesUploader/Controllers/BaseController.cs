using FilesUploader.Constants;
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

    }
}