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

        public const string DATE_FORMAT = "yyyy-MM-dd HH:mm:ss.SSS";
        public const string DATE_FORMAT_GUI = "dd-MM-yyyy h:mm:ss tt";

        public const string DEFAULT_TOPIC = "Home";

        public static string SUFFIX_DUMMY_EMAIL = "@shabbatlit.com";

        public const string APP_VERSION = "1.7";

        // API Keys for use by Stripe
        public static string STRIPE_PUBLISHABLE_KEY = ConfigurationManager.AppSettings["STRIPE_PUBLISHABLE_KEY"];
        public static string STRIPE_SECRET_KEY = ConfigurationManager.AppSettings["STRIPE_SECRET_KEY"];

        public const string BANK_ACCOUNT_STATUS_NEW = "new";
        public const string BANK_ACCOUNT_STATUS_VERIFIED = "verified";

        // Stripe Payment Methods
        public const string STRIPE_PAYMENT_METHOD_CARD = "card";
        public const string STRIPE_PAYMENT_METHOD_BANK = "bank";
    }
}