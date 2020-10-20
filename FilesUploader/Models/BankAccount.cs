using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Models
{
    /// <summary>
    /// Fields that we store / display for bank account
    /// </summary>
    public class BankAccount
    {
        public string BankName { set; get; }
        public string BankAccountName { set; get; }
        public string BankAccountLast4 { set; get; }
        public string BankAccountToken { set; get; }
        public string BankVerificationStatus { set; get; }
    }
}