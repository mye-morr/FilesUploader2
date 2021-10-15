using System;
using System.Collections.Generic;
using static FilesUploader.Constants.EventConstants;

namespace FilesUploader.DAO
{
    /// <summary>
    /// Programmatic representation of the physical table
    /// in database - TblEvents
    /// This table stores all events of different users which are 
    /// created using SMS Command
    /// </summary>
    public class TableEventsDAO : DAO
    {
        // Database Table column numbers
        public const int TBL_COL_ID          = 0;             // id
        public const int TBL_COL_USER_ID     = 1;             // UserId
        public const int TBL_COL_TYPE        = 2;             // type      
        public const int TBL_COL_DESC        = 3;             // desc
        public const int TBL_COL_APPROX_TIME = 4;             // approxTim
        public const int TBL_COL_CATEGORY    = 5;             // cat      
        public const int TBL_COL_DATE        = 6;             // dat
        public const int TBL_COL_TIME        = 7;             // tim
        public const int TBL_COL_AMOUNT      = 8;             // amount
        public const int TBL_COL_POINTS      = 9;             // points
        public const int TBL_MAX_COLS        = 10;

        // table name in database
        public const string TBL_NAME = "TblEvents";
        public const string TBL_FRIENDLY_NAME = "Events";

        // column name to number mapping
        private Dictionary<int, string> COL_NAMES 
            = new Dictionary<int, string>() {
                                                { TBL_COL_ID            , "id" },
                                                { TBL_COL_USER_ID       , "UserId" },
                                                { TBL_COL_DESC          , "descr" },
                                                { TBL_COL_APPROX_TIME   , "approxTim" },
                                                { TBL_COL_CATEGORY      , "cat" },
                                                { TBL_COL_DATE          , "dat" },
                                                { TBL_COL_TIME          , "tim" },
                                                { TBL_COL_TYPE          , "type" },
                                                { TBL_COL_AMOUNT        , "amount" },
                                                { TBL_COL_POINTS        , "points" },
                                            };


        /// <summary>
        /// Selects all events for given user
        /// </summary>
        /// <param name="userId">id of the user</param>
        /// <param name="start">date on which events are to be fetched</param>
        /// <returns></returns>
        public List<string[]> SelectAll(long userId, DateTime start)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USER_ID]  }", userId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_DATE] }", start.Date);

            return Select($"SELECT * FROM { TBL_NAME } WHERE { COL_NAMES[TBL_COL_DATE] } = @{ COL_NAMES[TBL_COL_DATE] } AND { COL_NAMES[TBL_COL_USER_ID]  } = @{ COL_NAMES[TBL_COL_USER_ID]  }", sqlParams);
        }

        /// <summary>
        /// Selects all events for given user with given desc
        /// </summary>
        /// <param name="userId">id of the user</param>
        /// <param name="start">date on which events are to be fetched</param>
        /// <param name="desc">Desc of event</param>
        /// <returns></returns>
        public List<string[]> SelectAll(long userId, DateTime start, string desc)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USER_ID]  }", userId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_DATE] }", start.Date);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_DESC] }", desc);

            return Select($" SELECT * FROM { TBL_NAME } " +
                          $" WHERE { COL_NAMES[TBL_COL_DATE] } = @{ COL_NAMES[TBL_COL_DATE] } " +
                          $" AND { COL_NAMES[TBL_COL_DESC]  } = @{ COL_NAMES[TBL_COL_DESC] } " +
                          $" AND { COL_NAMES[TBL_COL_USER_ID]  } = @{ COL_NAMES[TBL_COL_USER_ID] }", sqlParams);
        }

        /// <summary>
        /// Selects all events for given user
        /// </summary>
        /// <param name="userId">id of the user</param>
        /// <param name="start">date on which events are to be fetched</param>
        /// <param name="end">date till when events are to be fetched</param>
        /// <returns></returns>
        public List<string[]> SelectAll(long userId, DateTime start, DateTime end)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USER_ID]  }", userId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_DATE] }", start.Date);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_DATE] }_end", end.Date);

            return Select($"SELECT * FROM { TBL_NAME } WHERE { COL_NAMES[TBL_COL_DATE] } BETWEEN @{ COL_NAMES[TBL_COL_DATE] } AND @{ COL_NAMES[TBL_COL_DATE] }_end  AND { COL_NAMES[TBL_COL_USER_ID]  } = @{ COL_NAMES[TBL_COL_USER_ID]  }", sqlParams);
        }

        /// <summary>
        /// Selects all events for given user from start to end date, having amount or points not NULL
        /// </summary>
        /// <param name="userId">id of the user</param>
        /// <param name="start">date on which events are to be fetched</param>
        /// <param name="end">date till when events are to be fetched</param>
        /// <returns></returns>
        public List<string[]> SelectAllWithAmtOrPoints(long userId, DateTime start, DateTime end)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USER_ID]  }", userId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_DATE] }", start.Date);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_DATE] }_end", end.Date);

            return Select($" SELECT * FROM { TBL_NAME } " +
                          $" WHERE { COL_NAMES[TBL_COL_DATE] } " +
                          $" BETWEEN @{ COL_NAMES[TBL_COL_DATE] } AND @{ COL_NAMES[TBL_COL_DATE] }_end  " +
                          $" AND { COL_NAMES[TBL_COL_USER_ID]  } = @{ COL_NAMES[TBL_COL_USER_ID]  }" +
                          $" AND ({ COL_NAMES[TBL_COL_AMOUNT] } IS NOT NULL OR { COL_NAMES[TBL_COL_POINTS]  } IS NOT NULL) ", sqlParams);
        }

        /// <summary>
        /// Selects all events for given user having amount or points not NULL
        /// </summary>
        /// <param name="userId">id of the user</param>
        /// <returns></returns>
        public List<string[]> SelectAllWithAmtOrPoints(long userId)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USER_ID]  }", userId);

            return Select($" SELECT * FROM { TBL_NAME } " +
                          $" WHERE { COL_NAMES[TBL_COL_USER_ID]  } = @{ COL_NAMES[TBL_COL_USER_ID]  }" +
                          $" AND ({ COL_NAMES[TBL_COL_AMOUNT] } IS NOT NULL OR { COL_NAMES[TBL_COL_POINTS]  } IS NOT NULL) " +
                          $" ORDER BY { COL_NAMES[TBL_COL_DATE] } DESC, { COL_NAMES[TBL_COL_TIME] } DESC", sqlParams);
        }

        /// <summary>
        /// Selects all events for given user
        /// </summary>
        /// <param name="userId">id of the user</param>
        /// <param name="start">date on which events are to be fetched</param>
        /// <param name="end">date till when events are to be fetched</param>
        /// <returns></returns>
        public List<string[]> SelectAll(long userId, DateTime start, DateTime end, string desc)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USER_ID]  }", userId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_DATE] }", start.Date);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_DATE] }_end", end.Date);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_DESC] }", desc);

            return Select($" SELECT * FROM { TBL_NAME } " +
                          $" WHERE { COL_NAMES[TBL_COL_DATE] } BETWEEN @{ COL_NAMES[TBL_COL_DATE] } AND @{ COL_NAMES[TBL_COL_DATE] }_end " +
                          $" AND { COL_NAMES[TBL_COL_USER_ID]  } = @{ COL_NAMES[TBL_COL_USER_ID]  }" +
                          $" AND { COL_NAMES[TBL_COL_DESC]  } = @{ COL_NAMES[TBL_COL_DESC]  }", sqlParams);
        }

        /// <summary>
        /// Inserts an entry into the table
        /// </summary>
        /// <param name="userId">id of the user</param>
        /// <param name="description">description/name of the event</param>
        /// <param name="approxDuration">total duration for which event lasts</param>
        /// <param name="category">category of the event</param>
        /// <param name="date">date of event</param>
        /// <param name="time">time of event</param>
        public void Insert(long userId, string description, int approxDuration, string category, DateTime date, DateTime time)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_DESC]  }"          , description);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_APPROX_TIME]  }"   , approxDuration);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_CATEGORY]  }"      , category);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_DATE]  }"          , date.Date);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_TIME]  }"          , time.TimeOfDay);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USER_ID]  }"       , userId);

            InsertUpdateRow($"INSERT INTO { TBL_NAME } ([{ COL_NAMES[TBL_COL_DESC] }], { COL_NAMES[TBL_COL_APPROX_TIME] }, " +
                                        $"{ COL_NAMES[TBL_COL_CATEGORY] }, { COL_NAMES[TBL_COL_DATE] }, " +
                                        $"{ COL_NAMES[TBL_COL_TIME] }, { COL_NAMES[TBL_COL_USER_ID] }) " +
                              $"VALUES (@{ COL_NAMES[TBL_COL_DESC] }, @{ COL_NAMES[TBL_COL_APPROX_TIME] }, " +
                                        $"@{ COL_NAMES[TBL_COL_CATEGORY] }, @{ COL_NAMES[TBL_COL_DATE] }, " +
                                        $"@{ COL_NAMES[TBL_COL_TIME] }, @{ COL_NAMES[TBL_COL_USER_ID] })", sqlParams);
        }

        /// <summary>
        /// Inserts an entry into the table
        /// </summary>
        /// <param name="userId">id of the user</param>
        /// <param name="description">description/name of the event</param>
        /// <param name="eventType">type of event</param>
        /// <param name="amount">amount for the event</param>
        public void Insert(long userId, string description, EventTypes eventType, long amount)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_DESC]  }", description);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USER_ID]  }", userId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_TYPE]  }", eventType.ToString());
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_AMOUNT]  }", amount);

            InsertUpdateRow($"INSERT INTO { TBL_NAME } ([{ COL_NAMES[TBL_COL_DESC] }], { COL_NAMES[TBL_COL_TYPE] }, " +
                                        $"{ COL_NAMES[TBL_COL_AMOUNT] }, { COL_NAMES[TBL_COL_USER_ID] }) " +
                              $"VALUES (@{ COL_NAMES[TBL_COL_DESC] }, @{ COL_NAMES[TBL_COL_TYPE] }, " +
                                        $"@{ COL_NAMES[TBL_COL_AMOUNT] }, @{ COL_NAMES[TBL_COL_USER_ID] })", sqlParams);
        }

        /// <summary>
        /// Inserts an entry into the table
        /// </summary>
        /// <param name="userId">id of the user</param>
        /// <param name="description">description/name of the event</param>
        /// <param name="eventType">type of event</param>
        /// <param name="amount">amount for the event</param>
        public void Insert(long userId, string description, EventTypes eventType)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_DESC]  }", description);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USER_ID]  }", userId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_TYPE]  }", eventType.ToString());

            InsertUpdateRow($"INSERT INTO { TBL_NAME } ([{ COL_NAMES[TBL_COL_DESC] }], { COL_NAMES[TBL_COL_TYPE] }, " +
                                        $"{ COL_NAMES[TBL_COL_USER_ID] }) " +
                              $"VALUES (@{ COL_NAMES[TBL_COL_DESC] }, @{ COL_NAMES[TBL_COL_TYPE] }, " +
                                        $"@{ COL_NAMES[TBL_COL_USER_ID] })", sqlParams);
        }

        /// <summary>
        /// Inserts an entry into the table
        /// </summary>
        /// <param name="userId">id of the user</param>
        /// <param name="description">description/name of the event</param>
        /// <param name="eventType">type of event</param>
        /// <param name="points">points for the event</param>
        public void Insert(long userId, string description, EventTypes eventType, int points)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_DESC]  }", description);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USER_ID]  }", userId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_TYPE]  }", eventType.ToString());
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_POINTS]  }", points);

            InsertUpdateRow($"INSERT INTO { TBL_NAME } ([{ COL_NAMES[TBL_COL_DESC] }], { COL_NAMES[TBL_COL_TYPE] }, " +
                                        $"{ COL_NAMES[TBL_COL_POINTS] }, { COL_NAMES[TBL_COL_USER_ID] }) " +
                              $"VALUES (@{ COL_NAMES[TBL_COL_DESC] }, @{ COL_NAMES[TBL_COL_TYPE] }, " +
                                        $"@{ COL_NAMES[TBL_COL_POINTS] }, @{ COL_NAMES[TBL_COL_USER_ID] })", sqlParams);
        }

        /// <summary>
        /// Inserts an entry into the table
        /// </summary>
        /// <param name="userId">id of the user</param>
        /// <param name="description">description/name of the event</param>
        /// <param name="eventType">type of event</param>
        /// <param name="points">points for the event</param>
        /// <param name="category">category for the event</param>
        public void Insert(long userId, string description, EventTypes eventType, int points, string category)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_DESC]  }", description);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USER_ID]  }", userId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_TYPE]  }", eventType.ToString());
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_POINTS]  }", points);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_CATEGORY]  }", category);

            InsertUpdateRow($"INSERT INTO { TBL_NAME } ([{ COL_NAMES[TBL_COL_DESC] }], { COL_NAMES[TBL_COL_TYPE] }, " +
                                        $"{ COL_NAMES[TBL_COL_POINTS] }, { COL_NAMES[TBL_COL_USER_ID] }, { COL_NAMES[TBL_COL_CATEGORY] }) " +
                              $"VALUES (@{ COL_NAMES[TBL_COL_DESC] }, @{ COL_NAMES[TBL_COL_TYPE] }, " +
                                        $"@{ COL_NAMES[TBL_COL_POINTS] }, @{ COL_NAMES[TBL_COL_USER_ID] }, @{ COL_NAMES[TBL_COL_CATEGORY] })", sqlParams);
        }

        /// <summary>
        /// Updates an entry in the table
        /// </summary>
        /// <param name="userId">id of the user</param>
        /// <param name="eventId">id of event to be updated</param>
        /// <param name="description">description/name of the event</param>
        /// <param name="approxDuration">total duration for which event lasts</param>
        /// <param name="category">category of the event</param>
        /// <param name="date">date of event</param>
        /// <param name="time">time of event</param>
        public void Update(long userId, long eventId, string description, int approxDuration, string category, DateTime date, DateTime time)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_ID]  }", eventId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_DESC] }", description);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_APPROX_TIME] }", approxDuration);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_CATEGORY] }", category);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_DATE] }", date.Date);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_TIME] }", time.TimeOfDay);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USER_ID] }", userId);

            InsertUpdateRow($"UPDATE { TBL_NAME } " +
                $"SET [{ COL_NAMES[TBL_COL_DESC] }] = @{ COL_NAMES[TBL_COL_DESC] }, " +
                $"{ COL_NAMES[TBL_COL_APPROX_TIME] } = @{ COL_NAMES[TBL_COL_APPROX_TIME] }, " +
                $"{ COL_NAMES[TBL_COL_CATEGORY] } = @{ COL_NAMES[TBL_COL_CATEGORY] }, " +
                $"{ COL_NAMES[TBL_COL_DATE] } = @{ COL_NAMES[TBL_COL_DATE] }, " +
                $"{ COL_NAMES[TBL_COL_TIME] } = @{ COL_NAMES[TBL_COL_TIME] } " +
                $"WHERE { COL_NAMES[TBL_COL_ID] } = @{ COL_NAMES[TBL_COL_ID] } " +
                $"AND { COL_NAMES[TBL_COL_USER_ID] } = @{ COL_NAMES[TBL_COL_USER_ID] } ", sqlParams);
        }

        /// <summary>
        /// Deletes event from table
        /// </summary>
        /// <param name="userId">id of the user</param>
        /// <param name="eventId">id of event to be deleted</param>
        public void Delete(long userId, long eventId)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_ID]  }"     , eventId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USER_ID]  }", userId);

            // fire query
            InsertUpdateRow($"DELETE FROM { TBL_NAME } WHERE { COL_NAMES[TBL_COL_USER_ID] } = @{ COL_NAMES[TBL_COL_USER_ID] } AND { COL_NAMES[TBL_COL_ID] } = @{ COL_NAMES[TBL_COL_ID] }", sqlParams);
        }
    }
}