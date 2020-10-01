using FilesUploader.Constants;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace FilesUploader.DAO
{
    /// <summary>
    /// Basic class which initializes connectivity 
    /// to database. All DAOs inherit this class
    /// </summary>
    public abstract class DAO
    {
        // Holds reference to database Connection
        protected SqlConnection conn;

        /// <summary>
        /// Constructor
        /// </summary>
        public DAO()
        {
            // Get a connectin string fron confguration and create a connection to database
            conn = new SqlConnection(DbConstants.CONNECTION_STRING);
        }

        /// <summary>
        /// Selects rows from database based on query
        /// </summary>
        /// <param name="query">Query to execute</param>
        /// <param name="sqlParams">parameters for the query</param>
        /// <returns>List containing array of rows</returns>
        protected List<string[]> Select(string query, Dictionary<string, object> sqlParams)
        {
            // that's what we will return
            List<string[]> rows = null;

            // Create the query to fire
            SqlCommand cmd = new SqlCommand(query);

            // and open the connection
            conn.Open();

            // If any sql parameters are provided
            if (sqlParams != null)
            {
                // Go over and insert sql parameters in the command
                foreach (string sqlParamName in sqlParams.Keys)
                {
                    SqlParameter sqlParam = new SqlParameter();
                    sqlParam.ParameterName = sqlParamName;
                    sqlParam.Value = sqlParams[sqlParamName];
                    cmd.Parameters.Add(sqlParam);
                }
            }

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
                    string[] aRow = new string[reader.FieldCount];

                    for (int colInx = 0; colInx < reader.FieldCount; colInx++)
                    {
                        // If datatype is string
                        if (reader.GetDataTypeName(colInx).Equals("varchar"))
                            aRow[colInx] = reader.GetString(colInx);
                        else if(reader.GetDataTypeName(colInx).Equals("datetime"))
                            aRow[colInx] = reader.GetDateTime(colInx).ToString(GeneralConstants.DATE_FORMAT);
                        else /// otherwise it is numerics
                            aRow[colInx] = reader.GetInt64(colInx).ToString();
                    }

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
        /// Inserts a new row in the database
        /// </summary>
        /// <param name="query">Query to execute</param>
        /// <param name="sqlParams">parameters for the query</param>
        protected int InsertUpdateRow(string query, Dictionary<string, object> sqlParams)
        {
            // Create the query to fire
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = query;

            // If any sql parameters are provided
            if (sqlParams != null)
            {
                // Go over and insert sql parameters in the command
                foreach (string sqlParamName in sqlParams.Keys)
                {
                    SqlParameter sqlParam = new SqlParameter();
                    sqlParam.ParameterName = sqlParamName;
                    sqlParam.Value = sqlParams[sqlParamName];
                    cmd.Parameters.Add(sqlParam);
                }
            }

            // and open the connection
            conn.Open();

            // and finally execute the query
            cmd.Connection = conn;
            int rowsAffected = cmd.ExecuteNonQuery();

            // finaly close the connection
            conn.Close();

            // return affected
            return rowsAffected;
        }
    }
}