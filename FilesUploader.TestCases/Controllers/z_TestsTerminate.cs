using FilesUploader.TestCases.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace FilesUploader.TestCases.Controllers
{
    /// <summary>
    /// Contains test cases which are to be run 
    /// at the end of the all test cases
    /// </summary>
    [Collection("Sequential")]
    [TestCaseOrderer("FilesUploader.TestCases.Utilities.AlphabeticalOrderer", "FilesUploader.TestCases")]
    public class z_TestsTerminate
    {
        /// <summary>
        /// Deletes log files of previous run
        /// </summary>
        [Fact]
        public void a_TestsEnd()
        {
            Utils.Log($"Test cases run ended at { DateTime.Now }");
        }
    }
}
