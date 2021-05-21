using FilesUploader.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using static FilesUploader.Constants.EventConstants;

namespace FilesUploader.Utilities
{
    public class DbUtils
    {
        #region public static int Insert(UserTablesDAO userTablesDAO, long userId, string tablename, List<string> values)
        /// <summary>
        /// Insert values in a given table
        /// </summary>
        /// <param name="userTablesDAO">DAO for accessing table</param>
        /// <param name="userId">Id of user performing insertion</param>
        /// <param name="eventType">type of this event</param>
        /// <param name="tablename">name of table to insert data into</param>
        /// <param name="values">values to be inserted</param>
        /// <returns></returns>
        public static int Insert(UserTablesDAO userTablesDAO, long userId, EventTypes eventType, string tablename, List<string> values)
        {
            // first get columns in this table
            string[] colnames = userTablesDAO.GetColumns(tablename);

            // placeholder for insert query col names for values
            string valsInsertStr = string.Empty;

            // placeholder for insert query col names
            string colsInsertStr = string.Empty;

            // add userId to values
            values.Insert(0, userId.ToString());
            // add type of event to values
            values.Insert(1, eventType.ToString());

            // go over each column, value of this table, skip first column
            for (int valueInx = 0, colInx = 1; valueInx < values.Count; valueInx++, colInx++)
            {
                // append name to cols value string
                colsInsertStr += "[" + colnames[colInx] + "],";

                // append name to cols value string
                valsInsertStr += "@" + colnames[colInx] + ",";

                // trim value
                if (values[valueInx] != null)
                    values[valueInx] = values[valueInx].Trim();
            }

            // remove last comma
            valsInsertStr = valsInsertStr.Trim(',');
            colsInsertStr = colsInsertStr.Trim(',');

            // and fire it
            return userTablesDAO.Insert(tablename, colsInsertStr, valsInsertStr, values.ToArray<string>());
        }
        #endregion
    }
}