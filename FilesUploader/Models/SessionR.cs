using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using static FilesUploader.Constants.EventConstants;

namespace FilesUploader.Models
{
    /// <summary>
    /// Represents a class that is remote to this application
    /// </summary>
    public class SessionR
    {
        public long         id      { get; set; }         // Not serialized but used for database purposes
        public DateTime     start   { get; set; }         // Start date time of event
        public string       name    { get; set; }         // Name of the session
        public int          dur     { get; set; }         // Total time / Duration of the session
        public List<Int32> nxstep   { get; set; }         // Array of integer minute offsets storing sub task completion time
        public List<TreadR> tread   { get; set; }        // Currently Unknown
        public long         amt     { get; set; }        // Amount set by user (optional)
        public long         pts     { get; set; }        // Points set by user (optional)
        public EventTypes   type    { get; set; }        // Type of session - ChillPill, PhoneAway, InternetMonitor, Session, Habit, Impulse, Lost
    }

    public class TreadR
    {
        public int      min_offset  { get; set; }
        public int      dur         { get; set; }
        public String   a1          { get; set; }
        public int      a1_num      { get; set; }
        public String   a2          { get; set; }
        public int      a2_num      { get; set; }
        public String   a3          { get; set; }
        public int      a3_num      { get; set; }
        public String   a4          { get; set; }
        public int      a4_num      { get; set; }
        public String   a5          { get; set; }
        public int      a5_num      { get; set; }
    }
}