using FilesUploader.Constants;
using FilesUploader.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Utilities
{
    /// <summary>
    /// This is where the logic to retrieve data from DB 
    /// and building the Grid happens
    /// </summary>
    public class GridBuilder
    {
        // reference to database operations
        private DAO dao = null;

        // Constructor
        public GridBuilder(DAO dao)
        {
            this.dao = dao;
        }

        public List<UploadedItem> RetrieveData()
        {
            // Grid is simply a collection of rows
            List<UploadedItem> imageRows = null;

            // read from database
            List<string[]> dbRows = dao.Select("SELECT * FROM TblFiles ORDER BY Name, Id;");

            // if we got nay rows
            if (dbRows != null)
            {
                // Create a list of image rows which we will populate
                imageRows = new List<UploadedItem>();

                // and go over each row returned
                for (int rowInx = 0; rowInx < dbRows.Count; rowInx++)
                {
                    // Retrieve a row at this index
                    string[] dbRow = dbRows[rowInx];

                    // and this is where this retrieved row would be populated
                    UploadedItem imageRow = null;

                    // If the Name of picture we got in a row now, 
                    // is same has the one in the previous row
                    if (rowInx > 0 &&
                       (dbRows[rowInx][DbConstants.TBL_COL_NAME].Equals(dbRows[rowInx - 1][DbConstants.TBL_COL_NAME])))
                    {
                        // Get reference to the last stored row
                        imageRow = imageRows[imageRows.Count - 1];

                        // and add picture and thumb
                        imageRow.FilePaths.Add(dbRow[DbConstants.TBL_COL_FILE_NAME]);
                        imageRow.IconPaths.Add(dbRow[DbConstants.TBL_COL_FILE_ICON]);

                        // and also update the ID field
                        imageRow.Id = long.Parse(dbRow[DbConstants.TBL_COL_ID]);
                    }
                    else
                    {
                        // Create a a new row with relevant fields
                        imageRow = new UploadedItem()
                        {
                            Id = long.Parse(dbRow[DbConstants.TBL_COL_ID]),
                            Name = dbRow[DbConstants.TBL_COL_NAME],
                            FilePaths = new List<string>() { dbRow[DbConstants.TBL_COL_FILE_NAME] },
                            IconPaths = new List<string>() { dbRow[DbConstants.TBL_COL_FILE_ICON] },
                        };

                        // Add this row we populated just now to the list of rows
                        imageRows.Add(imageRow);
                    }
                }
            }

            // and finally return what we built
            return imageRows;
        }
    }
}