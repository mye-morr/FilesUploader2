using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using static FilesUploader.Constants.EventConstants;

namespace FilesUploader.DAO
{
    /// <summary>
    /// Programmatic representation of the physical table
    /// in database - TblUnplannedEvents
    /// </summary>
    public class TableUnplannedEventsDAO : DAO
    {
        // Database Table column numbers
        public const int TBL_COL_ID         = 0;
        public const int TBL_COL_USER_ID    = 1;
        public const int TBL_COL_TYPE       = 2;
        public const int TBL_COL_DATETIME   = 3;
        public const int TBL_COL_DESCR      = 4;
        public const int TBL_COL_POINTS     = 5;
        public const int TBL_MAX_COLS       = 6;

        // table name in database
        public const string TBL_NAME = "TblUnplannedEvents";

        // column name to number mapping
        private Dictionary<int, string> COL_NAMES
            = new Dictionary<int, string>() {
                                                { TBL_COL_ID         , "id"         },
                                                { TBL_COL_USER_ID    , "userId"     },
                                                { TBL_COL_TYPE       , "type"       },
                                                { TBL_COL_DATETIME   , "datetime"   },
                                                { TBL_COL_DESCR      , "descr"      },
                                                { TBL_COL_POINTS     , "points"     }
                                            };

        /// <summary>
        /// Inserts a row in table
        /// </summary>
        /// <param name="userId">id of user creating event</param>
        /// <param name="eventType">type of event</param>
        /// <param name="desc">description of event</param>
        /// <param name="points">points for event</param>
        public void Insert(long userId, EventTypes eventType, string desc, int points)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_USER_ID] }", userId);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_TYPE] }", eventType.ToString());
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_DESCR] }", desc);
            sqlParams.Add($"@{ COL_NAMES[TBL_COL_POINTS] }", points);

            // invoke via base
            InsertUpdateRow($"  INSERT INTO { TBL_NAME } " +
                            $"  ([{ COL_NAMES[TBL_COL_USER_ID] }], [{ COL_NAMES[TBL_COL_TYPE] }], [{ COL_NAMES[TBL_COL_DATETIME] }], [{ COL_NAMES[TBL_COL_DESCR] }], [{ COL_NAMES[TBL_COL_POINTS] }]) " +
                            $"  VALUES" +
                            $"  (@{ COL_NAMES[TBL_COL_USER_ID] }, @{ COL_NAMES[TBL_COL_TYPE] }, GETUTCDATE(), @{ COL_NAMES[TBL_COL_DESCR] }, @{ COL_NAMES[TBL_COL_POINTS] })", sqlParams);
        }
    }
}