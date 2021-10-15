using System;

namespace FilesUploader.Models.ComputeEngine
{
    /// <summary>
    /// Specialized class of IUserEntry where entry targeted for TblSchedule
    /// </summary>
    public class UserSchedule: IUserEntry
    {
        #region CTOR
        public UserSchedule()
        {
            ObjectType = EntryTypes.Schedule;
        }
        #endregion

        // id of schedule
        public long Id { get; set; }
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

        // Type of object
        public EntryTypes ObjectType { get; set; }
    }
}