using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.DAO
{
    /// <summary>
    /// Programmatic representation of TblUsersWallet
    /// </summary>
    public class TableUsersWalletDAO : DAO
    {
        //(Id, UserId, Datetime, Descr, Amount)
        // Database Table column numbers
        public const int TBL_COL_ID         = 0;
        public const int TBL_COL_USER_ID    = 1;
        public const int TBL_COL_DATETIME   = 2;
        public const int TBL_COL_DESCR      = 3;
        public const int TBL_COL_AMOUNT     = 4;
        public const int TBL_MAX_COLS       = 5;

        // table name in database
        public const string TBL_NAME = "TblUsersWallet";

        // column name to number mapping
        private Dictionary<int, string> COL_NAMES
            = new Dictionary<int, string>() {
                                                { TBL_COL_ID         , "id"         },
                                                { TBL_COL_USER_ID    , "userId"     },
                                                { TBL_COL_DATETIME   , "datetime"   },
                                                { TBL_COL_DESCR      , "descr"      },
                                                { TBL_COL_AMOUNT     , "amount"     }
                                            };

        /// <summary>
        /// Inserts a row in table
        /// </summary>
        /// <param name="userId">id of user being charged</param>
        /// <param name="descr">description of charge</param>
        /// <param name="amount">amount charged in cents</param>
        public void Insert(long userId, string descr, long amount)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USER_ID] }", userId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_DESCR] }", descr);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_AMOUNT] }", amount);

            // invoke via base
            InsertUpdateRow($"  INSERT INTO { TBL_NAME } " +
                            $"  ([{ COL_NAMES[TBL_COL_USER_ID] }], [{ COL_NAMES[TBL_COL_DATETIME] }], [{ COL_NAMES[TBL_COL_DESCR] }], [{ COL_NAMES[TBL_COL_AMOUNT] }]) " +
                            $"  VALUES" +
                            $"  (@{ COL_NAMES[TBL_COL_USER_ID] }, GETUTCDATE(), @{ COL_NAMES[TBL_COL_DESCR] }, @{ COL_NAMES[TBL_COL_AMOUNT] })", sqlParams);
        }

        /// <summary>
        /// Selects rows for given userId
        /// </summary>
        /// <param name="userId">id of user being charged</param>
        /// <returns></returns>
        public List<string[]> Select(long userId)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USER_ID] }", userId);

            // fire base
            return Select($" SELECT * FROM { TBL_NAME } " +
                          $" WHERE { COL_NAMES[TBL_COL_USER_ID] } = @{ COL_NAMES[TBL_COL_USER_ID] }" +
                          $" ORDER BY { COL_NAMES[TBL_COL_DATETIME] } DESC", sqlParams);
        }
    }
}