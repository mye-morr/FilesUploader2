using FilesUploader.Models.Goals;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.DAO
{
    /// <summary>
    /// Programmatic representation of TblPenalties
    /// </summary>
    public class TablePenaltiesDAO : DAO
    {
        // Database Table column numbers
        public const int TBL_COL_ID         = 0;
        public const int TBL_COL_USER_ID    = 1;
        public const int TBL_COL_TYPE       = 2;
        public const int TBL_COL_AMOUNT     = 3;
        public const int TBL_MAX_COLS       = 4;

        // table name in database
        public const string TBL_NAME = "TblPenalties";

        // column name to number mapping
        private Dictionary<int, string> COL_NAMES
            = new Dictionary<int, string>() {
                                                { TBL_COL_ID         , "id"         },
                                                { TBL_COL_USER_ID    , "userId"     },
                                                { TBL_COL_TYPE       , "type"       },
                                                { TBL_COL_AMOUNT     , "amount"     }
                                            };

        /// <summary>
        /// Inserts a row in table
        /// </summary>
        /// <param name="userId">id of user creating penalty</param>
        /// <param name="penaltyType">type of penalty</param>
        /// <param name="amount">amount for penalty in cents</param>
        public void Insert(long userId, PenaltyTypes penaltyType, long amount)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USER_ID] }"      , userId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_TYPE] }"         , penaltyType.ToString());
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_AMOUNT] }"       , amount);

            // invoke via base
            InsertUpdateRow($"  INSERT INTO { TBL_NAME } " +
                            $"  ([{ COL_NAMES[TBL_COL_USER_ID] }], [{ COL_NAMES[TBL_COL_TYPE] }], [{ COL_NAMES[TBL_COL_AMOUNT] }]) " +
                            $"  VALUES" +
                            $"  (@{ COL_NAMES[TBL_COL_USER_ID] }, @{ COL_NAMES[TBL_COL_TYPE] }, @{ COL_NAMES[TBL_COL_AMOUNT] })", sqlParams);
        }

        /// <summary>
        /// Updates a row in table
        /// </summary>
        /// <param name="userId">id of user creating penalty</param>
        /// <param name="penaltyType">type of penalty</param>
        /// <param name="amount">amount for penalty in cents</param>
        public void Update(long userId, PenaltyTypes penaltyType, long amount)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USER_ID] }", userId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_TYPE] }", penaltyType.ToString());
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_AMOUNT] }", amount);

            // invoke via base
            InsertUpdateRow($"  UPDATE { TBL_NAME } " +
                            $"  SET [{ COL_NAMES[TBL_COL_AMOUNT] }] = @{ COL_NAMES[TBL_COL_AMOUNT] } " +
                            $"  WHERE [{ COL_NAMES[TBL_COL_USER_ID] }] = @{ COL_NAMES[TBL_COL_USER_ID] }" +
                            $"  AND [{ COL_NAMES[TBL_COL_TYPE] }] = @{ COL_NAMES[TBL_COL_TYPE] }", sqlParams);
        }

        /// <summary>
        /// Inserts or updates a row in table if it already exists
        /// </summary>
        /// <param name="userId">id of user creating penalty</param>
        /// <param name="penaltyType">type of penalty</param>
        /// <param name="amount">amount for penalty in cents</param>
        public void InsertOrUpdate(long userId, PenaltyTypes penaltyType, long amount)
        {
            if(Select(userId, penaltyType) == null)
            {
                Insert(userId, penaltyType, amount);
            }
            else
            {
                Update(userId, penaltyType, amount);
            }
        }

        /// <summary>
        /// Selects rows for given userId
        /// </summary>
        /// <param name="userId">id of user creating penalty</param>
        /// <param name="penaltyType">type of penalty</param>
        /// <returns></returns>
        public string[] Select(long userId, PenaltyTypes penaltyType)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USER_ID] }", userId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_TYPE] }", penaltyType.ToString());

            // fire base
            var rows  = Select($" SELECT * FROM { TBL_NAME } " +
                               $" WHERE { COL_NAMES[TBL_COL_USER_ID] } = @{ COL_NAMES[TBL_COL_USER_ID] }" +
                               $" AND [{ COL_NAMES[TBL_COL_TYPE] }] = @{ COL_NAMES[TBL_COL_TYPE] }", sqlParams);
            
            // return just one row
            return rows?[0];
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
            return Select($"SELECT * FROM { TBL_NAME } WHERE { COL_NAMES[TBL_COL_USER_ID] } = @{ COL_NAMES[TBL_COL_USER_ID] }", sqlParams);
        }
    }
}