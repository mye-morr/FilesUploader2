using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace FilesUploader.Models
{
    public class SettingsModel
    {
        // All bank accounts of user
        public List<BankAccount> BankAccounts { get; set; }

        [Display(Name = "Mobile Number")]
        [Required(ErrorMessage = "Please enter mobile number.")]
        public string MobileNumber { set; get; }

        [Display(Name = "Email")]
        [Required(ErrorMessage = "Please enter email address.")]
        public string Email { set; get; }

        // Form for verification of bank account
        public VerifyBankAccountForm VerifyBankAccountForm { get; set; }

        // Form for adding new bank account
        public BankAccountForm BankAccountForm { get; set; }

        [Display(Name = "Timezone")]
        [Required(ErrorMessage = "Please select one of the timezones.")]
        public string Timezone { set; get; }

        // Phone Numbers to custom table mapping 
        public List<PhoneNumberCustomTableModel> PhoneNumbersToCustomTable { get; set;}
    }
}