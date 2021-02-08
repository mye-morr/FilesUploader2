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

        public const string TEMPLATE_DIR_RELATIVE_SERVER = "~/Templates/";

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

        public static string SUFFIX_DUMMY_EMAIL = "@shabbatlit.com";
        public static string DAILY_SCHEDULE_EMAIL_SUBJECT = ConfigurationManager.AppSettings["DAILY_SCHEDULE_EMAIL_SUBJECT"];
        public static string NO_REPLY_NAME          = ConfigurationManager.AppSettings["NO_REPLY_NAME"];
        public static string NO_REPLY_EMAIL         = ConfigurationManager.AppSettings["NO_REPLY_EMAIL"];
        public static string SMTP_MAIL_USER         = ConfigurationManager.AppSettings["SMTP_MAIL_USER"];
        public static string SMTP_MAIL_PASSWORD     = ConfigurationManager.AppSettings["SMTP_MAIL_PASSWORD"];
        public static string SMTP_MAIL_SERVER       = ConfigurationManager.AppSettings["SMTP_MAIL_SERVER"];
        public static int    SMTP_MAIL_SERVER_PORT  = Int32.Parse(ConfigurationManager.AppSettings["SMTP_MAIL_SERVER_PORT"]);
        public static bool   SMTP_MAIL_SERVER_SSL   = Boolean.Parse(ConfigurationManager.AppSettings["SMTP_MAIL_SERVER_SSL"]);

        // Possible phones number available with application
        public static readonly string[] PHONE_NUMBERS_LIST = ConfigurationManager.AppSettings["PHONE_NUMBERS"].Split(',').Select(number => number.Trim()).ToArray();

        public static string API_AUTH_KEY = ConfigurationManager.AppSettings["API_AUTH_KEY"];
        public const string APP_VERSION = "3.0";

    }
}