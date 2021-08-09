using FilesUploader.Models.Goals;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.DAO
{
    /// <summary>
    /// Programmatic representation of TblGoals
    /// </summary>
    public class TableGoalsDAO : DAO
    {
        // Database Table column numbers
        public const int TBL_COL_ID             = 0;
        public const int TBL_COL_USER_ID        = 1;
        public const int TBL_COL_TYPE           = 2;
        public const int TBL_COL_DATE           = 3;
        public const int TBL_COL_CATEGORY       = 4;
        public const int TBL_COL_DURATION       = 5;
        public const int TBL_COL_MAX_DURATION   = 6;
        public const int TBL_COL_UNIT           = 7;
        public const int TBL_COL_INFO           = 8;
        public const int TBL_COL_PENALTY        = 9;
        public const int TBL_COL_STEP_REWARD    = 10;
        public const int TBL_COL_INSERT_DT_TIME = 11;
        public const int TBL_MAX_COLS           = 12;

        // table name in database
        public const string TBL_NAME = "TblGoals";

        // column name to number mapping
        private Dictionary<int, string> COL_NAMES
            = new Dictionary<int, string>() {
                                                { TBL_COL_ID            , "id"          },
                                                { TBL_COL_USER_ID       , "userId"      },
                                                { TBL_COL_TYPE          , "type"        },
                                                { TBL_COL_DATE          , "date"        },
                                                { TBL_COL_CATEGORY      , "category"    },
                                                { TBL_COL_DURATION      , "duration"    },
                                                { TBL_COL_MAX_DURATION  , "maxDuration" },
                                                { TBL_COL_UNIT          , "unit"        },
                                                { TBL_COL_INFO          , "info"        },
                                                { TBL_COL_PENALTY       , "penalty"     },
                                                { TBL_COL_STEP_REWARD   , "stepReward"  },
                                                { TBL_COL_INSERT_DT_TIME, "insertDateTime"},
                                            };

        /// <summary>
        /// Inserts a row in table
        /// </summary>
        /// <param name="userId">id of the user craeting goal</param>
        /// <param name="goalType">type of goal</param>
        /// <param name="date">date for the goal</param>
        /// <param name="goalCategory">category for this goal</param>
        /// <param name="minDuration">min duration for the goal</param>
        /// <param name="maxDuration">max duration for the goal</param>
        /// <param name="goalUnit">unit for goal duration</param>
        /// <param name="info">free text for goal</param>
        /// <param name="penalty">penalty amount for not meeting the goal</param>
        /// <param name="stepReward">reward for each step</param>
        public void Insert(long userId, GoalTypes goalType, DateTime date, GoalCategories goalCategory, 
                           int minDuration, int maxDuration,
                           GoalUnits goalUnit, string info, long penalty, long stepReward)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USER_ID] }"        , userId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_TYPE] }"           , goalType.ToString());
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_DATE] }"           , date.Date);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_CATEGORY] }"       , goalCategory.ToString());
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_DURATION] }"       , minDuration);

            // max duration is optional
            if(maxDuration == 0)
                sqlParams.Add($"@{ COL_NAMES[TBL_COL_MAX_DURATION] }", DBNull.Value);
            else
                sqlParams.Add($"@{ COL_NAMES[TBL_COL_MAX_DURATION] }"   , maxDuration);

            sqlParams.Add($"@{ COL_NAMES[TBL_COL_UNIT] }"           , goalUnit.ToString());
            
            // in case of no info, store null
            if (string.IsNullOrEmpty(info))
                sqlParams.Add($"@{ COL_NAMES[TBL_COL_INFO] }"   , DBNull.Value);
            else
                sqlParams.Add($"@{ COL_NAMES[TBL_COL_INFO] }"   , info);

            sqlParams.Add($"@{ COL_NAMES[TBL_COL_PENALTY] }", penalty);
            
            // step reward is optional
            if(stepReward < 0)
                sqlParams.Add($"@{ COL_NAMES[TBL_COL_STEP_REWARD] }", DBNull.Value);
            else
                sqlParams.Add($"@{ COL_NAMES[TBL_COL_STEP_REWARD] }", stepReward);

            // invoke via base
            InsertUpdateRow($"  INSERT INTO { TBL_NAME } " +
                            $"  ([{ COL_NAMES[TBL_COL_USER_ID] }], [{ COL_NAMES[TBL_COL_TYPE] }], [{ COL_NAMES[TBL_COL_DATE] }], [{ COL_NAMES[TBL_COL_CATEGORY] }], " +
                            $"   [{ COL_NAMES[TBL_COL_DURATION] }], [{ COL_NAMES[TBL_COL_MAX_DURATION] }], [{ COL_NAMES[TBL_COL_UNIT] }], " +
                            $"   [{ COL_NAMES[TBL_COL_INFO] }], [{ COL_NAMES[TBL_COL_PENALTY] }], [{ COL_NAMES[TBL_COL_STEP_REWARD] }])" +
                            $"  VALUES" +
                            $"  (@{ COL_NAMES[TBL_COL_USER_ID] }, @{ COL_NAMES[TBL_COL_TYPE] }, @{ COL_NAMES[TBL_COL_DATE] }, @{ COL_NAMES[TBL_COL_CATEGORY] }, " +
                            $"   @{ COL_NAMES[TBL_COL_DURATION] }, @{ COL_NAMES[TBL_COL_MAX_DURATION] }, @{ COL_NAMES[TBL_COL_UNIT] }, " +
                            $"   @{ COL_NAMES[TBL_COL_INFO] }, @{ COL_NAMES[TBL_COL_PENALTY] }, @{ COL_NAMES[TBL_COL_STEP_REWARD] })", sqlParams);
        }

        /// <summary>
        /// Udpates a row in table
        /// </summary>
        /// <param name="userId">id of the user craeting goal</param>
        /// <param name="id">id of the goal to be updated</param>
        /// <param name="goalType">type of goal</param>
        /// <param name="date">date for the goal</param>
        /// <param name="goalCategory">category for this goal</param>
        /// <param name="duration">min duration for the goal</param>
        /// <param name="maxDuration">max duration for the goal</param>
        /// <param name="goalUnit">unit for goal duration</param>
        /// <param name="info">free text for goal</param>
        /// <param name="penalty">penalty amount for not meeting the goal</param>
        /// <param name="stepReward">reward for each step</param>
        public void Update(long userId, long id, GoalTypes goalType, DateTime date, GoalCategories goalCategory, 
                           int duration, int maxDuration,
                           GoalUnits goalUnit, string info, long penalty, long stepReward)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USER_ID] }", userId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_ID] }", id);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_TYPE] }", goalType.ToString());
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_DATE] }", date.Date);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_CATEGORY] }", goalCategory.ToString());
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_DURATION] }", duration);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_UNIT] }", goalUnit.ToString());
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_PENALTY] }", penalty);

            // max duration is optional
            if (maxDuration == 0)
                sqlParams.Add($"@{ COL_NAMES[TBL_COL_MAX_DURATION] }", DBNull.Value);
            else
                sqlParams.Add($"@{ COL_NAMES[TBL_COL_MAX_DURATION] }", maxDuration);

            // in case of no info, store null
            if (string.IsNullOrEmpty(info))
                sqlParams.Add($"@{ COL_NAMES[TBL_COL_INFO] }", DBNull.Value);
            else
                sqlParams.Add($"@{ COL_NAMES[TBL_COL_INFO] }", info);

            // step reward is optional
            if (stepReward < 0)
                sqlParams.Add($"@{ COL_NAMES[TBL_COL_STEP_REWARD] }", DBNull.Value);
            else
                sqlParams.Add($"@{ COL_NAMES[TBL_COL_STEP_REWARD] }", stepReward);

            // invoke via base
            InsertUpdateRow($"  UPDATE { TBL_NAME } " +
                            $"  SET [{ COL_NAMES[TBL_COL_TYPE] }] = @{ COL_NAMES[TBL_COL_TYPE] }" +
                            $"     ,[{ COL_NAMES[TBL_COL_DATE] }] = @{ COL_NAMES[TBL_COL_DATE] }" +
                            $"     ,[{ COL_NAMES[TBL_COL_CATEGORY] }] = @{ COL_NAMES[TBL_COL_CATEGORY] }" +
                            $"     ,[{ COL_NAMES[TBL_COL_DURATION] }] = @{ COL_NAMES[TBL_COL_DURATION] }" +
                            $"     ,[{ COL_NAMES[TBL_COL_MAX_DURATION] }] = @{ COL_NAMES[TBL_COL_MAX_DURATION] }" +
                            $"     ,[{ COL_NAMES[TBL_COL_UNIT] }] = @{ COL_NAMES[TBL_COL_UNIT] }" +
                            $"     ,[{ COL_NAMES[TBL_COL_INFO] }] = @{ COL_NAMES[TBL_COL_INFO] }" +
                            $"     ,[{ COL_NAMES[TBL_COL_PENALTY] }] = @{ COL_NAMES[TBL_COL_PENALTY] }" +
                            $"     ,[{ COL_NAMES[TBL_COL_STEP_REWARD] }] = @{ COL_NAMES[TBL_COL_STEP_REWARD] }" +
                            $"  WHERE [{ COL_NAMES[TBL_COL_USER_ID] }] = @{ COL_NAMES[TBL_COL_USER_ID] }" +
                            $"  AND [{ COL_NAMES[TBL_COL_ID] }] = @{ COL_NAMES[TBL_COL_ID] }", sqlParams);
        }

        /// <summary>
        /// Deletes a row in table
        /// </summary>
        /// <param name="userId">id of the user craeting goal</param>
        /// <param name="id">id of the goal to be deleted</param>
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
        /// Selects rows for given userId on given date and goal type/category
        /// </summary>
        /// <param name="userId">id of user whose rows are to be retrieved</param>
        /// <param name="goalType">type of goal</param>
        /// <param name="date">date for the goal</param>
        /// <param name="goalCategory">category for this goal</param>
        /// <returns></returns>
        public List<string[]> Select(long userId, GoalTypes goalType, DateTime date, GoalCategories goalCategory)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USER_ID] }", userId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_TYPE] }"   , goalType.ToString());
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_DATE] }"   , date.Date);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_CATEGORY] }", goalCategory.ToString());

            // fire base
            return Select($" SELECT * FROM { TBL_NAME } " +
                          $" WHERE { COL_NAMES[TBL_COL_USER_ID] } = @{ COL_NAMES[TBL_COL_USER_ID] }" +
                          $" AND [{ COL_NAMES[TBL_COL_DATE] }] = @{ COL_NAMES[TBL_COL_DATE] }" +
                          $" AND [{ COL_NAMES[TBL_COL_TYPE] }] = @{ COL_NAMES[TBL_COL_TYPE] }" +
                          $" AND [{ COL_NAMES[TBL_COL_CATEGORY] }] = @{ COL_NAMES[TBL_COL_CATEGORY] }", sqlParams);
        }

        /// <summary>
        /// Selects rows for given userId on given date and goal type/category and errand text
        /// </summary>
        /// <param name="userId">id of user whose rows are to be retrieved</param>
        /// <param name="goalType">type of goal</param>
        /// <param name="date">date for the goal</param>
        /// <param name="goalCategory">category for this goal</param>
        /// <param name="goalTxt">text set in errand</param>
        /// <returns></returns>
        public List<string[]> Select(long userId, GoalTypes goalType, DateTime date, GoalCategories goalCategory, string goalTxt)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USER_ID] }", userId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_TYPE] }", goalType.ToString());
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_DATE] }", date.Date);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_CATEGORY] }", goalCategory.ToString());
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_INFO] }", goalTxt);

            // fire base
            return Select($" SELECT * FROM { TBL_NAME } " +
                          $" WHERE { COL_NAMES[TBL_COL_USER_ID] } = @{ COL_NAMES[TBL_COL_USER_ID] }" +
                          $" AND [{ COL_NAMES[TBL_COL_DATE] }] = @{ COL_NAMES[TBL_COL_DATE] }" +
                          $" AND [{ COL_NAMES[TBL_COL_TYPE] }] = @{ COL_NAMES[TBL_COL_TYPE] }" +
                          $" AND [{ COL_NAMES[TBL_COL_INFO] }] = @{ COL_NAMES[TBL_COL_INFO] }" +
                          $" AND [{ COL_NAMES[TBL_COL_CATEGORY] }] = @{ COL_NAMES[TBL_COL_CATEGORY] }", sqlParams);
        }


        /// <summary>
        /// Selects rows for given userId on given date and goal type/category and errand text
        /// </summary>
        /// <param name="userId">id of user whose rows are to be retrieved</param>
        /// <param name="goalType">type of goal</param>
        /// <param name="date">date for the goal</param>
        /// <param name="goalCategories">categories for the goals</param>
        /// <param name="goalTxt">text set in errand</param>
        /// <returns></returns>
        public List<string[]> Select(long userId, GoalTypes goalType, DateTime date, List<GoalCategories> goalCategories, string goalTxt)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USER_ID] }", userId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_TYPE] }", goalType.ToString());
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_DATE] }", date.Date);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_INFO] }", goalTxt);

            var categories = string.Empty;
            foreach (var category in goalCategories)
                categories += $"'{category}', ";
            categories = categories.Substring(0, categories.Length - 2);

            // fire base
            return Select($" SELECT * FROM { TBL_NAME } " +
                          $" WHERE { COL_NAMES[TBL_COL_USER_ID] } = @{ COL_NAMES[TBL_COL_USER_ID] }" +
                          $" AND [{ COL_NAMES[TBL_COL_DATE] }] = @{ COL_NAMES[TBL_COL_DATE] }" +
                          $" AND [{ COL_NAMES[TBL_COL_TYPE] }] = @{ COL_NAMES[TBL_COL_TYPE] }" +
                          $" AND [{ COL_NAMES[TBL_COL_INFO] }] = @{ COL_NAMES[TBL_COL_INFO] }" +
                          $" AND [{ COL_NAMES[TBL_COL_CATEGORY] }] IN ({ categories })", sqlParams);
        }

        /// <summary>
        /// Selects rows for given userId on given date
        /// </summary>
        /// <param name="userId">id of user whose rows are to be retrieved</param>
        /// <param name="goalType">type of goal daily or weekly</param>
        /// <param name="date">date for which goals are to be retrieved</param>
        /// <returns></returns>
        public List<string[]> SelectByUserIdAndDateAndType(long userId, GoalTypes goalType, DateTime date)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USER_ID] }", userId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_DATE] }", date.Date);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_TYPE] }", goalType.ToString());

            // fire base
            return Select($" SELECT * FROM { TBL_NAME } " +
                          $" WHERE { COL_NAMES[TBL_COL_USER_ID] } = @{ COL_NAMES[TBL_COL_USER_ID] }" +
                          $" AND [{ COL_NAMES[TBL_COL_DATE] }] = @{ COL_NAMES[TBL_COL_DATE] }" +
                          $" AND [{ COL_NAMES[TBL_COL_TYPE] }] = @{ COL_NAMES[TBL_COL_TYPE] }", sqlParams);
        }

        /// <summary>
        /// Selects rows for given userId on given date based on type and category
        /// </summary>
        /// <param name="userId">id of user whose rows are to be retrieved</param>
        /// <param name="goalType">type of goal daily or weekly</param>
        /// <param name="goalCategory">category of goal</param>
        /// <param name="date">date for which goals are to be retrieved</param>
        /// <returns></returns>
        public List<string[]> SelectByUserIdDateTypeCategory(long userId, GoalTypes goalType, GoalCategories goalCategory, DateTime date)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USER_ID] }", userId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_DATE] }", date.Date);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_TYPE] }", goalType.ToString());
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_CATEGORY] }", goalCategory.ToString());

            // fire base
            return Select($" SELECT * FROM { TBL_NAME } " +
                          $" WHERE { COL_NAMES[TBL_COL_USER_ID] } = @{ COL_NAMES[TBL_COL_USER_ID] }" +
                          $" AND [{ COL_NAMES[TBL_COL_DATE] }] = @{ COL_NAMES[TBL_COL_DATE] }" +
                          $" AND [{ COL_NAMES[TBL_COL_CATEGORY] }] = @{ COL_NAMES[TBL_COL_CATEGORY] }" +
                          $" AND [{ COL_NAMES[TBL_COL_TYPE] }] = @{ COL_NAMES[TBL_COL_TYPE] }", sqlParams);
        }
    }
}