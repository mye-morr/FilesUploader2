using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using FilesUploader.Constants;

namespace FilesUploader.Utilities
{
    /// <summary>
    /// This class contains all Database operations of the project
    /// </summary>
    public class DAO
    {
        // Holds reference to database Connection
        private SqlConnection conn;

        /// <summary>
        /// Constructor
        /// </summary>
        public DAO()
        {
            // Get a connectin string fron confguration
            string connString = ConfigurationManager.ConnectionStrings["FilesDB_ConnStr"].ConnectionString;
            conn = new SqlConnection(connString);
        }

        /// <summary>
        /// Inserts a new row in database
        /// </summary>
        /// <param name="description">name of file as given by user input field</param>
        /// <param name="filePath">relative path where original file is uplaoded</param>
        /// <param name="iconPath">relative path where icon is created</param>
        public void InsertRow(string description, string filePath, string iconPath)
        {
            // Create the query to fire
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "INSERT INTO TblFiles (Name, FilePath, IconPath) VALUES (@Name, @Path, @Icon)";

            // Create parameters for the query
            SqlParameter paramName = new SqlParameter();
            paramName.ParameterName = "@Name";
            paramName.Value = description;

            SqlParameter paramPath = new SqlParameter();
            paramPath.ParameterName = "@Path";
            paramPath.Value = filePath;

            SqlParameter paramIcon = new SqlParameter();
            paramIcon.ParameterName = "@Icon";
            paramIcon.Value = iconPath;

            cmd.Parameters.Add(paramName);
            cmd.Parameters.Add(paramPath);
            cmd.Parameters.Add(paramIcon);

            // and open the connection
            conn.Open();

            // and finally execute the query
            cmd.Connection = conn;
            cmd.ExecuteNonQuery();

            // finaly close the connection
            conn.Close();
        }

        // Selects a new row from database
        public List<string[]> Select(string query)
        {
            // that's what we will return
            List<string[]> rows = null;

            // Create the query to fire
            SqlCommand cmd = new SqlCommand(query);

            // and open the connection
            conn.Open();
            
            // and finally execute the query
            cmd.Connection = conn;
            SqlDataReader reader = cmd.ExecuteReader();
            
            // If we got any rows
            if (reader.HasRows)
            {
                // Create an empty list of rows
                rows = new List<string[]>();

                // then start reading
                while (reader.Read())
                {
                    // Create a row
                    string[] aRow = new string[DbConstants.TBL_MAX_COLS];

                    // and populate it
                    aRow[DbConstants.TBL_COL_ID] = reader.GetInt64(DbConstants.TBL_COL_ID).ToString();
                    aRow[DbConstants.TBL_COL_NAME] = reader.GetString(DbConstants.TBL_COL_NAME);
                    aRow[DbConstants.TBL_COL_FILE_NAME] = reader.GetString(DbConstants.TBL_COL_FILE_NAME);
                    aRow[DbConstants.TBL_COL_FILE_ICON] = reader.GetString(DbConstants.TBL_COL_FILE_ICON);

                    // and store it in collection
                    rows.Add(aRow);
                }
            }

            // finally close the reader
            reader.Close();

            // and close the connection
            conn.Close();

            // and return what we populated
            return rows;
        }


        /// <summary>
        /// Updates a row in database
        /// </summary>
        /// <param name="oldFilePath">relative file old path acting as a key for update</param>
        /// <param name="newDescription">new description which is to be updated</param>
        /// <param name="newFilePath">relative file path which is to be updated</param>
        /// <param name="newIconPath">relative icon path which is to be updated</param>
        public int UpdateRow(string oldFilePath, string newDescription, string newFilePath, string newIconPath,
                             out string existingDescription)
        {
            // Find and set the existing description for the file path (old)
            existingDescription = GetCurrentRow(oldFilePath)[DbConstants.TBL_COL_NAME];

            // Create the query to fire
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "UPDATE TblFiles " +
                              "SET Name = @Name, " +
                                  "FilePath = @Path, " +
                                  "IconPath = @Icon " +
                              "WHERE FilePath = @oldPath";

            // and open the connection
            conn.Open();

            // Create parameters for the query
            SqlParameter paramName = new SqlParameter();
            paramName.ParameterName = "@Name";
            paramName.Value = newDescription;

            SqlParameter paramPath = new SqlParameter();
            paramPath.ParameterName = "@Path";
            paramPath.Value = newFilePath;

            SqlParameter paramIcon = new SqlParameter();
            paramIcon.ParameterName = "@Icon";
            paramIcon.Value = newIconPath;

            SqlParameter paramOldPath = new SqlParameter();
            paramOldPath.ParameterName = "@oldPath";
            paramOldPath.Value = oldFilePath;

            cmd.Parameters.Add(paramName);
            cmd.Parameters.Add(paramPath);
            cmd.Parameters.Add(paramIcon);
            cmd.Parameters.Add(paramOldPath);

            // and finally execute the query
            cmd.Connection = conn;
            int rowsUpdated =  cmd.ExecuteNonQuery();

            // and close the connection
            conn.Close();

            //and return the number of rows updated
            return rowsUpdated;
        }


        /// <summary>
        /// Updates a row in database
        /// </summary>
        /// <param name="filePath">relative file old path acting as a key for update</param>
        public int DeleteRow(string filePath)
        {
            // Create the query to fire
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "DELETE FROM TblFiles " +
                              "WHERE FilePath = @Path;";

            // and open the connection
            conn.Open();

            // Create parameters for the query
            SqlParameter paramPath = new SqlParameter();
            paramPath.ParameterName = "@Path";
            paramPath.Value = filePath;

            cmd.Parameters.Add(paramPath);

            // and finally execute the query
            cmd.Connection = conn;
            int rowsDeleted = cmd.ExecuteNonQuery();

            // and close the connection
            conn.Close();

            //and return the number of rows deleted
            return rowsDeleted;
        }


        /// <summary>
        /// Gets current row for input file path
        /// </summary>
        /// <param name="filePath">relative file path</param>
        /// <returns>Single row even if there are multiple rows</returns>
        public string[] GetCurrentRow(string filePath)
        {
            return GetCurrentRows(filePath)[0];
        }

        /// <summary>
        /// Gets current rows for input file path
        /// </summary>
        /// <param name="filePath">relative file path</param>
        /// <returns>rows present in database</returns>
        public List<string[]> GetCurrentRows(string filePath)
        {
            return Select("SELECT * FROM TblFiles WHERE FilePath = '" + filePath + "'");
        }
    }
}