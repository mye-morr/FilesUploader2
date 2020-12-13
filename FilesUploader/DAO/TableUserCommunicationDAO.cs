using System;
using System.Collections.Generic;

namespace FilesUploader.DAO
{
    /// <summary>
    /// Programmatic representation of the physical table
    /// in database - TblUserCommunication
    /// This table stores all communication sent via email etc to different users
    /// </summary>
    public class TableUserCommunicationDAO : DAO
    {
        // Database Table column numbers
        public const int TBL_COL_ID = 0;                    // id
        public const int TBL_COL_USER_ID = 1;               // UserId
        public const int TBL_COL_DATE = 2;                  // date
        public const int TBL_COL_MODE = 3;                  // Mode
        public const int TBL_COL_TYPE = 4;                  // Type      
        public const int TBL_COL_TEXT = 5;                  // Text
        public const int TBL_MAX_COLS = 7;

        // table name in database
        public const string TBL_NAME = "TblUserCommunication";

        // column name to number mapping
        private Dictionary<int, string> COL_NAMES
            = new Dictionary<int, string>() {
                                                { TBL_COL_ID            , "id" },
                                                { TBL_COL_USER_ID       , "UserId" },
                                                { TBL_COL_DATE          , "date" },
                                                { TBL_COL_MODE          , "Mode" },
                                                { TBL_COL_TYPE          , "Type" },
                                                { TBL_COL_TEXT          , "Text" }
                                            };


        /// <summary>
        /// Selects a communication rows for given date
        /// </summary>
        /// <param name="date">date till when events are to be fetched</param>
        /// <param name="mode">mode of communication like Email</param>
        /// <param name="type">type of communication like DailySchedule</param>
        /// <returns></returns>
        public List<string[]> Select(DateTime date, string mode, string type)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_DATE] }", date.Date);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_MODE] }", mode);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_TYPE] }", type);

            return Select($"SELECT * FROM { TBL_NAME } WHERE [{ COL_NAMES[TBL_COL_DATE] }] = @{ COL_NAMES[TBL_COL_DATE] } " +
                                                     $"AND [{ COL_NAMES[TBL_COL_MODE] }] = @{ COL_NAMES[TBL_COL_MODE] } " +
                                                     $"AND [{ COL_NAMES[TBL_COL_TYPE] }] = @{ COL_NAMES[TBL_COL_TYPE] }", sqlParams);
        }

        /// <summary>
        /// Selects a communication rows for given userid 
        /// </summary>
        /// <param name="userId">date from which events are to be fetched</param>
        /// <param name="mode">mode of communication like Email</param>
        /// <param name="type">type of communication like DailySchedule</param>
        /// <returns></returns>
        public List<string[]> Select(long userId, string mode, string type)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USER_ID] }", userId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_MODE] }", mode);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_TYPE] }", type);

            return Select($"SELECT * FROM { TBL_NAME } WHERE { COL_NAMES[TBL_COL_USER_ID] } = @{ COL_NAMES[TBL_COL_USER_ID] } " +
                                                     $"AND [{ COL_NAMES[TBL_COL_MODE] }] = @{ COL_NAMES[TBL_COL_MODE] } " +
                                                     $"AND [{ COL_NAMES[TBL_COL_TYPE] }] = @{ COL_NAMES[TBL_COL_TYPE] } ", sqlParams);
        }

        /// <summary>
        /// Inserts a communication row for given userid on given date
        /// </summary>
        /// <param name="userId">date from which events are to be fetched</param>
        /// <param name="date">date till when events are to be fetched</param>
        /// <param name="text">text which was sent in communication</param>
        /// <param name="mode">mode of communication like Email</param>
        /// <param name="type">type of communication like DailySchedule</param>
        public void Insert(long userId, DateTime date, string text, string mode, string type)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_DATE] }", date.Date);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USER_ID] }", userId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_MODE] }", mode);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_TYPE] }", type);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_TEXT] }", text);

            InsertUpdateRow($"INSERT INTO { TBL_NAME } ([{ COL_NAMES[TBL_COL_DATE] }], { COL_NAMES[TBL_COL_USER_ID] }, " +
                                        $" [{ COL_NAMES[TBL_COL_MODE] }], [{ COL_NAMES[TBL_COL_TYPE] }], " +
                                        $" [{ COL_NAMES[TBL_COL_TEXT] }]) " +
                              $"VALUES (@{ COL_NAMES[TBL_COL_DATE] }, @{ COL_NAMES[TBL_COL_USER_ID] }, " +
                                        $"@{ COL_NAMES[TBL_COL_MODE] }, @{ COL_NAMES[TBL_COL_TYPE] }, " +
                                        $"@{ COL_NAMES[TBL_COL_TEXT] })", sqlParams);
        }

        /// <summary>
        /// Updates a communication row for given userid on given date
        /// </summary>
        /// <param name="userId">date from which events are to be fetched</param>
        /// <param name="date">date till when events are to be fetched</param>
        /// <param name="text">text which was sent in communication</param>
        /// <param name="mode">mode of communication like Email</param>
        /// <param name="type">type of communication like DailySchedule</param>
        public void Update(long userId, DateTime date, string text, string mode, string type)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_DATE] }", date.Date);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USER_ID] }", userId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_MODE] }", mode);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_TYPE] }", type);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_TEXT] }", text);

            InsertUpdateRow($"UPDATE { TBL_NAME } SET [{ COL_NAMES[TBL_COL_DATE] }] =  @{ COL_NAMES[TBL_COL_DATE] }" +
                                        $" , [{ COL_NAMES[TBL_COL_TEXT] }] =  @{ COL_NAMES[TBL_COL_TEXT] } " +
                            $" WHERE { COL_NAMES[TBL_COL_USER_ID] } =  @{ COL_NAMES[TBL_COL_USER_ID] } " +
                            $" AND   [{ COL_NAMES[TBL_COL_MODE] }] = @{ COL_NAMES[TBL_COL_MODE] }" +
                            $" AND   [{ COL_NAMES[TBL_COL_TYPE] }] = @{ COL_NAMES[TBL_COL_TYPE] }", sqlParams);
        }

        /// <summary>
        /// Inserts or Updates a row in a table
        /// </summary>
        /// <param name="userId">date from which events are to be fetched</param>
        /// <param name="date">date till when events are to be fetched</param>
        /// <param name="text">text which was sent in communication</param>
        /// <param name="mode">mode of communication like Email</param>
        /// <param name="type">type of communication like DailySchedule</param>
        public void InsertOrUpdate(long userId, DateTime date, string text, string mode, string type)
        {
            // if we could not find a record
            if (Select(userId, mode, type) == null)
            {
                // insert it
                Insert(userId, date, text, mode, type);
            }
            else
            {
                // Update it
                Update(userId, date, text, mode, type);
            }
        }
    }
}