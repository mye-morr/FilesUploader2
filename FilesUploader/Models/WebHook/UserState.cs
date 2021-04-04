using FilesUploader.Models.Goals;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Models.WebHook
{
    public class UserState
    {
        public List<Goal> DailyGoals                                                        { get; set; }
        public List<Goal> WeeklyGoals                                                       { get; set; }
        public List<Penalty> Penalties                                                      { get; set; }
        public Dictionary<DateTime, int> MinutesLoggedDayWise                               { get; set; }
        public int MinutesLoggedWeekly                                                      { get; set; } = 0;
        public Dictionary<DateTime, Dictionary<string, int>> MinutesLoggedCategoryWiseDaily { get; set; }
        public Dictionary<string, int> MinutesLoggedCategoryWiseWeekly                      { get; set; }
        public int PointsLoggedInHabitsWeekly                                               { get; set; } = 0;
        public Dictionary<DateTime, int> PointsLoggedInHabitsDayWise                        { get; set; }
        public Dictionary<DateTime, Dictionary<string, int>> ErrandsLoggedDayWise           { get; set; }
        public Dictionary<string, int> ErrandsLoggedWeekly                                  { get; set; }
        public Dictionary<DateTime, bool> NoEvents                                          { get; set; } = new Dictionary<DateTime, bool>();
    }
}