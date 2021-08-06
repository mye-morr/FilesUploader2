using FilesUploader.DAO;
using FilesUploader.Models.Habits;
using FilesUploader.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FilesUploader.Handlers
{
    public class HabitsHandler
    {
        // reference to DAOs
        private readonly TableHabitsDAO tableHabitsDAO;

        #region CTOR
        public HabitsHandler(TableHabitsDAO tableHabitsDAO)
        {
            this.tableHabitsDAO = tableHabitsDAO;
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
            if (habitRows != null)
            {
                // go over each row
                foreach (var habitRow in habitRows)
                {
                    // add to habits
                    habits.Add(new Habit()
                    {
                        Id = Utils.ToLong(habitRow[TableHabitsDAO.TBL_COL_ID]),
                        Name = habitRow[TableHabitsDAO.TBL_COL_NAME],
                        Acronym = habitRow[TableHabitsDAO.TBL_COL_ACRONYM],
                        PlusPoints = Utils.ToInt(habitRow[TableHabitsDAO.TBL_COL_PLUSPOINTS]),
                        MinusPoints = Utils.ToInt(habitRow[TableHabitsDAO.TBL_COL_MINUSPOINTS]),
                        Category = habitRow[TableHabitsDAO.TBL_COL_CATEGORY],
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
        public long AddHabit(long userId, string name, string acronym, int plusPoints, int minusPoints, string category)
        {
            // add via DAO
            tableHabitsDAO.Insert(userId, name, acronym, plusPoints, minusPoints, category);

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
        public void UpdateHabit(long userId, long id, string name, string acronym, int plusPoints, int minusPoints, string category)
        {
            // update via DAO
            tableHabitsDAO.Update(userId, id, name, acronym, plusPoints, minusPoints, category);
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

    }
}
