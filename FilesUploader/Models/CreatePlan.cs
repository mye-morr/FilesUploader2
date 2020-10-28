using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace FilesUploader.Models
{
    public class CreatePlan
    {
        [Display(Name = "Name")]
        [Required(ErrorMessage = "Please enter name.")]
        public string Name { get; set; }

        [Display(Name = "Date Due")]
        [Required(ErrorMessage = "Please enter date due.")]
        public string DtDue { get; set; }

        [Display(Name = "Number of Times")]
        public int NumTimes { get; set; } = 1;

        [Display(Name = "Amount")]
        [Required(ErrorMessage = "Please enter amount.")]
        public float Amount { get; set; }
    }
}