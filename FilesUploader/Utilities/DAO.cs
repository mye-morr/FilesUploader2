using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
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

            // and return what we populated
            return rows;
        }
    }
}