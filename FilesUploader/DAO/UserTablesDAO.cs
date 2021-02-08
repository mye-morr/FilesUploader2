using System;
using System.Collections.Generic;
using System.Data;
using FilesUploader.Models;

namespace FilesUploader.DAO
{
    /// <summary>
    /// DAO for handling operations in users' table
    /// </summary>
    public class UserTablesDAO : DAO
    {
        // Column indices
        public static int COL_SCHEMA_COL_NAME = 0;
        public static int COL_SCHEMA_DATA_TYPE = 1;

        /// <summary>
        /// <summary>
        /// Get schema of the given table
        /// </summary>
        /// <param name="tablename">table whose schema is to be fetched</param>
        /// <returns>schema of this table</returns>
        public List<string[]> GetSchema(string tablename)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@TableName", tablename.ToLower());

            // and fire
            return Select("SELECT COLUMN_NAME, DATA_TYPE FROM INFORMATION_SCHEMA.COLUMNS WHERE lower(TABLE_NAME) = @TableName", sqlParams);
        }

        /// <summary>
        /// Get names of the column in the given table
        /// </summary>
        /// <param name="tablename">table whose columns are to be found</param>
        /// <returns>column names of table</returns>
        public string[] GetColumns(string tablename)
        {
            // Get the schema for this table
            List<string[]> schema = GetSchema(tablename);

            // palceholder for columns
            string[] cols = null;

            // if we got schema for this table
            if (schema != null && schema.Count > 0)
            {
                // instantiate col names array
                cols = new string[schema.Count];

                // and go over each returned row of schema
                for (int rowInx = 0; rowInx < schema.Count; rowInx++)
                {
                    // and copy column name
                    cols[rowInx] = schema[rowInx][0];
                }
            }

            // finally return what we built
            return cols;
        }

        /// <summary>
        /// Inserts values in the table
        /// </summary>
        /// <param name="tablename">table where values are to be inserted</param>
        /// <param name="values">values to be inserted</param>
        /// <returns>number of rows inserted</returns>
        public int Insert(string tablename, string colsInsertStr, string valsInsertStr, string[] values)
        {
            // placeholder for rows inserted
            int rowsInserted = 0;

            // If we have a valid table name 
            if (!string.IsNullOrEmpty(tablename) &&
                // and values
                (values != null && values.Length > 0))
            {

                // and prepare the query
                string queryForinsert = "INSERT INTO " + tablename +
                                        " (" + colsInsertStr + ") " +
                                        "VALUES " +
                                        "(" + valsInsertStr + ");";

                // create parameters for query
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();

                // split keys sent to us having placeholders
                string[] sqlParamKeys = valsInsertStr.Split(',');

                // and form sql params
                for (int inx = 0; inx < sqlParamKeys.Length; inx++)
                {
                    if(values[inx] == null)
                        sqlParams.Add(sqlParamKeys[inx], DBNull.Value);
                    else
                        sqlParams.Add(sqlParamKeys[inx], values[inx]);
                }

                // and fire it
                rowsInserted = InsertUpdateRow(queryForinsert, sqlParams);
            }

            // return number of rows inserted
            return rowsInserted;
        }

        /// <summary>
        /// Gets all the custom tables of this user which 
        /// are present in the database
        /// </summary>
        /// <param name="username">username whose tables are to be retrieved</param>
        /// <returns>all tables of this user</returns>
        public string[] GetTables(string username)
        {
            List<string> tablenames = new List<string>();

            // and fire
            List<string[]> dbRows = Select("SELECT DISTINCT TABLE_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME LIKE '"+ username +"_%'", null);

            // if we got something
            if (dbRows != null && dbRows.Count > 0)
            {
                // then go over each row
                foreach (string[] dbRow in dbRows)
                {
                    // and add tablename in list after removing the suffix of username 
                    tablenames.Add(dbRow[0].Substring(dbRow[0].IndexOf('_') + 1));
                }
            }

            // return what we built
            return tablenames.ToArray();
        }

        /// <summary>
        /// Gets current rows present in this table. Since this table
        /// is for a single user, so no need for userId
        /// 
        /// </summary>
        /// <returns>rows present in database</returns>
        public void SelectAll(string tablename, out DataTable dataTable)
        {
            // create new data table
            dataTable = new DataTable();

            // and fill is using base's function
            Select($"SELECT * FROM { tablename.Split(' ')[0] }", null, ref dataTable);
        }

        /// <summary>
        /// Gets current rows present in this table. Since this table
        /// is for a single user, so no need for userId
        /// </summary>
        /// <returns>rows present in database</returns>
        public List<string[]> SelectAll(string tablename)
        {
            return Select($"SELECT * FROM { tablename.Split(' ')[0] }", null);
        }

        /// <summary>
        /// Gets the row with current id in this table. Since this table
        /// is for a single user, so no need for userId
        /// </summary>
        /// <param name="tablename">table name to be queried</param>
        /// <param name="id">id for row to be fetched</param>
        /// <returns>rows present in database</returns>
        public List<string[]> Select(string tablename, long id)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@id", id);

            return Select($"SELECT * FROM { tablename.Split(' ')[0] } WHERE id = @id", sqlParams);
        }

        /// <summary>
        /// Creates new table in database
        /// </summary>
        /// <param name="tablename">name of the table to be created</param>
        /// <param name="schemaCols">rows ofschema information</param>
        public void CreateTable(string tablename, List<UserTableSchemaCol> schemaCols)
        {
            // form initially query
            string query = "CREATE TABLE " + tablename + " (";
            
            // go over each schema row
            foreach(UserTableSchemaCol schemaCol in schemaCols)
            {
                // form query
                query += "" + schemaCol.Name + " " + schemaCol.DataType + " " + ("Id".Equals(schemaCol.Name) ? "IDENTITY(1,1)" : "") + " " + (!schemaCol.Optional ? "NOT NULL" : "") + ", ";
            }

            // close the query
            query = query.Trim().Substring(0, query.Length - 2);
            query += ")";

            // fire via base's function
            base.CreateTable(query, null);
        }
    }
}