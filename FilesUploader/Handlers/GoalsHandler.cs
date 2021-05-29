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
        private readonly TableHabitsDAO tableHabitsDAO;
        private readonly TablePenaltiesDAO tablePenaltiesDAO;
        private readonly TableScheduleDAO tableScheduleDAO;
        private readonly TableGoalsDAO tableGoalsDAO;
        private readonly TableUserTimezoneDAO tableUserTimezoneDAO;

        #region CTOR
        public GoalsHandler(TableHabitsDAO tableHabitsDAO, TablePenaltiesDAO tablePenaltiesDAO, 
                            TableScheduleDAO tableScheduleDAO, TableGoalsDAO tableGoalsDAO,
                            TableUserTimezoneDAO tableUserTimezoneDAO)
        {
            this.tableHabitsDAO = tableHabitsDAO;
            this.tablePenaltiesDAO = tablePenaltiesDAO;
            this.tableScheduleDAO = tableScheduleDAO;
            this.tableGoalsDAO = tableGoalsDAO;
            this.tableUserTimezoneDAO = tableUserTimezoneDAO;
        }
        #endregion

        //
        // Good / Bad Habits
        //

        #region public List<Habit> GetHabits(long userId)
        /// <summary>
        /// Gets habits for given user
        /// </summary>
        /// <returns></returns>
        public List<Habit> GetHabits(long userId)
        {
            // placeholder for habits
            List<Habit> habits = new List<Habit>();

            // get habits for user
            var habitRows = tableHabitsDAO.SelectByUserId(userId);

            // if we got something
            if(habitRows != null)
            {
                // go over each row
                foreach(var habitRow in habitRows)
                {
                    // add to habits
                    habits.Add(new Habit() {
                        Id = Utils.ToLong(habitRow[TableHabitsDAO.TBL_COL_ID]),
                        Name = habitRow[TableHabitsDAO.TBL_COL_NAME],
                        Acronym = habitRow[TableHabitsDAO.TBL_COL_ACRONYM],
                        PlusPoints = Utils.ToInt(habitRow[TableHabitsDAO.TBL_COL_PLUSPOINTS]),
                        MinusPoints = Utils.ToInt(habitRow[TableHabitsDAO.TBL_COL_MINUSPOINTS]),
                    });
                }
            }

            // return what we built
            return habits;
        }
        #endregion

        #region public void AddHabit(long userId, string name, string acronym, int plusPoints, int minusPoints)
        /// <summary>
        /// Adds a habit for given user
        /// </summary>
        /// <param name="userId">id of user whose habit is to be added</param>
        /// <param name="name">name of habit</param>
        /// <param name="acronym">acronym for habit</param>
        /// <param name="plusPoints">plus poitns for habit</param>
        /// <param name="minusPoints">minus points for habit</param>
        /// <returns></returns>
        public long AddHabit(long userId, string name, string acronym, int plusPoints, int minusPoints)
        {
            // add via DAO
            tableHabitsDAO.Insert(userId, name, acronym, plusPoints, minusPoints);

            // return id of the row
            return Utils.ToLong(tableHabitsDAO.SelectByUserIdNameAcronym(userId, name, acronym)[0][TableHabitsDAO.TBL_COL_ID]);
        }
        #endregion

        #region public void UpdateHabit(long userId, long id, string name, string acronym, int plusPoints, int minusPoints)
        /// <summary>
        /// Updates a habit for given user
        /// </summary>
        /// <param name="userId">id of user whose habit is to be added</param>
        /// <param name="id">id of habit to be updated</param>
        /// <param name="name">name of habit</param>
        /// <param name="acronym">acronym for habit</param>
        /// <param name="plusPoints">plus poitns for habit</param>
        /// <param name="minusPoints">minus points for habit</param>
        /// <returns></returns>
        public void UpdateHabit(long userId, long id, string name, string acronym, int plusPoints, int minusPoints)
        {
            // update via DAO
            tableHabitsDAO.Update(userId, id, name, acronym, plusPoints, minusPoints);
        }
        #endregion

        #region public void DeleteHabit(long userId, long id)
        /// <summary>
        /// Deletes a habit for given user
        /// </summary>
        /// <param name="userId">id of user whose habit is to be deleted</param>
        /// <param name="id">id of habit to be deleted</param>
        /// <returns></returns>
        public void DeleteHabit(long userId, long id)
        {
            // delete via DAO
            tableHabitsDAO.Delete(userId, id);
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
        /// Gets unique categories for this user
        /// </summary>
        /// <param name="userId">id of user for whom categories are to be found</param>
        /// <returns></returns>
        public List<string> GetCategories(long userId)
        {
            return tableScheduleDAO.SelectDistinctCategories(userId);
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
            var startOfTheWeek = date.Date.StartOfWeek(DayOfWeek.Monday).Date;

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
                        Info = goalRow[TableGoalsDAO.TBL_COL_INFO],
                        Penalty = Utils.ToDollar(Utils.ToLong(goalRow[TableGoalsDAO.TBL_COL_PENALTY])),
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
            var startOfTheWeek = goal.Dt.StartOfWeek(DayOfWeek.Monday).Date;

            // insert via DAO
            tableGoalsDAO.Insert(userId, goal.Type, startOfTheWeek, goal.Category, goal.Duration, goal.Unit, goal.Info, Utils.ToCents(goal.Penalty));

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
            var startOfTheWeek = goal.Dt.StartOfWeek(DayOfWeek.Monday).Date;

            // insert via DAO
            tableGoalsDAO.Update(userId, goal.Id, goal.Type, startOfTheWeek, goal.Category, goal.Duration, goal.Unit, goal.Info, Utils.ToCents(goal.Penalty));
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