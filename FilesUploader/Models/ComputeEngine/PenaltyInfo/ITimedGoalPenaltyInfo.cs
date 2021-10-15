using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Models.ComputeEngine.PenaltyInfo
{
    // Information outputted by the Compute engine for a time based goal
    public interface ITimedGoalPenaltyInfo: IPenaltyInfo
    {
        // deadline as set in goal
        DateTime GoalDeadline { get; set; }

        // date/time when goal was actually completed
        DateTime? ActualDeadline { get; set; }
    }
}