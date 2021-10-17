using FilesUploader.Models.ComputeEngine;
using FilesUploader.Models.ComputeEngine.PenaltyInfo;
using FilesUploader.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using FilesUploader.Models.Goals;
using FilesUploader.Utilities;
using FilesUploader.Constants;

namespace FilesUploader.Handlers
{
    public class ComputeEngineHandler
    {
        private readonly TableUserTimezoneDAO tableUserTimezoneDAO;
        private readonly TableUsersStateDAO tableUsersStateDAO;
        private readonly TablePenaltiesDAO tablePenaltiesDAO;
        private readonly TableGoalsMetaDAO tableGoalsMetaDAO;

        #region CTOR
        public ComputeEngineHandler(TableUserTimezoneDAO tableUserTimezoneDAO, 
                                    TableUsersStateDAO tableUsersStateDAO,
                                    TablePenaltiesDAO tablePenaltiesDAO,
                                    TableGoalsMetaDAO tableGoalsMetaDAO)
        {
            this.tableUserTimezoneDAO = tableUserTimezoneDAO;
            this.tableUsersStateDAO = tableUsersStateDAO;
            this.tablePenaltiesDAO = tablePenaltiesDAO;
            this.tableGoalsMetaDAO = tableGoalsMetaDAO;
        }
        #endregion

        #region private long GetPenalty(long userId, PenaltyTypes penaltyType)
        /// <summary>
        /// Gets the penalty amount for the given user and given penalty
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="penaltyType"></param>
        /// <returns></returns>
        private long GetPenalty(long userId, PenaltyTypes penaltyType)
        {
            long penaltyAmt = 0;

            // get all general penalties
            var penaltyRow = tablePenaltiesDAO.Select(userId, penaltyType);

            // if penalty is defined
            if (penaltyRow != null)
                penaltyAmt = Utils.ToLong(penaltyRow[TablePenaltiesDAO.TBL_COL_AMOUNT]);

            return penaltyAmt;
        }
        #endregion

        #region private Dictionary<PenaltyTypes, long> GetGeneralPenalties(long userId)
        /// <summary>
        /// Gets general penalties amount for the given user
        /// </summary>
        /// <param name="userId">Id of the user whose general penalty amounts are to be retrieved</param>
        /// <returns></returns>
        private Dictionary<PenaltyTypes, long> GetGeneralPenalties(long userId)
        {
            Dictionary<PenaltyTypes, long> penaltyAmounts = new Dictionary<PenaltyTypes, long>();
            penaltyAmounts.Add(PenaltyTypes.GoalsNotViewed, GetPenalty(userId, PenaltyTypes.GoalsNotViewed));
            penaltyAmounts.Add(PenaltyTypes.LessThanFiveEventsLogged, GetPenalty(userId, PenaltyTypes.LessThanFiveEventsLogged));
            penaltyAmounts.Add(PenaltyTypes.NoPointsLogged, GetPenalty(userId, PenaltyTypes.NoPointsLogged));
            penaltyAmounts.Add(PenaltyTypes.NoSchedule, GetPenalty(userId, PenaltyTypes.NoSchedule));
            penaltyAmounts.Add(PenaltyTypes.NoWeeklyGoals, GetPenalty(userId, PenaltyTypes.NoWeeklyGoals));
            return penaltyAmounts;
        }
        #endregion

        #region private List<IPenaltyInfo> ComputeGeneralPenalties(entriesLogged, pointsLogged, goalsViewedMeta, penaltyAmounts)
        /// <summary>
        /// Computes the general penalty information based on the given inputs
        /// </summary>
        /// <param name="entriesLogged">entries logged by the user on the a particular day</param>
        /// <param name="pointsLogged">total points logged as per the entries</param>
        /// <param name="goalsViewedMeta">meta information indicating is user viewed the goals page on this day</param>
        /// <param name="dateYesterday">date of the yesterday</param>
        /// <param name="penaltyAmounts">information about penalty to be charged for different penalty types</param>
        private List<IPenaltyInfo> ComputeGeneralPenalties(List<IUserEntry> entriesLogged, int pointsLogged,
                                            List<string[]> goalsViewedMeta,
                                            DateTime dateYesterday, Dictionary<PenaltyTypes, long> penaltyAmounts)
        {
            // placeholder for penalties
            List<IPenaltyInfo> generalPenalties = new List<IPenaltyInfo>();

            // ------------------------------------------
            // 1 - Penalty for Goals not viewed
            // ------------------------------------------
            var penalty = ComputePenaltyForGoalsNotViewed(penaltyAmounts[PenaltyTypes.GoalsNotViewed],
                                                          dateYesterday, goalsViewedMeta);
            if (penalty != null)
                generalPenalties.Add(penalty);

            // ------------------------------------------
            // 2 - Penalty for less then 5 events logged
            // ------------------------------------------
            penalty = ComputePenaltyForLessEventsLogged(penaltyAmounts[PenaltyTypes.LessThanFiveEventsLogged],
                                                        dateYesterday, entriesLogged);
            if (penalty != null)
                generalPenalties.Add(penalty);

            // ------------------------------------------
            // 3 - Penalty for No Points logged
            // ------------------------------------------
            penalty = ComputePenaltyNoPointsLogged(penaltyAmounts[PenaltyTypes.NoPointsLogged],
                                                   dateYesterday, pointsLogged);
            if (penalty != null)
                generalPenalties.Add(penalty);

            // ------------------------------------------
            // 4 - Penalty for No Schedule
            // ------------------------------------------
            penalty = ComputePenaltyForNoSchedule(penaltyAmounts[PenaltyTypes.NoSchedule],
                                                   dateYesterday, entriesLogged);
            if (penalty != null)
                generalPenalties.Add(penalty);

            return generalPenalties;
        }
        #endregion

        #region public List<IPenaltyInfo> ComputeGeneralPenalties(userId, dateYesterday, entriesLogged, pointsLogged)
        /// <summary>
        /// Computes general penalties for given inputs
        /// Wrapper of overloaded ComputeGeneralPenalties
        /// </summary>
        /// <param name="userId">Id of the user whose general penalties are to be calculated</param>
        /// <param name="dateYesterday">date of the yesterday</param>
        /// <param name="entriesLogged">entries logged by the user on the a particular day</param>
        /// <param name="pointsLogged">total points logged as per the entries</param>
        /// <returns></returns>
        public List<IPenaltyInfo> ComputeGeneralPenalties(long userId, DateTime dateYesterday,
                                                          List<IUserEntry> entriesLogged, int pointsLogged)
        {
            // get meta info if the user viewed his/her goals yesterday
            var goalsViewedMeta = tableGoalsMetaDAO.SelectByUserIdDate(userId, dateYesterday);

            // Compute general penalties
            return ComputeGeneralPenalties(entriesLogged,
                                           pointsLogged, 
                                           goalsViewedMeta, 
                                           dateYesterday,
                                           GetGeneralPenalties(userId));

        }
        #endregion

        //
        // Individual Penalty Computations
        //

        #region public IPenaltyInfo ComputePenaltyForGoalsNotViewed(penaltyAmt, dateYesterday, goalsViewedMeta)
        public IPenaltyInfo ComputePenaltyForGoalsNotViewed(long penaltyAmt, DateTime dateYesterday, List<string[]> goalsViewedMeta)
        {
            // placeholder for penalty to be charged
            var generalPenaltyInfo = (IPenaltyInfo)null;

            // compute penalty
            if (goalsViewedMeta == null && penaltyAmt > 0)
            {
                generalPenaltyInfo = new GeneralPenaltyInfo();
                generalPenaltyInfo.Amount = penaltyAmt;
                generalPenaltyInfo.Reason = String.Format(Strings.PenaltyReasonGoalsNotViewed,
                                                            Utils.ToDollar(generalPenaltyInfo.Amount),
                                                            DateTimeUtilities.ToDate(dateYesterday.Date));
            }

            return generalPenaltyInfo;
        }
        #endregion

        #region public IPenaltyInfo ComputePenaltyForNoSchedule(penaltyAmt, dateYesterdat, entriesLogged)
        public IPenaltyInfo ComputePenaltyForNoSchedule(long penaltyAmt, DateTime dateYesterday, List<IUserEntry> entriesLogged)
        {
            // placeholder for penalty to be charged
            var generalPenaltyInfo = (IPenaltyInfo)null;

            // assume no schedule logged
            bool noSchedule = true;

            // if any entries are logged
            if (entriesLogged != null && entriesLogged.Count > 0)
            {
                int totalScheduleEntries = 0;
                // loop and find count of schedule entries
                foreach (var entry in entriesLogged)
                    if (entry is UserSchedule)
                        totalScheduleEntries++;

                // and if we find schedule entries
                if (totalScheduleEntries > 0)
                    // set flag to false
                    noSchedule = false;
            }

            // if no schedule is found
            if (noSchedule && penaltyAmt > 0)
            {
                generalPenaltyInfo = new GeneralPenaltyInfo();
                generalPenaltyInfo.Amount = penaltyAmt;
                generalPenaltyInfo.Reason = String.Format(Strings.PenaltyReasonNoSchedule,
                                                            Utils.ToDollar(generalPenaltyInfo.Amount),
                                                            DateTimeUtilities.ToDate(dateYesterday.Date));
            }

            return generalPenaltyInfo;
        }
        #endregion

        #region public IPenaltyInfo ComputePenaltyForLessEventsLogged(penaltyAmt, dateYesterday, entriesLogged)
        public IPenaltyInfo ComputePenaltyForLessEventsLogged(long penaltyAmount, DateTime dateYesterday, 
                                                              List<IUserEntry> entriesLogged)
        {
            // placeholder for penalty to be charged
            var generalPenaltyInfo = (IPenaltyInfo)null;

            // assume less entries are logged
            bool lessThanFiveEntriesLogged = true;

            // placholder to put enteries we considered in this penalty
            List<IUserEntry> entriesConsidered = null;

            // if more than five entries are logged
            if (entriesLogged != null && entriesLogged.Count > 5)
            {
                int totalEventEntries = 0;
                // loop and find count of event entries
                foreach (var entry in entriesLogged)
                    if (entry is UserEvent)
                    {
                        // create list if not already done so
                        if (entriesConsidered == null) entriesConsidered = new List<IUserEntry>();
                        
                        totalEventEntries++;
                        entriesConsidered.Add(entry);
                    }

                // and if we find more than five
                if (totalEventEntries >= 5)
                    // set flag to false
                    lessThanFiveEntriesLogged = false;
            }

            // if less than 5 entries are logged
            if(lessThanFiveEntriesLogged && penaltyAmount > 0)
            {
                generalPenaltyInfo = new GeneralPenaltyInfo();
                generalPenaltyInfo.Amount = penaltyAmount;
                generalPenaltyInfo.EntriesConsidered = entriesConsidered;
                generalPenaltyInfo.Reason = String.Format(Strings.PenaltyReasonLessThanFiveEventsLogged,
                                                            Utils.ToDollar(generalPenaltyInfo.Amount),
                                                            DateTimeUtilities.ToDate(dateYesterday.Date));
            }

            return generalPenaltyInfo;
        }
        #endregion

        #region public IPenaltyInfo ComputePenaltyNoPointsLogged(penaltyAmt, DateTime dateYesterday, pointsLogged)
        public IPenaltyInfo ComputePenaltyNoPointsLogged(long penaltyAmount, DateTime dateYesterday, 
                                                         int pointsLogged)
        {
            // placeholder for penalty to be charged
            var generalPenaltyInfo = (IPenaltyInfo)null;

            // if we have no points logged
            if (pointsLogged <= 0 && penaltyAmount > 0)
            {
                generalPenaltyInfo = new GeneralPenaltyInfo();
                generalPenaltyInfo.Amount = penaltyAmount;
                generalPenaltyInfo.Reason = String.Format(Strings.PenaltyReasonNoPointsLogged,
                                                          Utils.ToDollar(generalPenaltyInfo.Amount),
                                                          DateTimeUtilities.ToDate(dateYesterday.Date));
            }

            return generalPenaltyInfo;
        }
        #endregion

        #region public List<IPenaltyInfo> ComputePenaltyTimedBasedGoals(dateYesterday, timedGoals, entries)
        /// <summary>
        /// Computes penalty for the goals which were to be achieved in a fixed timed
        /// </summary>
        /// <param name="dateYesterday"></param>
        /// <param name="timedGoals"></param>
        /// <param name="entries"></param>
        /// <returns></returns>
        public List<IPenaltyInfo> ComputePenaltyTimedBasedGoals(DateTime dateYesterday, 
                                                                List<Goal> timedGoals, List<IUserEntry> entries)
        {
            // placeholder for penalty information
            List<IPenaltyInfo> penaltyInfo = new List<IPenaltyInfo>();

            // if we have goals
            if (timedGoals != null & timedGoals.Count > 0)
            {
                // go over goals
                foreach (var timedGoal in timedGoals)
                {
                    // if this goal was added on later date
                    if (dateYesterday < timedGoal.InsertDtTime)
                        continue; // skip & move to next

                    var goalDeadlineInUserTimezone = dateYesterday.Date.AddSeconds(timedGoal.Duration);

                    // assume no event entry for this goal will be found
                    bool eventEntryForGoalFound = false;

                    foreach (var entry in entries)
                    {
                        // if this entry is an event
                        if (entry is UserEvent)
                        {
                            // and is a timed entry
                            var userEvent = entry as UserEvent;
                            if (userEvent.Type == EventConstants.EventTypes.Timed
                                // matching the goal
                                && userEvent.Description == timedGoal.Info)
                            {
                                // since we found any entry for this goal
                                // set flag to true
                                eventEntryForGoalFound = true;

                                // if goal was achieved after deadline
                                if (userEvent.DateTime > goalDeadlineInUserTimezone && timedGoal.Penalty > 0)
                                {
                                    // create timed penalty
                                    TimedGoalPenaltyInfo timedGoalPenalty = new TimedGoalPenaltyInfo();
                                    timedGoalPenalty.Amount = Utils.ToCents(timedGoal.Penalty);
                                    timedGoalPenalty.EntriesConsidered.Add(userEvent);
                                    timedGoalPenalty.GoalDeadline = goalDeadlineInUserTimezone;
                                    timedGoalPenalty.ActualDeadline = userEvent.DateTime;
                                    timedGoalPenalty.Reason = String.Format(Strings.PenaltyReasonTimedGoals, 
                                                                            timedGoal.Penalty, timedGoal.Info, 
                                                                            DateTimeUtilities.ToTime(goalDeadlineInUserTimezone), 
                                                                            DateTimeUtilities.ToDate(goalDeadlineInUserTimezone));

                                    // add to penaty list
                                    penaltyInfo.Add(timedGoalPenalty);
                                    break;
                                }
                            }
                        }
                    }

                    // if no entry for the goal was found
                    if (!eventEntryForGoalFound)
                    {
                        // create timed penalty
                        TimedGoalPenaltyInfo timedGoalPenalty = new TimedGoalPenaltyInfo();
                        timedGoalPenalty.Amount = Utils.ToCents(timedGoal.Penalty);
                        timedGoalPenalty.EntriesConsidered.Add(null);
                        timedGoalPenalty.GoalDeadline = goalDeadlineInUserTimezone;
                        timedGoalPenalty.ActualDeadline = null; // It was never achieved
                        timedGoalPenalty.Reason = String.Format(Strings.PenaltyReasonTimedGoals,
                                                                timedGoal.Penalty, timedGoal.Info,
                                                                DateTimeUtilities.ToTime(goalDeadlineInUserTimezone),
                                                                DateTimeUtilities.ToDate(goalDeadlineInUserTimezone));

                        // add to penaty list
                        penaltyInfo.Add(timedGoalPenalty);
                    }
                }
            }

            return penaltyInfo;
        }
        #endregion

        #region public List<IPenaltyInfo> ComputePenaltyStepBasedGoals(dateYesterday, stepGoals, entries)
        /// <summary>
        /// Computes penalty for the goals which were to be achieved in a given steps
        /// </summary>
        /// <param name="dateYesterday"></param>
        /// <param name="stepGoals"></param>
        /// <param name="entries"></param>
        /// <returns></returns>
        public List<IPenaltyInfo> ComputePenaltyStepBasedGoals(DateTime dateYesterday,
                                                                List<Goal> stepGoals, List<IUserEntry> entries)
        {
            // placeholder for penalty information
            List<IPenaltyInfo> penaltyInfo = new List<IPenaltyInfo>();

            // if we have goals
            if (stepGoals != null & stepGoals.Count > 0)
            {
                // go over goals
                foreach (var stepGoal in stepGoals)
                {
                    // if this goal was added on later date
                    if (dateYesterday < stepGoal.InsertDtTime)
                        continue; // skip & move to next

                    // steps taken by user for this goal
                    int stepsTaken = 0;
                    int goalMinSteps = stepGoal.Duration;
                    var entriesConsidered = new List<IUserEntry>();

                    // go over user reported events
                    foreach (var entry in entries)
                    {
                        // if this entry is an event
                        if (entry is UserEvent)
                        {
                            var userEvent = entry as UserEvent;
                            // and is a step entry (which is planned)
                            if (userEvent.Type == EventConstants.EventTypes.Planned
                                // matching the goal
                                && userEvent.Description == stepGoal.Info)
                            {
                                stepsTaken++;
                                entriesConsidered.Add(userEvent);
                            }
                        }
                    }

                    // if the steps taken are less than the required
                    if(stepsTaken < goalMinSteps && stepGoal.Penalty > 0)
                    {
                        // create timed penalty
                        StepGoalPenaltyInfo stepGoalPenalty = new StepGoalPenaltyInfo();
                        stepGoalPenalty.Amount = Utils.ToCents(stepGoal.Penalty);
                        stepGoalPenalty.EntriesConsidered = entriesConsidered;
                        stepGoalPenalty.GoalMinSteps = goalMinSteps;
                        stepGoalPenalty.ActualSteps = stepsTaken;
                        stepGoalPenalty.Reason = String.Format(Strings.PenaltyReasonStepGoals,
                                                                stepGoal.Penalty, stepGoal.Info,
                                                                (goalMinSteps - stepsTaken),
                                                                DateTimeUtilities.ToDate(dateYesterday));
                        // add to penaty list
                        penaltyInfo.Add(stepGoalPenalty);

                    }
                }
            }

            return penaltyInfo;
        }
        #endregion

        #region public List<IPenaltyInfo> ComputePenaltyForHabitBasedGoals(dateYesterday, habitGoals, entries)
        public List<IPenaltyInfo> ComputePenaltyForHabitBasedGoals(DateTime dateYesterday,
                                                                   List<Goal> habitGoals, List<IUserEntry> entries)
        {
            // placeholder for penalty information
            List<IPenaltyInfo> penaltyInfo = new List<IPenaltyInfo>();

            // placeholder for entries considered
            List<IUserEntry> entriesConsidered = null;

            // if we have goals
            if(habitGoals != null && habitGoals.Count > 0)
            {
                entriesConsidered = new List<IUserEntry>();

                // go over them
                foreach (var habitGoal in habitGoals)
                {
                    int pointsObtained = 0;
                    // go over the entries
                    foreach(var entry in entries)
                    {
                        // if entry is aa event
                        if(entry is UserEvent)
                        {
                            var userEvent = entry as UserEvent;

                            // if this is event for the the given goal
                            if (userEvent.Category == habitGoal.Info)
                            {
                                // add points
                                pointsObtained += userEvent.Points;
                                // add event to entries considered
                                entriesConsidered.Add(userEvent);
                            }
                        }
                    }

                    // if less points are obtained than what was set
                    if(pointsObtained < habitGoal.Duration && habitGoal.Penalty > 0)
                    {
                        // Charge Penalty
                        HabitPenaltyInfo habitPenaltyInfo = new HabitPenaltyInfo();
                        habitPenaltyInfo.TotalPointsAchieved = pointsObtained;
                        habitPenaltyInfo.TotalPointsInGoal = habitGoal.Duration;
                        habitPenaltyInfo.EntriesConsidered = entriesConsidered;
                        habitPenaltyInfo.Amount = Utils.ToCents(habitGoal.Penalty);
                        habitPenaltyInfo.Reason = String.Format(Strings.PenaltyReasonHabitGoals,
                                                                habitGoal.Penalty, habitGoal.Info,
                                                                DateTimeUtilities.ToDate(dateYesterday));
                        // add to penalties
                        penaltyInfo.Add(habitPenaltyInfo);
                    }
                }
            }

            return penaltyInfo;
        }
        #endregion

        #region public List<IPenaltyInfo> ComputePenaltyForScheduleBasedGoals(dateYesterday, scheduleGoals, entries)
        public List<IPenaltyInfo> ComputePenaltyForScheduleBasedGoals(DateTime dateYesterday,
                                                                      List<Goal> scheduleGoals, List<IUserEntry> entries)
        {
            // placeholder for penalty information
            List<IPenaltyInfo> penaltyInfo = new List<IPenaltyInfo>();

            // if we have goals
            if (scheduleGoals != null && scheduleGoals.Count > 0)
            {
                // placeholder for entries considered
                List<IUserEntry> entriesConsidered = new List<IUserEntry>();

                // go over them
                foreach (var scheduleGoal in scheduleGoals)
                {
                    int timeInSchedule = 0;
                    // go over the entries
                    foreach (var entry in entries)
                    {
                        // if entry is a schedule
                        if (entry is UserSchedule)
                        {
                            var userSchedule = entry as UserSchedule;

                            // if this is a category based goal
                            if( scheduleGoal.Category == GoalCategories.Category)
                            {
                                // and this schedule entry matches the category
                                if (userSchedule.Category == scheduleGoal.Info)
                                {
                                    // add to time
                                    timeInSchedule += userSchedule.ApproxTime;
                                    // add event to entries considered
                                    entriesConsidered.Add(userSchedule);
                                }
                            }
                            else
                            {
                                // add to time
                                timeInSchedule += userSchedule.ApproxTime;
                                // add event to entries considered
                                entriesConsidered.Add(userSchedule);
                            }
                        }
                    }

                    // if less time is present in the schedule than was set in the goal
                    if (timeInSchedule < scheduleGoal.Duration && scheduleGoal.Penalty > 0)
                    {
                        // Charge Penalty
                        SchedulePenaltyInfo schedulePenaltyInfo = new SchedulePenaltyInfo();
                        schedulePenaltyInfo.Amount = Utils.ToCents(scheduleGoal.Penalty);
                        schedulePenaltyInfo.EntriesConsidered = entriesConsidered;
                        schedulePenaltyInfo.TotalMinutesAchieved = timeInSchedule;
                        schedulePenaltyInfo.TotalMinutesInGoal = scheduleGoal.Duration;
                        
                        // if this is category based goal
                        if (scheduleGoal.Category == GoalCategories.Category)
                        {
                            // set category in reason
                            schedulePenaltyInfo.Reason = String.Format(Strings.PenaltyReasonScheduleCategoryGoals,
                                                                        scheduleGoal.Penalty,
                                                                        (scheduleGoal.Duration - timeInSchedule),
                                                                        scheduleGoal.Info,
                                                                        DateTimeUtilities.ToDate(dateYesterday));
                        }
                        else
                        {
                            schedulePenaltyInfo.Reason = String.Format(Strings.PenaltyReasonScheduleGoals,
                                                                        scheduleGoal.Penalty,
                                                                        (scheduleGoal.Duration - timeInSchedule),
                                                                        DateTimeUtilities.ToDate(dateYesterday));
                        }

                        // add to penalties
                        penaltyInfo.Add(schedulePenaltyInfo);
                    }
                }
            }

            return penaltyInfo;
        }
        #endregion
    }
}