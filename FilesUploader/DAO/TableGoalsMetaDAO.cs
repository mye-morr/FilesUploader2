using System;
using System.Collections.Generic;

namespace FilesUploader.DAO
{
    /// <summary>
    /// DAO for accessing TblGoalsMeta
    /// </summary>
    public class TableGoalsMetaDAO : DAO
    {
        // Database Table column numbers
        public const int TBL_COL_ID         = 0;
        public const int TBL_COL_USER_ID    = 1;
        public const int TBL_COL_DATE   = 2;
        public const int TBL_MAX_COLS       = 3;

        // table name in database
        public const string TBL_NAME = "TblGoalsMeta";

        // column name to number mapping
        private Dictionary<int, string> COL_NAMES
            = new Dictionary<int, string>() {
                                                { TBL_COL_ID         , "id"         },
                                                { TBL_COL_USER_ID    , "userId"     },
                                                { TBL_COL_DATE       , "date"   }
                                            };

        /// <summary>
        /// Selects rows for given userId on given date
        /// </summary>
        /// <param name="userId">id of user whose rows are to be retrieved</param>
        /// <param name="date">date of page render</param>
        /// <returns></returns>
        public List<string[]> SelectByUserIdDate(long userId, DateTime date)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USER_ID] }", userId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_DATE] }", date.Date);

            // fire via base
            return Select($" SELECT * FROM { TBL_NAME }" +
                          $" WHERE { COL_NAMES[TBL_COL_USER_ID] } = @{ COL_NAMES[TBL_COL_USER_ID] }" +
                          $" AND { COL_NAMES[TBL_COL_DATE] } = @{ COL_NAMES[TBL_COL_DATE] }", sqlParams);
        }

        /// <summary>
        /// Selects rows for given date
        /// </summary>
        /// <param name="date">date of page render</param>
        /// <returns></returns>
        public List<string[]> SelectAllByDate(DateTime date)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_DATE] }", date.Date);

            // fire via base
            return Select($" SELECT * FROM { TBL_NAME }" +
                          $" WHERE { COL_NAMES[TBL_COL_DATE] } = @{ COL_NAMES[TBL_COL_DATE] }", sqlParams);
        }

        /// <summary>
        /// Selects rows for given date
        /// </summary>
        /// <param name="from">start date of page render</param>
        /// <param name="to">end date of page render</param>
        /// <returns></returns>
        public List<string[]> SelectAllByDatesForUser(long userId, DateTime from, DateTime to)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_DATE] }_start", from.Date);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_DATE] }_end", to.Date);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USER_ID] }", userId);

            // fire via base
            return Select($" SELECT * FROM { TBL_NAME }" +
                          $" WHERE { COL_NAMES[TBL_COL_DATE] } BETWEEN @{ COL_NAMES[TBL_COL_DATE] }_start AND @{ COL_NAMES[TBL_COL_DATE] }_end" +
                          $" AND { COL_NAMES[TBL_COL_USER_ID] } = @{ COL_NAMES[TBL_COL_USER_ID] }", sqlParams);
        }

        /// <summary>
        /// Inserts a row in table
        /// </summary>
        /// <param name="userId">id of the user creating habit</param>
        /// <param name="date">date of page render</param>
        public void Insert(long userId, DateTime date)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USER_ID] }", userId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_DATE] }", date.Date);

            // invoke via base
            InsertUpdateRow($"  INSERT INTO { TBL_NAME } " +
                            $"  ([{ COL_NAMES[TBL_COL_USER_ID] }], [{ COL_NAMES[TBL_COL_DATE] }])" +
                            $"  VALUES" +
                            $"  (@{ COL_NAMES[TBL_COL_USER_ID] }, @{ COL_NAMES[TBL_COL_DATE] })", sqlParams);
        }

    }
}