using FilesUploader.Constants;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;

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
            if(conn.State != ConnectionState.Open)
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
                        try
                        {
                            // If datatype is string
                            if (reader.GetDataTypeName(colInx).Equals("varchar") ||
                                reader.GetDataTypeName(colInx).Equals("nvarchar") ||
                                reader.GetDataTypeName(colInx).Equals("char") ||
                                reader.GetDataTypeName(colInx).Equals("ntext"))
                            {
                                aRow[colInx] = reader.GetString(colInx);
                            }
                            // If datatype is datetime
                            else
                            if (reader.GetDataTypeName(colInx).Equals("datetime"))
                            {
                                aRow[colInx] = reader.GetDateTime(colInx).ToString(GeneralConstants.DATE_FORMAT);
                            }
                            // If datatype is Decimal
                            else
                            if (reader.GetDataTypeName(colInx).Equals("decimal") ||
                                reader.GetDataTypeName(colInx).Equals("numeric"))
                            {
                                aRow[colInx] = reader.GetDecimal(colInx).ToString();
                            }
                            // If datatype is float
                            else
                            if (reader.GetDataTypeName(colInx).Equals("float"))
                            {
                                aRow[colInx] = reader.GetDouble(colInx).ToString();
                            }
                            // If datatype is smallint
                            else
                            if (reader.GetDataTypeName(colInx).Equals("smallint"))
                            {
                                aRow[colInx] = reader.GetInt16(colInx).ToString();
                            }
                            // If datatype is int
                            else
                            if (reader.GetDataTypeName(colInx).Equals("int"))
                            {
                                aRow[colInx] = reader.GetInt32(colInx).ToString();
                            }
                            // If datatype is bigint
                            else
                            if (reader.GetDataTypeName(colInx).Equals("bigint"))
                            {
                                aRow[colInx] = reader.GetInt64(colInx).ToString();
                            }
                            else // every other type is a string for us
                            {
                                aRow[colInx] = reader.GetSqlValue(colInx).ToString();
                            }
                        }
                        catch(SqlNullValueException)
                        {
                            // since value is null, so set it null
                            aRow[colInx] = null;
                        }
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
        /// Selects rows from database based on query and fills in datatable
        /// </summary>
        /// <param name="query">Query to execute</param>
        /// <param name="sqlParams">parameters for the query</param>
        /// <param name="datatable">datatable which to be populated with data</param>
        protected void Select(string query, Dictionary<string, object> sqlParams, ref DataTable dataTable)
        {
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

            // create data adapter
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                // fill data table with the data fetched
                adapter.Fill(dataTable);

                // and close the connection
                conn.Close();
            }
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

        /// <summary>
        /// Creates a new table in the database
        /// </summary>
        /// <param name="query">Query to execute</param>
        /// <param name="sqlParams">parameters for the query</param>
        protected int CreateTable(string query, Dictionary<string, object> sqlParams)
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
            int tablesCreated = cmd.ExecuteNonQuery();

            // finaly close the connection
            conn.Close();

            // return affected
            return tablesCreated;
        }
    }
}