using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using FilesUploader.Constants;
using FilesUploader.DAO;

namespace FilesUploader.Commands
{
    public class SchemaQueryCommand : ISmsCommand
    {
        // Regular expression for this command
        public const string REGEX = @"(what)\s[\w\d]+";

        /// <summary>
        /// Construtor
        /// </summary>
        /// <param name="tablename">table name whose schema is to be found</param>
        public SchemaQueryCommand(string tablename) : base(SmsCommands.SchemaQuery)
        {
            this.tablename = tablename;
        }

        // Gets command parameters for debugging
        #region public override Dictionary<string, object> GetCommandParams(...)
        public override Dictionary<string, object> GetCommandParams(List<DAO.DAO> dao) { throw new NotImplementedException(); }
        public override Dictionary<string, object> GetCommandParams(DAO.DAO dao)
        {
            Dictionary<string, object> commandParams = new Dictionary<string, object>();
            commandParams.Add("tablename", tablename);

            try
            {
                // placeholder for response
                string response;

                // get DAO object
                UserTablesDAO userTablesDAO = dao as UserTablesDAO;

                // Get schema for this table
                List<string[]> schema = userTablesDAO.GetSchema(GetTablename());

                // We we did not get a valid schema
                if (schema == null || schema.Count == 0)
                {
                    // then throw
                    throw new Exception(UIConstants.SMS_ERRORS[1]);
                }

                // assign response prefix
                response = tablename + ": ";

                // Go over each schema row, skip first column which is Id
                for (int rowInx = 1; rowInx < schema.Count; rowInx++)
                {
                    // Get schema row at this id
                    string[] schemaRow = schema[rowInx];

                    // and append schema information in response
                    response += schemaRow[UserTablesDAO.COL_SCHEMA_COL_NAME] + "(" + schemaRow[UserTablesDAO.COL_SCHEMA_DATA_TYPE] + "), ";
                }

                // Remove last comma
                response = response.Trim().Trim(',');

                commandParams.Add("response", response);
            }
            catch(Exception e)
            {
                commandParams.Add("response", e.Message);
            }
            
            return commandParams;
        }
        #endregion

        /// <summary>
        /// Executes the command i.e. returns the colnames and datatypes
        /// for the given table
        /// </summary>
        /// <param name="dao">reference to DAO object</param>
        /// <returns>schema of table</returns>
        public override string Execute(DAO.DAO dao)
        {
            // placeholder for response
            string response;

            // get DAO object
            UserTablesDAO userTablesDAO = dao as UserTablesDAO;

            // Get schema for this table
            List<string[]> schema = userTablesDAO.GetSchema(GetTablename());

            // We we did not get a valid schema
            if (schema == null || schema.Count == 0)
            {
                // then throw
                throw new Exception(UIConstants.SMS_ERRORS[1]);
            }

            // assign response prefix
            response = tablename + ": ";

            // Go over each schema row, skip first column which is Id
            for (int rowInx = 1; rowInx < schema.Count; rowInx++)
            {
                // Get schema row at this id
                string[] schemaRow = schema[rowInx];

                // and append schema information in response
                response += schemaRow[UserTablesDAO.COL_SCHEMA_COL_NAME] + "(" + schemaRow[UserTablesDAO.COL_SCHEMA_DATA_TYPE] + "), ";
            }

            // Remove last comma
            response = response.Trim().Trim(',');

            // finally return what we found
            return response;
        }

        public override string Execute(List<DAO.DAO> dao)
        {
            throw new NotImplementedException();
        }
    }
}