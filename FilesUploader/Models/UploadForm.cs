using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace FilesUploader.Models
{
    public class UploadForm
    {
        [Display(Name = "Name")]
        [Required(ErrorMessage = "Please enter name.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Please select file(s).")]
        [Display(Name = "Files")]
        public HttpPostedFileBase[] files { get; set; }

        [Display(Name = "Topic")]
        [Required(ErrorMessage = "Please provide topic name.")]
        public string Topic { get; set; }
    }
}