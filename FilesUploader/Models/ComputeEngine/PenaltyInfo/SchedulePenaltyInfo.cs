using FilesUploader.Utilities.JsonConverters;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Models.ComputeEngine.PenaltyInfo
{
    // Information outputted by the Compute engine for a schedule based goal
    public class SchedulePenaltyInfo: IPenaltyInfo
    {
        #region CTOR
        public SchedulePenaltyInfo()
        {
            EntriesConsidered = new List<IUserEntry>();
            Type = PenaltyInfoTypes.Schedule;
        }
        #endregion

        // penalty amount as set in goal
        public long Amount { get; set; }

        // text for why was penalty charged
        public string Reason { get; set; }

        // which enteries were considered when computing goal penalty
        // these will be either from TblEvent or TblSchedule
        [JsonConverter(typeof(EntryTypesListConverter))]
        public List<IUserEntry> EntriesConsidered { get; set; }

        // mins as set in goal
        public int TotalMinutesInGoal { get; set; }

        // total mins achieved
        public int TotalMinutesAchieved { get; set; }

        // Type of the penalty
        public PenaltyInfoTypes Type { get; set; } = PenaltyInfoTypes.Schedule;

        public override string ToString() { return Reason; }
    }
}