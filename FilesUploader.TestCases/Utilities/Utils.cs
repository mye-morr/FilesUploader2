using FilesUploader.Constants;
using FilesUploader.DAO;
using FilesUploader.Handlers;
using Moq;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Xunit;

namespace FilesUploader.TestCases.Utilities
{
    /// <summary>
    /// Contains various utilities for use in test cases
    /// </summary>
    class Utils
    {
        /// <summary>
        /// Gets the UserId of the account we created for test purposes
        /// </summary>
        /// <returns></returns>
        public static long GetMockUserId()
        {
            // Query for user row
            List<string[]> user = new GenericDAO().Select("SELECT * FROM TblLoginInfo WHERE Username = 'testaccount'", null);

            // and we should find it
            Assert.NotNull(user);

            // make sure it is single
            Assert.Single(user);

            // return its Id
            return Int64.Parse(user[0][TableLoginInfoDAO.TBL_COL_ID]);
        }

        public static Controller GetMockControllerPostLogin(Controller controller, NameValueCollection queryString = null, string urlReferrer = null)
        {
            // instantitate DAOs
            TableUserBankAccountsDAO tableUserBankAccountsDAO = new TableUserBankAccountsDAO();
            TableUserBankAccountsDetailDAO tableUserBankAccountsDetailDAO = new TableUserBankAccountsDetailDAO();

            // instantitate handlers
            RoleHandler roleHandler = new RoleHandler();

            var mockRequest = new Mock<HttpRequestBase>();
            mockRequest.Setup(r => r.QueryString).Returns(queryString == null ? new NameValueCollection { } : queryString);
            if(urlReferrer != null)
                mockRequest.Setup(r => r.UrlReferrer).Returns(new Uri(urlReferrer, UriKind.Relative));

            // get user Id for mock user
            var userId = Utils.GetMockUserId();

            var mockSession = new Mock<HttpSessionStateBase>();
            mockSession.Setup(s => s[SessionConstants.SESSION_VAR_USERID]).Returns(userId);
            mockSession.Setup(s => s[SessionConstants.SESSION_VAR_USERNAME]).Returns("testaccount");
            mockSession.Setup(s => s[SessionConstants.SESSION_VAR_USERROLES]).Returns(roleHandler.GetRolesForUser(userId));

            // Get Bank tokens for this user
            List<string> bankTokensForUser = tableUserBankAccountsDAO.GetBankTokens(userId);

            // Initially assume no bank account is verified
            var bankAccountVerified = false;

            // Go over each token
            foreach (string bankToken in bankTokensForUser)
            {
                // and if its bank account status ia verified, set it in viewbag
                bankAccountVerified |= tableUserBankAccountsDetailDAO.GetDetails(bankToken)[TableUserBankAccountsDetailDAO.TBL_COL_VERIFICATION_STATUS]
                    == PaymentConstants.BANK_ACCOUNT_STATUS_VERIFIED;
            }

            // and set bank verification status in session
            mockSession.Setup(s => s[SessionConstants.SESSION_VAR_BANK_ACCOUNT_VERIFIED]).Returns(bankAccountVerified);

            //create mock of HttpServerUtilityBase
            var server = new Mock<HttpServerUtilityBase>();

            //set up mock to return known value on call.
            server.Setup(x => x.MapPath(GeneralConstants.UPLOAD_DIR_RELATIVE_SERVER)).Returns(GetTempDirectory());
            server.Setup(x => x.MapPath(CommunicationConstants.TEMPLATE_DIR_RELATIVE_SERVER)).Returns(GetTemplateDirectory());
            
            var mockHttpContext = new Mock<HttpContextBase>();
            mockHttpContext.Setup(c => c.Request).Returns(mockRequest.Object);
            mockHttpContext.Setup(c => c.Session).Returns(mockSession.Object);
            mockHttpContext.Setup(x => x.Server).Returns(server.Object);

            var mockControllerContext = new Mock<ControllerContext>();
            mockControllerContext.Setup(c => c.HttpContext).Returns(mockHttpContext.Object);

            // instantiate the controller
            controller.ControllerContext = mockControllerContext.Object;

            return controller;
        }

        /// <summary>
        /// Gets mock files for upload functionality
        /// </summary>
        /// <returns></returns>
        public static List<HttpPostedFileBase> GetMockFiles()
        {
            // get path to files directory
            var filesDir = GetFilesDirectory();

            // Create mock PDF file
            var pdfFile = new Mock<HttpPostedFileBase>();
            pdfFile.Setup(x => x.FileName).Returns("Pdf.pdf");
            pdfFile.Setup(x => x.InputStream).Returns(new MemoryStream(File.ReadAllBytes(filesDir + "Pdf.pdf")));
            pdfFile.Setup(x => x.SaveAs(It.IsAny<string>())).Callback<string>((pathname) => File.Copy(filesDir + "Pdf.pdf", pathname));

            // Create mock Image file
            var imageFile = new Mock<HttpPostedFileBase>();
            imageFile.Setup(x => x.FileName).Returns("Image.jpg");
            imageFile.Setup(x => x.InputStream).Returns(File.OpenRead(filesDir + "Image.jpg"));
            imageFile.Setup(x => x.SaveAs(It.IsAny<string>())).Callback<string>((pathname) => File.Copy(filesDir + "Image.jpg", pathname));

            // Create mock Audio file
            var audioFile = new Mock<HttpPostedFileBase>();
            audioFile.Setup(x => x.FileName).Returns("Audio.mp3");
            audioFile.Setup(x => x.InputStream).Returns(File.OpenRead(filesDir + "Audio.mp3"));
            audioFile.Setup(x => x.SaveAs(It.IsAny<string>())).Callback<string>((pathname) => File.Copy(filesDir + "Audio.mp3", pathname));

            // Create mock Text file
            var txtFile = new Mock<HttpPostedFileBase>();
            txtFile.Setup(x => x.FileName).Returns("Text.txt");
            txtFile.Setup(x => x.InputStream).Returns(File.OpenRead(filesDir + "Text.txt"));
            txtFile.Setup(x => x.SaveAs(It.IsAny<string>())).Callback<string>((pathname) => File.Copy(filesDir + "Text.txt", pathname));

            // Create mock PDF Form file
            var pdfFormFile = new Mock<HttpPostedFileBase>();
            pdfFormFile.Setup(x => x.FileName).Returns("Form File.pdf");
            pdfFormFile.Setup(x => x.InputStream).Returns(File.OpenRead(filesDir + "Form File.pdf"));
            pdfFormFile.Setup(x => x.SaveAs(It.IsAny<string>())).Callback<string>((pathname) => File.Copy(filesDir + "Form File.pdf", pathname));

            // Create mock Excel file
            var excelFile = new Mock<HttpPostedFileBase>();
            excelFile.Setup(x => x.FileName).Returns("Excel File.xlsx");
            excelFile.Setup(x => x.InputStream).Returns(File.OpenRead(filesDir + "Excel File.xlsx"));
            excelFile.Setup(x => x.SaveAs(It.IsAny<string>())).Callback<string>((pathname) => File.Copy(filesDir + "Excel File.xlsx", pathname));

            // return what we build
            return new List<HttpPostedFileBase>() { pdfFile.Object, imageFile.Object, audioFile.Object, txtFile.Object, pdfFormFile.Object, excelFile.Object };
        }

        /// <summary>
        /// Gets storage directory of test run
        /// </summary>
        /// <returns></returns>
        public static string GetStorageDirectory()
        {
            // Get current project dir
            var assemblyDir = Assembly.GetExecutingAssembly().CodeBase.Split('/');
            var projectDir = string.Empty;

            // and form project directory
            for (int i = 3; i < assemblyDir.Length - 4; i++)
                projectDir += assemblyDir[i] + "\\";

            return projectDir + "Storage\\";
        }

        /// <summary>
        /// Return Temp directory path inside storage directory
        /// </summary>
        /// <returns></returns>
        public static string GetTempDirectory() { return GetStorageDirectory() + "\\Temp\\"; }

        /// <summary>
        /// Return Files directory path inside storage directory
        /// </summary>
        /// <returns></returns>
        public static string GetFilesDirectory() { return GetStorageDirectory() + "\\Files\\"; }

        /// <summary>
        /// Return Templates directory path inside storage directory
        /// </summary>
        /// <returns></returns>
        public static string GetTemplateDirectory() { return GetStorageDirectory() + "\\Templates\\"; }

        /// <summary>
        /// Gets log file name
        /// </summary>
        /// <returns></returns>
        public static string GetLogFileName() { return GetStorageDirectory() + "Logs\\TestRun.log"; }

        /// <summary>
        /// Logs a string in log file
        /// </summary>
        /// <param name="strToLog"></param>
        public static void Logln(string strToLog)
        {
            // call overloaded func
            Log(strToLog, '\n');
        }

        /// <summary>
        /// Logs a string in log file
        /// </summary>
        /// <param name="strToLog"></param>
        public static void Log(string strToLog, char newLine = ' ')
        {
            // log in file
            File.AppendAllText(GetLogFileName(), $"{ strToLog} { newLine }");
        }
    }
}
