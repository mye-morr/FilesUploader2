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
        public DateTime Date            { get; set; }
        public int Duration             { get; set; }
        public GoalUnits Unit           { get; set; }
        public string Info              { get; set; }
        public double Penalty           { get; set; }
    }
}