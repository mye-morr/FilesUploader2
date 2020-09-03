using FilesUploader.Constants;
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
    public class HomeController : Controller
    {
        // Handler for the files which are uploaded
        private FileHandler fileHandler = null;

        // Reference to Database
        private DAO dao = null;

        // builder utility for grid
        GridBuilder gridBuilder = null;

        /// <summary>
        /// Constructor
        /// </summary>
        public HomeController()
        {
            // Connect to Database
            dao = new DAO();

            // instantiate handler
            fileHandler = new FileHandler(dao);

            // instantitate builder utility for grid
            gridBuilder = new GridBuilder(dao);
        }

        /// <summary>
        /// Root action which is invoked when page is addressed
        /// </summary>
        /// <returns>View for the page</returns>
        public ActionResult Index()
        {
            // Read values from database
            HomeModel model = new HomeModel();
            model.UploadedItems = gridBuilder.RetrieveData();
            
            // Set items from TempData to ViewBag for display
            ViewBag.FilesCount = TempData["FilesCount"];            // UploadFiles
            ViewBag.NewRelativePath = TempData["NewRelativePath"];  // MoveFile
            ViewBag.ExistingName = TempData["ExistingName"];        // MoveFile
            ViewBag.Action =  TempData["Action"];                   // Last Action Triggered

            //  and pass to model view
            return View(model);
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
                // Perform this action with handler
                fileHandler.Save(Server.MapPath(GeneralConstants.UPLOAD_DIR_RELATIVE_SERVER),
                                 GeneralConstants.UPLOAD_DIR_RELATIVE_WEB,
                                 model.UploadForm.Name,
                                 model.UploadForm.files);

                // Set the state in TempData for information to user
                TempData["FilesCount"] = model.UploadForm.files.Length;
                TempData["Action"] = "UploadFiles";

                // and redirect to home page 
                return RedirectToAction("Index");
            }

            // else our model has error, so return is back
            return View("Index", model);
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
                string fileName = Path.GetFileName(filePath);
                string folderName = GeneralUtilities.GetUniqueFolderName(filePath);
                string contentType = GeneralUtilities.GetFileType(filePath);
                string filePathOnServer = Server.MapPath(GeneralConstants.UPLOAD_DIR_RELATIVE_SERVER + folderName + "\\" + fileName);
                return File(filePathOnServer, contentType, GeneralUtilities.GetOriginalFileName(fileName));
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
            // if we get some directory name
            if (!string.IsNullOrEmpty(dirName))
            {
                // then create a zip file
                string zipFile = fileHandler.Zip(Server.MapPath(GeneralConstants.UPLOAD_DIR_RELATIVE_SERVER),
                                                 id,
                                                 dirName);
                string contentType = FileConstants.ContentTypes.ZIP;
                
                // and return the same
                return File(zipFile, contentType, Path.GetFileName(zipFile));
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
                // Submit request to our file handler to move the file
                fileHandler.Move(Server.MapPath(GeneralConstants.UPLOAD_DIR_RELATIVE_SERVER), 
                                 model.MoveFileForm.ExistingFilePath, 
                                 model.MoveFileForm.Name,
                                 out string newRelativePath,
                                 out string existingName);

                // Set the state in TempData for information to user
                TempData["NewRelativePath"] = newRelativePath;
                TempData["ExistingName"] = existingName;
                TempData["Action"] = "MoveFile";

                // and redirect to home page 
                return RedirectToAction("Index");
            }

            // else our model has error, so return is back
            return View("Index", model);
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
                // Submit request to our file handler to move the file
                fileHandler.Delete(Server.MapPath(GeneralConstants.UPLOAD_DIR_RELATIVE_SERVER),
                                 model.DeleteFileForm.ExistingFilePath);

                // Set action
                TempData["Action"] = "DeleteFile";

                // and redirect to home page 
                return RedirectToAction("Index");
            }

            // else our model has error, so return is back
            return View("Index", model);
        }
    }
}