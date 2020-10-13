using System;
using System.Collections.Generic;
using FilesUploader.Models;
using FilesUploader.DAO;
using FilesUploader.Utilities;

namespace FilesUploader.Handlers
{
    /// <summary>
    /// This class is a handler for doing operations related to 
    /// the tables which are created by users
    /// </summary>
    public class TablesHandler
    {
        // reference to DAO
        private UserTablesDAO userTablesDAO;

        // Just a contructor
        public TablesHandler(UserTablesDAO userTablesDAO)
        {
            this.userTablesDAO = userTablesDAO;
        }

        /// <summary>
        /// Creates a new table in the database
        /// </summary>
        /// <param name="tablename">name of the table</param>
        /// <param name="schemaRows">rows containing the schema information</param>
        public void CreateTable(string tablename, List<UserTableSchemaRow> schemaRows)
        {
            if(schemaRows != null && schemaRows.Count > 0) 
            {
                // if Id column is not present with correct data type
                if(schemaRows[0].Name != "Id" &&
                    schemaRows[0].DataType != "bigint")
                {
                    // throw an exception
                    throw new Exception("First column must be Id with datatype as bigint");
                }

                // Go over each schema row
                foreach (UserTableSchemaRow schemaRow in schemaRows)
                {
                    // if we find invalid data type
                    if (!GeneralUtilities.IsValidDataType(schemaRow.DataType))
                    {
                        // throw an exception
                        throw new Exception("Invalid data type for column " + schemaRow.Name);
                    }
                }

                // Invoke creation via DAO
                userTablesDAO.CreateTable(tablename, schemaRows);
            }
        }
    }
}