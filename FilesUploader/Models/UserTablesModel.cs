using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Models
{
    /// <summary>
    /// Representation of generic user tables
    /// which can vary on schema
    /// </summary>
    public class UserTablesModel
    {
        // Contains name of columns for this table
        public string[] ColumnNames { get; set; }

        // Data rows of this table
        public List<string[]> DataRows { get; set; }

        // Model table for create table
        public CreateTableForm CreateTableForm { get; set;}

        // PDF Form file for this table
        public HttpPostedFileBase FormFile { get; set; }

        // Excel Form file for this table
        public HttpPostedFileBase ExcelFile { get; set; }

        // Indicates whether form file upload functionality is to be enabled for this table or not
        // default is to enable for all custom tables
        public bool FormFileUpload { get; set; } = true;
    }
}