using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using static FilesUploader.Constants.EventConstants;

namespace FilesUploader.Models.WebHook
{
    public class ScheduleOrEvent
    {
        public int Mins { get; set; }
        public string Category { get; set; }
        public double Amount { get; set; }
        public int Points { get; set; }
        public string Desc { get; set; }
        public EventTypes Type { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public bool HasAmount { get; set; }
    }
}