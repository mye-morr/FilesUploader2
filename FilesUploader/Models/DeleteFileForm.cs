using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace FilesUploader.Models
{
    public class DeleteFileForm
    {
        [Required]
        public string ExistingFilePath { get; set; }
    }
}