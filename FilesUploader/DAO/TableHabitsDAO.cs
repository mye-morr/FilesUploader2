using FilesUploader.Models.Goals;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.DAO
{
    /// <summary>
    /// Programmatic representation of TblHabits
    /// </summary>
    public class TableHabitsDAO : DAO
    {
        // Database Table column numbers
        public const int TBL_COL_ID         = 0;
        public const int TBL_COL_USER_ID    = 1;
        public const int TBL_COL_NAME       = 2;
        public const int TBL_COL_ACRONYM    = 3;
        public const int TBL_COL_PLUSPOINTS = 4;
        public const int TBL_COL_CATEGORY   = 5;
        public const int TBL_MAX_COLS       = 6;

        // table name in database
        public const string TBL_NAME = "TblHabits";

        // column name to number mapping
        private Dictionary<int, string> COL_NAMES
            = new Dictionary<int, string>() {
                                                { TBL_COL_ID         , "id"         },
                                                { TBL_COL_USER_ID    , "userId"     },
                                                { TBL_COL_NAME       , "name"       },
                                                { TBL_COL_ACRONYM    , "acronym"    },
                                                { TBL_COL_PLUSPOINTS , "plusPoints" },
                                                { TBL_COL_CATEGORY   , "category"   }
                                            };

        /// <summary>
        /// Inserts a row in table
        /// </summary>
        /// <param name="userId">id of the user creating habit</param>
        /// <param name="name">name of the habit</param>
        /// <param name="acronym">acronym for the habit</param>
        /// <param name="plusPoints">points gained on achievment</param>
        public void Insert(long userId, string name, string acronym, int plusPoints, string category)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USER_ID] }"      , userId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_NAME] }"         , name);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_ACRONYM] }"      , acronym);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_PLUSPOINTS] }"   , plusPoints);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_CATEGORY] }"     , category);

            // invoke via base
            InsertUpdateRow($"  INSERT INTO { TBL_NAME } " +
                            $"  ([{ COL_NAMES[TBL_COL_USER_ID] }], [{ COL_NAMES[TBL_COL_NAME] }], [{ COL_NAMES[TBL_COL_ACRONYM] }], " +
                            $"   [{ COL_NAMES[TBL_COL_PLUSPOINTS] }], [{ COL_NAMES[TBL_COL_CATEGORY] }])" +
                            $"  VALUES" +
                            $"  (@{ COL_NAMES[TBL_COL_USER_ID] }, @{ COL_NAMES[TBL_COL_NAME] }, @{ COL_NAMES[TBL_COL_ACRONYM] }, " +
                            $"   @{ COL_NAMES[TBL_COL_PLUSPOINTS] }, @{ COL_NAMES[TBL_COL_CATEGORY] })", sqlParams);
        }

        /// <summary>
        /// Updates a row in table
        /// </summary>
        /// <param name="userId">id of the user creating habit</param>
        /// <param name="id">id of the habit to be updated</param>
        /// <param name="name">name of the habit</param>
        /// <param name="acronym">acronym for the habit</param>
        /// <param name="plusPoints">points gained on achievment</param>
        public void Update(long userId, long id, string name, string acronym, int plusPoints, string category)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USER_ID] }", userId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_ID] }", id);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_NAME] }", name);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_ACRONYM] }", acronym);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_PLUSPOINTS] }", plusPoints);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_CATEGORY] }", category);

            // invoke via base
            InsertUpdateRow($"  UPDATE { TBL_NAME } " +
                            $"  SET [{ COL_NAMES[TBL_COL_NAME] }] = @{ COL_NAMES[TBL_COL_NAME] }" +
                            $"  , [{ COL_NAMES[TBL_COL_ACRONYM] }] = @{ COL_NAMES[TBL_COL_ACRONYM] }" +
                            $"  , [{ COL_NAMES[TBL_COL_PLUSPOINTS] }] = @{ COL_NAMES[TBL_COL_PLUSPOINTS] }" +
                            $"  , [{ COL_NAMES[TBL_COL_CATEGORY] }] = @{ COL_NAMES[TBL_COL_CATEGORY] }" +
                            $"  WHERE [{ COL_NAMES[TBL_COL_USER_ID] }] = @{ COL_NAMES[TBL_COL_USER_ID] }" +
                            $"  AND [{ COL_NAMES[TBL_COL_ID] }] = @{ COL_NAMES[TBL_COL_ID] }", sqlParams);
        }

        /// <summary>
        /// Deletes a row in table
        /// </summary>
        /// <param name="userId">id of the user creating habit</param>
        /// <param name="id">id of the habit to be updated</param>
        public void Delete(long userId, long id)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USER_ID] }", userId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_ID] }", id);

            // invoke via base
            InsertUpdateRow($"  DELETE FROM { TBL_NAME } " +
                            $"  WHERE [{ COL_NAMES[TBL_COL_USER_ID] }] = @{ COL_NAMES[TBL_COL_USER_ID] }" +
                            $"  AND [{ COL_NAMES[TBL_COL_ID] }] = @{ COL_NAMES[TBL_COL_ID] }", sqlParams);
        }

        /// <summary>
        /// Selects distinct categories for given user
        /// </summary>
        /// <param name="userId">id of the user</param>
        /// <returns></returns>
        public List<string> SelectDistinctCategories(long userId)
        {
            // placeholder for categories
            List<string> categories = new List<string>();

            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USER_ID]  }", userId);

            var rows = Select($" SELECT DISTINCT [{ COL_NAMES[TBL_COL_CATEGORY] }] " +
                              $" FROM { TBL_NAME } " +
                              $" WHERE { COL_NAMES[TBL_COL_USER_ID] } = @{ COL_NAMES[TBL_COL_USER_ID] } " +
                              $" AND [{ COL_NAMES[TBL_COL_CATEGORY] }] IS NOT NULL", sqlParams);

            if (rows != null && rows.Count > 0)
                rows.ForEach(row => categories.Add(row[0]));

            // return categories we found
            return categories;
        }

        /// <summary>
        /// Selects rows for given userId
        /// </summary>
        /// <param name="userId">id of user whose rows are to be retrieved</param>
        /// <returns></returns>
        public List<string[]> SelectByUserId(long userId)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USER_ID] }", userId);

            // fire base
            return Select($"SELECT * FROM { TBL_NAME } WHERE { COL_NAMES[TBL_COL_USER_ID] } = @{ COL_NAMES[TBL_COL_USER_ID] } ORDER BY [Category]", sqlParams);
        }

        /// <summary>
        /// Selects rows for given userId
        /// </summary>
        /// <param name="userId">id of user whose rows are to be retrieved</param>
        /// <returns></returns>
        public List<string[]> SelectByUserIdAcronym(long userId, string acronym)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USER_ID] }", userId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_ACRONYM] }", acronym);

            // fire base
            return Select($" SELECT * FROM { TBL_NAME } " +
                          $" WHERE { COL_NAMES[TBL_COL_USER_ID] } = @{ COL_NAMES[TBL_COL_USER_ID] }" +
                          $" AND [{ COL_NAMES[TBL_COL_ACRONYM] }] = @{ COL_NAMES[TBL_COL_ACRONYM] }", sqlParams);
        }

        /// <summary>
        /// Selects rows for given userId
        /// </summary>
        /// <param name="userId">id of user whose rows are to be retrieved</param>
        /// <returns></returns>
        public List<string[]> SelectByUserIdNameAcronym(long userId, string name, string acronym)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USER_ID] }", userId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_NAME] }", name);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_ACRONYM] }", acronym);

            // fire base
            return Select($" SELECT * FROM { TBL_NAME } " +
                          $" WHERE { COL_NAMES[TBL_COL_USER_ID] } = @{ COL_NAMES[TBL_COL_USER_ID] }" +
                          $" AND [{ COL_NAMES[TBL_COL_NAME] }] = @{ COL_NAMES[TBL_COL_NAME] }" +
                          $" AND [{ COL_NAMES[TBL_COL_ACRONYM] }] = @{ COL_NAMES[TBL_COL_ACRONYM] }", sqlParams);
        }
    }
}