using System.Collections.Generic;

namespace FilesUploader.DAO
{
    /// <summary>
    /// Programmatic representation of the physical table
    /// in database - TblCharges
    /// </summary>
    public class TableChargesDAO : DAO
    {
        // Database Table column numbers
        public const int TBL_COL_USER_ID = 0;
        public const int TBL_COL_CHARGE_FOR = 1;
        public const int TBL_COL_FOR_ID = 2;
        public const int TBL_COL_CHARGE_ID = 3;
        public const int TBL_COL_SOURCE_TOKEN = 4;
        public const int TBL_COL_REMAKRS = 5;
        public const int TBL_MAX_COLS = 6;

        // table name in database
        public const string TBL_NAME = "TblCharges";

        /// <summary>
        /// Gets charges for given user for given category
        /// </summary>
        /// <param name="userId">user id of the user</param>
        /// <param name="chargeFor">Category for which charge occured</param>
        /// <returns>All rows for this user</returns>
        public List<string[]> Select(long userId, string chargeFor)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@UserId", userId);
            sqlParams.Add("@ChargeFor", chargeFor);

            // Fetch rows against current user id
            return Select("Select * from " + TBL_NAME + " where UserId = @UserId AND ChargeFor = @ChargeFor", sqlParams);
        }

        /// <summary>
        /// Inserts a charge against given userId, forId
        /// </summary>
        /// <param name="userId">user id of the user</param>
        /// <param name="chargeFor">Type whose Id is in forId for which charge is made</param>
        /// <param name="forId">Id of the type for which charge happened</param>
        /// <param name="chargeId">Id of the charge</param>
        /// <param name="sourceToken">Id of the payment soruce on which transaction occured</param>
        /// <param name="remarks">Remarks to describe charge</param>
        public void Insert(long userId, string chargeFor, long forId, string chargeId, string remarks, string sourceToken)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@UserId", userId);
            sqlParams.Add("@ChargeFor", chargeFor);
            sqlParams.Add("@ForId", forId);
            sqlParams.Add("@ChargeId", chargeId);
            sqlParams.Add("@SourceToken", sourceToken);
            sqlParams.Add("@Remarks", remarks);

            // invoke via base
            InsertUpdateRow("INSERT INTO " + TBL_NAME + " (UserId, ChargeFor, ForId, ChargeId, SourceToken, Remarks) VALUES(@UserId, @ChargeFor, @ForId, @ChargeId, @SourceToken, @Remarks)", sqlParams);
        }
    }
}