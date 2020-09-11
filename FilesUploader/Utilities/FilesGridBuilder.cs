using FilesUploader.Constants;
using FilesUploader.DAO;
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
    public class FilesGridBuilder
    {
        // reference to database operations
        private TableFilesDAO tableFilesDAO = null;

        // Constructor
        public FilesGridBuilder(TableFilesDAO dao)
        {
            this.tableFilesDAO = dao;
        }

        public List<UploadedItem> RetrieveData(long userId, string topic)
        {
            // Grid is simply a collection of rows
            List<UploadedItem> filesRows = null;

            // read from database
            List<string[]> dbRows = tableFilesDAO.SelectAll(userId ,topic);

            // if we got nay rows
            if (dbRows != null)
            {
                // Create a list of file rows which we will populate
                filesRows = new List<UploadedItem>();

                // and go over each row returned
                for (int rowInx = 0; rowInx < dbRows.Count; rowInx++)
                {
                    // Retrieve a row at this index
                    string[] dbRow = dbRows[rowInx];

                    // and this is where this retrieved row would be populated
                    UploadedItem fileRow = null;

                    // If the Name against file we got in a row now, 
                    // is same has the one in the previous row
                    if (rowInx > 0 &&
                       (dbRows[rowInx][TableFilesDAO.TBL_COL_NAME].Equals(dbRows[rowInx - 1][TableFilesDAO.TBL_COL_NAME])))
                    {
                        // Get reference to the last stored row
                        fileRow = filesRows[filesRows.Count - 1];

                        // just store dbRow in the Uploaded Item
                        fileRow.DbRows.Add(dbRow);
                    }
                    else
                    {
                        // Create a a new row with relevant fields
                        fileRow = new UploadedItem()
                        {
                            // just store dbRow in the Uploaded Item
                            DbRows = new List<string[]>() { dbRow }
                        };

                        // Add this row we populated just now to the list of rows
                        filesRows.Add(fileRow);
                    }
                }
            }

            // and finally return what we built
            return filesRows;
        }
    }
}