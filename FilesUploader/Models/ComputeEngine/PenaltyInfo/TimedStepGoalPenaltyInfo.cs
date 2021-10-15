using FilesUploader.Utilities.JsonConverters;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Models.ComputeEngine.PenaltyInfo
{
    /// <summary>
    /// Information outputted by the Compute engine for a step based goal 
    /// with date/time deadline
    /// </summary>
    public class TimedStepGoalPenaltyInfo: ITimedGoalPenaltyInfo, IStepGoalPenaltyInfo
    {
        #region CTOR
        public TimedStepGoalPenaltyInfo()
        {
            EntriesConsidered = new List<IUserEntry>();
            Type = PenaltyInfoTypes.TimedStepGoal;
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

        // deadline as set in goal
        public DateTime GoalDeadline { get; set; }

        // date/time when goal was actually completed
        // i.e. Deadline of the last event SMS for this goal
        public DateTime? ActualDeadline { get; set; }

        // min steps as set in goal
        public int GoalMinSteps { get; set; }
        // steps actually achieved
        public int ActualSteps { get; set; }

        // Type of the penalty
        public PenaltyInfoTypes Type { get; set; }

        public override string ToString() { return Reason; }
    }
}