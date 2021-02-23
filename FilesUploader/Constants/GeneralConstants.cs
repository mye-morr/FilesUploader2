using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;

namespace FilesUploader.Constants
{
    public class GeneralConstants
    {
        public const string UPLOAD_DIR_RELATIVE_SERVER = "~/Uploads/";
        public const string UPLOAD_DIR_RELATIVE_WEB = "./Uploads/";
        public const string FILE_UNIQUE_SEP = "_";

        public const string SESSION_VAR_USERID   = "UserId";
        public const string SESSION_VAR_USERNAME = "Username";
        public const string SESSION_VAR_USERROLES = "UserRoles";
        // Indicates that (atleast one) bank account of user is verified
        public const string SESSION_VAR_BANK_ACCOUNT_VERIFIED = "BankAccountVerified";

        // possible actions
        public const string ACTION_SCHEDULE_ADD        = "Add";
        public const string ACTION_SCHEDULE_DELETE     = "Delete";
        public const string ACTION_SCHEDULE_RENAME     = "Rename";
        public const string ACTION_SCHEDULE_RESCHEDULE = "Reschedule";

        public const string DT_FORMAT = "yyyy-MM-dd";
        public const string DT_FORMAT2 = "dd-MMM-yyyy";
        public const string TIME_FORMAT = @"hh\:mm\:ss";
        public const string DATE_FORMAT = "yyyy-MM-dd HH:mm:ss.fff";
        public const string DATE_FORMAT_GUI = "dd-MM-yyyy h:mm:ss tt";
        public const string DATE_FORMAT_EVENTS = "yyyy'-'MM'-'dd'T'HH':'mm':'ss";
        public const string DATE_FORMAT_EVENTS_GUI = "yyyy'-'MM'-'dd'T'HH':'mm':'sszzz";
        public const string DATE_FORMAT_PLANS_GUI = "dd-MM-yyyy h:mm:ss tt";
        public const string DATE_FORMAT_UTC = "yyyy'-'MM'-'dd'T'HH':'mm':'ss'Z'";

        public const string DEFAULT_TOPIC = "Home";

        public static string API_AUTH_KEY = ConfigurationManager.AppSettings["API_AUTH_KEY"];
        public const string APP_VERSION = "3.1";

    }
}