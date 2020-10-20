using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace FilesUploader.Models
{
    /// <summary>
    /// Forms for verify bank account
    /// </summary>
    public class VerifyBankAccountForm
    {
        [Display(Name = "Microdeposit 1")]
        [Required(ErrorMessage = "Please enter the amount received.")]
        public float Microdeposit1 { get; set; }

        [Display(Name = "Microdeposit 2")]
        [Required(ErrorMessage = "Please enter the amount received.")]
        public float Microdeposit2 { get; set; }

        public BankAccount BankAccount { get; set; }
    }
}