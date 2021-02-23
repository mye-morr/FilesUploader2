using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Models.Plans
{
    public class AppealedPlan
    {
        public string Name { get; set; }
        public string FailureReason { get; set; }
        public long PlanId { get; set; }
        public DateTime DateDueUtc { get; set; }
        public string DateDueUserTimezone { get; set; }
        public long OverseerId { get; set; }
        public long AppealId { get; set; }
        public string Status { get; set; }
    }
}