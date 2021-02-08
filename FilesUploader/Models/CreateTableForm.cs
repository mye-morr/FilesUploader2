using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace FilesUploader.Models
{
    public class CreateTableForm
    {
        [Display(Name = "Table Name")]
        [Required(ErrorMessage = "Please enter name of the new table.")]
        public string TableName { get; set; }

        // Schema rows
        public IList<UserTableSchemaCol> SchemaCols { get; set; }
    }
}