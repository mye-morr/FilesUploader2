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
        private const string QUERY_STR_TOPIC = "t";

        // Handler for the files which are uploaded
        private readonly FileHandler fileHandler = null;

        // Handler for the plans which are uploaded
        private readonly PlanHandler planHandler = null;

        // Handler for the custom tables of users
        private readonly TablesHandler tablesHandler = null;

        // Handler for the events
        private readonly ScheduleHandler scheduleHandler = null;

        // Reference to DAOs
        #region Reference to DAOs
        private readonly TableFilesDAO tableFilesDAO = null;
        private readonly TablePlansDAO tablePlansDAO = null;
        private readonly UserTablesDAO userTablesDAO = null;
        private readonly TableUserBankAccountsDAO tableUserBankAccountsDAO = null;
        private readonly TableUserBankAccountsDetailDAO tableUserBankAccountsDetailDAO = null;
        private readonly TableChargesDAO tableChargesDAO = null;
        private readonly TableChargesAndRefundsDetailDAO tableChargesAndRefundsDetailsDAO = null;
        private readonly TableEventsDAO tableEventsDAO = null;
        private readonly TableScheduleDAO tableScheduleDAO = null;
        private readonly TableUserTimezoneDAO tableUserTimezoneDAO = null;
        #endregion

        #region Grid Builders
        // builder utility for files grid
        FilesGridBuilder gridBuilder = null;

        // builder utility for our plans grid
        PlansGridBuilder plansGridBuilder = null;

        // builder utility for custom user tables
        UserTableGridBuilder userTableGridBuilder = null;

        // builder for schedule
        ScheduleGridBuilder scheduleGridBuilder = null;

        // builder for events
        EventsGridBuilder eventsGridBuilder = null;
        #endregion

        /// <summary>
        /// Constructor
        /// </summary>
        public HomeController()
        {
            // Connect to Database
            tableFilesDAO = new TableFilesDAO();
            tablePlansDAO = new TablePlansDAO();
            userTablesDAO = new UserTablesDAO();
            tableUserBankAccountsDAO = new TableUserBankAccountsDAO();
            tableUserBankAccountsDetailDAO = new TableUserBankAccountsDetailDAO();
            tableChargesDAO = new TableChargesDAO();
            tableChargesAndRefundsDetailsDAO = new TableChargesAndRefundsDetailDAO();
            tableEventsDAO = new TableEventsDAO();
            tableScheduleDAO = new TableScheduleDAO();
            tableUserTimezoneDAO = new TableUserTimezoneDAO();

            // instantiate handlers
            fileHandler = new FileHandler(tableFilesDAO);
            planHandler = new PlanHandler(tablePlansDAO);
            tablesHandler = new TablesHandler(userTablesDAO);
            scheduleHandler = new ScheduleHandler(tableScheduleDAO);

            // instantitate builder utility for grid
            gridBuilder = new FilesGridBuilder(tableFilesDAO);
            plansGridBuilder = new PlansGridBuilder(tablePlansDAO, tableChargesDAO, tableChargesAndRefundsDetailsDAO, tableUserBankAccountsDetailDAO, tableUserTimezoneDAO);
            userTableGridBuilder = new UserTableGridBuilder(userTablesDAO);
            eventsGridBuilder = new EventsGridBuilder(tableEventsDAO);
            scheduleGridBuilder = new ScheduleGridBuilder(tableScheduleDAO);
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

                // Set title for viewbag
                ViewBag.Title = "Plans";

                // Populate ViewBag Data
                PopulateViewBag("Plans");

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
                        createPlan.Name, createPlan.DtDue, createPlan.NumTimes, createPlan.Amount);

                    // redirect to plans page
                    return RedirectToAction("Plans");
                }
            }

            // return to plans page
            return View("Plans");
        }

        /// <summary>
        /// Root action which is invoked when page is addressed /Home/Topics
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
                if (string.IsNullOrWhiteSpace(topic))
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
                ViewBag.Title = topic;                                 // Topic choosen by user

                // Populate ViewBag Data
                PopulateViewBag("Topics");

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
                    string filePathOnServer = Server.MapPath(GeneralConstants.UPLOAD_DIR_RELATIVE_SERVER) + folderName + "\\" + fileName;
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

        /**************************************************************************
         * 
         *             A C T I O N    F O R    T A B L E S    V I E W 
         * 
         **************************************************************************/

        /// <summary>
        /// Root action which is invoked when page is addressed /Home/Tables
        /// </summary>
        /// <returns>View for the page</returns>
        public ActionResult Tables(string tablename)
        {
            // If the session is established
            if (Session[GeneralConstants.SESSION_VAR_USERID] != null)
            {
                // If we got something in tablename
                if (!string.IsNullOrEmpty(tablename))
                {
                    // Populate ViewBag Data
                    PopulateViewBag("Tables");

                    // Set ViewBag to indicate name of the table
                    ViewBag.Title = tablename == DbConstants.NEW_TABLE ? UIConstants.ADD_NEW_TABLE : tablename;

                    // If we are to create a new table
                    if (tablename.Equals(DbConstants.NEW_TABLE))
                    {
                        // Populate model with default values
                        UserTablesModel userTablesModel = new UserTablesModel()
                        {
                            CreateTableForm = new CreateTableForm()
                            {
                                SchemaCols = new List<UserTableSchemaCol>() {
                                            new UserTableSchemaCol() { Name = DbConstants.USR_CUSTOM_TABLE_COL_ID, DataType = DbConstants.USR_CUSTOM_TABLE_COL_ID_DTYPE },
                                            new UserTableSchemaCol() { Name = string.Empty, DataType = string.Empty, Optional = true }
                                        }
                            }
                        };

                        // render view for create new table
                        return View(userTablesModel);
                    }
                    else
                    {
                        // create full name of the table which is combination of username and tablename
                        string fullTablename = GeneralUtilities.GetTableName(Session[GeneralConstants.SESSION_VAR_USERNAME].ToString(), tablename);

                        // get data for this model
                        UserTablesModel userTablesModel = new UserTablesModel();

                        // Populate data into the model with the help of DAO / builders
                        userTablesModel.ColumnNames = userTablesDAO.GetColumns(fullTablename);
                        userTablesModel.DataRows = userTableGridBuilder.RetrieveData(fullTablename);

                        // Set form file name if it exists
                        ViewBag.FormFileName = tablesHandler.FormFileExists(uploadDir: Server.MapPath(GeneralConstants.UPLOAD_DIR_RELATIVE_SERVER),
                                                                            table: ViewBag.Title,
                                                                            username: Session[GeneralConstants.SESSION_VAR_USERNAME].ToString()) ? 
                                                                            ViewBag.Title : null;

                        // Set viewbag items
                        ViewBag.Message = TempData["Message"];
                        ViewBag.Error = TempData["Error"];

                        //  and pass to model view
                        return View(userTablesModel);
                    }
                }

                return View();
            }

            // else redirect user to login page
            return RedirectToAction("Login", "Account", new { r = "auth" });
        }

        /// <summary>
        /// Invoked for creating new custom table
        /// </summary>
        /// <param name="createTable"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult Tables(string tablename, List<UserTableSchemaCol> userTableSchemaCols)
        {
            if(ModelState.IsValid)
            {
                // If the session is established
                if (Session[GeneralConstants.SESSION_VAR_USERID] != null)
                {
                    // Populate model with incoming values which may have to return 
                    // in case of an error
                    ViewBag.Title = UIConstants.ADD_NEW_TABLE;

                    // Populate ViewBag Data
                    PopulateViewBag("Tables");

                    // Create model
                    UserTablesModel userTablesModel = new UserTablesModel()
                    {
                        CreateTableForm = new CreateTableForm()
                        {
                            TableName = tablename,
                            SchemaCols = userTableSchemaCols
                        }
                    };

                    // prefix username to tablename
                    string fullTablename = GeneralUtilities.GetTableName(Session[GeneralConstants.SESSION_VAR_USERNAME].ToString(), tablename);

                    try
                    {
                        // try to create this table
                        tablesHandler.CreateTable(fullTablename, userTableSchemaCols);
                    }
                    catch (Exception e)
                    {
                        // set error
                        ViewBag.Error = e.Message;

                        // Remove uername in tablename
                        if (e.Message.Contains(fullTablename))
                            ViewBag.Error = e.Message.Replace(fullTablename, tablename);

                        // else return the model back to same page view
                        return View(userTablesModel);
                    }

                    // Redirect now to the view page to display this table
                    return RedirectToAction("Tables", "Home", new { tableName = tablename });
                }
                // else redirect user to login page
                return RedirectToAction("Login", "Account", new { r = "auth" });
            }

            // else return the model back to same page view
            return View(userTableSchemaCols);
        }

        /// <summary>
        /// Invoked on call to /Home/FormFile
        /// Saves form file on disk
        /// </summary>
        /// <param name="topic">current topic</param>
        /// <param name="model">model for form</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult FormFile(string table, UserTablesModel model)
        {
            // If our model has a valid state
            if (ModelState.IsValid)
            {
                // If the session is established
                if (Session[GeneralConstants.SESSION_VAR_USERID] != null)
                {
                    try
                    {
                        // upload file using handler
                        tablesHandler.UploadFormFile(uploadDir: Server.MapPath(GeneralConstants.UPLOAD_DIR_RELATIVE_SERVER),
                                                     username: Session[GeneralConstants.SESSION_VAR_USERNAME].ToString(),
                                                     table: table,
                                                     file: model.FormFile);

                        TempData["Message"] = "File Uploaded Successfully";
                    }
                    catch (Exception e) {
                        TempData["Error"] = e.Message;
                    }

                    // and return to the original view
                    return RedirectToAction("Tables", "Home", new { tablename = table });
                }

                // else redirect user to login page
                return RedirectToAction("Login", "Account", new { r = "auth" });
            }

            // nothing to do
            return null;
        }

        /// <summary>
        /// Gets a original form file for download
        /// </summary>
        /// <param name="table"></param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult FormFile(string table)
        {
            // If the session is established
            if (Session[GeneralConstants.SESSION_VAR_USERID] != null)
            {
                // Get path of the form file
                var filePathOnServer = tablesHandler.GetFormFileNameWithPath(Server.MapPath(GeneralConstants.UPLOAD_DIR_RELATIVE_SERVER),
                                                                            Session[GeneralConstants.SESSION_VAR_USERNAME].ToString(),
                                                                            table);
                string filename = Path.GetFileName(filePathOnServer);
                string contentType = FileUtilities.GetFileType(filename);

                // and return the file for download with original name
                return File(filePathOnServer, contentType, FileUtilities.GetOriginalFileName(filename));
            }

            // else redirect user to login page
            return RedirectToAction("Login", "Account", new { r = "auth" });
        }

        /// <summary>
        /// Deletes a form file from server disk
        /// </summary>
        /// <param name="table">name of table to which form file is associated</param>
        /// <returns></returns>
        public ActionResult DeleteFormFile(string table)
        {
            // If the session is established
            if (Session[GeneralConstants.SESSION_VAR_USERID] != null)
            {
                try
                {
                    // Delete form file using handler
                    tablesHandler.DeleteFormFile(Server.MapPath(GeneralConstants.UPLOAD_DIR_RELATIVE_SERVER),
                                                 Session[GeneralConstants.SESSION_VAR_USERNAME].ToString(),
                                                 table);

                    TempData["Message"] = "Form File Deleted Successfully";
                }
                catch(Exception e)
                {
                    TempData["Error"] = e.Message;
                }

                // and return to the original view
                return RedirectToAction("Tables", "Home", new { tablename = table });
            }

            // else redirect user to login page
            return RedirectToAction("Login", "Account", new { r = "auth" });
        }

        /// <summary>
        /// Fills the Form File with values of row with current Id
        /// </summary>
        /// <param name="id">id of the row whose values are to be populated</param>
        /// <param name="table">table whose form file is to be referred for this purpose</param>
        /// <returns></returns>
        public ActionResult DownloadForm(long id, string table)
        {
            // If the session is established
            if (Session[GeneralConstants.SESSION_VAR_USERID] != null)
            {
                // Populate the form file using handler
                string filledFormFilePath = tablesHandler.FillFormFile(Server.MapPath(GeneralConstants.UPLOAD_DIR_RELATIVE_SERVER),
                                                                       Session[GeneralConstants.SESSION_VAR_USERNAME].ToString(),
                                                                       table, 
                                                                       id);

                string filename = Path.GetFileName(filledFormFilePath);
                string contentType = FileUtilities.GetFileType(filledFormFilePath);

                // and return the file for download with original name preappened with id
                return File(filledFormFilePath, contentType, id + "_" + FileUtilities.GetOriginalFileName(filename));
            }

            // else redirect user to login page
            return RedirectToAction("Login", "Account", new { r = "auth" });
        }

        /// <summary>
        /// Invoked on call to /Home/ExcelFile
        /// Saves excel file on disk
        /// </summary>
        /// <param name="table">current table</param>
        /// <param name="model">model for form</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult ExcelFile(string table, UserTablesModel model)
        {
            // If our model has a valid state
            if (ModelState.IsValid)
            {
                // If the session is established
                if (Session[GeneralConstants.SESSION_VAR_USERID] != null)
                {
                    try
                    {
                        // upload data from file using handler
                        var rowsUploaded = tablesHandler.UploadDataFromExcel(username: Session[GeneralConstants.SESSION_VAR_USERNAME].ToString(),
                                                                         tablename: table,
                                                                         file: model.ExcelFile);

                        TempData["Message"] = $"{ rowsUploaded } { (rowsUploaded > 1 ? "rows" : "row") } uploaded successfully";
                    }
                    catch (Exception e)
                    {
                        TempData["Error"] = e.Message;
                    }

                    // and return to the original view
                    return RedirectToAction("Tables", "Home", new { tablename = table });
                }

                // else redirect user to login page
                return RedirectToAction("Login", "Account", new { r = "auth" });
            }

            // nothing to do
            return null;
        }

        /// <summary>
        /// Fills the Excel File with values from given table
        /// </summary>
        /// <param name="table">table name whose values are to be placed in excel</param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult ExcelFile(string table)
        {
            // If the session is established
            if (Session[GeneralConstants.SESSION_VAR_USERID] != null)
            {
                // Populate the excel using handler
                byte[] excelData = tablesHandler.DownloadDataInExcel(username: Session[GeneralConstants.SESSION_VAR_USERNAME].ToString(),
                                                                     tablename: table);

                // form a filename which is same as that of table
                string filename = $"{table}{FileConstants.FileTypeExcel.EXTENTION_XLXS}";
                string contentType = FileUtilities.GetFileType(filename);

                // and return the file for download
                return File(excelData, contentType, filename);
            }

            // else redirect user to login page
            return RedirectToAction("Login", "Account", new { r = "auth" });
        }

        /**************************************************************************
         * 
         *             A C T I O N    F O R    E V E N T S    V I E W 
         * 
         **************************************************************************/

        /// <summary>
        /// Gets schedule of logged in user
        /// </summary>
        /// <param name="start">start datetime from when schedule are needed</param>
        /// <param name="end">end datetime until when schedule are needed</param>
        /// <returns></returns>
        [HttpGet]
        public string GetSchedule(DateTime start, DateTime end)
        {
            // If the session is established
            if (Session[GeneralConstants.SESSION_VAR_USERID] != null)
            {
                return scheduleGridBuilder.RetrieveData(Int64.Parse(Session[GeneralConstants.SESSION_VAR_USERID].ToString()), 
                                                        start.Subtract(TimeSpan.FromDays(1)).Date, // start
                                                        start.AddDays(1).Date);                    // end  
            }

            // nothing to return 
            return null;
        }

        /// <summary>
        /// Gets schedule of logged in user
        /// </summary>
        /// <param name="start">start datetime from when events are needed</param>
        /// <returns></returns>
        [HttpGet]
        public string GetEvents(DateTime start)
        {
            // If the session is established
            if (Session[GeneralConstants.SESSION_VAR_USERID] != null)
            {
                return eventsGridBuilder.RetrieveData(Int64.Parse(Session[GeneralConstants.SESSION_VAR_USERID].ToString()),
                                                      start.Subtract(TimeSpan.FromDays(1)).Date, // start
                                                      start.AddDays(1).Date);                    // end 
            }

            // nothing to return 
            return null;
        }

        /// <summary>
        /// Invoked on call to /Home/Schedule
        /// </summary>
        /// <returns></returns>
        public ActionResult Schedule()
        {
            // If the session is established
            if (Session[GeneralConstants.SESSION_VAR_USERID] != null)
            {
                ViewBag.Message = TempData["Message"];
                ViewBag.Error = TempData["Error"];
                ViewBag.ViewDate = TempData["ViewDate"];
                if (ViewBag.ViewDate == null)
                    ViewBag.ViewDate = DateTime.UtcNow.ToString(GeneralConstants.DATE_FORMAT_UTC);
                ViewBag.Title = "Schedule";

                // Set user's timezone
                ViewBag.Timezone = tableUserTimezoneDAO.Select(Int64.Parse(Session[GeneralConstants.SESSION_VAR_USERID].ToString()));

                // Populate common view bag data
                PopulateViewBag("Schedule");

                return View();
            }

            // else redirect user to login page
            return RedirectToAction("Login", "Account", new { r = "auth" });
        }

        /// <summary>
        /// Invoked for adding, renaming and deleting schedule
        /// </summary>
        /// <param name="currentDate">Date which is currently viewed in calendar</param>
        /// <param name="schedule"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult Schedule(DateTime currentDate, List<ScheduleEventModel> schedule)
        {
            // set current date in temp data
            TempData["ViewDate"] = currentDate.ToUniversalTime().ToString(GeneralConstants.DATE_FORMAT_UTC);

            // If our model has a valid state
            if (ModelState.IsValid)
            {
                // If the session is established
                if (Session[GeneralConstants.SESSION_VAR_USERID] != null)
                {
                    try
                    {
                        // process schedule using handler
                        scheduleHandler.ProcessSchedule(Int64.Parse(Session[GeneralConstants.SESSION_VAR_USERID].ToString()), schedule);

                        // show success
                        TempData["Message"] = "Changes saved on server";
                    }
                    catch(Exception ex)
                    {
                        TempData["Error"] = ex.Message;
                    }

                    // redirect to plans page
                    return RedirectToAction("Schedule");
                }
            }

            // return to Events page
            return View("Schedule");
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