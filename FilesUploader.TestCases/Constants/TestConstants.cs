using FilesUploader.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FilesUploader.TestCases.Constants
{
    /// <summary>
    /// Contains all constants used in test project
    /// </summary>
    class TestConstants
    {
        /// Table names in database
        public const string TBL_LOGIN_INFO                  = "TblLoginInfo";
        public const string TBL_USER_TIMEZONE               = "TblUserTimeZone";
        public const string TBL_USER_BANK_ACCOUNTS          = "TblUserBankAccounts";
        public const string TBL_USER_BANK_ACCOUNTS_DETAIL   = "TblUserBankAccountsDetail";
        public const string TBL_CHARGES                     = "TblCharges";
        public const string TBL_CHARGES_REFUNDS_DETAIL      = "TblChargesAndRefundsDetail";
        public const string TBL_FILES                       = "TblFiles";
        public const string TBL_PLANS                       = "TblPlans";
        public const string TBL_ROLE_INFO                   = "TblRoleInfo";
        public const string TBL_USER_DEVICES                = "TblUserDevices";
        public const string TBL_TRANSACTIONS_MANAGEMENT     = "TblTransactionsManagement";
        public const string TBL_SCHEDULE                    = "TblSchedule";
        public const string TBL_EVENTS                      = "TblEvents";
        public const string TBL_OVERSEER_INFO               = "TblOverseerInfo";
        public const string TBL_OVERSEER_ACCESS_CODES       = "TblOverseerAccessCodes";
        public const string TBL_PLANS_APPEALS               = "TblPlansAppeals";

        // Test account
        public const string TEST_ACCOUNT_NAME           = "testaccount";
        public const string TEST_ACCOUNT_PASSWORD       = "testpassword";
        public const string TEST_ACCOUNT_MOBILE         = "+19999999999";
        public const string TEST_ACCOUNT_EMAIL          = "test@shabbatlit.com";
        public const string TEST_ACCOUNT_TIMEZONE       = "Asia/Kolkata";
        public const string TEST_ACCOUNT_BANK_ACC_NAME  = "Test Name";
        public const string TEST_ACCOUNT_BANK_ACC       = "000123456789";
        public const string TEST_ACCOUNT_BANK_ROUTING   = "110000000";
        public const  float TEST_ACCOUNT_BANK_MICRO_DEP_1 = 0.32f;
        public const  float TEST_ACCOUNT_BANK_MICRO_DEP_2 = 0.45f;

        // Test Table
        public const string TEST_TABLE_NAME                 = "testtable";
        public const string TEST_TABLE_SCEHMA               = "testtable: TestCol1(varchar), TestCol2(int)";
        public const string TEST_TABLE_INSERT_1_COL_1_VALUE = "Valid Value 1";
        public const    int TEST_TABLE_INSERT_1_COL_2_VALUE = 345;
        public const string TEST_TABLE_INSERT_2_COL_1_VALUE = "Valid Value 2";
        public const    int TEST_TABLE_INSERT_2_COL_2_VALUE = 300;

        // TestPlan
        public const string TEST_PLAN_1                 = "Clean my garage";
        public const    int TEST_PLAN_1_TIMES           = 2;
        public const  float TEST_PLAN_1_AMT             = 2.5f;
        public const string TEST_PLAN_2                 = "Do laundry";
        public const    int TEST_PLAN_2_TIMES           = 1;
        public const  float TEST_PLAN_2_AMT             = 1.5f;
        public const string TEST_PLAN_3                 = "Watch Money Heist series";
        public const    int TEST_PLAN_3_TIMES           = 1;
        public const  float TEST_PLAN_3_AMT             = 1.75f;
        public const string TEST_PLAN_4                 = "Watch SuperBowl";
        public const    int TEST_PLAN_4_TIMES           = 1;
        public const  float TEST_PLAN_4_AMT             = 1.45f;

        // Test meeting
        // R means used in Reschedule
        public           const string TEST_MEETING_1_NAME                 = "Meeting with Dave (Official)";
        public           const string TEST_MEETING_1_R_NAME               = "Meeting with David (Official)";
        public static readonly string TEST_MEETING_1_START_DATE_TIME      = DateTime.Now.ToString(GeneralConstants.DATE_FORMAT_EVENTS_GUI);//"09-11-2020 10:00:00 AM"; // "2020-11-15T14:30:00+05:30"
        public static readonly string TEST_MEETING_1_START_DATE_TIME_T    = DateTime.Now.ToUniversalTime().ToString(GeneralConstants.DATE_FORMAT_UTC); 
        public static readonly string TEST_MEETING_1_END_DATE_TIME_T      = DateTime.Now.ToUniversalTime().AddHours(TEST_MEETING_1_DURATION_HRS).AddMinutes(TEST_MEETING_1_DURATION_MINS).ToString(GeneralConstants.DATE_FORMAT_UTC);//"2020-11-09T11:10:00";
        public static readonly string TEST_MEETING_1_R_START_DATE_TIME    = DateTime.Now.AddHours(1).AddMinutes(30).ToString(GeneralConstants.DATE_FORMAT_EVENTS_GUI); //"09-11-2020 11:30:00 AM";
        public static readonly string TEST_MEETING_1_R_START_DATE_TIME_T  = DateTime.Now.ToUniversalTime().AddHours(1).AddMinutes(30).ToString(GeneralConstants.DATE_FORMAT_UTC);//"2020-11-09T11:30:00";
        public static readonly string TEST_MEETING_1_R_END_DATE_TIME_T    = DateTime.Now.ToUniversalTime().AddHours(1).AddMinutes(30).AddHours(TEST_MEETING_1_DURATION_HRS).AddMinutes(TEST_MEETING_1_DURATION_MINS).ToString(GeneralConstants.DATE_FORMAT_UTC);
        public           const    int TEST_MEETING_1_DURATION_HRS         = 1;
        public           const    int TEST_MEETING_1_DURATION_MINS        = 10;
        public           const string TEST_MEETING_2_NAME                 = "Meeting with John";
        public           const string TEST_MEETING_2_CATEGORY             = "Official";
        public           const    int TEST_MEETING_2_DURATION_TOTAL_MINS  = 0;
        public           const string TEST_MEETING_3_NAME                 = "Meeting with Sam";
        public           const string TEST_MEETING_3_CATEGORY             = "Official";
        public           const    int TEST_MEETING_3_DURATION_TOTAL_MINS  = 65;
        public           const string TEST_MEETING_4_NAME                 = "Presentation on Azure";
        public           const string TEST_MEETING_4_CATEGORY             = "AlphaQ";
        public           const    int TEST_MEETING_4_DURATION_TOTAL_MINS  = 115;

        // Test session
        public           const string TEST_SESSION_NAME                   = "Template Session";
        public           const    int TEST_SESSION_DUR                    = 12;
        public static readonly string TEST_SESSION_DATE                   = DateTime.Now.Date.ToString(GeneralConstants.DT_FORMAT);
        public static readonly string TEST_SESSION_TIME                   = DateTime.Now.TimeOfDay.ToString(GeneralConstants.TIME_FORMAT);
        public static readonly string TEST_SESSION_UTC_OFFSET             = ((TimeZone.CurrentTimeZone.GetUtcOffset(DateTime.Now) < TimeSpan.Zero) ? "-" : "+") + TimeZone.CurrentTimeZone.GetUtcOffset(DateTime.Now).ToString("hhmm");
        public static readonly string TEST_SESSION_DATE_TIME_WITH_OFFSET  = TEST_SESSION_DATE + "T" + TEST_SESSION_TIME + "" + TEST_SESSION_UTC_OFFSET;
        public static readonly string TEST_SESSION_JSON                   = "{\"dur\":" + TEST_SESSION_DUR + ",\"name\":\""+ TEST_SESSION_NAME + "\",\"nxstep\":[],\"start\":\""+ TEST_SESSION_DATE_TIME_WITH_OFFSET + "\",\"tread\":[]}";
    }
}
