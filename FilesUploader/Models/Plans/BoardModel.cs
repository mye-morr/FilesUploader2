using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Models.Plans
{
    public class BoardModel
    {
        public string Username { get; set; }
        public List<AppealedPlan> AppealedPlans { get; set; } = new List<AppealedPlan>();
    }
}