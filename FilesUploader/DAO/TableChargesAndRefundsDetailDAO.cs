using System;
using System.Collections.Generic;
using System.Linq;

namespace FilesUploader.DAO
{
    /// <summary>
    /// Programmatic representation of the physical table
    /// in database - TblChargesAndRefundsDetail
    /// </summary>
    public class TableChargesAndRefundsDetailDAO : DAO
    {
        // Database Table column numbers
        public const int TBL_COL_ID = 0;
        public const int TBL_COL_AMOUNT = 1;
        public const int TBL_COL_STATUS = 2;
        public const int TBL_COL_TYPE = 3;
        public const int TBL_COL_RELATED_ID = 4;
        public const int TBL_COL_FAILURE_REASON = 5;
        public const int TBL_COL_INSERT_TIMESTAMP = 6;
        public const int TBL_COL_UPDATE_TIMESTAMP = 7;
        public const int TBL_COL_OBJECT_JSON = 8;
        public const int TBL_MAX_COLS = 9;

        // table name in database
        public const string TBL_NAME = "TblChargesAndRefundsDetail";

        /// <summary>
        /// Gets all charges for given user
        /// </summary>
        /// <param name="ids">id for which data is to be fetched</param>
        /// <param name="selectStar">Optional, decides if all fields are to be selected</param>
        /// <returns>details of all charges/Ids supplied</returns>
        public List<string[]> GetAll(List<string> ids, bool selectStar = false)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            for (int idInx = 0; idInx < ids.Count; idInx++)
                sqlParams.Add("@Id" + idInx, ids[idInx]);

            // Decide fields to select 
            string fieldsToSelect = "Id, Amount, Status, Type, RelatedId, FailureReason, InsertTimestamp, UpdateTimestamp";
            if(selectStar)
                fieldsToSelect = "*";

            // Fetch rows against current user id
            return Select(string.Format("Select " + fieldsToSelect + " from " + TBL_NAME + " WHERE Id IN ({0})", 
                            string.Join(",", ids.Select((x, i) => "@Id" + i).ToArray())), 
                            sqlParams);
        }

        /// <summary>
        /// Inserts a row against given userId
        /// </summary>
        /// <param name="id">Id of charge or refund</param>
        /// <param name="amount">Amount in cents</param>
        /// <param name="status">Status of charge or refund</param>
        /// <param name="amount">Type of Charge - Charge / Refund</param>
        /// <param name="objectJson">JSON of the object to be stored</param>
        /// <param name="relatedId">Id of the original charge in case of a refund</param>
        public void Insert(string id, long amount, string status, string type, string objectJson, string relatedId = null)
        {
            // query to fire
            string query = "INSERT INTO " + TBL_NAME + " (Id, Amount, Status, Type, InsertTimestamp, ObjectJson {0} VALUES(@Id, @Amount, @Status, @Type, @InsertTimestamp, @ObjectJson {1}";

            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@Id", id);
            sqlParams.Add("@Amount", amount);
            sqlParams.Add("@Status", status);
            sqlParams.Add("@Type", type);
            sqlParams.Add("@InsertTimestamp", DateTime.Now);
            sqlParams.Add("@ObjectJson", objectJson);

            // If we got related id too
            if (relatedId != null)
            {
                // add it to query and params
                sqlParams.Add("@RelatedId", relatedId);
                query = string.Format(query, "RelatedId)", "@RelatedId)");
            }
            else
            {
                // else close the query
                query = string.Format(query, ")", ")");
            }

            // invoke via base
            InsertUpdateRow(query, sqlParams);
        }

        /// <summary>
        /// Updates the status in database for a given id
        /// </summary>
        /// <param name="id">id of charge or refund</param>
        /// <param name="status">status to be updated with</param>
        /// <param name="objectJson">JSON of the object to be stored</param>
        /// <param name="failureReason"> user friendly reason explaining why charge failed</param>
        public void UpdateStatus(string id, string status, string objectJson, string failureReason = null)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@Id", id);
            sqlParams.Add("@Status", status);
            sqlParams.Add("@UpdateTimestamp", DateTime.Now.Ticks);
            sqlParams.Add("@ObjectJson", objectJson);
            if(!string.IsNullOrEmpty(failureReason))
                sqlParams.Add("@FailureReason", failureReason);

            // fire via base
            InsertUpdateRow("UPDATE " + TBL_NAME +
                                   "SET Status = @Status, " +
                                        "UpdateTimestamp = @UpdateTimestamp, " +
                                        "ObjectJson = @ObjectJson " +
                                        (!string.IsNullOrEmpty(failureReason) ? ", FailureReason = @FailureReason" : string.Empty) +
                                   " WHERE Id = @Id ", sqlParams); ;
        }
    }
}