using FilesUploader.Controllers;
using FilesUploader.TestCases.Constants;
using FilesUploader.TestCases.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Net;
using Xunit;
using FilesUploader.Constants;
using FilesUploader.DAO;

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
            var plans = genericDAO.Select($"SELECT * FROM { TestConstants.TBL_PLANS } WHERE UserId = { accountId } AND Outcome = '{ DbConstants.PLAN_OUTCOME_IN_PROGRESS }'", null);

            // we will get one plan which is in progress state
            Assert.Single(plans);

            // update this plan's due date to 10minutes past
            var updated = genericDAO.InsertUpdateRow($"UPDATE { TestConstants.TBL_PLANS } SET DtDue = Convert(datetime, '{ DateTime.Now.Subtract(TimeSpan.FromHours(2.5)).ToString(GeneralConstants.DATE_FORMAT_GUI) }', 103) WHERE UserId = { accountId } AND Id = { plans[0][TablePlansDAO.TBL_COL_ID] }", null);

            // 1 row will be updated
            Assert.Equal(1, updated);

            // invoke the action to check for plans which expired. This plan is expired.
            var result = webhookController.CheckForExpiredPlans() as HttpStatusCodeResult;

            // we must get result
            Assert.NotNull(result);

            // and we should get Okay as status
            Assert.Equal("200", result.StatusCode.ToString());

            // query database to get plans
            plans = genericDAO.Select($"SELECT * FROM { TestConstants.TBL_PLANS } WHERE UserId = { accountId } AND Outcome = '{ DbConstants.PLAN_OUTCOME_IN_PROGRESS }'", null);

            // we will not any plans with in progress status
            Assert.Null(plans);

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }
    }
}
