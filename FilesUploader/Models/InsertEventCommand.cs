using FilesUploader.Constants;
using FilesUploader.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Models
{
    /// <summary>
    /// Command for inserting values in TblEvents
    /// </summary>
    public class InsertEventCommand : SmsCommand
    {
        // Regular expression for this command
        public const string REGEX = @"(done)\s[\w\d]+\s[\w\d\s]+";

        // placeholders
        private List<string> values;

        /// <summary>
        /// Construtor
        /// </summary>
        /// <param name="valuesToInsert">values to be inserted</param>
        public InsertEventCommand(string[] valuesToInsert) : base(TYPE_INSERT_EVENT)
        {
            this.tablename = TableEventsDAO.TBL_NAME;
            this.values = new List<string>(valuesToInsert);
        }

        public override string Execute(DAO.DAO dao)
        {
            // placeholder for value to return
            string returnValue = null;

            // If we have a valid table name 
            if (!string.IsNullOrEmpty(tablename) &&
                // and values
                (values != null && values.Count > 0))
            {
                // we need minimum two values
                if (values.Count == 1)
                {
                    // then set appropriate code
                    // "Error: Event insert command requires minimum of event description and duration"
                    throw new Exception(UIConstants.SMS_ERRORS[7]);
                }

                UserTablesDAO userTablesDAO = dao as UserTablesDAO;

                // first get columns in this table
                string[] colnames = userTablesDAO.GetColumns(tablename);

                // placeholder for insert query col names for values
                string valsInsertStr = string.Empty;

                // placeholder for insert query col names
                string colsInsertStr = string.Empty;

                // add userId to values
                values.Insert(0, userId.ToString());

                // go over each column, value of this table, skip first column
                for (int valueInx = 0, colInx = 1; valueInx < values.Count; valueInx++, colInx++)
                {
                    // append name to cols value string
                    colsInsertStr += "[" + colnames[colInx] + "],";

                    // append name to cols value string
                    valsInsertStr += "@" + colnames[colInx] + ",";

                    // trim value
                    values[valueInx] = values[valueInx].Trim();
                }

                // remove last comma
                valsInsertStr = valsInsertStr.Trim(',');
                colsInsertStr = colsInsertStr.Trim(',');

                // and fire it
                int rowsInserted = userTablesDAO.Insert(tablename, colsInsertStr, valsInsertStr, values.ToArray<string>());

                // If row could not be inserted
                if (rowsInserted != 1)
                {
                    // then set appropriate code
                    // "Error: Failed to insert row"
                    throw new Exception(UIConstants.SMS_ERRORS[3]);
                }

                // response to user
                // No response to be sent in case of success
            }

            // return what we found
            return returnValue;
        }
    }
}