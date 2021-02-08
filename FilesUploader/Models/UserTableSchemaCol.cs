using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace FilesUploader.Models
{
    public class UserTableSchemaCol
    {
        public string Name { get; set; }

        public string DataType { get; set; }

        // Indicates if the field is NULLABLE or not
        public bool Optional { get; set; } = false;
    }
}