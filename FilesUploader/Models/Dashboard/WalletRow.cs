using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Models.Dashboard
{
    public class WalletRow
    {
        public string Desc { get; set; }
        public double Amount { get; set; }
        public long AmountCents { get; set; }
        public string DateTime { get; set; }
    }
}