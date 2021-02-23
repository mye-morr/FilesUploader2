using FilesUploader.Constants;
using FilesUploader.Controllers;
using FilesUploader.DAO;
using FilesUploader.Models;
using FilesUploader.TestCases.Constants;
using FilesUploader.TestCases.Utilities;
using FilesUploader.Utilities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Web.Mvc;
using Twilio.AspNet.Common;
using Twilio.AspNet.Mvc;
using Twilio.TwiML;
using Xunit;
using static FilesUploader.Constants.PlanConstants;
using Utils = FilesUploader.TestCases.Utilities.Utils;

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
        /// Tests Webhook /Sms/ReceiveSms - UnregisteredMobile
        /// </summary>
        [Fact]
        public void a_ReceiveSms_UnregisteredMobile_PostTest()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // instantiate the controller
            var smsController = new SmsController();

            #region Send SMS - Schema Query - Unregistered Mobile

            // Send an SMS for Schema Query - Invalid
            var response = smsController.ReceiveSms(new SmsRequest()
            {
                To = CommunicationUtilities.GetPhoneNumbers()[0],
                From = TestConstants.TEST_ACCOUNT_MOBILE + "0",
                Body = $"what { TestConstants.TEST_TABLE_NAME }"
            }) as TwiMLResult;

            // We will get response
            Assert.NotNull(response);
            Assert.Equal(UIConstants.SMS_ERRORS[0], response.Data.Document.Element("Response").Value.Trim());

            #endregion

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests Webhook /Sms/ReceiveSms - SchemaQueryCommand
        /// </summary>
        [Fact]
        public void b_ReceiveSms_SchemaQueryCommand_PostTest()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // instantiate the controller
            var smsController = new SmsController();


            #region Send SMS - Schema Query - Table does not exists

            // Send an SMS for Table does not exists
            var response = smsController.ReceiveSms(new SmsRequest()
            {
                To = CommunicationUtilities.GetDefaultPhoneNumber(),
                From = TestConstants.TEST_ACCOUNT_MOBILE,
                Body = "what TestTab"
            }) as TwiMLResult;

            // We will get response
            Assert.NotNull(response);
            Assert.Equal(UIConstants.SMS_ERRORS[1], response.Data.Document.Element("Response").Value.Trim());

            #endregion

            #region Send SMS - Schema Query - Valid

            // Send an SMS for Plans - Does not exist
            response = smsController.ReceiveSms(new SmsRequest()
            {
                To = CommunicationUtilities.GetDefaultPhoneNumber(),
                From = TestConstants.TEST_ACCOUNT_MOBILE,
                Body = $"what { TestConstants.TEST_TABLE_NAME }"
            }) as TwiMLResult;

            // We will get response
            Assert.NotNull(response);
            Assert.Equal(TestConstants.TEST_TABLE_SCEHMA, response.Data.Document.Element("Response").Value.Trim());

            #endregion

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests Webhook /Sms/ReceiveSms - InsertRowCommand
        /// </summary>
        [Fact]
        public void c_ReceiveSms_InsertRowCommand_PostTest()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // instantiate the controller
            var smsController = new SmsController();

            // Send an SMS for User Table - Insert New Row
            var response = smsController.ReceiveSms(new SmsRequest()
            {
                To = CommunicationUtilities.GetPhoneNumbers()[0],
                From = TestConstants.TEST_ACCOUNT_MOBILE,
                Body = $"{ TestConstants.TEST_TABLE_INSERT_1_COL_1_VALUE }, { TestConstants.TEST_TABLE_INSERT_1_COL_2_VALUE }"
            }) as TwiMLResult;

            // We will get response
            Assert.NotNull(response);
            // but nothing in it
            Assert.Equal(string.Empty, response.Data.Document.Element("Response").Value.Trim());

            // create DAO
            GenericDAO genericDAO = new GenericDAO();

            // get rows in this table
            var rows = genericDAO.Select($"SELECT * FROM {TestConstants.TEST_ACCOUNT_NAME }_{ TestConstants.TEST_TABLE_NAME }", null);

            // we must get two (previous) + two
            Assert.Equal(2 + 2, rows.Count);

            // verify values
            Assert.Equal(TestConstants.TEST_TABLE_INSERT_1_COL_1_VALUE, rows[3][1]);
            Assert.Equal(TestConstants.TEST_TABLE_INSERT_1_COL_2_VALUE, Int32.Parse(rows[3][2]));

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests Webhook /Sms/ReceiveSms - RemainingPlanCommand
        /// </summary>
        [Fact]
        public void d_ReceiveSms_RemainingPlanCommand_PostTest()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // instantiate the controller
            var smsController = new SmsController();

            #region Send SMS - Plans - Valid query - Find plan details

            // Send an SMS for Plans - Valid query - Find plan details
            var response = smsController.ReceiveSms(new SmsRequest()
            {
                To = CommunicationUtilities.GetDefaultPhoneNumber(),
                From = TestConstants.TEST_ACCOUNT_MOBILE,
                Body = $"remaining { TestConstants.TEST_PLAN_1 }"
            }) as TwiMLResult;

            // We will get response
            Assert.NotNull(response);

            // create DAO
            GenericDAO genericDAO = new GenericDAO();

            // get id of test account 
            var accountId = Utils.GetMockUserId();

            // query database to get plans
            var plans = genericDAO.Select($"SELECT * FROM { TestConstants.TBL_PLANS } WHERE UserId = { accountId } ", null);

            // we must get them
            Assert.NotNull(plans);
            // and they should be two
            Assert.Equal(4, plans.Count);

            // paceholder for inx to query
            var inx = 0;
            if (plans[0][TablePlansDAO.TBL_COL_NAME] != TestConstants.TEST_PLAN_1)
                inx = 1;

            // and this plan should have not achieved anything
            Assert.Equal("0", plans[inx][TablePlansDAO.TBL_COL_TIMES_ACHIEVED]);
            // planned should be same as original
            Assert.Equal(TestConstants.TEST_PLAN_1_TIMES.ToString(), plans[inx][TablePlansDAO.TBL_COL_TIMES_PLANNED]);
            // and outcome will be in progress
            Assert.Equal(PlanOutcomes.IN_PROGRESS, plans[inx][TablePlansDAO.TBL_COL_OUTCOME]);

            // Match the command response with value in database
            Assert.Equal($"Due 2 times until { DateTime.ParseExact(plans[inx][TablePlansDAO.TBL_COL_DT_DUE], GeneralConstants.DATE_FORMAT, System.Globalization.CultureInfo.InvariantCulture).ToString(GeneralConstants.DATE_FORMAT_GUI) }", response.Data.Document.Element("Response").Value.Trim());

            #endregion

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests Webhook /Sms/ReceiveSms - AchievePlanCommand
        /// </summary>
        [Fact]
        public void e_ReceiveSms_AchievePlanCommand_PostTest()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // instantiate the controller
            var smsController = new SmsController();

            #region Send SMS - Plans - Does not exist

            // Send an SMS for Plans - Does not exist
            var response = smsController.ReceiveSms(new SmsRequest()
            {
                To = CommunicationUtilities.GetDefaultPhoneNumber(),
                From = TestConstants.TEST_ACCOUNT_MOBILE,
                Body = "complete non existent plan"
            }) as TwiMLResult;

            // We will get response
            Assert.NotNull(response);
            Assert.Equal(UIConstants.SMS_ERRORS[2], response.Data.Document.Element("Response").Value.Trim());

            #endregion

            #region Send SMS - Plans - Valid query - Update Progress

            // Send an SMS for Plans - Valid query - Update Progress
            response = smsController.ReceiveSms(new SmsRequest()
            {
                To = CommunicationUtilities.GetDefaultPhoneNumber(),
                From = TestConstants.TEST_ACCOUNT_MOBILE,
                Body = $"completed { TestConstants.TEST_PLAN_1 }"
            }) as TwiMLResult;

            // We will get response
            Assert.NotNull(response);
            Assert.Equal(string.Empty, response.Data.Document.Element("Response").Value.Trim());

            // create DAO
            GenericDAO genericDAO = new GenericDAO();

            // get id of test account 
            var accountId = Utils.GetMockUserId();

            // query database to get plans
            var plans = genericDAO.Select($"SELECT * FROM { TestConstants.TBL_PLANS } WHERE UserId = { accountId } ", null);

            // we must get them
            Assert.NotNull(plans);
            // and they should be two
            Assert.Equal(4, plans.Count);

            // paceholder for inx to query
            var inx = 0;
            if (plans[0][TablePlansDAO.TBL_COL_NAME] != TestConstants.TEST_PLAN_1)
                inx = 1;

            // and this plan should have been achieved by one
            Assert.Equal("1", plans[inx][TablePlansDAO.TBL_COL_TIMES_ACHIEVED]);
            // but planned should be same as original
            Assert.Equal(TestConstants.TEST_PLAN_1_TIMES.ToString(), plans[inx][TablePlansDAO.TBL_COL_TIMES_PLANNED]);
            // and outcome will be in progress
            Assert.Equal(PlanOutcomes.IN_PROGRESS, plans[inx][TablePlansDAO.TBL_COL_OUTCOME]);

            #endregion

            #region Send SMS - Plans - Valid query - Achieve Plan

            // Send an SMS for Plans - Valid query - Achieve Plan
            response = smsController.ReceiveSms(new SmsRequest()
            {
                To = CommunicationUtilities.GetDefaultPhoneNumber(),
                From = TestConstants.TEST_ACCOUNT_MOBILE,
                Body = $"completed { TestConstants.TEST_PLAN_1 }"
            }) as TwiMLResult;

            // We will get response
            Assert.NotNull(response);
            Assert.Equal(string.Empty, response.Data.Document.Element("Response").Value.Trim());

            // query database to get plans
            plans = genericDAO.Select($"SELECT * FROM { TestConstants.TBL_PLANS } WHERE UserId = { accountId } ", null);

            // we must get them
            Assert.NotNull(plans);
            // and they should be two
            Assert.Equal(4, plans.Count);

            // paceholder for inx to query
            inx = 0;
            if (plans[0][TablePlansDAO.TBL_COL_NAME] != TestConstants.TEST_PLAN_1)
                inx = 1;

            // and this plan should have been achieved
            Assert.Equal(TestConstants.TEST_PLAN_1_TIMES.ToString(), plans[inx][TablePlansDAO.TBL_COL_TIMES_ACHIEVED]);
            // but planned should be same as original
            Assert.Equal(TestConstants.TEST_PLAN_1_TIMES.ToString(), plans[inx][TablePlansDAO.TBL_COL_TIMES_PLANNED]);
            // and outcome will be achieved
            Assert.Equal(PlanOutcomes.ACHIEVED, plans[inx][TablePlansDAO.TBL_COL_OUTCOME]);

            #endregion

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests Webhook /Sms/ReceiveSms - RemainingPlanCommand
        /// </summary>
        [Fact]
        public void f_ReceiveSms_RemainingPlanCommand_PostTest()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // instantiate the controller
            var smsController = new SmsController();

            #region Send SMS - Plans - Valid query - Find plan details

            // Send an SMS for Plans - Valid query - Find plan details
            var response = smsController.ReceiveSms(new SmsRequest()
            {
                To = CommunicationUtilities.GetDefaultPhoneNumber(),
                From = TestConstants.TEST_ACCOUNT_MOBILE,
                Body = $"remaining { TestConstants.TEST_PLAN_1 }"
            }) as TwiMLResult;

            // We will get response
            Assert.NotNull(response);

            // create DAO
            GenericDAO genericDAO = new GenericDAO();

            // get id of test account 
            var accountId = Utils.GetMockUserId();

            // query database to get plans
            var plans = genericDAO.Select($"SELECT * FROM { TestConstants.TBL_PLANS } WHERE UserId = { accountId } ", null);

            // we must get them
            Assert.NotNull(plans);
            // and they should be two
            Assert.Equal(4, plans.Count);

            // paceholder for inx to query
            var inx = 0;
            if (plans[0][TablePlansDAO.TBL_COL_NAME] != TestConstants.TEST_PLAN_1)
                inx = 1;

            // and this plan should have been achieved by one
            Assert.Equal("2", plans[inx][TablePlansDAO.TBL_COL_TIMES_ACHIEVED]);
            // but planned should be same as original
            Assert.Equal(TestConstants.TEST_PLAN_1_TIMES.ToString(), plans[inx][TablePlansDAO.TBL_COL_TIMES_PLANNED]);
            // and outcome will be in progress
            Assert.Equal(PlanOutcomes.ACHIEVED, plans[inx][TablePlansDAO.TBL_COL_OUTCOME]);

            // Match the command response with value in database
            Assert.Equal($"Achieved { plans[inx][TablePlansDAO.TBL_COL_TIMES_ACHIEVED] } of { plans[inx][TablePlansDAO.TBL_COL_TIMES_PLANNED] }" +
                         $" times until { DateTime.ParseExact(plans[inx][TablePlansDAO.TBL_COL_DT_DUE], GeneralConstants.DATE_FORMAT, System.Globalization.CultureInfo.InvariantCulture).ToString(GeneralConstants.DATE_FORMAT_GUI) }", response.Data.Document.Element("Response").Value.Trim());

            #endregion

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests Webhook /Sms/ReceiveSms - InsertEventCommand
        /// </summary>
        [Fact]
        public void g_ReceiveSms_InsertEventCommand_PostTest()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            #region First reset the default insert to events table

            var settingsController = Utils.GetMockControllerPostLogin(new SettingsController()) as SettingsController;
            // it should not be null
            Assert.NotNull(settingsController);

            // invoke settings/all action
            var view = settingsController.All(string.Empty) as ViewResult;

            // view should not be null
            Assert.NotNull(view);

            // get model for view
            var model = view.Model as SettingsModel;

            // model should not be null
            Assert.NotNull(model);

            // modify model to set Events table
            model.PhoneNumbersToCustomTable[0].TableName = TableEventsDAO.TBL_FRIENDLY_NAME;

            // invoke settings/update transaction settings action
            view = settingsController.UpdateTransactionManagement(model.PhoneNumbersToCustomTable) as ViewResult;

            // view should not be null
            Assert.NotNull(view);

            // settings r should be updated
            Assert.Equal("Transaction managament settings updated successfully", view.ViewBag.Message);

            #endregion

            // instantiate the controller
            var smsController = new SmsController();

            #region Insert Event - Just Meeting name

            // Send an SMS for Event - Insert Event - Meeting name
            var response = smsController.ReceiveSms(new SmsRequest()
            {
                To = CommunicationUtilities.GetPhoneNumbers()[0],
                From = TestConstants.TEST_ACCOUNT_MOBILE,
                Body = $"{ TestConstants.TEST_MEETING_2_NAME }"
            }) as TwiMLResult;

            // We will get response
            Assert.NotNull(response);
            Assert.Equal(string.Empty, response.Data.Document.Element("Response").Value.Trim());

            // create DAO
            GenericDAO genericDAO = new GenericDAO();

            // get id of test account 
            var accountId = Utils.GetMockUserId();

            // query database to get events
            var events = genericDAO.Select($"SELECT * FROM { TestConstants.TBL_EVENTS } WHERE UserId = { accountId } ", null);

            // we must get one
            Assert.NotNull(events);
            Assert.Single(events);

            // Verify data
            Assert.Equal(TestConstants.TEST_MEETING_2_NAME, events[0][TableEventsDAO.TBL_COL_DESC]);
            Assert.Equal(TestConstants.TEST_MEETING_2_DURATION_TOTAL_MINS, Int32.Parse(events[0][TableEventsDAO.TBL_COL_APPROX_TIME]));
            Assert.Null(events[0][TableEventsDAO.TBL_COL_CATEGORY]);
            Assert.NotNull(events[0][TableEventsDAO.TBL_COL_DATE]);
            Assert.NotNull(events[0][TableEventsDAO.TBL_COL_TIME]);

            #endregion

            #region Insert Event - Meeting name, duration

            // Send an SMS for Event - Insert Event - Meeting name, duration
            response = smsController.ReceiveSms(new SmsRequest()
            {
                To = CommunicationUtilities.GetPhoneNumbers()[0],
                From = TestConstants.TEST_ACCOUNT_MOBILE,
                Body = $"{ TestConstants.TEST_MEETING_3_NAME }, { TestConstants.TEST_MEETING_3_DURATION_TOTAL_MINS }"
            }) as TwiMLResult;

            // We will get response
            Assert.NotNull(response);
            Assert.Equal(string.Empty, response.Data.Document.Element("Response").Value.Trim());

            // query database to get events
            events = genericDAO.Select($"SELECT * FROM { TestConstants.TBL_EVENTS } WHERE UserId = { accountId } ", null);

            // we must get one
            Assert.NotNull(events);
            Assert.Equal(2, events.Count);

            var inx = 0;
            if (TestConstants.TEST_MEETING_3_NAME.Equals(events[1][TableEventsDAO.TBL_COL_DESC]))
                inx = 1;

            // Verify data
            Assert.Equal(TestConstants.TEST_MEETING_3_NAME, events[inx][TableEventsDAO.TBL_COL_DESC]);
            Assert.Equal(TestConstants.TEST_MEETING_3_DURATION_TOTAL_MINS, Int32.Parse(events[inx][TableEventsDAO.TBL_COL_APPROX_TIME]));
            Assert.Null(events[inx][TableEventsDAO.TBL_COL_CATEGORY]);
            Assert.NotNull(events[inx][TableEventsDAO.TBL_COL_DATE]);
            Assert.NotNull(events[inx][TableEventsDAO.TBL_COL_TIME]);

            #endregion

            #region Insert Event - Meeting name, duration, category

            // Insert Event - Meeting name, duration, category
            response = smsController.ReceiveSms(new SmsRequest()
            {
                To = CommunicationUtilities.GetPhoneNumbers()[0],
                From = TestConstants.TEST_ACCOUNT_MOBILE,
                Body = $"{ TestConstants.TEST_MEETING_4_NAME }, { TestConstants.TEST_MEETING_4_DURATION_TOTAL_MINS }, { TestConstants.TEST_MEETING_4_CATEGORY }"
            }) as TwiMLResult;

            // We will get response
            Assert.NotNull(response);
            Assert.Equal(string.Empty, response.Data.Document.Element("Response").Value.Trim());

            // Get mock controller which looks as if user logged in
            var homeController = Utils.GetMockControllerPostLogin(new HomeController()) as HomeController;

            // invoke the get to fetch events
            var eventsJson = homeController.GetEvents(DateTime.Now);

            // it should not be null
            Assert.NotNull(eventsJson);

            var eventsList = JsonConvert.DeserializeObject<List<EventJson>>(eventsJson);

            // it should not be null
            Assert.NotNull(eventsList);
            // and it must have three items
            Assert.Equal(3, eventsList.Count);

            // get event at index 2 (i.e. third event in list)
            var ev = eventsList[2];

            // Verify data
            Assert.Equal($"{TestConstants.TEST_MEETING_4_NAME } ({TestConstants.TEST_MEETING_4_CATEGORY})", ev.title);
            Assert.True(ev.id > 0);
            Assert.NotNull(ev.startStr);
            Assert.NotNull(ev.endStr);
            Assert.True((ev.start - DateTime.UtcNow).TotalMinutes < 1);
            Assert.True((ev.end - DateTime.UtcNow).TotalMinutes < TestConstants.TEST_MEETING_4_DURATION_TOTAL_MINS + 1);
            Assert.True(Math.Abs((ev.start - ev.end).TotalMinutes) == TestConstants.TEST_MEETING_4_DURATION_TOTAL_MINS);

            #endregion

            #region Now change default insert table to custom table

            settingsController = Utils.GetMockControllerPostLogin(new SettingsController()) as SettingsController;
            // it should not be null
            Assert.NotNull(settingsController);

            // invoke settings/all action
            view = settingsController.All(string.Empty) as ViewResult;

            // view should not be null
            Assert.NotNull(view);

            // get model for view
            model = view.Model as SettingsModel;

            // model should not be null
            Assert.NotNull(model);

            // modify model
            model.PhoneNumbersToCustomTable[0].TableName = TestConstants.TEST_TABLE_NAME;

            // invoke settings/update transaction settings action
            view = settingsController.UpdateTransactionManagement(model.PhoneNumbersToCustomTable) as ViewResult;

            // view should not be null
            Assert.NotNull(view);

            // settings r should be updated
            Assert.Equal("Transaction managament settings updated successfully", view.ViewBag.Message);

            #endregion

            #region Insert into custom table - Meeting name, duration

            // Send an SMS for Insert into custom table - Meeting name, duration
            response = smsController.ReceiveSms(new SmsRequest()
            {
                To = CommunicationUtilities.GetPhoneNumbers()[0],
                From = TestConstants.TEST_ACCOUNT_MOBILE,
                Body = $"{ TestConstants.TEST_MEETING_3_NAME }, { TestConstants.TEST_MEETING_3_DURATION_TOTAL_MINS }"
            }) as TwiMLResult;

            // We will get response as nothing
            Assert.NotNull(response);
            Assert.Equal(string.Empty, response.Data.Document.Element("Response").Value.Trim());

            // query database to get events
            var rows = genericDAO.Select($"SELECT * FROM { GeneralUtilities.GetTableName(TestConstants.TEST_ACCOUNT_NAME, TestConstants.TEST_TABLE_NAME) }", null);

            // we must get one
            Assert.NotNull(rows);
            Assert.Equal(5, rows.Count);

            bool found = false;
            foreach(var row in rows)
            {
                // if we found our row
                if (row[1].Equals(TestConstants.TEST_MEETING_3_NAME) && row[2].Equals(TestConstants.TEST_MEETING_3_DURATION_TOTAL_MINS.ToString()))
                {
                    found = true;
                    break;
                }
            }

            // we must find a row with inserted values
            Assert.True(found);

            #endregion

            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }

        /// <summary>
        /// Tests Webhook /Sms/ReceiveSms - AppealPlanCommand
        /// </summary>
        [Fact]
        public void h_ReceiveSms_AppealPlanCommand_PostTest()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // get mock user id
            var userId = Utils.GetMockUserId();

            #region Set overseer for user
            TableOverseerInfoDAO tableOverseerInfoDAO = new TableOverseerInfoDAO();
            tableOverseerInfoDAO.InsertRow(userId, "Mike Morris", "smiling.ak.git@gmail.com", "+918552807689");
            #endregion

            #region Set plan status to flagged
            TablePlansDAO tablePlansDAO = new TablePlansDAO();
            var planRow = tablePlansDAO.Select(userId, TestConstants.TEST_PLAN_3);
            Assert.NotNull(planRow);
            var planId = Int64.Parse(planRow[0][TablePlansDAO.TBL_COL_ID]);
            tablePlansDAO.UpdateOutcome(planId, false, PlanConstants.PlanOutcomes.FLAGGED);
            #endregion

            // instantiate the controller
            var smsController = new SmsController();

            // Send an SMS to appeal plan
            var response = smsController.ReceiveSms(new SmsRequest()
            {
                To = CommunicationUtilities.GetDefaultPhoneNumber(),
                From = TestConstants.TEST_ACCOUNT_MOBILE,
                Body = $"appeal  Mike Morris for { TestConstants.TEST_PLAN_3 } reason got a medical emergency"
            }) as TwiMLResult;

            // we will get this reply
            Assert.Contains("Your appeal is sent to Mike Morris", response.Data.Root.Value);
            
            // since test case completed, so print success log
            Utils.Logln("\tSUCCESS");
        }
    }
}
