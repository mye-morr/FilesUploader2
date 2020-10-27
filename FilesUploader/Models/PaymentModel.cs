using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Models
{
    /// <summary>
    /// Representation of the items which are needed
    /// for any payment to be made
    /// </summary>
    public class PaymentModel
    {
        public string PaymentType { get; set; }
        public float PaymentAmount { get; set; }
        public string PaymentDescription { get; set; }
    }
}