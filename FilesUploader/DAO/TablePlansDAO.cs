using FilesUploader.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using static FilesUploader.Constants.PlanConstants;

namespace FilesUploader.DAO
{
    /// <summary>
    /// Programmatic representation of the physical table
    /// in database - TblPlans
    /// </summary>
    public class TablePlansDAO : DAO
    {
        // Database Table column numbers
        public const int TBL_COL_ID         = 0;
        public const int TBL_COL_NAME       = 1;
        public const int TBL_COL_DT_DUE     = 2;
        public const int TBL_COL_USER_ID    = 3;
        public const int TBL_COL_AMT        = 4;
        public const int TBL_COL_OUTCOME    = 5;
        public const int TBL_COL_TIMES_PLANNED  = 6;
        public const int TBL_COL_TIMES_ACHIEVED = 7;
        public const int TBL_COL_DT_LAST_ACTION = 8;
        public const int TBL_MAX_COLS           = 9;

        // table name in database
        public const string TBL_NAME = "TblPlans";

        /// <summary>
        /// Gets all expired plan rows in the table
        /// In database, the date time is stored in UTC
        /// </summary>
        /// <param name="cutOffDate">date less than which plans are to be retrieved, satisfying other crieteria</param>
        /// <param name="outcome">outcome of the plan</param>
        /// <returns>rows present in database</returns>
        public List<string[]> SelectByOutcome(string cutOffDate, string outcome)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@DtDue", cutOffDate);
            sqlParams.Add("@Outcome", outcome);

            return Select($" SELECT * FROM { TBL_NAME }"  + 
                          $" WHERE DtDue < @DtDue " +
                          $" AND Outcome = @Outcome" +
                          $" ORDER BY UserId DESC", sqlParams);
        }

        /// <summary>
        /// Selects Plans which are in flagged status and difference in date between
        /// now and DtLastAction is X days
        /// </summary>
        /// <returns></returns>
        public List<string[]> SelectFlagged(int days)
        {
            return Select($" SELECT * FROM { TBL_NAME }" +
                          $" WHERE DATEDIFF_BIG(day, [DtLastAction], GETUTCDATE()) >= { days }" +
                          $" AND Outcome = '{ PlanOutcomes.FLAGGED }'" +
                          $" ORDER BY UserId DESC", null);
        }

        /// <summary>
        /// Selects Plans which are in appealed/appealed rejected status and difference in date between
        /// now and DtLastAction is X days
        /// </summary>
        /// <returns></returns>
        public List<string[]> SelectAppealedOrAppealRejected(int days)
        {
            return Select($" SELECT * FROM { TBL_NAME }" +
                          $" WHERE DATEDIFF_BIG(day, [DtLastAction], GETUTCDATE()) >= { days }" +
                          $" AND Outcome IN ('{ PlanOutcomes.APPEALED }', '{ PlanOutcomes.APPEAL_REJECTED }')" +
                          $" ORDER BY UserId DESC", null);
        }

        /// <summary>
        /// Selects Plans which are in appealed/flagged status and difference in date between
        /// now and DtLastAction is X days
        /// </summary>
        /// <returns></returns>
        public List<string[]> SelectAppealedOrFlagged(int days)
        {
            return Select($" SELECT * FROM { TBL_NAME }" +
                          $" WHERE DATEDIFF_BIG(day, [DtLastAction], GETUTCDATE()) >= { days }" +
                          $" AND Outcome IN ('{ PlanOutcomes.APPEALED }', '{ PlanOutcomes.FLAGGED }')" +
                          $" ORDER BY UserId DESC", null);
        }

        /// <summary>
        /// Gets current rows for given user id
        /// </summary>
        /// <param name="userId">Id of the user for whom operation is to be performed</param>
        /// <returns>rows present in database</returns>
        public List<string[]> SelectAll(long userId)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@UserId", userId);

            return Select("SELECT * FROM TblPlans WHERE UserId = @UserId", sqlParams);
        }

        /// <summary>
        /// Gets current rows for given user id
        /// </summary>
        /// <param name="userId">Id of the user for whom operation is to be performed</param>
        /// <param name="name">name of the plan</param>
        /// <returns>rows present in database</returns>
        public List<string[]> Select(long userId, string name)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@UserId", userId);
            sqlParams.Add("@Name", name);

            return Select("SELECT * FROM TblPlans WHERE UserId = @UserId AND Name = @Name", sqlParams);
        }

        /// <summary>
        /// Gets current rows for given plan id
        /// </summary>
        /// <param name="planId">Id of the plan to retrieve</param>
        public string[] SelectByPlanId(long planId)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@Id", planId);

            // get rows for this planId
            var rows = Select("SELECT * FROM TblPlans WHERE Id = @Id", sqlParams);

            // return just one row, we get get one row with one id anyways
            return rows?[0];
        }

        /// <summary>
        /// Inserts a new row in the database
        /// </summary>
        /// <param name="name">name for the plan</param>
        /// <param name="datetime">due date time for plan</param>
        /// <param name="timesPlanned">number of times task is planned</param>
        /// <param name="userId">id of user for which plan is created</param>
        /// <param name="outcome">Outcome of the plan</param>
        /// <param name="amount">amount to be commited for this plan, 0 if not committed with money</param>
        public void InsertRow(string name, DateTime datetime, int timesPlanned, long userId, string outcome, long amount = 0)
        {
            // query to fire
            string query = "INSERT INTO " + TBL_NAME + " (Name, DtDue, TimesPlanned, UserId, Outcome, DtLastAction {0} VALUES (@Name, @DtDue, @TimesPlanned, @UserId, @Outcome, @DtLastAction {1}";

            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@Name", name);
            sqlParams.Add("@DtDue", datetime);
            sqlParams.Add("@TimesPlanned", timesPlanned);
            sqlParams.Add("@Outcome", outcome);
            sqlParams.Add("@UserId", userId);
            sqlParams.Add("@DtLastAction", DateTime.UtcNow);

            // If we got amount too
            if (amount != 0)
            {
                // add it to query and params
                sqlParams.Add("@Amount", amount);
                query = string.Format(query, ",Amount)", ",@Amount)");
            }
            else
            {
                // else close the query
                query = string.Format(query, ")", ")");
            }

            // fire the query
            InsertUpdateRow(query, sqlParams);
        }

        /// <summary>
        /// Updates the outcome in database for a given plan id
        /// </summary>
        /// <param name="id">id of plan</param>
        /// <param name="updateTimesAchieved">if times achieved is to be updated as times planned</param>
        /// <param name="outcome">outcome to be updated with</param>
        /// <param name="existingExpectedOutcome">outcome expected before updatation</param>
        public int UpdateOutcome(long id, bool updateTimesAchieved, string outcome, string existingExpectedOutcome = null)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@Id", id);
            sqlParams.Add("@Outcome", outcome);
            sqlParams.Add("@DtLastAction", DateTime.UtcNow);

            // If we got epected outcome, set that too
            if (!string.IsNullOrEmpty(existingExpectedOutcome))
                sqlParams.Add("@ExistingOutcome", existingExpectedOutcome);

            // fire via base
            return InsertUpdateRow("UPDATE " + TBL_NAME +
                                   " SET Outcome = @Outcome " +
                                   " ,DtLastAction = @DtLastAction " +
                                   (updateTimesAchieved ? ", TimesAchieved = TimesPlanned" : string.Empty) + 
                                   " WHERE Id = @Id " + 
                                   (!string.IsNullOrEmpty(existingExpectedOutcome) ? " AND Outcome = @ExistingOutcome" : "") + 
                                   "", sqlParams);
        }

        /// <summary>
        /// Increments the number of times achieved field by 1 for a given plan id
        /// </summary>
        /// <param name="id">id of plan</param>
        public int IncrementTimesAchieved(long id, long userId)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@Id", id);
            sqlParams.Add("@DtLastAction", DateTime.UtcNow);
            sqlParams.Add("@UserId", userId);

            // fire via base
            return InsertUpdateRow("UPDATE " + TBL_NAME +
                                   " SET TimesAchieved = TimesAchieved + 1 " +
                                   " ,DtLastAction = @DtLastAction "         +
                                   " WHERE Id = @Id "       +
                                   " AND UserId = @UserId " +
                                   "", sqlParams);
        }
    }
}