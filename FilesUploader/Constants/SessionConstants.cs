using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Constants
{
    public class SessionConstants
    {
        public const string SESSION_VAR_USERID = "UserId";
        public const string SESSION_VAR_USERNAME = "Username";
        public const string SESSION_VAR_USERROLES = "UserRoles";
        // Indicates that (atleast one) bank account of user is verified
        public const string SESSION_VAR_BANK_ACCOUNT_VERIFIED = "BankAccountVerified";
    }
}