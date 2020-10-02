using FilesUploader.Constants;
using FilesUploader.DAO;
using FilesUploader.Handlers;
using FilesUploader.Models;
using FilesUploader.Utilities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebGrease.Activities;

namespace FilesUploader.Controllers
{
    /// <summary>
    /// This class is the controller for the Home Page
    /// of our application. It contains all actions which
    /// are possible on our Home Page
    /// </summary>
    [Authorize(Roles = TableRoleInfoDAO.ROLE_USER_SUPERUSER_ADMIN)]
    public class HomeController : Controller
    {
        // Query string fro topic
        private static string QUERY_STR_TOPIC = "t";

        // Handler for the files which are uploaded
        private FileHandler fileHandler = null;

        // Handler for the plans which are uploaded
        private PlanHandler planHandler = null;

        // Reference to Database
        private TableFilesDAO tableFilesDAO = null;
        private TablePlansDAO tablePlansDAO = null;

        // builder utility for files grid
        FilesGridBuilder gridBuilder = null;

        // builder utility for our plans grid
        PlansGridBuilder plansGridBuilder = null;

        /// <summary>
        /// Constructor
        /// </summary>
        public HomeController()
        {
            // Connect to Database
            tableFilesDAO = new TableFilesDAO();
            tablePlansDAO = new TablePlansDAO();

            // instantiate handlers
            fileHandler = new FileHandler(tableFilesDAO);
            planHandler = new PlanHandler(tablePlansDAO);

            // instantitate builder utility for grid
            gridBuilder = new FilesGridBuilder(tableFilesDAO);
            plansGridBuilder = new PlansGridBuilder(tablePlansDAO);
        }

        /// <summary>
        /// Root action which is invoked when page is addressed /Home/Plans
        /// </summary>
        /// <returns>View for the page</returns>
        public ActionResult Plans()
        {
            // If the session is established
            if (Session[GeneralConstants.SESSION_VAR_USERID] != null)
            {
                // get data for this model
                PlansModel plansModel = new PlansModel();
                plansModel.Plans = plansGridBuilder.RetrieveData(Int64.Parse(Session[GeneralConstants.SESSION_VAR_USERID].ToString()));

                // All topics for a user needed for display in menu
                ViewBag.Topics = tableFilesDAO.SelectAllTopics(Int64.Parse(Session[GeneralConstants.SESSION_VAR_USERID].ToString()));

                //  and pass to model view
                return View(plansModel);
            }

            // else redirect user to login page
            return RedirectToAction("Login", "Account", new { r = "auth" });
        }

        /// <summary>
        /// Root action which is invoked when create new plan is invoked in /Home/Plans
        /// </summary>
        /// <returns>View for the page</returns>
        [HttpPost]
        public ActionResult Plans(CreatePlan createPlan)
        {
            // If our model has a valid state
            if (ModelState.IsValid)
            {
                // If the session is established
                if (Session[GeneralConstants.SESSION_VAR_USERID] != null)
                {
                    // invoke handler funtion to do the job
                    planHandler.CreatePlan(Int64.Parse(Session[GeneralConstants.SESSION_VAR_USERID].ToString()),
                        createPlan.Name, createPlan.DtDue);

                    // redirect to plans page
                    return RedirectToAction("Plans");
                }
            }

            // return to plans page
            return View("Plans");
        }

        /// <summary>
        /// Root action which is invoked when page is addressed
        /// </summary>
        /// <returns>View for the page</returns>
        public ActionResult Topics()
        {
            // If the session is established
            if (Session[GeneralConstants.SESSION_VAR_USERID] != null)
            {
                // Obtain a topic name from query param
                string topic = Request.QueryString[QUERY_STR_TOPIC];

                // If no topic is provided
                if(string.IsNullOrWhiteSpace(topic))
                {
                    // then choose default topic
                    topic = GeneralConstants.DEFAULT_TOPIC;
                }

                // Read values from database
                HomeModel model = new HomeModel();
                model.UploadedItems = gridBuilder.RetrieveData(Int64.Parse(Session[GeneralConstants.SESSION_VAR_USERID].ToString()), topic);

                // Set items from TempData to ViewBag for display
                ViewBag.FilesCount = TempData["FilesCount"];            // UploadFiles
                ViewBag.NewRelativePath = TempData["NewRelativePath"];  // MoveFile
                ViewBag.ExistingName = TempData["ExistingName"];        // MoveFile
                ViewBag.Action = TempData["Action"];                   // Last Action Triggered
                ViewBag.Topic = topic;                                 // Topic choosen by user
                
                // All topics for a user
                ViewBag.Topics = tableFilesDAO.SelectAllTopics(Int64.Parse(Session[GeneralConstants.SESSION_VAR_USERID].ToString()));

                //  and pass to model view
                return View(model);
            }

            // else redirect user to login page
            return RedirectToAction("Login", "Account", new { r = "auth" });
        }

        /// <summary>
        /// Action for event UploadFiles
        /// </summary>
        /// <param name="model">model associated with view</param>
        /// <returns>redirects to a success page</returns>
        [HttpPost]
        public ActionResult UploadFiles(HomeModel model)
        {
            // If our model has a valid state
            if (ModelState.IsValid)
            {
                // If the session is established
                if (Session[GeneralConstants.SESSION_VAR_USERID] != null)
                {
                    // Perform this action with handler
                    fileHandler.Save(Int64.Parse(Session[GeneralConstants.SESSION_VAR_USERID].ToString()),
                                 Server.MapPath(GeneralConstants.UPLOAD_DIR_RELATIVE_SERVER),
                                 GeneralConstants.UPLOAD_DIR_RELATIVE_WEB,
                                 model.UploadForm.Name,
                                 model.UploadForm.Topic,
                                 model.UploadForm.files);

                    // Set the state in TempData for information to user
                    TempData["FilesCount"] = model.UploadForm.files.Length;
                    TempData["Action"] = "UploadFiles";

                    // and redirect to home page of this topic 
                    return RedirectToAction("Topics", new { t = model.UploadForm.Topic });
                }

                // else redirect user to login page
                return RedirectToAction("Login", "Account", new { r = "auth" });
            }

            // else our model has error, so return is back
            return View("Topics", model);
        }

        /// <summary>
        /// Action for DownloadFile event
        /// Used for downloading a single file when it is clicked by user
        /// </summary>
        /// <param name="filePath">Relative Path of the file</param>
        /// <returns>File which is requested for download</returns>
        public FileResult DownloadFile(string filePath)
        {
            if (!string.IsNullOrEmpty(filePath))
            {
                // Check if this file belongs to current user
                if (fileHandler.IsUsersFile(Int64.Parse(Session[GeneralConstants.SESSION_VAR_USERID].ToString()),
                    filePath))
                {
                    string fileName = Path.GetFileName(filePath);
                    string folderName = FileUtilities.GetUniqueFolderName(filePath);
                    string contentType = FileUtilities.GetFileType(filePath);
                    string filePathOnServer = Server.MapPath(GeneralConstants.UPLOAD_DIR_RELATIVE_SERVER + folderName + "\\" + fileName);
                    return File(filePathOnServer, contentType, FileUtilities.GetOriginalFileName(fileName));
                }
            }

            return null;
        }

        /// <summary>
        /// Action for DownloadFiles event
        /// Used for downloading a multiple files as zip when download button is clicked by user
        /// </summary>
        /// <param name="id">Recent id for this upload</param>
        /// <param name="dirName">Name of the directory which contains files</param>
        /// <returns>Zip file containing all files which are requested for download</returns>
        public FileResult DownloadFiles(long id, string dirName)
        {
            // If the session is established
            if (Session[GeneralConstants.SESSION_VAR_USERID] != null)
            {
                // if we get some directory name
                if (!string.IsNullOrEmpty(dirName))
                {
                    // Check if this file belongs to current user
                    if (fileHandler.IsUsersFile(Int64.Parse(Session[GeneralConstants.SESSION_VAR_USERID].ToString()),
                        id))
                    {
                        // then create a zip file
                        string zipFile = fileHandler.Zip(Int64.Parse(Session[GeneralConstants.SESSION_VAR_USERID].ToString()),
                                                     Server.MapPath(GeneralConstants.UPLOAD_DIR_RELATIVE_SERVER),
                                                     id,
                                                     dirName);
                        string contentType = FileConstants.ContentTypes.ZIP;

                        // and return the same
                        return File(zipFile, contentType, Path.GetFileName(zipFile));
                    }
                }

            }

            return null;
        }

        /// <summary>
        /// Action for event MoveFile
        /// </summary>
        /// <param name="model">model associated with view</param>
        /// <returns>redirects to a success page</returns>
        [HttpPost]
        public ActionResult MoveFile(HomeModel model)
        {
            // If our model has a valid state
            if (ModelState.IsValid)
            {
                // If the session is established
                if (Session[GeneralConstants.SESSION_VAR_USERID] != null)
                {
                    // Check if this file belongs to current user
                    if (fileHandler.IsUsersFile(Int64.Parse(Session[GeneralConstants.SESSION_VAR_USERID].ToString()),
                        model.MoveFileForm.ExistingFilePath))
                    {

                        // Submit request to our file handler to move the file
                        fileHandler.Move(Int64.Parse(Session[GeneralConstants.SESSION_VAR_USERID].ToString()),
                                 Server.MapPath(GeneralConstants.UPLOAD_DIR_RELATIVE_SERVER),
                                 model.MoveFileForm.ExistingFilePath,
                                 model.MoveFileForm.Name,
                                 out string newRelativePath,
                                 out string existingName);

                        // Set the state in TempData for information to user
                        TempData["NewRelativePath"] = newRelativePath;
                        TempData["ExistingName"] = existingName;
                        TempData["Action"] = "MoveFile";

                        // and redirect back to where we were
                        return Redirect(Request.UrlReferrer.ToString());
                    }
                }

                // else redirect user to login page
                return RedirectToAction("Login", "Account", new { r = "auth" });
            }

            // else our model has error, so return is back
            return View("Topics", model);
        }

        /// <summary>
        /// Action for event MoveFile
        /// </summary>
        /// <param name="model">model associated with view</param>
        /// <returns>redirects to a success page</returns>
        [HttpPost]
        public ActionResult DeleteFile(HomeModel model)
        {
            // If our model has a valid state
            if (ModelState.IsValid)
            {
                // If the session is established
                if (Session[GeneralConstants.SESSION_VAR_USERID] != null)
                {
                    // Check if this file belongs to current user
                    if (fileHandler.IsUsersFile(Int64.Parse(Session[GeneralConstants.SESSION_VAR_USERID].ToString()),
                        model.DeleteFileForm.ExistingFilePath))
                    {

                        // Submit request to our file handler to move the file
                        fileHandler.Delete(Int64.Parse(Session[GeneralConstants.SESSION_VAR_USERID].ToString()),
                                     Server.MapPath(GeneralConstants.UPLOAD_DIR_RELATIVE_SERVER),
                                     model.DeleteFileForm.ExistingFilePath);

                        // Set action
                        TempData["Action"] = "DeleteFile";

                        // and redirect to home page 
                        return Redirect(Request.UrlReferrer.ToString());
                    }
                }

                // else redirect user to login page
                return RedirectToAction("Login", "Account", new { r = "auth" });
            }

            // else our model has error, so return is back
            return View("Topics", model);
        }

    }
}