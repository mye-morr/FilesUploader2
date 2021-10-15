using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.DAO
{
    /// <summary>
    /// Programmatic representation of TblUsersState
    /// </summary>
    public class TableUsersStateDAO: DAO
    {
        // Database Table column numbers
        public const int TBL_COL_ID         = 0;
        public const int TBL_COL_USER_ID    = 1;
        public const int TBL_COL_DATE       = 2;
        public const int TBL_COL_JSON       = 3;
        public const int TBL_MAX_COLS       = 4;

        // table name in database
        public const string TBL_NAME = "TblUsersState";

        // column name to number mapping
        private Dictionary<int, string> COL_NAMES
            = new Dictionary<int, string>() {
                                                { TBL_COL_ID         , "id"         },
                                                { TBL_COL_USER_ID    , "userId"     },
                                                { TBL_COL_DATE       , "date"       },
                                                { TBL_COL_JSON       , "objectJson" }
                                            };

        /// <summary>
        /// Inserts a row in table
        /// </summary>
        /// <param name="userId">Id of the user whose entry is to be inserted</param>
        /// <param name="date">date of the start of the week</param>
        /// <param name="objectJson">serialized object of user state</param>
        public void Insert(long userId, DateTime date, string objectJson)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USER_ID] }", userId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_DATE] }", date);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_JSON] }", objectJson);

            // invoke via base
            InsertUpdateRow($"  INSERT INTO { TBL_NAME } " +
                            $"  ([{ COL_NAMES[TBL_COL_USER_ID] }], [{ COL_NAMES[TBL_COL_DATE] }], [{ COL_NAMES[TBL_COL_JSON] }]) " +
                            $"  VALUES" +
                            $"  (@{ COL_NAMES[TBL_COL_USER_ID] }, @{ COL_NAMES[TBL_COL_DATE] }, @{ COL_NAMES[TBL_COL_JSON] })", sqlParams);
        }

        /// <summary>
        /// Updates a row in table
        /// </summary>
        /// <param name="userId">Id of the user whose entry is to be inserted</param>
        /// <param name="date">date of the start of the week</param>
        /// <param name="objectJson">serialized object of user state</param>
        public void Update(long userId, DateTime date, string objectJson)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USER_ID] }", userId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_DATE] }", date);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_JSON] }", objectJson);

            // invoke via base
            InsertUpdateRow($"  UPDATE { TBL_NAME } " +
                            $"  SET [{ COL_NAMES[TBL_COL_JSON] }] = @{ COL_NAMES[TBL_COL_JSON] } " +
                            $"  WHERE [{ COL_NAMES[TBL_COL_USER_ID] }] = @{ COL_NAMES[TBL_COL_USER_ID] }" +
                            $"  AND [{ COL_NAMES[TBL_COL_DATE] }] = @{ COL_NAMES[TBL_COL_DATE] }", sqlParams);
        }

        /// <summary>
        /// Inserts or updates a row in table if it already exists
        /// </summary>
        /// <param name="userId">Id of the user whose entry is to be inserted</param>
        /// <param name="date">date of the start of the week</param>
        /// <param name="objectJson">serialized object of user state</param>
        public void InsertOrUpdate(long userId, DateTime date, string objectJson)
        {
            if (Select(userId, date) == null)
            {
                Insert(userId, date, objectJson);
            }
            else
            {
                Update(userId, date, objectJson);
            }
        }

        /// <summary>
        /// Selects row for given userId and date
        /// </summary>
        /// <param name="userId">Id of the user whose entry is to be inserted</param>
        /// <param name="date">date of the start of the week</param>
        /// <returns></returns>
        public string[] Select(long userId, DateTime date)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USER_ID] }", userId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_DATE] }", date);

            // fire base
            var rows = Select($" SELECT * FROM { TBL_NAME } " +
                               $" WHERE { COL_NAMES[TBL_COL_USER_ID] } = @{ COL_NAMES[TBL_COL_USER_ID] }" +
                               $" AND [{ COL_NAMES[TBL_COL_DATE] }] = @{ COL_NAMES[TBL_COL_DATE] }", sqlParams);

            // return just one row
            return rows?[0];
        }
    }
}