using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Constants
{
    public class EventConstants
    {
        public enum EventTypes
        {
            Unplanned,
            Planned,
            Session,
            Timed,
            ChillPillSession,
            PhoneAwaySession,
            InternetMonitorSession,
            Habit,
            Impulse,
            Lost
        }
    }
}