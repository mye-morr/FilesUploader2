using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace FilesUploader.Constants
{
    public class DbConstants
    {
        public static string CONNECTION_STRING = ConfigurationManager.ConnectionStrings["FilesDB_ConnStr"].ConnectionString;
    }
}