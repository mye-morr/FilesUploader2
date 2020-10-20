using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace FilesUploader.Models
{
    public class BankAccountForm
    {
        [Display(Name = "Name")]
        [Required(ErrorMessage = "Please provide name.")]
        public string BankAccountName { get; set; }

        [Display(Name = "Account Number")]
        [Required(ErrorMessage = "Please provide account number")]
        public string BankAccountNumber { get; set; }

        [Display(Name = "Routing Number")]
        [Required(ErrorMessage = "Please provide routing number")]
        public string BankRoutingNumber { get; set; }

        [Display(Name = "Account Type")]
        [Required(ErrorMessage = "Please choose account type")]
        public BankAccountType AccountType { get; set; }
    }
}