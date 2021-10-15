using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Models.ComputeEngine.PenaltyInfo
{
    public interface IStepGoalPenaltyInfo: IPenaltyInfo
    {
        // min steps as set in goal
        int GoalMinSteps { get; set; }
        // steps actually achieved
        int ActualSteps { get; set; }
    }
}