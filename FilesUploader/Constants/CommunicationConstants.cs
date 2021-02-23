using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace FilesUploader.Constants
{
    public class CommunicationConstants
    {
        public static string SUFFIX_DUMMY_EMAIL = "@shabbatlit.com";
        public static string DAILY_SCHEDULE_EMAIL_SUBJECT = ConfigurationManager.AppSettings["DAILY_SCHEDULE_EMAIL_SUBJECT"];
        public static string NO_REPLY_NAME = ConfigurationManager.AppSettings["NO_REPLY_NAME"];
        public static string NO_REPLY_EMAIL = ConfigurationManager.AppSettings["NO_REPLY_EMAIL"];
        public static string SMTP_MAIL_USER = ConfigurationManager.AppSettings["SMTP_MAIL_USER"];
        public static string SMTP_MAIL_PASSWORD = ConfigurationManager.AppSettings["SMTP_MAIL_PASSWORD"];
        public static string SMTP_MAIL_SERVER = ConfigurationManager.AppSettings["SMTP_MAIL_SERVER"];
        public static int SMTP_MAIL_SERVER_PORT = Int32.Parse(ConfigurationManager.AppSettings["SMTP_MAIL_SERVER_PORT"]);
        public static bool SMTP_MAIL_SERVER_SSL = Boolean.Parse(ConfigurationManager.AppSettings["SMTP_MAIL_SERVER_SSL"]);

        // Possible phones number available with application
        public static readonly string[] PHONE_NUMBERS_LIST = ConfigurationManager.AppSettings["PHONE_NUMBERS"].Split(',').Select(number => number.Trim()).ToArray();

        public const string TEMPLATE_DIR_RELATIVE_SERVER = "~/Templates/";
        public const string TEMPLATE_DIR                 = @"Templates\";

        public class TemplateFiles
        {
            public const string DAILY_SCHEDULE_SUMMARY_EMAIL = "DailyScheduleSummaryEmailTemplate.html";
            public const string DAILY_NO_SCHEDULE_SUMMARY_EMAIL = "DailyNoScheduleSummaryEmailTemplate.html";
            public const string APPEAL_TO_OVERSEER_EMAIL = "AppealMailToOverseer.html";
        }

        public static string COMMUNICATION_MODE_EMAIL = "Email";
        public static string COMMUNICATION_TYPE_DAILY_SCHEDULE = "DailySchedule";

        //
        // SMS Settings
        //
        public static string TWILIO_AUTH_TOKEN = ConfigurationManager.AppSettings["TWILIO_AUTH_TOKEN"];
        public static string TWILIO_ACC_SID = ConfigurationManager.AppSettings["TWILIO_ACC_SID"];
    }
}