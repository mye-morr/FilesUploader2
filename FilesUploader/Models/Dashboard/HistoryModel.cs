using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Models.Dashboard
{
    public class HistoryModel
    {
        public List<EventRow> EventsRows { get; set; } = new List<EventRow>();
    }
}