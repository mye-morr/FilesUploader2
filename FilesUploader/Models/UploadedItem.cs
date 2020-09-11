using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using FilesUploader.Constants;
using FilesUploader.DAO;

namespace FilesUploader.Models
{
    /// <summary>
    /// This class represents the structure of each row which 
    /// is displayed on the web page
    /// </summary>
    public class UploadedItem
    {
        public long Id
        {
            get
            {
                // assume nothing
                long id = -1;
                // and if we have somthing
                if (DbRows != null && DbRows.Count > 0)
                {
                    // and get that.We are picking the last one
                    id = long.Parse(DbRows[DbRows.Count - 1][TableFilesDAO.TBL_COL_ID]);
                }

                // return what we have
                return id;
            }
        }
        public string Name 
        {
            get 
            {
                // assume nothing
                string name = string.Empty;
                // and if we have somthing
                if(DbRows != null && DbRows.Count > 0)
                {
                    // and get that. Since all names in DbRow would be same,
                    // we are picking the last one
                    name  = DbRows[DbRows.Count - 1][TableFilesDAO.TBL_COL_NAME];
                }

                // return what we have
                return name;
            }
        }
        public List<string> FilePaths 
        {
            get 
            {
                return DbRows.Select(item => item[TableFilesDAO.TBL_COL_FILE_NAME]).ToList();
            } 
        }
        public List<string> IconPaths {
            get
            {
                return DbRows.Select(item => item[TableFilesDAO.TBL_COL_FILE_ICON]).ToList();
            }
        }
        public List<string[]> DbRows { get; set; }
    }
}