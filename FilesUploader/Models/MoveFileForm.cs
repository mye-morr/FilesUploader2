using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace FilesUploader.Models
{
    public class MoveFileForm
    {
        [Display(Name = "Name")]
        [Required(ErrorMessage = "Please enter name.")]
        public string Name { get; set; }

        [Required]
        public string ExistingFilePath { get; set; }
    }
}