using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using Xunit;
using FilesUploader.TestCases.Utilities;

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
        }
    }
}
