using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.DAO
{
    /// <summary>
    /// DAO for database table - TblPlansAppeals
    /// </summary>
    public class TablePlansAppealsDAO : DAO
    {
        // Database Table column numbers
        public const int TBL_COL_ID = 0;
        public const int TBL_COL_USERID = 1;
        public const int TBL_COL_PLAN_ID = 2;
        public const int TBL_COL_OVERSEERID = 3;
        public const int TBL_COL_FAILURE_REASON = 4;
        public const int TBL_COL_APPEAL_STATUS = 5;
        public const int TBL_MAX_COLS = 5;

        // table name in database
        public const string TBL_NAME = "TblPlansAppeals";

        // column name to number mapping
        private Dictionary<int, string> COL_NAMES
            = new Dictionary<int, string>() {
                                                { TBL_COL_ID            , "id"           },
                                                { TBL_COL_USERID        , "userId"       },
                                                { TBL_COL_PLAN_ID       , "planId"       },
                                                { TBL_COL_OVERSEERID    , "overseerId"   },
                                                { TBL_COL_FAILURE_REASON, "failureReason"},
                                                { TBL_COL_APPEAL_STATUS , "appealStatus" }
                                            };

        /// <summary>
        /// Inserts a new row in the database
        /// </summary>
        /// <param name="userId">id which user has been provided</param>
        /// <param name="planId">id of the plan which is appealed</param>
        /// <param name="overseerId">id of the overseer from TblOverseerInfo</param>
        /// <param name="failureReason">reason for non achievement of plan</param>
        public void InsertRow(long userId, long planId, long overseerId, string failureReason, string appealStatus)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USERID] }", userId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_PLAN_ID] }", planId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_OVERSEERID] }", overseerId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_FAILURE_REASON] }", failureReason);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_APPEAL_STATUS] }", appealStatus);

            // fire the query
            InsertUpdateRow($"INSERT INTO { TBL_NAME }" +
                            $" ({ COL_NAMES[TBL_COL_USERID] }, { COL_NAMES[TBL_COL_PLAN_ID] }, { COL_NAMES[TBL_COL_OVERSEERID] }, { COL_NAMES[TBL_COL_FAILURE_REASON] }, { COL_NAMES[TBL_COL_APPEAL_STATUS] }) " +
                            $" VALUES " +
                            $" (@{ COL_NAMES[TBL_COL_USERID] }, @{ COL_NAMES[TBL_COL_PLAN_ID] }, @{ COL_NAMES[TBL_COL_OVERSEERID] }, @{ COL_NAMES[TBL_COL_FAILURE_REASON] }, @{ COL_NAMES[TBL_COL_APPEAL_STATUS] })", sqlParams);
        }

        /// <summary>
        /// Updates a row in the database
        /// </summary>
        /// <param name="appealId">id of a row in table</param>
        /// <param name="overseerId">id of the overseer from TblOverseerInfo</param>
        /// <param name="appealStatus">status of the appeal</param>
        public void UpdateStatus(long appealId, long overseerId, string appealStatus)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_ID] }", appealId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_OVERSEERID] }", overseerId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_APPEAL_STATUS] }", appealStatus);

            // fire the query
            InsertUpdateRow($" UPDATE { TBL_NAME }" +
                            $" SET { COL_NAMES[TBL_COL_APPEAL_STATUS] } = @{ COL_NAMES[TBL_COL_APPEAL_STATUS] }" +
                            $" WHERE { COL_NAMES[TBL_COL_OVERSEERID] } = @{ COL_NAMES[TBL_COL_OVERSEERID] }" +
                            $" AND { COL_NAMES[TBL_COL_ID] } = @{ COL_NAMES[TBL_COL_ID] }", sqlParams);
        }

        /// <summary>
        /// Selects rows from the database
        /// </summary>
        /// <param name="overseerId">id of the overseer from TblOverseerInfo</param>
        public List<string[]> SelectByOverseerId(long overseerId)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_OVERSEERID] }", overseerId);

            // fire the query
            return Select($"SELECT * FROM { TBL_NAME }" +
                          $" WHERE { COL_NAMES[TBL_COL_OVERSEERID] } = @{ COL_NAMES[TBL_COL_OVERSEERID] } ", sqlParams);
        }

        /// <summary>
        /// Selects a row from the database
        /// </summary>
        /// <param name="id">id of the appeal</param>
        public string[] SelectById(long id)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_ID] }", id);

            // fire the query
            var rows = Select($"SELECT * FROM { TBL_NAME }" +
                              $" WHERE { COL_NAMES[TBL_COL_ID] } = @{ COL_NAMES[TBL_COL_ID] } ", sqlParams);

            // return just one row
            return rows?[0];
        }

        /// <summary>
        /// Selects a row from the database based of plan id for which appeal is raised
        /// </summary>
        /// <param name="id">id of the appeal</param>
        public string[] SelectByPlanId(long planId)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_PLAN_ID] }", planId);

            // fire the query
            var rows = Select($"SELECT * FROM { TBL_NAME }" +
                              $" WHERE { COL_NAMES[TBL_COL_PLAN_ID] } = @{ COL_NAMES[TBL_COL_PLAN_ID] } ", sqlParams);

            // return just one row
            return rows?[0];
        }

        /// <summary>
        /// Deletes an appeal for the plan
        /// </summary>
        /// <param name="planId">id of plan for which appeal is raised</param>
        public void DeleteByPlanId(long planId)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_PLAN_ID] }", planId);

            // invoke via base
            InsertUpdateRow($"  DELETE FROM { TBL_NAME } " +
                            $"  WHERE [{ COL_NAMES[TBL_COL_PLAN_ID] }] = @{ COL_NAMES[TBL_COL_PLAN_ID] }", sqlParams);
        }

        /// <summary>
        /// Deletes an appeal for the plan
        /// </summary>
        /// <param name="appealId">id of appeal which is raised</param>
        public void DeleteByAppealId(long appealId)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_ID] }", appealId);

            // invoke via base
            InsertUpdateRow($"  DELETE FROM { TBL_NAME } " +
                            $"  WHERE [{ COL_NAMES[TBL_COL_ID] }] = @{ COL_NAMES[TBL_COL_ID] }", sqlParams);
        }
    }
}