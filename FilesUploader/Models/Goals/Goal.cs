using FilesUploader.Constants;
using FilesUploader.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Models.Goals
{
    public class Goal
    {
        public long Id                  { get; set; }
        public GoalTypes Type           { get; set; }
        public GoalCategories Category  { get; set; }
        public string Date              { get; set; }
        public DateTime Dt              { 
            get
            {
                return DateTimeUtilities.FromString(Date, DateTimeConstants.MM_DD_YY_2);
            }
        }
        public int Duration             { get; set; }
        public int MaxDuration          { get; set; } = 0;
        public GoalUnits Unit           { get; set; }
        public string Info              { get; set; }
        public double Penalty           { get; set; }
        public double StepReward        { get; set; } = -1;
        public DateTime InsertDtTime    { get; set; }
    }
}