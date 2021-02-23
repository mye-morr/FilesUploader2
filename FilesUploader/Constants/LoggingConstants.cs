using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Constants
{
    public class LoggingConstants
    {
        public enum LogCategories
        {
            Charge,
            UploadSession,
            Plan,
            SendDailyScheduleMail,
            Payment
        }
    }
}