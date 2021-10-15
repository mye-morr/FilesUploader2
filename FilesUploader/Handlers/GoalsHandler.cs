using FilesUploader.DAO;
using FilesUploader.Models.Goals;
using FilesUploader.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Handlers
{
    /// <summary>
    /// Handler for Goals controllers
    /// </summary>
    public class GoalsHandler
    {
        // reference to DAOs
        private readonly TablePenaltiesDAO tablePenaltiesDAO;
        private readonly TableScheduleDAO tableScheduleDAO;
        private readonly TableHabitsDAO tableHabitsDAO;
        private readonly TableGoalsDAO tableGoalsDAO;
        private readonly TableUserTimezoneDAO tableUserTimezoneDAO;

        #region CTOR
        public GoalsHandler(TablePenaltiesDAO tablePenaltiesDAO, 
                            TableScheduleDAO tableScheduleDAO, TableGoalsDAO tableGoalsDAO,
                            TableHabitsDAO tableHabitsDAO, TableUserTimezoneDAO tableUserTimezoneDAO)
        {
            this.tablePenaltiesDAO = tablePenaltiesDAO;
            this.tableScheduleDAO = tableScheduleDAO;
            this.tableGoalsDAO = tableGoalsDAO;
            this.tableHabitsDAO = tableHabitsDAO;
            this.tableUserTimezoneDAO = tableUserTimezoneDAO;
        }
        #endregion

        //
        // General Penalties
        //

        #region public List<Habit> GetPenalties(long userId)
        /// <summary>
        /// Gets Penalties for given user
        /// </summary>
        /// <returns></returns>
        public List<Penalty> GetPenalties(long userId)
        {
            // all penalties available out of the box will be stored here
            Dictionary<PenaltyTypes, Penalty> allPenalties = new Dictionary<PenaltyTypes, Penalty>();
            allPenalties.Add(PenaltyTypes.LessThanFiveEventsLogged, new Penalty() { PenaltyType = PenaltyTypes.LessThanFiveEventsLogged });
            allPenalties.Add(PenaltyTypes.NoPointsLogged, new Penalty() { PenaltyType = PenaltyTypes.NoPointsLogged });
            allPenalties.Add(PenaltyTypes.NoSchedule, new Penalty() { PenaltyType = PenaltyTypes.NoSchedule });
            allPenalties.Add(PenaltyTypes.NoWeeklyGoals, new Penalty() { PenaltyType = PenaltyTypes.NoWeeklyGoals });
            allPenalties.Add(PenaltyTypes.GoalsNotViewed, new Penalty() { PenaltyType = PenaltyTypes.GoalsNotViewed });

            // placeholder for habits
            List<Penalty> penalties = new List<Penalty>();

            // get penalties for user
            var penaltyRows = tablePenaltiesDAO.SelectByUserId(userId);

            // if we got something
            if (penaltyRows != null)
            {
                // go over each row
                foreach (var penaltyRow in penaltyRows)
                {
                    // get type for the penalty
                    var penaltyType = (PenaltyTypes)Enum.Parse(typeof(PenaltyTypes), penaltyRow[TablePenaltiesDAO.TBL_COL_TYPE]);

                    var penalty = allPenalties[penaltyType];
                    penalty.Id = Utils.ToLong(penaltyRow[TablePenaltiesDAO.TBL_COL_ID]);
                    penalty.Amount = Utils.ToDollar(Utils.ToLong(penaltyRow[TablePenaltiesDAO.TBL_COL_AMOUNT]));
                }
            }

            // add all penalties now to the list
            foreach(var penalty in allPenalties.Keys)
                penalties.Add(allPenalties[penalty]);

            // return what we built
            return penalties;
        }
        #endregion

        #region public void SetPenalty(PenaltyTypes penaltyType, long amount)
        /// <summary>
        /// Sets a penalty of given type for the given user
        /// </summary>
        /// <param name="penaltyType">type of penalty for which amount is to be set</param>
        /// <param name="amount">amount to be set</param>
        /// <returns></returns>
        public void SetPenalty(long userId, PenaltyTypes penaltyType, double amount)
        {
            // convert amount to cents
            var amountInCents = Utils.ToCents(amount);

            // handle via DAO
            tablePenaltiesDAO.InsertOrUpdate(userId, penaltyType, amountInCents);
        }
        #endregion

        //
        // Daily Goals / Weekly Goals
        //

        #region public List<string> GetCategories(long userId)
        /// <summary>
        /// Gets unique schedule categories for this user
        /// </summary>
        /// <param name="userId">id of user for whom categories are to be found</param>
        /// <returns></returns>
        public List<string> GetCategories(long userId)
        {
            return tableScheduleDAO.SelectDistinctCategories(userId);
        }
        #endregion

        #region public List<string> GetHabitsCategories(long userId)
        /// <summary>
        /// Gets unique habits categories for this user
        /// </summary>
        /// <param name="userId">id of user for whom categories are to be found</param>
        /// <returns></returns>
        public List<string> GetHabitsCategories(long userId)
        {
            return tableHabitsDAO.SelectDistinctCategories(userId);
        }
        #endregion

        #region public List<Goal> GetGoals(long userId, DateTime date)
        /// <summary>
        /// Gets Goals for user
        /// </summary>
        /// <param name="userId">id of user for whom goals are to be retrieved</param>
        /// <param name="goalType">type of goals to retrieve</param>
        /// <param name="date">date for which goals are to be retrieved</param>
        /// <returns></returns>
        public List<Goal> GetGoals(long userId, GoalTypes goalType, DateTime date)
        {
            // placeholder for goals to be returned
            List<Goal> goals = new List<Goal>();

            // get date as on start of the week
            var startOfTheWeek = DateTimeUtilities.GetStartOfTheWeek(date);

            // query database
            var goalRows = tableGoalsDAO.SelectByUserIdAndDateAndType(userId, goalType, startOfTheWeek);

            // get users timezone
            var userTimezone = tableUserTimezoneDAO.Select(userId);

            // if we got something
            if(goalRows != null)
            {
                foreach(var goalRow in goalRows)
                {
                    goals.Add(new Goal() { 
                        Id = Utils.ToLong(goalRow[TableGoalsDAO.TBL_COL_ID]),
                        Category = (GoalCategories)Enum.Parse(typeof(GoalCategories), goalRow[TableGoalsDAO.TBL_COL_CATEGORY]),
                        Type = (GoalTypes)Enum.Parse(typeof(GoalTypes), goalRow[TableGoalsDAO.TBL_COL_TYPE]),
                        Unit = (GoalUnits)Enum.Parse(typeof(GoalUnits), goalRow[TableGoalsDAO.TBL_COL_UNIT]),
                        //Date = DateTime.Parse(goalRow[TableGoalsDAO.TBL_COL_DATE]),
                        Date = goalRow[TableGoalsDAO.TBL_COL_DATE].Split(' ')[0],
                        Duration = Utils.ToInt(goalRow[TableGoalsDAO.TBL_COL_DURATION]),
                        MaxDuration = Utils.ToInt(goalRow[TableGoalsDAO.TBL_COL_MAX_DURATION]),
                        Info = goalRow[TableGoalsDAO.TBL_COL_INFO],
                        Penalty = Utils.ToDollar(Utils.ToLong(goalRow[TableGoalsDAO.TBL_COL_PENALTY])),
                        StepReward = !string.IsNullOrEmpty(goalRow[TableGoalsDAO.TBL_COL_STEP_REWARD]) ? Utils.ToDollar(Utils.ToLong(goalRow[TableGoalsDAO.TBL_COL_STEP_REWARD])) : -1,
                        InsertDtTime = DateTimeUtilities.GetDateTime(DateTime.Parse(goalRow[TableGoalsDAO.TBL_COL_INSERT_DT_TIME]), userTimezone).ToDateTime().Date
                    });
                }
            }

            // return what we populated
            return goals;
        }
        #endregion

        #region public void AddGoal(long userId, Goal goal) 
        /// <summary>
        /// Adds a goal for user
        /// </summary>
        /// <param name="userId">id of user</param>
        /// <param name="goal">goal to be added</param>
        public long AddGoal(long userId, Goal goal)
        {
            //var userTimezone = tableUserTimezoneDAO.Select(userId);
            //goal.Date = DateTimeUtilities.GetDateTime(goal.Date, userTimezone).ToDateTime();

            // get date as on start of the week
            var startOfTheWeek = DateTimeUtilities.GetStartOfTheWeek(goal.Dt);

            // insert via DAO
            tableGoalsDAO.Insert(userId, goal.Type, startOfTheWeek, goal.Category, goal.Duration, goal.MaxDuration, 
                                         goal.Unit, goal.Info, Utils.ToCents(goal.Penalty),
                                         goal.StepReward != -1 ? Utils.ToCents(goal.StepReward) : -1);

            // return id of goal added
            return Utils.ToLong(tableGoalsDAO.Select(userId, goal.Type, startOfTheWeek, goal.Category)[0][TableGoalsDAO.TBL_COL_ID]);
        }
        #endregion

        #region public void UpdateGoal(long userId, Goal goal)
        /// <summary>
        /// Adds a goal for user
        /// </summary>
        /// <param name="userId">id of user</param>
        /// <param name="goal">goal to be added</param>
        public void UpdateGoal(long userId, Goal goal)
        {
            // get date as on start of the week
            var startOfTheWeek = DateTimeUtilities.GetStartOfTheWeek(goal.Dt);

            // insert via DAO
            tableGoalsDAO.Update(userId, goal.Id, goal.Type, startOfTheWeek, goal.Category, 
                                 goal.Duration, goal.MaxDuration, goal.Unit, goal.Info, Utils.ToCents(goal.Penalty),
                                 goal.StepReward != -1 ? Utils.ToCents(goal.StepReward) : -1);
        }
        #endregion

        #region public void DeleteGoal(long userId, Goal goal)
        /// <summary>
        /// Deletes a goal for user
        /// </summary>
        /// <param name="userId">id of user</param>
        /// <param name="goalId">Id of goal to be deleted</param>
        public void DeleteGoal(long userId, long goalId)
        {
            // insert via DAO
            tableGoalsDAO.Delete(userId, goalId);
        }
        #endregion
    }

}