using FilesUploader.Constants;
using FilesUploader.DAO;
using FilesUploader.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;

namespace FilesUploader.Utilities
{
    /// <summary>
    /// This is where the logic to retrieve data from DB 
    /// and building the Grid happens for Plans
    /// </summary>
    public class PlansGridBuilder
    {
        // Reference to our DAOs
        TablePlansDAO tablePlansDAO = null;
        /// <summary>
        /// Just a constructor
        /// </summary>
        public PlansGridBuilder(TablePlansDAO tablePlansDAO)
        {
            this.tablePlansDAO = tablePlansDAO;
        }

        /// <summary>
        /// Builds a Plan in Tabular Form containing below columns
        /// Id, Name, DtDue
        /// These columns are stored in Plan Object
        /// </summary>
        /// <returns>Collection of Plan Objects</returns>
        public List<Plan> RetrieveData(long userId)
        {
            List<Plan> plans = new List<Plan>();

            // read from database
            List<string[]> dbRows = tablePlansDAO.SelectAll(userId);

            // if we got any rows
            if (dbRows != null)
            {
                // Create a list of plan rows which we will populate
                plans = new List<Plan>();

                // and go over each row returned
                for (int rowInx = 0; rowInx < dbRows.Count; rowInx++)
                {
                    // Retrieve a row at this index
                    string[] dbRow = dbRows[rowInx];

                    // and build a plan object
                    Plan plan = new Plan()
                    {
                        Id = Int64.Parse(dbRow[TablePlansDAO.TBL_COL_ID]),
                        Name = dbRow[TablePlansDAO.TBL_COL_NAME],
                        DtDue = DateTime.ParseExact(dbRow[TablePlansDAO.TBL_COL_DT_DUE], GeneralConstants.DATE_FORMAT, CultureInfo.InvariantCulture)
                    };

                    // and add to our list
                    plans.Add(plan);
                }
            }
            // return what we built
            return plans;
        }
    }
}