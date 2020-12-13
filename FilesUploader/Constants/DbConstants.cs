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

        public static string NEW_TABLE = "New";
        public static string USR_CUSTOM_TABLE_COL_ID = "Id";
        public static string USR_CUSTOM_TABLE_COL_ID_DTYPE = "bigint";

        public static readonly string[] DATA_TYPES = new string[] {
                                                                     // Exact Numeric
                                                                    "bigint", "numeric", "bit", "smallint", "decimal", "smallmoney", "int", "tinyint", "money",

                                                                    // Approximate Numeric 
                                                                    "float", "real",

                                                                    // Date and time
                                                                    "date", "datetimeoffset", "datetime2", "smalldatetime", "datetime", "time", 

                                                                    // Character
                                                                    "char", "varchar", "text",

                                                                    // Unicode character strings
                                                                    "nchar", "nvarchar", "ntext",

                                                                    // Binary strings
                                                                    "binary", "varbinary", "image",

                                                                    // Other data types
                                                                    "cursor", "rowversion", "hierarchyid", "uniqueidentifier", "sql_variant", "xml", "Spatial Geometry Types", "Spatial Geography Types", "table"

                                                                  };

        public static string PLAN_OUTCOME_IN_PROGRESS = "In Progress";
        public static string PLAN_OUTCOME_ACHIEVED = "Achieved";
        public static string PLAN_OUTCOME_NOT_ACHIEVED = "Not Achieved";

        public static string COMMUNICATION_MODE_EMAIL = "Email";
        public static string COMMUNICATION_TYPE_DAILY_SCHEDULE = "DailySchedule";
    }
}