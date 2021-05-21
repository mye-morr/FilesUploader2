using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using static FilesUploader.Constants.EventConstants;

namespace FilesUploader.Models.Dashboard
{
    public class EventRow
    {
        public string Desc { get; set; }
        public EventTypes Type { get; set; }
        public DateTime Date { get; set; }
    }

    public class ScheduleEventRow : EventRow
    {
        public int Time { get; set; }
        public string Category { get; set; }
    }

    public class PointsEventRow : EventRow
    {
        public int Points { get; set; }
    }

    public class AmountEventRow : EventRow
    {
        public double Amount { get; set; }
    }
}