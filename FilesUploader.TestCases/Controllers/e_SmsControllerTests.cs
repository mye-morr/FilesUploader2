using FilesUploader.Constants;
using FilesUploader.Controllers;
using FilesUploader.DAO;
using FilesUploader.TestCases.Constants;
using FilesUploader.TestCases.Utilities;
using Twilio.AspNet.Common;
using Twilio.AspNet.Mvc;
using Twilio.TwiML;
using Xunit;

namespace FilesUploader.TestCases.Controllers
{
    /// <summary>
    /// Test Class for SmsController
    /// </summary>
    [Collection("Sequential")]
    [TestCaseOrderer("FilesUploader.TestCases.Utilities.AlphabeticalOrderer", "FilesUploader.TestCases")]
    public class e_SmsControllerTests
    {
        /// <summary>
        /// Tests Webhook /Sms/ReceiveSms
        /// </summary>
        [Fact]
        public void a_ReceiveSms_PostTest()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // instantiate the controller
            var smsController = new SmsController();

            #region Send SMS - Schema Query - Unregistered Mobile

            // Send an SMS for Schema Query - Invalid
            var response = smsController.ReceiveSms(new SmsRequest()
            {
                From = TestConstants.TEST_ACCOUNT_MOBILE + "0",
                Body = "#TestTab ?"
            }) as TwiMLResult;

            // We will get response
            Assert.NotNull(response);
            Assert.Equal(UIConstants.SMS_ERRORS[0], response.Data.Document.Element("Response").Value.Trim());

            #endregion

            #region Send SMS - Schema Query - Table does not exists

            // Send an SMS for Table does not exists
            response = smsController.ReceiveSms(new SmsRequest() { 
                From = TestConstants.TEST_ACCOUNT_MOBILE,
                Body = "#TestTab ?"
            }) as TwiMLResult;

            // We will get response
            Assert.NotNull(response);
            Assert.Equal(UIConstants.SMS_ERRORS[1], response.Data.Document.Element("Response").Value.Trim());

            #endregion

            #region Send SMS - Schema Query - Invalid Command

            // Send an SMS for Invalid command
            response = smsController.ReceiveSms(new SmsRequest()
            {
                From = TestConstants.TEST_ACCOUNT_MOBILE,
                Body = "TestTab ?"
            }) as TwiMLResult;

            // We will get response
            Assert.NotNull(response);
            Assert.Equal(UIConstants.SMS_ERRORS[2], response.Data.Document.Element("Response").Value.Trim());

            #endregion

            #region Send SMS - Schema Query - Valid

            // Send an SMS for Plans - Does not exist
            response = smsController.ReceiveSms(new SmsRequest()
            {
                From = TestConstants.TEST_ACCOUNT_MOBILE,
                Body = $"#{ TestConstants.TEST_TABLE_NAME } ?"
            }) as TwiMLResult;

            // We will get response
            Assert.NotNull(response);
            Assert.Equal("testtable: TestCol1(varchar), TestCol2(int)", response.Data.Document.Element("Response").Value.Trim());

            #endregion

            #region Send SMS - Plans - Does not exist

            // Send an SMS for Plans - Does not exist
            response = smsController.ReceiveSms(new SmsRequest()
            {
                From = TestConstants.TEST_ACCOUNT_MOBILE,
                Body = "#plans non existent plan"
            }) as TwiMLResult;

            // We will get response
            Assert.NotNull(response);
            Assert.Equal(UIConstants.SMS_ERRORS[4], response.Data.Document.Element("Response").Value.Trim());

            #endregion

            #region Send SMS - Plans - Valid query - Update Progress

            // Send an SMS for Plans - Valid query - Update Progress
            response = smsController.ReceiveSms(new SmsRequest()
            {
                From = TestConstants.TEST_ACCOUNT_MOBILE,
                Body = $"#plans { TestConstants.TEST_PLAN_1 }"
            }) as TwiMLResult;

            // We will get response
            Assert.NotNull(response);
            Assert.Equal(string.Empty, response.Data.Document.Element("Response").Value.Trim());

            // create DAO
            GenericDAO genericDAO = new GenericDAO();

            // get id of test account 
            var accountId = Utils.GetMockUserId();

            // query database to get plans
            var plans = genericDAO.Select($"SELECT * FROM { TestConstants.TBL_PLANS } WHERE UserId = { accountId } " ,null);

            // we must get them
            Assert.NotNull(plans);
            // and they should be two
            Assert.Equal(2, plans.Count);

            // paceholder for inx to query
            var inx = 0;
            if (plans[0][TablePlansDAO.TBL_COL_NAME] != TestConstants.TEST_PLAN_1)
                inx = 1;

            // and this plan should have been achieved by one
            Assert.Equal("1", plans[inx][TablePlansDAO.TBL_COL_TIMES_ACHIEVED]);
            // but planned should be same as original
            Assert.Equal(TestConstants.TEST_PLAN_1_TIMES.ToString(), plans[inx][TablePlansDAO.TBL_COL_TIMES_PLANNED]);
            // and outcome will be in progress
            Assert.Equal(DbConstants.PLAN_OUTCOME_IN_PROGRESS, plans[inx][TablePlansDAO.TBL_COL_OUTCOME]);

            #endregion

            #region Send SMS - Plans - Valid query - Achieve Plan

            // Send an SMS for Plans - Valid query - Achieve Plan
            response = smsController.ReceiveSms(new SmsRequest()
            {
                From = TestConstants.TEST_ACCOUNT_MOBILE,
                Body = $"#plans { TestConstants.TEST_PLAN_1 }"
            }) as TwiMLResult;

            // We will get response
            Assert.NotNull(response);
            Assert.Equal(string.Empty, response.Data.Document.Element("Response").Value.Trim());

            // query database to get plans
            plans = genericDAO.Select($"SELECT * FROM { TestConstants.TBL_PLANS } WHERE UserId = { accountId } ", null);

            // we must get them
            Assert.NotNull(plans);
            // and they should be two
            Assert.Equal(2, plans.Count);

            // paceholder for inx to query
            inx = 0;
            if (plans[0][TablePlansDAO.TBL_COL_NAME] != TestConstants.TEST_PLAN_1)
                inx = 1;

            // and this plan should have been achieved
            Assert.Equal(TestConstants.TEST_PLAN_1_TIMES.ToString(), plans[inx][TablePlansDAO.TBL_COL_TIMES_ACHIEVED]);
            // but planned should be same as original
            Assert.Equal(TestConstants.TEST_PLAN_1_TIMES.ToString(), plans[inx][TablePlansDAO.TBL_COL_TIMES_PLANNED]);
            // and outcome will be achieved
            Assert.Equal(DbConstants.PLAN_OUTCOME_ACHIEVED, plans[inx][TablePlansDAO.TBL_COL_OUTCOME]);

            #endregion

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }
    }
}
