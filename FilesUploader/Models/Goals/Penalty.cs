using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Models.Goals
{
    public class Penalty
    {
        #region public string PenaltyTypeStr 
        public string PenaltyTypeStr 
        { 
            get
            {
                switch(PenaltyType)
                {
                    case PenaltyTypes.LessThanFiveEventsLogged: return Strings.LessThanFiveEventsLogged;
                    case PenaltyTypes.NoPointsLogged: return Strings.NoPointsLogged;
                    case PenaltyTypes.NoSchedule: return Strings.NoSchedule;
                    case PenaltyTypes.NoWeeklyGoals: return Strings.NoWeeklyGoals;
                    case PenaltyTypes.GoalsNotViewed: return Strings.GoalsNotViewed;
                    default: throw new Exception(Strings.InvalidPenaltyType);
                }
            } 
        }
        #endregion

        public long Id { get; set; }
        public PenaltyTypes PenaltyType { get; set; }
        public double Amount { get; set; }
        public string AmountStr { get => String.Format("{0:0.00}", Amount); }
    }
}