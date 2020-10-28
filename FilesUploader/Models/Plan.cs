using FilesUploader.Constants;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace FilesUploader.Models
{
    /// <summary>
    /// This class represents the structure of each row which 
    /// is displayed on the Plans web page
    /// </summary>
    public class Plan
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public DateTime DtDue { get; set; }
        public float Amount { get; set; }
        public int NumTimesPlanned { get; set; }
        public int NumTimesAchieved { get; set; }
        public string Outcome { get; set; }
        public bool IsCharged { get; set; } = false;
        public string ChargeStatus { get; set; }
        public string ChargeDescription { get; set; }
        public string ChargedBank { get; set; }
        public string ChargeId { get; set; }
    }
}