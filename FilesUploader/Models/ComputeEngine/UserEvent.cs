using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using static FilesUploader.Constants.EventConstants;

namespace FilesUploader.Models.ComputeEngine
{
    /// <summary>
    /// Specialized class of IUserEntry where entry targeted for TblEvent
    /// </summary>
    public class UserEvent: IUserEntry
    {
        // desc
        public string Description { get; set; }
        // approxTim
        public int ApproxTime { get; set; }
        // cat
        public string Category { get; set; }
        // dat
        public string Date { get; set; }
        // tim
        public string Time { get; set; }
        // date in user's timezone
        public DateTime DateTime { get; set; }
        // amount
        public long Amount { get; set; }
        // points
        public int Points { get; set; }
        // type
        public EventTypes Type { get; set; }

        // Type of object
        public EntryTypes ObjectType { get; set; } = EntryTypes.Event;
    }
}