using FilesUploader.Constants;
using FilesUploader.Controllers;
using FilesUploader.Models;
using FilesUploader.Utilities;
using FilesUploader.TestCases.Utilities;
using Moq;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Xunit;
using System.IO;
using FilesUploader.TestCases.Constants;
using Newtonsoft.Json;
using Twilio.AspNet.Common;
using Twilio.AspNet.Mvc;
using Utils = FilesUploader.TestCases.Utilities.Utils;
using static FilesUploader.Constants.PlanConstants;

namespace FilesUploader.TestCases.Controllers
{
    /// <summary>
    /// Test Class for HomeController
    /// </summary>
    [Collection("Sequential")]
    [TestCaseOrderer("FilesUploader.TestCases.Utilities.AlphabeticalOrderer", "FilesUploader.TestCases")]
    public class c_HomeControllerTests
    {
        /// <summary>
        /// Tests Construtor for Controller
        /// </summary>
		[Fact]
        public void a_HomeController_Test()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // Get mock controller which looks as if user logged in
            var homeController = Utils.GetMockControllerPostLogin(new HomeController());

            // controller cannot be null
            Assert.NotNull(homeController);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests Home/Topics page GET request
        /// </summary>
        [Fact]
        public void b_Topics_GetTest()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // Get mock controller which looks as if user logged in
            var homeController = Utils.GetMockControllerPostLogin(new HomeController()) as HomeController;

            /// invoke the view
            var view = homeController.Topics() as ViewResult;

            // it should not be null
            Assert.NotNull(view);

            // and there should be no errors
            Assert.Null(view.ViewBag.Error);

            // and default topic will be Home
            Assert.Equal(GeneralConstants.DEFAULT_TOPIC, view.ViewBag.Topic);
            Assert.Equal(GeneralConstants.DEFAULT_TOPIC, view.ViewBag.Title);

            // get model for view
            var model = view.Model as HomeModel;

            // model should not be null
            Assert.NotNull(model);

            // and there will be no topics, as user hasn't created any
            Assert.Null(view.ViewBag.Topics);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests Home/UploadFiles POST request
        /// </summary>
        [Fact]
        public void c_UploadFiles_Test()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // Get mock controller which looks as if user logged in
            var homeController = Utils.GetMockControllerPostLogin(new HomeController(), new NameValueCollection { { "t", "Home" } }) as HomeController;

            // invoke the action
            var redirect = homeController.UploadFiles(new HomeModel()
            {
                UploadForm = new UploadForm {
                    Name = "Test Case Files with a test name",
                    Topic = "Test Case Topic",
                    files = Utils.GetMockFiles().GetRange(0, 3).ToArray<HttpPostedFileBase>() // take three files only
                }
            }) as RedirectToRouteResult;

            // Redirect View must be not null
            Assert.NotNull(redirect);

            // we are rediected to topic created
            Assert.Equal("Test Case Topic", redirect.RouteValues["t"]);

            // Get mock controller which looks as if user accessed the topic he/she created
            homeController = Utils.GetMockControllerPostLogin(new HomeController(), new NameValueCollection { { "t", "Test Case Topic" } }) as HomeController;

            // invoke the get view
            var view = homeController.Topics() as ViewResult;
            
            // it should not be null
            Assert.NotNull(view);

            // get model for the view
            var model = view.Model as HomeModel;

            // And the view we got will have title as we created
            Assert.Equal("Test Case Topic", view.ViewBag.Topic);
            Assert.Equal("Test Case Topic", view.ViewBag.Title);

            // and there would be one item uploaded
            Assert.Single(model.UploadedItems);

            // and that item will have file inside it
            Assert.NotNull(model.UploadedItems[0].FilePaths);

            // and count of files would be three
            Assert.Equal(3, model.UploadedItems[0].FilePaths.Count);

            // invoke the action to upload single file in new topic
            redirect = homeController.UploadFiles(new HomeModel()
            {
                UploadForm = new UploadForm
                {
                    Name = "Test Case Files with a another test name",
                    Topic = "Test Case Topic",
                    files = Utils.GetMockFiles().GetRange(3, 1).ToArray<HttpPostedFileBase>() // take one file only
                }
            }) as RedirectToRouteResult;

            // Redirect View must be not null
            Assert.NotNull(redirect);

            // we are rediected to topic created
            Assert.Equal("Test Case Topic", redirect.RouteValues["t"]);

            // Get mock controller which looks as if user accessed the topic he/she created
            homeController = Utils.GetMockControllerPostLogin(new HomeController(), new NameValueCollection { { "t", "Test Case Topic" } }) as HomeController;

            // invoke the get view
            view = homeController.Topics() as ViewResult;

            // it should not be null
            Assert.NotNull(view);

            // get model for the view
            model = view.Model as HomeModel;

            // And the view we got will have title as we created
            Assert.Equal("Test Case Topic", view.ViewBag.Topic);
            Assert.Equal("Test Case Topic", view.ViewBag.Title);

            // and there would be one item uploaded
            Assert.Equal(2, model.UploadedItems.Count);

            // and count of files would be one
            if (model.UploadedItems[0].Name == "Test Case Files with a another test name")
                Assert.Single(model.UploadedItems[0].FilePaths);
            else
                Assert.Single(model.UploadedItems[1].FilePaths);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests for individual File Download - /Home/DownloadFile
        /// </summary>
        [Fact]
        public void d01_DownloadFile_Test()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // Get mock controller which looks as if user logged in
            var homeController = Utils.GetMockControllerPostLogin(new HomeController(), new NameValueCollection { { "t", "Test Case Topic" } }) as HomeController;

            // invoke the get view
            var view = homeController.Topics() as ViewResult;

            // it should not be null
            Assert.NotNull(view);

            // get model for the view
            var model = view.Model as HomeModel;

            // and there would be one item uploaded
            Assert.Equal(2, model.UploadedItems.Count);

            // and that item will have files inside it
            Assert.NotNull(model.UploadedItems[0].FilePaths);
            Assert.NotNull(model.UploadedItems[1].FilePaths);

            // check count of files in items
            if (model.UploadedItems[0].Name == "Test Case Files with a another test name")
            {
                Assert.Single(model.UploadedItems[0].FilePaths);
                Assert.Equal(3, model.UploadedItems[1].FilePaths.Count);
            }
            else
            {
                Assert.Single(model.UploadedItems[1].FilePaths);
                Assert.Equal(3, model.UploadedItems[0].FilePaths.Count);
            }

            // placeholder for files to test. It will contain file paths
            Dictionary<string, string> filesToTest = new Dictionary<string, string>();
            // Add to collection for testing
            model.UploadedItems[1].FilePaths.ForEach(filePath => filesToTest.Add(Path.GetExtension(filePath), filePath));
            model.UploadedItems[0].FilePaths.ForEach(filePath => filesToTest.Add(Path.GetExtension(filePath), filePath));

            // put request to download a PDF file 
            var file = homeController.DownloadFile(filesToTest[FileConstants.FileTypePdf.EXTENTION_PDF]); 
            // Check if file name matches our expectations
            Assert.Equal("Pdf.pdf", file.FileDownloadName);
            // Check if file content type matches our expectations
            Assert.Equal(FileConstants.ContentTypes.PDF, file.ContentType);

            // put request to download a Image file 
            file = homeController.DownloadFile(filesToTest[FileConstants.FileTypeImage.EXTENTION_JPG]);
            // Check if file name matches our expectations
            Assert.Equal("Image.jpg", file.FileDownloadName);
            // Check if file content type matches our expectations
            Assert.Equal(FileConstants.ContentTypes.IMAGE, file.ContentType);

            // put request to download a Audio file 
            file = homeController.DownloadFile(filesToTest[FileConstants.FileTypeAudio.EXTENTION_MP3]);
            // Check if file name matches our expectations
            Assert.Equal("Audio.mp3", file.FileDownloadName);
            // Check if file content type matches our expectations
            Assert.Equal(FileConstants.ContentTypes.AUDIO_MP3, file.ContentType);

            // put request to download a Text file 
            file = homeController.DownloadFile(filesToTest[FileConstants.FileTypeTxt.EXTENTION_TXT]);
            // Check if file name matches our expectations
            Assert.Equal("Text.txt", file.FileDownloadName);
            // Check if file content type matches our expectations
            Assert.Equal(FileConstants.ContentTypes.TEXT, file.ContentType);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests bulk download files as zip - Home/DownloadFiles
        /// </summary>
        [Fact]
        public void d02_DownloadFiles_Test()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // Get mock controller which looks as if user logged in
            var homeController = Utils.GetMockControllerPostLogin(new HomeController(), new NameValueCollection { { "t", "Test Case Topic" } }) as HomeController;

            // invoke the get view
            var view = homeController.Topics() as ViewResult;

            // it should not be null
            Assert.NotNull(view);

            // get model for the view
            var model = view.Model as HomeModel;

            // and there would be one item uploaded
            Assert.Equal(2, model.UploadedItems.Count);

            // and that item will have file inside it
            Assert.NotNull(model.UploadedItems[0].FilePaths);
            Assert.NotNull(model.UploadedItems[1].FilePaths);

            // check count of files in items
            if (model.UploadedItems[0].Name == "Test Case Files with a another test name")
            {
                Assert.Single(model.UploadedItems[0].FilePaths);
                Assert.Equal(3, model.UploadedItems[1].FilePaths.Count);
            }
            else
            {
                Assert.Single(model.UploadedItems[1].FilePaths);
                Assert.Equal(3, model.UploadedItems[0].FilePaths.Count);
            }

            // Invoke download files
            var zipFile = homeController.DownloadFiles(model.UploadedItems[0].Id, FileUtilities.GetUniqueFolderName(model.UploadedItems[0].FilePaths[0]));

            // and we expect file to be not null
            Assert.NotNull(zipFile);

            // Check if file name matches our expectations
            Assert.Equal($"{model.UploadedItems[0].Id}.zip", zipFile.FileDownloadName);
            // Check if file content type matches our expectations
            Assert.Equal(FileConstants.ContentTypes.ZIP, zipFile.ContentType);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests Move File functionality - Home/MoveFile
        /// </summary>
        [Fact]
        public void e01_MoveFile_Test()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // Get mock controller which looks as if user logged in
            var homeController = Utils.GetMockControllerPostLogin(new HomeController(), 
                                                                  new NameValueCollection { { "t", "Test Case Topic" } },
                                                                  urlReferrer: "/Home/Topics") as HomeController;

            // invoke the get view
            var view = homeController.Topics() as ViewResult;

            // it should not be null
            Assert.NotNull(view);

            // get model for the view
            var model = view.Model as HomeModel;

            // and there would be one item uploaded
            Assert.Equal(2, model.UploadedItems.Count);

            // and that item will have file inside it
            Assert.NotNull(model.UploadedItems[0].FilePaths);
            Assert.NotNull(model.UploadedItems[1].FilePaths);

            // palceholder for file path which is to be moved
            var fileToBeMoved = string.Empty;

            // check count of files in items
            if (model.UploadedItems[0].Name == "Test Case Files with a another test name")
            {
                Assert.Single(model.UploadedItems[0].FilePaths);
                Assert.Equal(3, model.UploadedItems[1].FilePaths.Count);
                fileToBeMoved = model.UploadedItems[1].FilePaths[0];
            }
            else
            {
                Assert.Single(model.UploadedItems[1].FilePaths);
                Assert.Equal(3, model.UploadedItems[0].FilePaths.Count);
                fileToBeMoved = model.UploadedItems[0].FilePaths[0];
            }

            // Invoke Move file API to move a file
            var redirect = homeController.MoveFile(new HomeModel() {
                MoveFileForm = new MoveFileForm
                {
                    Name = "Test Case Files with a another test name",
                    ExistingFilePath = fileToBeMoved
                }
            }) as RedirectResult;

            // result should not be null
            Assert.NotNull(redirect);

            // and redirect URL should match
            Assert.Equal("/Home/Topics", redirect.Url);

            // Now fetch the topics page with given topic name (in controller above)
            view = homeController.Topics() as ViewResult;

            // it should not be null
            Assert.NotNull(view);

            // get model for the view
            model = view.Model as HomeModel;

            // and there would be one item uploaded
            Assert.Equal(2, model.UploadedItems.Count);

            // and that item will have files inside it
            Assert.NotNull(model.UploadedItems[0].FilePaths);
            Assert.NotNull(model.UploadedItems[1].FilePaths);

            // and count of files would be two, as we moved one file to 
            // another name
            Assert.Equal(2, model.UploadedItems[0].FilePaths.Count);
            Assert.Equal(2, model.UploadedItems[1].FilePaths.Count);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests Delete File functionality - Home/DeleteFile
        /// </summary>
        [Fact]
        public void e02_DeleteFile_Test()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // Get mock controller which looks as if user logged in
            var homeController = Utils.GetMockControllerPostLogin(new HomeController(),
                                                                  new NameValueCollection { { "t", "Test Case Topic" } },
                                                                  urlReferrer: "/Home/Topics") as HomeController;

            // invoke the get view
            var view = homeController.Topics() as ViewResult;

            // it should not be null
            Assert.NotNull(view);

            // get model for the view
            var model = view.Model as HomeModel;

            // and there would be one item uploaded
            Assert.Equal(2, model.UploadedItems.Count);

            // and that item will have file inside it
            Assert.NotNull(model.UploadedItems[0].FilePaths);
            Assert.NotNull(model.UploadedItems[1].FilePaths);

            // and count of files would be two, as we moved one file to 
            // another name
            Assert.Equal(2, model.UploadedItems[0].FilePaths.Count);
            Assert.Equal(2, model.UploadedItems[1].FilePaths.Count);

            // palcehodler for file path, which is to be deleted
            string fileToBeDeleted;

            // select file to be deleted
            if (model.UploadedItems[0].Name == "Test Case Files with a another test name")
            {
                fileToBeDeleted = model.UploadedItems[0].FilePaths[0];
            }
            else
            {
                fileToBeDeleted = model.UploadedItems[1].FilePaths[0];
            }

            // Trigger API to delete a file
            var redirect = homeController.DeleteFile(new HomeModel() { 
                DeleteFileForm = new DeleteFileForm
                {
                    ExistingFilePath = fileToBeDeleted
                }
            }) as RedirectResult;

            // result should not be null
            Assert.NotNull(redirect);

            // and redirect URL should match
            Assert.Equal("/Home/Topics", redirect.Url);

            // Now fetch the topics page with given topic name (in controller above)
            view = homeController.Topics() as ViewResult;

            // it should not be null
            Assert.NotNull(view);

            // get model for the view
            model = view.Model as HomeModel;

            // and there would be one item uploaded
            Assert.Equal(2, model.UploadedItems.Count);

            // and that item will have files inside it
            Assert.NotNull(model.UploadedItems[0].FilePaths);
            Assert.NotNull(model.UploadedItems[1].FilePaths);

            // and count of files would be two in one and one in another
            // as we delete one file in another name
            if (model.UploadedItems[0].Name == "Test Case Files with a another test name")
            {
                Assert.Single(model.UploadedItems[0].FilePaths);
                Assert.Equal(2, model.UploadedItems[1].FilePaths.Count);
            }
            else
            {
                Assert.Equal(2, model.UploadedItems[0].FilePaths.Count);
                Assert.Single(model.UploadedItems[1].FilePaths);
            }

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests Get on Home/Plans
        /// </summary>
        [Fact]
        public void f01_Plans_GetTest()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // Get mock controller which looks as if user logged in
            var homeController = Utils.GetMockControllerPostLogin(new HomeController()) as HomeController;

            // invoke the get view
            var view = homeController.Plans() as ViewResult;

            // it should not be null
            Assert.NotNull(view);

            // get model for view
            var model = view.Model as PlansModel;

            // it should not be null
            Assert.NotNull(model);

            // and there would be no plans yet
            Assert.Empty(model.Plans);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests creating a new plan via call to /Home/Plans
        /// </summary>
        [Fact]
        public void f02_Plans_PostTest()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // Get mock controller which looks as if user logged in
            var homeController = Utils.GetMockControllerPostLogin(new HomeController()) as HomeController;

            // Create a plan
            var redirect = homeController.Plans(new CreatePlan()
            {
                Name = TestConstants.TEST_PLAN_1,
                DtDue = DateTime.Now.AddHours(2).ToString(GeneralConstants.DATE_FORMAT_GUI),
                Amount = TestConstants.TEST_PLAN_1_AMT,
                NumTimes = TestConstants.TEST_PLAN_1_TIMES
            }) as RedirectToRouteResult;

            // View must be not null
            Assert.NotNull(redirect);

            // and redirection would be to Plans action
            Assert.Equal("Plans", redirect.RouteValues["action"]);

            // invoke the get view to verify result
            var view = homeController.Plans() as ViewResult;

            // it should not be null
            Assert.NotNull(view);

            // get model for view
            var model = view.Model as PlansModel;

            // it should not be null
            Assert.NotNull(model);

            // and there would be one plans which we created above
            Assert.Single(model.Plans);
            
            // that plan will be in progress
            Assert.Equal(PlanOutcomes.IN_PROGRESS, model.Plans[0].Outcome);
            // and planned to be achieved two times
            Assert.Equal(TestConstants.TEST_PLAN_1_TIMES, model.Plans[0].NumTimesPlanned);
            // and amount committed is given
            Assert.Equal(TestConstants.TEST_PLAN_1_AMT, model.Plans[0].Amount);
            // and not achieved any time
            Assert.Equal(0, model.Plans[0].NumTimesAchieved);
            // and plan is not charged
            Assert.False(model.Plans[0].IsCharged);

            // Create one more plan
            redirect = homeController.Plans(new CreatePlan()
            {
                Name = TestConstants.TEST_PLAN_2,
                DtDue = DateTime.Now.AddHours(2).ToString(GeneralConstants.DATE_FORMAT_GUI),
                Amount = TestConstants.TEST_PLAN_2_AMT,
                NumTimes = TestConstants.TEST_PLAN_2_TIMES
            }) as RedirectToRouteResult;

            // View must be not null
            Assert.NotNull(redirect);

            // and redirection would be to Plans action
            Assert.Equal("Plans", redirect.RouteValues["action"]);

            // invoke the get view to verify result
            view = homeController.Plans() as ViewResult;

            // it should not be null
            Assert.NotNull(view);

            // get model for view
            model = view.Model as PlansModel;

            // it should not be null
            Assert.NotNull(model);

            // and there would be two plans created so far
            Assert.Equal(2, model.Plans.Count);

            // placeholer for inx to query
            var inx = 0;
            if (model.Plans[0].Name != TestConstants.TEST_PLAN_2)
                inx = 1;

            // that plan will be in progress
            Assert.Equal(PlanOutcomes.IN_PROGRESS, model.Plans[inx].Outcome);
            // and planned to be achieved two times
            Assert.Equal(TestConstants.TEST_PLAN_2_TIMES, model.Plans[inx].NumTimesPlanned);
            // and amount committed is given
            Assert.Equal(TestConstants.TEST_PLAN_2_AMT, model.Plans[inx].Amount);
            // and not achieved any time
            Assert.Equal(0, model.Plans[inx].NumTimesAchieved);
            // and plan is not charged
            Assert.False(model.Plans[inx].IsCharged);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests creating a new plan via call to /Home/Plans
        /// </summary>
        [Fact]
        public void f03_Plans_PostTest()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // Get mock controller which looks as if user logged in
            var homeController = Utils.GetMockControllerPostLogin(new HomeController()) as HomeController;

            #region Create one plan which has expired
            // Create a plan
            var redirect = homeController.Plans(new CreatePlan()
            {
                Name = TestConstants.TEST_PLAN_3,
                // plan is set to expired by setting due date 15 mins earlier
                DtDue = DateTime.Now.AddMinutes(-15).ToString(GeneralConstants.DATE_FORMAT_GUI),
                Amount = TestConstants.TEST_PLAN_3_AMT,
                NumTimes = TestConstants.TEST_PLAN_3_TIMES
            }) as RedirectToRouteResult;

            // View must be not null
            Assert.NotNull(redirect);

            // and redirection would be to Plans action
            Assert.Equal("Plans", redirect.RouteValues["action"]);

            // invoke the get view to verify result
            var view = homeController.Plans() as ViewResult;

            // it should not be null
            Assert.NotNull(view);

            // get model for view
            var model = view.Model as PlansModel;

            // it should not be null
            Assert.NotNull(model);

            // and there would be two plans created so far
            Assert.Equal(3, model.Plans.Count);

            // placeholer for inx to query
            var inx = 0;
            for (int i = 0; i < model.Plans.Count; i++)
            {
                if (model.Plans[i].Name == TestConstants.TEST_PLAN_3)
                    inx = i;
            }

            // that plan will be in progress
            Assert.Equal(PlanOutcomes.IN_PROGRESS, model.Plans[inx].Outcome);
            // and planned to be achieved two times
            Assert.Equal(TestConstants.TEST_PLAN_3_TIMES, model.Plans[inx].NumTimesPlanned);
            // and amount committed is given
            Assert.Equal(TestConstants.TEST_PLAN_3_AMT, model.Plans[inx].Amount);
            // and not achieved any time
            Assert.Equal(0, model.Plans[inx].NumTimesAchieved);
            // and plan is not charged
            Assert.False(model.Plans[inx].IsCharged);
            #endregion

            #region Create another plan which has expired
            // Create a plan
            redirect = homeController.Plans(new CreatePlan()
            {
                Name = TestConstants.TEST_PLAN_4,
                // plan is set to expired by setting due date 15 mins earlier
                DtDue = DateTime.Now.AddMinutes(-15).ToString(GeneralConstants.DATE_FORMAT_GUI),
                Amount = TestConstants.TEST_PLAN_4_AMT,
                NumTimes = TestConstants.TEST_PLAN_4_TIMES
            }) as RedirectToRouteResult;

            // View must be not null
            Assert.NotNull(redirect);

            // and redirection would be to Plans action
            Assert.Equal("Plans", redirect.RouteValues["action"]);

            // invoke the get view to verify result
            view = homeController.Plans() as ViewResult;

            // it should not be null
            Assert.NotNull(view);

            // get model for view
            model = view.Model as PlansModel;

            // it should not be null
            Assert.NotNull(model);

            // and there would be two plans created so far
            Assert.Equal(4, model.Plans.Count);

            // placeholer for inx to query
            inx = 0;
            for (int i = 0; i < model.Plans.Count; i++)
            {
                if (model.Plans[i].Name == TestConstants.TEST_PLAN_4)
                    inx = i;
            }

            // that plan will be in progress
            Assert.Equal(PlanOutcomes.IN_PROGRESS, model.Plans[inx].Outcome);
            // and planned to be achieved two times
            Assert.Equal(TestConstants.TEST_PLAN_4_TIMES, model.Plans[inx].NumTimesPlanned);
            // and amount committed is given
            Assert.Equal(TestConstants.TEST_PLAN_4_AMT, model.Plans[inx].Amount);
            // and not achieved any time
            Assert.Equal(0, model.Plans[inx].NumTimesAchieved);
            // and plan is not charged
            Assert.False(model.Plans[inx].IsCharged);
            #endregion

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests creating a new table via call to /Home/Tables
        /// </summary>
        [Fact]
        public void g01_Tables_PostTest()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // Get mock controller which looks as if user logged in
            var homeController = Utils.GetMockControllerPostLogin(new HomeController()) as HomeController;

            #region Failure Scenario - Create a table without first column as 'Id'

            // Create a table without first column as 'Id'
            var redirect = homeController.Tables("testtable", new List<UserTableSchemaCol>()
            {
                new UserTableSchemaCol() { Name = "TestCol1", DataType = "varchar(100)" },
                new UserTableSchemaCol() { Name = "TestCol2", DataType = "int" }
            }) as RedirectToRouteResult;

            // View must be null as creation failed
            Assert.Null(redirect);
            #endregion

            #region Success Scenario - Create a new table with two columns

            // Create a new table with two columns
            redirect = homeController.Tables(TestConstants.TEST_TABLE_NAME, new List<UserTableSchemaCol>()
            {
                new UserTableSchemaCol() { Name = "Id", DataType = "bigint" },
                new UserTableSchemaCol() { Name = "TestCol1", DataType = "varchar(100)" },
                new UserTableSchemaCol() { Name = "TestCol2", DataType = "int" }
            }) as RedirectToRouteResult;

            // View must be not null
            Assert.NotNull(redirect);

            // and redirection would be to Tables action
            Assert.Equal("Tables", redirect.RouteValues["action"]);

            #endregion

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests GET on /Home/Tables
        /// </summary>
        [Fact]
        public void g02_Tables_GetTest()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // Get mock controller which looks as if user logged in
            var homeController = Utils.GetMockControllerPostLogin(new HomeController()) as HomeController;

            // invoke the get view
            var view = homeController.Tables(TestConstants.TEST_TABLE_NAME) as ViewResult;

            // it should not be null
            Assert.NotNull(view);

            // get model for view
            var model = view.Model as UserTablesModel;

            // it should not be null
            Assert.NotNull(model);

            // and there are two columns in table
            Assert.Equal(3, model.ColumnNames.Length);

            // and no rows at the moment
            Assert.Null(model.DataRows);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests POST on /Home/FormFile
        /// Uploads Form file to server
        /// </summary>
        [Fact]
        public void g03_Tables_FormFile_PostTest()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // Get mock controller which looks as if user logged in
            var homeController = Utils.GetMockControllerPostLogin(new HomeController()) as HomeController;

            // invoke the view to upload form file
            var redirect = homeController.FormFile(TestConstants.TEST_TABLE_NAME, new UserTablesModel() {
                FormFile = Utils.GetMockFiles().GetRange(4,1).ToArray<HttpPostedFileBase>()[0]
            }) as RedirectToRouteResult;

            // Redirect View must be not null
            Assert.NotNull(redirect);

            // we are rediected to table for which upload happened
            Assert.Equal(TestConstants.TEST_TABLE_NAME, redirect.RouteValues["tablename"]);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests GET on /Home/FormFile
        /// Downloads original Form File
        /// </summary>
        [Fact]
        public void g04_Tables_FormFile_GetTest()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // Get mock controller which looks as if user logged in
            var homeController = Utils.GetMockControllerPostLogin(new HomeController()) as HomeController;

            // invoke the view to download form file
            var filePathResult = homeController.FormFile(TestConstants.TEST_TABLE_NAME) as FilePathResult;

            // Redirect View must be not null
            Assert.NotNull(filePathResult);

            // content type should be PDF
            Assert.Equal(FileConstants.ContentTypes.PDF, filePathResult.ContentType);

            // File name will be original
            Assert.Equal("Form File.pdf", filePathResult.FileDownloadName);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests GET on /Home/DownloadForm
        /// Downloads form file populated with the data of corresponding row
        /// </summary>
        [Fact]
        public void g05_Tables_DownloadForm_GetTest()
        {
            #region Insert Values in Test Table

            // instantiate the controller
            var smsController = new SmsController();

            // Send an SMS for User Table - Insert New Row
            smsController.ReceiveSms(new SmsRequest()
            {
                To = CommunicationUtilities.GetPhoneNumbers()[0],
                From = TestConstants.TEST_ACCOUNT_MOBILE,
                Body = $"{ TestConstants.TEST_TABLE_NAME } { TestConstants.TEST_TABLE_INSERT_2_COL_1_VALUE }, { TestConstants.TEST_TABLE_INSERT_2_COL_2_VALUE }"
            });

            #endregion

            #region Invoke GET to find id for insertion

            // Get mock controller which looks as if user logged in
            var homeController = Utils.GetMockControllerPostLogin(new HomeController()) as HomeController;

            // invoke the get view
            var view = homeController.Tables(TestConstants.TEST_TABLE_NAME) as ViewResult;

            // it should not be null
            Assert.NotNull(view);

            // get model for view
            var model = view.Model as UserTablesModel;

            // it should not be null
            Assert.NotNull(model);

            // and there are three columns in table
            Assert.Equal(3, model.ColumnNames.Length);

            // and one row at the moment
            Assert.Single(model.DataRows);

            // get id for the row
            var id = Int64.Parse(model.DataRows[0][0]);

            #endregion

            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // invoke the view to upload form file
            var filePathResult = homeController.DownloadForm(id, TestConstants.TEST_TABLE_NAME) as FilePathResult;

            // Redirect View must be not null
            Assert.NotNull(filePathResult);

            // content type should be PDF
            Assert.Equal(FileConstants.ContentTypes.PDF, filePathResult.ContentType);

            // File name will be original prefixed with id
            Assert.Equal($"{id}_Form File.pdf", filePathResult.FileDownloadName);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests POST on /Home/ExcelFile
        /// Uploads data in Excel file to table
        /// </summary>
        [Fact]
        public void g06_Tables_ExcelFile_PostTest()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // Get mock controller which looks as if user logged in
            var homeController = Utils.GetMockControllerPostLogin(new HomeController()) as HomeController;

            // invoke the view to upload excel file
            var redirect = homeController.ExcelFile(TestConstants.TEST_TABLE_NAME, new UserTablesModel()
            {
                ExcelFile = Utils.GetMockFiles().GetRange(5, 1).ToArray<HttpPostedFileBase>()[0]
            }) as RedirectToRouteResult;

            // Redirect View must be not null
            Assert.NotNull(redirect);

            // we are rediected to table for which upload happened
            Assert.Equal(TestConstants.TEST_TABLE_NAME, redirect.RouteValues["tablename"]);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests GET on /Home/Tables
        /// Renders the tables page on screen
        /// </summary>
        [Fact]
        public void g07_Tables_GetTest()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // Get mock controller which looks as if user logged in
            var homeController = Utils.GetMockControllerPostLogin(new HomeController()) as HomeController;

            // invoke the get view
            var view = homeController.Tables(TestConstants.TEST_TABLE_NAME) as ViewResult;

            // it should not be null
            Assert.NotNull(view);

            // get model for view
            var model = view.Model as UserTablesModel;

            // it should not be null
            Assert.NotNull(model);

            // and there are two columns in table
            Assert.Equal(3, model.ColumnNames.Length);

            // and 1 + 2 rows at the moment
            Assert.Equal(1 + 2, model.DataRows.Count);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests GET on /Home/ExcelFile
        /// Downloads excel file with table data populated
        /// </summary>
        [Fact]
        public void g08_Tables_ExcelFile_GetTest()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // Get mock controller which looks as if user logged in
            var homeController = Utils.GetMockControllerPostLogin(new HomeController()) as HomeController;

            // invoke the view to upload form file
            var fileContentResult = homeController.ExcelFile(TestConstants.TEST_TABLE_NAME) as FileContentResult;

            // Redirect View must be not null
            Assert.NotNull(fileContentResult);

            // content type should be PDF
            Assert.Equal(FileConstants.ContentTypes.EXCEL_XLSX, fileContentResult.ContentType);

            // File name will be original prefixed with id
            Assert.Equal($"{TestConstants.TEST_TABLE_NAME}{FileConstants.FileTypeExcel.EXTENTION_XLXS}", fileContentResult.FileDownloadName);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests GET on /Home/Schedule
        /// </summary>
        [Fact]
        public void h01_Schedule_GetTest()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // Get mock controller which looks as if user logged in
            var homeController = Utils.GetMockControllerPostLogin(new HomeController()) as HomeController;

            // invoke the get view
            var view = homeController.Schedule() as ViewResult;

            // it should not be null
            Assert.NotNull(view);
            // we will get some view date as well
            Assert.NotNull(view.ViewBag.ViewDate);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests POST on /Home/Schedule
        /// </summary>
        [Fact]
        public void h02_Schedule_Action_Add_PostTest()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // Get mock controller which looks as if user logged in
            var homeController = Utils.GetMockControllerPostLogin(new HomeController()) as HomeController;

            // create events for user
            var redirect = homeController.Schedule(DateTime.Now, new List<ScheduleEventModel>() { 
                new ScheduleEventModel() { 
                                   Action = GeneralConstants.ACTION_SCHEDULE_ADD, Name = TestConstants.TEST_MEETING_1_NAME, 
                                   StartDateTime = TestConstants.TEST_MEETING_1_START_DATE_TIME, DurationHours = TestConstants.TEST_MEETING_1_DURATION_HRS, 
                                   DurationMins = TestConstants.TEST_MEETING_1_DURATION_MINS 
                                 }
            }) as RedirectToRouteResult;

            // it should not be null
            Assert.NotNull(redirect);

            // and redirect URL should match
            Assert.Equal("Schedule", redirect.RouteValues["action"]);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests GET on /Home/GetSchedule
        /// </summary>
        [Fact]
        public void h03_GetSchedule_GetTest()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // Get mock controller which looks as if user logged in
            var homeController = Utils.GetMockControllerPostLogin(new HomeController()) as HomeController;

            // invoke the get to fetch events
            var scheduleJson = homeController.GetSchedule(DateTime.Now, DateTime.Now);

            // it should not be null
            Assert.NotNull(scheduleJson);

            // De-Serialize
            var schedule = JsonConvert.DeserializeObject<List<ScheduleJson>>(scheduleJson);

            // and we have single schedule for user
            Assert.Single(schedule);

            // verify result
            Assert.Equal(TestConstants.TEST_MEETING_1_NAME, schedule[0].title);
            Assert.Equal(TestConstants.TEST_MEETING_1_START_DATE_TIME_T, schedule[0].start);
            Assert.Equal(TestConstants.TEST_MEETING_1_END_DATE_TIME_T, schedule[0].end);
            Assert.Equal(2, schedule[0].classNames.Length);
            Assert.Equal("has-menu", schedule[0].classNames[0]);
            Assert.StartsWith("data-schedule-" + schedule[0].id, schedule[0].classNames[1]);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests POST on /Home/Schedule - Reschedule
        /// </summary>
        [Fact]
        public void h04_Schedule_Action_Reschedule_PostTest()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // Get mock controller which looks as if user logged in
            var homeController = Utils.GetMockControllerPostLogin(new HomeController()) as HomeController;

            // invoke the get to fetch schedule
            var eventsJson = homeController.GetSchedule(DateTime.Now, DateTime.Now);

            // it should not be null
            Assert.NotNull(eventsJson);

            // De-Serialize
            var schedule = JsonConvert.DeserializeObject<List<ScheduleJson>>(eventsJson);

            // and we have single schedule for user
            Assert.Single(schedule);

            // reschedule event for user
            var redirect = homeController.Schedule(DateTime.Now, new List<ScheduleEventModel>() {
                new ScheduleEventModel() {
                                   Id = schedule[0].id,
                                   Action = GeneralConstants.ACTION_SCHEDULE_RESCHEDULE, Name = TestConstants.TEST_MEETING_1_NAME,
                                   StartDateTime = TestConstants.TEST_MEETING_1_R_START_DATE_TIME, DurationHours = TestConstants.TEST_MEETING_1_DURATION_HRS,
                                   DurationMins = TestConstants.TEST_MEETING_1_DURATION_MINS
                                 }
            }) as RedirectToRouteResult;

            // it should not be null
            Assert.NotNull(redirect);

            // and redirect URL should match
            Assert.Equal("Schedule", redirect.RouteValues["action"]);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests GET on /Home/GetSchedule - Post Reschedule
        /// </summary>
        [Fact]
        public void h05_GetSchedule_GetTest()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // Get mock controller which looks as if user logged in
            var homeController = Utils.GetMockControllerPostLogin(new HomeController()) as HomeController;

            // invoke the get to fetch schedule
            var scheduleJson = homeController.GetSchedule(DateTime.Now, DateTime.Now);

            // it should not be null
            Assert.NotNull(scheduleJson);

            // De-Serialize
            var schedule = JsonConvert.DeserializeObject<List<ScheduleJson>>(scheduleJson);

            // and we have single schedule for user
            Assert.Single(schedule);

            // verify result
            Assert.Equal(TestConstants.TEST_MEETING_1_NAME, schedule[0].title);
            Assert.Equal(TestConstants.TEST_MEETING_1_R_START_DATE_TIME_T, schedule[0].start);
            Assert.Equal(TestConstants.TEST_MEETING_1_R_END_DATE_TIME_T, schedule[0].end);
            Assert.Equal(2, schedule[0].classNames.Length);
            Assert.Equal("has-menu", schedule[0].classNames[0]);
            Assert.StartsWith("data-schedule-" + schedule[0].id, schedule[0].classNames[1]);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests POST on /Home/Schedule - Rename
        /// </summary>
        [Fact]
        public void h06_Schedule_Action_Rename_PostTest()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // Get mock controller which looks as if user logged in
            var homeController = Utils.GetMockControllerPostLogin(new HomeController()) as HomeController;

            // invoke the get to fetch schedule
            var scheduleJson = homeController.GetSchedule(DateTime.Now, DateTime.Now);

            // it should not be null
            Assert.NotNull(scheduleJson);

            // De-Serialize
            var schedule = JsonConvert.DeserializeObject<List<ScheduleJson>>(scheduleJson);

            // and we have single schedule for user
            Assert.Single(schedule);

            // rename event of user
            var redirect = homeController.Schedule(DateTime.Now, new List<ScheduleEventModel>() {
                new ScheduleEventModel() {
                                   Id = schedule[0].id,
                                   Action = GeneralConstants.ACTION_SCHEDULE_RENAME, Name = TestConstants.TEST_MEETING_1_R_NAME,
                                   StartDateTime = TestConstants.TEST_MEETING_1_R_START_DATE_TIME, DurationHours = TestConstants.TEST_MEETING_1_DURATION_HRS,
                                   DurationMins = TestConstants.TEST_MEETING_1_DURATION_MINS
                                 }
            }) as RedirectToRouteResult;

            // it should not be null
            Assert.NotNull(redirect);

            // and redirect URL should match
            Assert.Equal("Schedule", redirect.RouteValues["action"]);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests GET on /Home/GetSchedule - Post Rename
        /// </summary>
        [Fact]
        public void h07_GetSchedule_GetTest()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // Get mock controller which looks as if user logged in
            var homeController = Utils.GetMockControllerPostLogin(new HomeController()) as HomeController;

            // invoke the get to fetch schedule
            var scheduleJson = homeController.GetSchedule(DateTime.Now, DateTime.Now);

            // it should not be null
            Assert.NotNull(scheduleJson);

            // De-Serialize
            var schedule = JsonConvert.DeserializeObject<List<ScheduleJson>>(scheduleJson);

            // and we have single schedule for user
            Assert.Single(schedule);

            // verify result
            Assert.Equal(TestConstants.TEST_MEETING_1_R_NAME, schedule[0].title);
            Assert.Equal(TestConstants.TEST_MEETING_1_R_START_DATE_TIME_T, schedule[0].start);
            Assert.Equal(TestConstants.TEST_MEETING_1_R_END_DATE_TIME_T, schedule[0].end);
            Assert.Equal(2, schedule[0].classNames.Length);
            Assert.Equal("has-menu", schedule[0].classNames[0]);
            Assert.StartsWith("data-schedule-" + schedule[0].id, schedule[0].classNames[1]);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests POST on /Home/Schedule - Delete
        /// </summary>
        [Fact]
        public void h08_Schedule_Action_Delete_PostTest()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // Get mock controller which looks as if user logged in
            var homeController = Utils.GetMockControllerPostLogin(new HomeController()) as HomeController;

            // invoke the get to fetch schedule
            var scheduleJson = homeController.GetSchedule(DateTime.Now, DateTime.Now);

            // it should not be null
            Assert.NotNull(scheduleJson);

            // De-Serialize
            var schedule = JsonConvert.DeserializeObject<List<ScheduleJson>>(scheduleJson);

            // and we have single schedule for user
            Assert.Single(schedule);

            // rename event of user
            var redirect = homeController.Schedule(DateTime.Now, new List<ScheduleEventModel>() {
                new ScheduleEventModel() {
                                   Id = schedule[0].id,
                                   Action = GeneralConstants.ACTION_SCHEDULE_DELETE
                                 }
            }) as RedirectToRouteResult;

            // it should not be null
            Assert.NotNull(redirect);

            // and redirect URL should match
            Assert.Equal("Schedule", redirect.RouteValues["action"]);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests GET on /Home/GetSchedule - Post Delete
        /// </summary>
        [Fact]
        public void h09_GetSchedule_GetTest()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // Get mock controller which looks as if user logged in
            var homeController = Utils.GetMockControllerPostLogin(new HomeController()) as HomeController;

            // invoke the get to fetch schedule
            var scheduleJson = homeController.GetSchedule(DateTime.Now, DateTime.Now);

            // it will be null as we have deleted schedule
            Assert.Null(scheduleJson);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }
    }
}
