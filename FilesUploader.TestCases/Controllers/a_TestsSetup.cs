using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using Xunit;
using FilesUploader.TestCases.Utilities;
using FilesUploader.TestCases.Constants;
using Twilio;
using FilesUploader.Constants;

namespace FilesUploader.TestCases.Controllers
{
    /// <summary>
    /// Setup code for test cases 
    /// </summary>
    [Collection("Sequential")]
    [TestCaseOrderer("FilesUploader.TestCases.Utilities.AlphabeticalOrderer", "FilesUploader.TestCases")]
    public class a_TestsSetup
    {
        /// <summary>
        /// Deletes log files of previous run
        /// </summary>
        [Fact]
        public void a_Delete_TempFiles()
        {
            // Delete log file if it exists
            if(File.Exists(Utils.GetLogFileName()))
                File.Delete(Utils.GetLogFileName());
        }

        /// <summary>
        /// Deletes log files of previous run
        /// </summary>
        [Fact]
        public void b_InitializeLogFile()
        {
            Utils.Logln($"Test cases run started at { DateTime.Now }");

            // Instantiate Twilio Client - used for sending messages
            TwilioClient.Init(CommunicationConstants.TWILIO_ACC_SID, CommunicationConstants.TWILIO_AUTH_TOKEN);
        }

        /// <summary>
        /// Deletes all data from all tables
        /// </summary>
        [Fact]
        public void c_DeleteTablesData()
        {
            // Show log
            Utils.Log($"Running Test: { System.Reflection.MethodBase.GetCurrentMethod().Name }");

            // create new dao
            GenericDAO dao = new GenericDAO();

            dao.InsertUpdateRow($"DELETE FROM { TestConstants.TBL_CHARGES_REFUNDS_DETAIL }", null);
            dao.InsertUpdateRow($"DELETE FROM { TestConstants.TBL_CHARGES }", null);
            dao.InsertUpdateRow($"DELETE FROM { TestConstants.TBL_USER_BANK_ACCOUNTS_DETAIL }", null);
            dao.InsertUpdateRow($"DELETE FROM { TestConstants.TBL_USER_BANK_ACCOUNTS }", null);
            dao.InsertUpdateRow($"DELETE FROM { TestConstants.TBL_PLANS }", null);
            dao.InsertUpdateRow($"DELETE FROM { TestConstants.TBL_EVENTS }", null);
            dao.InsertUpdateRow($"DELETE FROM { TestConstants.TBL_SCHEDULE }", null);
            dao.InsertUpdateRow($"DELETE FROM { TestConstants.TBL_USER_DEVICES }", null);
            dao.InsertUpdateRow($"DELETE FROM { TestConstants.TBL_ROLE_INFO }", null);
            dao.InsertUpdateRow($"DELETE FROM { TestConstants.TBL_LOGIN_INFO }", null);
            

            // All good
            Utils.Log("SUCCESS");
        }
    }
}
