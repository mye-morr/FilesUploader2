using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.DAO
{
    /// <summary>
    /// DAO for database table - TableOverseerInfo
    /// </summary>
    public class TableOverseerInfoDAO : DAO
    {
        // Database Table column numbers
        public const int TBL_COL_ID         = 0;
        public const int TBL_COL_USERID     = 1;
        public const int TBL_COL_NAME       = 2;
        public const int TBL_COL_EMAIL      = 3;
        public const int TBL_COL_MOBILE     = 4;
        public const int TBL_MAX_COLS       = 5;

        // table name in database
        public const string TBL_NAME = "TblOverseerInfo";

        // column name to number mapping
        private Dictionary<int, string> COL_NAMES
            = new Dictionary<int, string>() {
                                                { TBL_COL_ID     , "id"     },
                                                { TBL_COL_USERID , "userId" },
                                                { TBL_COL_NAME   , "name"   },
                                                { TBL_COL_EMAIL  , "email"  },
                                                { TBL_COL_MOBILE , "mobile" }
                                            };

        /// <summary>
        /// Inserts a new row in the database
        /// </summary>
        /// <param name="userId">id which user has been provided</param>
        /// <param name="name">name of overseer</param>
        /// <param name="email">email of overseer</param>
        /// <param name="mobile">mobile of overseer</param>
        public void InsertRow(long userId, string name, string email, string mobile)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USERID] }" , userId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_NAME] }"   , name);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_EMAIL] }"  , email);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_MOBILE] }" , mobile);

            // fire the query
            InsertUpdateRow($"INSERT INTO { TBL_NAME }" +
                            $" ({ COL_NAMES[TBL_COL_USERID] }, { COL_NAMES[TBL_COL_NAME] }, { COL_NAMES[TBL_COL_EMAIL] }, { COL_NAMES[TBL_COL_MOBILE] }) " +
                            $" VALUES " +
                            $" (@{ COL_NAMES[TBL_COL_USERID] }, @{ COL_NAMES[TBL_COL_NAME] }, @{ COL_NAMES[TBL_COL_EMAIL] }, @{ COL_NAMES[TBL_COL_MOBILE] })", sqlParams);
        }

        /// <summary>
        /// Deletes a row from the database
        /// </summary>
        /// <param name="userId">id which user has been provided</param>
        /// <param name="name">nameof overseer</param>
        public void DeleteRow(long userId, string name)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USERID] }", userId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_NAME] }", name);

            // fire the query
            InsertUpdateRow($" DELETE FROM { TBL_NAME }" +
                            $" WHERE { COL_NAMES[TBL_COL_USERID] } = @{ COL_NAMES[TBL_COL_USERID] } " +
                            $" AND { COL_NAMES[TBL_COL_NAME] } = @{ COL_NAMES[TBL_COL_NAME] } ", sqlParams);
        }

        /// <summary>
        /// Select a row which has given name
        /// </summary>
        public List<string[]> SelectByName(long userId, string name)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_NAME] }", name);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USERID] }", userId);

            // fire via base
            return Select($" SELECT * " +
                          $" FROM { TBL_NAME }" +
                          $" WHERE { COL_NAMES[TBL_COL_NAME] } = @{ COL_NAMES[TBL_COL_NAME] }" +
                          $" AND { COL_NAMES[TBL_COL_USERID] } = @{ COL_NAMES[TBL_COL_USERID] }", sqlParams);
        }

        /// <summary>
        /// Select rows gor given userId
        /// </summary>
        public List<string[]> SelectByUserId(long userId)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USERID] }", userId);

            // fire via base
            return Select($" SELECT * " +
                          $" FROM { TBL_NAME }" +
                          $" WHERE { COL_NAMES[TBL_COL_USERID] } = @{ COL_NAMES[TBL_COL_USERID] }", sqlParams);
        }

        /// <summary>
        /// Selects row with given id
        /// </summary>
        public List<string[]> SelectById(long id)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_ID] }", id);

            // fire via base
            return Select($" SELECT * " +
                          $" FROM { TBL_NAME }" +
                          $" WHERE { COL_NAMES[TBL_COL_ID] } = @{ COL_NAMES[TBL_COL_ID] }", sqlParams);
        }
    }
}