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
        public const string TBL_USER_BANK_ACCOUNTS          = "TblUserBankAccounts";
        public const string TBL_USER_BANK_ACCOUNTS_DETAIL   = "TblUserBankAccountsDetail";
        public const string TBL_CHARGES                     = "TblCharges";
        public const string TBL_CHARGES_REFUNDS_DETAIL      = "TblChargesAndRefundsDetail";
        public const string TBL_FILES                       = "TblFiles";
        public const string TBL_PLANS                       = "TblPlans";
        public const string TBL_ROLE_INFO                   = "TblRoleInfo";
        public const string TBL_USER_DEVICES                = "TblUserDevices";

        // Test account
        public const string TEST_ACCOUNT_NAME           = "testaccount";
        public const string TEST_ACCOUNT_PASSWORD       = "testpassword";
        public const string TEST_ACCOUNT_MOBILE         = "+19999999999";
        public const string TEST_ACCOUNT_BANK_ACC_NAME  = "Test Name";
        public const string TEST_ACCOUNT_BANK_ACC       = "000123456789";
        public const string TEST_ACCOUNT_BANK_ROUTING   = "110000000";
        public const  float TEST_ACCOUNT_BANK_MICRO_DEP_1 = 0.32f;
        public const  float TEST_ACCOUNT_BANK_MICRO_DEP_2 = 0.45f;
        public const string TEST_TABLE_NAME             = "testtable";
        public const string TEST_PLAN_1                 = "Clean my garage";
        public const    int TEST_PLAN_1_TIMES           = 2;
        public const  float TEST_PLAN_1_AMT             = 2.5f;
        public const string TEST_PLAN_2                 = "Do laundry";
        public const    int TEST_PLAN_2_TIMES           = 1;
        public const  float TEST_PLAN_2_AMT             = 1.5f;
    }
}
