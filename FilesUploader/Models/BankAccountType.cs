using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Models
{
    /// <summary>
    /// Type of bank account as required
    /// by Stripe
    /// </summary>
    public enum BankAccountType
    {
        Individual,
        Company
    }
}