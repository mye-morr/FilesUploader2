using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.DAO
{
    /// <summary>
    /// Programmatic representation for TblOverseerAccessCodes
    /// </summary>
    public class TableOverseerAccessCodesDAO : DAO
    {
        // Database Table column numbers
        public const int TBL_COL_OVERSEERID = 0;
        public const int TBL_COL_ACCESS_CODE = 1;
        public const int TBL_MAX_COLS = 2;

        // table name in database
        public const string TBL_NAME = "TblOverseerAccessCodes";

        // column name to number mapping
        private Dictionary<int, string> COL_NAMES
            = new Dictionary<int, string>() {
                                                { TBL_COL_OVERSEERID    , "overseerId"   },
                                                { TBL_COL_ACCESS_CODE   , "accessCode"   }
                                            };

        /// <summary>
        /// Inserts a new row in the database
        /// </summary>
        /// <param name="accessCode">access code for overseer</param>
        /// <param name="overseerId">id of the overseer from TblOverseerInfo</param>
        public void InsertRow(long overseerId, Guid accessCode)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_ACCESS_CODE] }", accessCode);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_OVERSEERID] }", overseerId);

            // fire the query
            InsertUpdateRow($"INSERT INTO { TBL_NAME }" +
                            $" ({ COL_NAMES[TBL_COL_OVERSEERID] }, { COL_NAMES[TBL_COL_ACCESS_CODE] }) " +
                            $" VALUES " +
                            $" (@{ COL_NAMES[TBL_COL_OVERSEERID] }, @{ COL_NAMES[TBL_COL_ACCESS_CODE] })", sqlParams);
        }

        /// <summary>
        /// Update a row in the database
        /// </summary>
        /// <param name="accessCode">access code for overseer</param>
        /// <param name="overseerId">id of the overseer from TblOverseerInfo</param>
        public void UpdateRow(long overseerId, Guid accessCode)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_ACCESS_CODE] }", accessCode);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_OVERSEERID] }", overseerId);

            // fire the query
            InsertUpdateRow($"UPDATE { TBL_NAME }" +
                            $" SET { COL_NAMES[TBL_COL_ACCESS_CODE] } = @{ COL_NAMES[TBL_COL_ACCESS_CODE] } " +
                            $" WHERE { COL_NAMES[TBL_COL_OVERSEERID] } = @{ COL_NAMES[TBL_COL_OVERSEERID] }", sqlParams);
        }

        /// <summary>
        /// Inserts or Updates a row in the database
        /// </summary>
        /// <param name="accessCode">access code for overseer</param>
        /// <param name="overseerId">id of the overseer from TblOverseerInfo</param>
        public void InsertOrUpdate(long overseerId, Guid accessCode)
        {
            if(SelectById(overseerId) == null)
            {
                InsertRow(overseerId, accessCode);
            }
            else
            {
                UpdateRow(overseerId, accessCode);
            }
        }

        /// <summary>
        /// Selects a row from the database
        /// </summary>
        /// <param name="accessCode">access code for overseer</param>
        public List<string[]> SelectByAccessCode(Guid accessCode)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_ACCESS_CODE] }", accessCode);

            // fire the query
            return Select($" SELECT * FROM { TBL_NAME } " +
                          $" WHERE { COL_NAMES[TBL_COL_ACCESS_CODE] } = @{ COL_NAMES[TBL_COL_ACCESS_CODE] }", sqlParams);
        }

        /// <summary>
        /// Selects a row from the database
        /// </summary>
        /// <param name="overseerId">id of the overseer from TblOverseerInfo</param>
        public List<string[]> SelectById(long overseerId)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_OVERSEERID] }", overseerId);

            // fire the query
            return Select($" SELECT * FROM { TBL_NAME } " +
                          $" WHERE { COL_NAMES[TBL_COL_OVERSEERID] } = @{ COL_NAMES[TBL_COL_OVERSEERID] }", sqlParams);
        }

    }
}