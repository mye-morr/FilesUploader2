using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Models
{
    /// <summary>
    /// This model is used for add, rename and delete Schedule
    /// </summary>
    public class ScheduleEventModel
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string StartDateTime { get; set; }
        public int DurationHours { get; set; }
        public int DurationMins { get; set; }

        // should be one from the possible actions
        public string Action { get; set; }
    }
}