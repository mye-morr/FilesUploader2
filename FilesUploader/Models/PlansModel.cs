using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace FilesUploader.Models
{
    /// <summary>
    /// Plans model is just a collection of plans
    /// </summary>
    public class PlansModel
    {
        public List<Plan> Plans { set; get; }

        // Form fields to display for Plan creation
        public CreatePlan CreatePlan { get; set; }
    }
}