using FilesUploader.Controllers;
using FilesUploader.TestCases.Constants;
using FilesUploader.TestCases.Utilities;
using System;
using System.Web.Mvc;
using Xunit;
using FilesUploader.Constants;
using FilesUploader.Utilities;
using FilesUploader.DAO;
using System.Collections.Generic;
using Utils = FilesUploader.TestCases.Utilities.Utils;
using static FilesUploader.Constants.PlanConstants;

namespace FilesUploader.TestCases.Controllers
{
    /// <summary>
    /// Test Class for WebHookController
    /// </summary>
    [Collection("Sequential")]
    [TestCaseOrderer("FilesUploader.TestCases.Utilities.AlphabeticalOrderer", "FilesUploader.TestCases")]
    public class f_WebHookControllerTests
    {
        /// <summary>
        /// Tests the GET on /WebHook/CheckForExpiredPlans
        /// </summary>
        [Fact]
        public void a_CheckForExpiredPlans_GetTest()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // instantiate the controller
            var webhookController = new WebHookController();

            // get id of test account 
            var accountId = Utils.GetMockUserId();

            // create DAO
            GenericDAO genericDAO = new GenericDAO();

            // query database to get plans
            var plans = genericDAO.Select($"SELECT * FROM { TestConstants.TBL_PLANS } WHERE UserId = { accountId } AND Outcome = '{ PlanOutcomes.IN_PROGRESS }'", null);

            // we will get one plan which is in progress state
            Assert.Equal(2, plans.Count);

            // update this plan's due date to 10minutes past
            var updated = genericDAO.InsertUpdateRow($"UPDATE { TestConstants.TBL_PLANS } SET DtDue = Convert(datetime, '{ DateTime.UtcNow.Subtract(TimeSpan.FromHours(2.5)).ToString(GeneralConstants.DATE_FORMAT_GUI) }', 103) WHERE UserId = { accountId } AND Id = { plans[0][TablePlansDAO.TBL_COL_ID] }", null);

            // 1 row will be updated
            Assert.Equal(1, updated);

            // invoke the action to check for plans which expired. This plan is expired.
            var result = webhookController.CheckForExpiredPlans(GeneralConstants.API_AUTH_KEY) as HttpStatusCodeResult;

            // we must get result
            Assert.NotNull(result);

            // and we should get Okay as status
            Assert.Equal("200", result.StatusCode.ToString());

            // query database to get plans
            plans = genericDAO.Select($"SELECT * FROM { TestConstants.TBL_PLANS } WHERE UserId = { accountId } AND Outcome = '{ PlanOutcomes.IN_PROGRESS }'", null);

            // we will not any plans with in progress status
            Assert.Null(plans);

            // query database to get plans which are flagged 
            plans = genericDAO.Select($"SELECT * FROM { TestConstants.TBL_PLANS } WHERE UserId = { accountId } AND Outcome = '{ PlanOutcomes.FLAGGED }'", null);

            // we will not any plans with in progress status
            Assert.Equal(2, plans.Count);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Invoked CheckForAppealRejectedPlans on WebHook
        /// </summary>
        [Fact]
        public void b_CheckForAppealRejectedPlans_GetTest()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // instantiate the controller
            var webhookController = new WebHookController();

            // get id of test account 
            var accountId = Utils.GetMockUserId();

            // create DAO
            GenericDAO genericDAO = new GenericDAO();

            // query database to get plans
            var plans = genericDAO.Select($"SELECT * FROM { TestConstants.TBL_PLANS } WHERE UserId = { accountId } AND Name = '{ TestConstants.TEST_PLAN_3 }'", null);

            // we will get one plan we queried for
            Assert.Single(plans);

            // update this plan's due date to 10minutes past and reject appeal
            var updated = genericDAO.InsertUpdateRow($" UPDATE { TestConstants.TBL_PLANS } " +
                                                     $" SET DtDue = Convert(datetime, '{ DateTime.UtcNow.Subtract(TimeSpan.FromHours(2.5)).ToString(GeneralConstants.DATE_FORMAT_GUI) }', 103) " +
                                                     $" ,Outcome = '{ PlanOutcomes.APPEAL_REJECTED }' " +
                                                     $" WHERE Id = { plans[0][TablePlansDAO.TBL_COL_ID] }", null);

            // 1 row will be updated
            Assert.Equal(1, updated);

            // invoke the action to check for plans which appeal rejected. This plan is expired.
            var result = webhookController.CheckForAppealRejectedPlans(GeneralConstants.API_AUTH_KEY) as HttpStatusCodeResult;

            // we must get result
            Assert.NotNull(result);

            // and we should get Okay as status
            Assert.Equal("200", result.StatusCode.ToString());

            // query database to get plans
            plans = genericDAO.Select($"SELECT * FROM { TestConstants.TBL_PLANS } WHERE UserId = { accountId } AND Name = '{ TestConstants.TEST_PLAN_3 }'", null);

            // we will one plan with in progress status
            Assert.Single(plans);

            Assert.Equal(PlanOutcomes.NOT_ACHIEVED, plans[0][TablePlansDAO.TBL_COL_OUTCOME]);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests the GET on /WebHook/UploadSession
        /// </summary>
        [Fact]
        public void c_UploadSessions_GetTest()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // instantiate the controller
            var webhookController = new WebHookController();

            // get id of test account 
            var accountId = Utils.GetMockUserId();

            // invoke the action to upload asession
            var result = webhookController.UploadSessions(accountId, new List<string>() { TestConstants.TEST_SESSION_JSON }, GeneralConstants.API_AUTH_KEY) as JsonResult;

            // we must get result
            Assert.NotNull(result);
            Assert.NotNull(result.Data);
            Assert.Equal("{ response = 1 }", result.Data.ToString());

            // Create DAO
            TableEventsDAO eventsDAO = new TableEventsDAO();

            // Select all events from database
            var events = eventsDAO.SelectAll(accountId, DateTime.Now.AddDays(-1), DateTime.Now.AddDays(1)); // TODO

            // we must get them
            Assert.NotNull(events);
            Assert.Equal(4, events.Count);

            // go over each one
            foreach(var row in events)
            {
                // if we find recently inserted one
                if(row[TableEventsDAO.TBL_COL_DESC] == TestConstants.TEST_SESSION_NAME)
                {
                    // match values
                    Assert.Equal(Int32.Parse(row[TableEventsDAO.TBL_COL_APPROX_TIME]), TestConstants.TEST_SESSION_DUR);
                    Assert.Equal(DateTime.Parse(row[TableEventsDAO.TBL_COL_DATE]).ToString(GeneralConstants.DT_FORMAT), DateTime.Parse(TestConstants.TEST_SESSION_DATE_TIME_WITH_OFFSET).ToUniversalTime().Date.ToString(GeneralConstants.DT_FORMAT));                        
                    Assert.Equal(row[TableEventsDAO.TBL_COL_TIME], DateTime.Parse(TestConstants.TEST_SESSION_DATE_TIME_WITH_OFFSET).ToUniversalTime().TimeOfDay.ToString(GeneralConstants.TIME_FORMAT));
                    Assert.Null(row[TableEventsDAO.TBL_COL_CATEGORY]);
                }
            }

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests the GET on /WebHook/SendDailyScheduleMail
        /// Sanity Only
        /// </summary>
        [Fact]
        public void d_SendDailyScheduleMail_GetTest()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // instantiate the controller
            var webhookController = Utils.GetMockControllerPostLogin(new WebHookController()) as WebHookController;

            // invoke the action to check for plans which expired. This plan is expired.
            var result = webhookController.SendDailyScheduleMail(GeneralConstants.API_AUTH_KEY) as ViewResult;

            // we must get result
            Assert.NotNull(result);

            // get model for view
            var model = result.Model as List<string>;

            // and we should get one row
            Assert.Single(model);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests the GET on /WebHook/Post
        /// Sanity Only
        /// </summary>
        [Fact]
        public void e_Charge_PostTest()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // instantiate the controller
            var webhookController = Utils.GetMockControllerPostLogin(new WebHookController()) as WebHookController;

            #region Get user Id of Test User

            // create new dao
            GenericDAO dao = new GenericDAO();

            // crate parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@Username", TestConstants.TEST_ACCOUNT_NAME);

            // query to get results
            var userRow = dao.Select($"SELECT * FROM { TestConstants.TBL_LOGIN_INFO } WHERE Username = @Username", sqlParams);

            // and we must get it
            Assert.NotNull(userRow);

            // get id
            var userId = Int64.Parse(userRow[0][TableLoginInfoDAO.TBL_COL_ID]);

            #endregion

            // invoke the action to check for plans which expired. This plan is expired.
            var result = webhookController.Charge(userId, 120, "Test charge", string.Empty, GeneralConstants.API_AUTH_KEY) as JsonResult;

            // we must get result
            Assert.NotNull(result);

            // and we should get some data too
            Assert.NotNull(result.Data);
            Assert.Equal("{ response = 120 }", result.Data.ToString());

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }
    }
}
