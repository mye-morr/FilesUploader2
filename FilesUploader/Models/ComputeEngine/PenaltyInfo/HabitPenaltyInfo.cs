using FilesUploader.Utilities.JsonConverters;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Models.ComputeEngine.PenaltyInfo
{
    /// <summary>
    /// Information outputted by the Compute engine for a Habit based goal
    /// </summary>
    public class HabitPenaltyInfo: IPenaltyInfo
    {
        #region CTOR
        public HabitPenaltyInfo()
        {
            EntriesConsidered = new List<IUserEntry>();
            Type = PenaltyInfoTypes.Habit;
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

        // points as set in goal
        public int TotalPointsInGoal { get; set; }

        // total points achieved
        public int TotalPointsAchieved { get; set; }

        // Type of the penalty
        public PenaltyInfoTypes Type { get; set; }

        public override string ToString() { return Reason; }
    }
}