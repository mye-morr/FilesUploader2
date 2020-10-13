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
    }
}