using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using FilesUploader.Constants;
using FilesUploader.DAO;

namespace FilesUploader.Commands
{
    public class InsertRowCommand : ISmsCommand
    {
        // placeholder for values to insert
        public string[] values;

        // Regular expression for this commandd
        public static string REGEX = @"(TBL)\s([\w\d\s]+(,)*)+";

        /// <summary>
        /// Construtor
        /// </summary>
        /// <param name="values">values to be inserted</param>
        public InsertRowCommand(string tablename, string[] values) : base(SmsCommands.InsertRow)
        {
            this.tablename = tablename;
            this.values = values;
        }

        // Gets command parameters for debugging
        #region public override Dictionary<string, object> GetCommandParams(...)
        public override Dictionary<string, object> GetCommandParams(DAO.DAO dao) { throw new NotImplementedException(); }
        public override Dictionary<string, object> GetCommandParams(List<DAO.DAO> dao)
        {
            Dictionary<string, object> commandParams = new Dictionary<string, object>();
            commandParams.Add("tablename", tablename);
            for (int i = 0; i < values.Length; i++)
            {
                commandParams.Add($"value[{i}]", values[i]);
            }
            commandParams.Add("response", null);
            return commandParams;
        }
        #endregion

        /// <summary>
        /// Executes the command i.e. inserts data in the user 
        /// table as specified in values
        /// </summary>
        /// <param name="dao">reference to DAO object</param>
        /// <returns>number of rows inserted</returns>
        public override string Execute(DAO.DAO dao)
        {
            // placeholder for value to return
            string returnValue = null;

            // If we have a valid table name 
            if (!string.IsNullOrEmpty(tablename) &&
                // and values
                (values != null && values.Length > 0))
            {
                UserTablesDAO userTablesDAO = dao as UserTablesDAO;

                // first get columns in this table
                string[] colnames = userTablesDAO.GetColumns(GetTablename());

                // If we could not find the table
                if (colnames == null || colnames.Length == 0)
                {
                    // then throw
                    // "Error: Table not found"
                    throw new Exception(UIConstants.SMS_ERRORS[1]);
                }

                // placeholder for insert query col names for values
                string valsInsertStr = string.Empty;

                // placeholder for insert query col names
                string colsInsertStr = string.Empty;

                // go over each column, value of this table, skip first column
                for (int valueInx = 0, colInx = 1; valueInx < values.Length; valueInx++, colInx++)
                {
                    // append name to cols value string
                    colsInsertStr += "[" + colnames[colInx] + "],";

                    // append name to cols value string
                    valsInsertStr += "@" + colnames[colInx] + ",";

                    // trim the value
                    values[valueInx] = values[valueInx].Trim();
                }

                // remove last comma
                valsInsertStr = valsInsertStr.Trim(',');
                colsInsertStr = colsInsertStr.Trim(',');

                // and fire it
                int rowsInserted = userTablesDAO.Insert(GetTablename(), colsInsertStr, valsInsertStr, values);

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

        public override string Execute(List<DAO.DAO> dao)
        {
            throw new NotImplementedException();
        }
    }
}