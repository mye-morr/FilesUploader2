using FilesUploader.Constants;
using FilesUploader.DAO;
using FilesUploader.Handlers;
using FilesUploader.Models.Goals;
using FilesUploader.Utilities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace FilesUploader.Controllers
{
    [Authorize(Roles = TableRoleInfoDAO.ROLE_USER_SUPERUSER_ADMIN)]
    public class GoalsController : BaseController
    {
        // reference to DAOs
        private readonly TableHabitsDAO tableHabitsDAO;
        private readonly TablePenaltiesDAO tablePenaltiesDAO;
        private readonly TableScheduleDAO tableScheduleDAO;
        private readonly TableGoalsDAO tableGoalsDAO;
        private readonly TableGoalsMetaDAO tableGoalsMetaDAO;
        private readonly TableUserTimezoneDAO tableUserTimezoneDAO;

        // reference to handler
        private readonly GoalsHandler goalsHandler;

        #region CTOR
        public GoalsController()
        {
            // instantiate DAOs
            tableHabitsDAO = new TableHabitsDAO();
            tablePenaltiesDAO = new TablePenaltiesDAO();
            tableScheduleDAO = new TableScheduleDAO();
            tableGoalsDAO = new TableGoalsDAO();
            tableGoalsMetaDAO = new TableGoalsMetaDAO();
            tableUserTimezoneDAO = new TableUserTimezoneDAO();

            // instantiate handler
            goalsHandler = new GoalsHandler(tableHabitsDAO, tablePenaltiesDAO, tableScheduleDAO, tableGoalsDAO, tableUserTimezoneDAO);
        }
        #endregion

        #region public ActionResult Index()
        // GET: Goals
        public ActionResult Index()
        {
            // if we haev valid session
            if(HasValidUserId)
            {
                // populate menu items
                base.PopulateViewBag("Goals");

                ViewBag.Categories = goalsHandler.GetCategories(UserId);

                #region Update Date that user viewed this page today
                var userTimezone = tableUserTimezoneDAO.Select(UserId);
                if (!string.IsNullOrEmpty(userTimezone))
                {
                    var dateNowInUserTimezone = DateTimeUtilities.GetDateTime(DateTime.UtcNow, userTimezone)
                                    .ToDateTime();
                    // Now that user has requested to view this page, so udpate the date viewed
                    var viewed = tableGoalsMetaDAO.SelectByUserIdDate(UserId, dateNowInUserTimezone);
                
                    // if user has not viewed this page yet
                    if (viewed == null)
                        // then insert the date
                        tableGoalsMetaDAO.Insert(UserId, dateNowInUserTimezone);
                }
                #endregion

                return View();
            }
            else
            {
                // redirect to login
                return RedirectToLoginPage();
            }
        }
        #endregion

        //
        // Good / Bad Habits Actions
        //

        #region public JsonResult GetHabits()
        /// <summary>
        /// Returns habits for the logged in user
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public JsonResult GetHabits()
        {
            // if we have session
            if(HasValidUserId)
            {
                // return habits for this user
                return Json(goalsHandler.GetHabits(UserId), JsonRequestBehavior.AllowGet);
            }

            // return invalid session
            return Json(new { Error = Strings.InvalidSession, ErrorCode = Strings.InvalidSessionCode }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region public JsonResult AddHabit(string name, string acronym, int plusPoints, int minusPoints)
        /// <summary>
        /// Adds a habit
        /// </summary>
        /// <param name="name">name of habit</param>
        /// <param name="acronym">acronym for habit</param>
        /// <param name="plusPoints">plus poitns for habit</param>
        /// <param name="minusPoints">minus points for habit</param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult AddHabit(string name, string acronym, int plusPoints, int minusPoints)
        {
            // if we have session
            if (HasValidUserId)
            {
                try
                {
                    // invoke handler to process
                    var id = goalsHandler.AddHabit(UserId, name, acronym, plusPoints, minusPoints);

                    // return habits for this user
                    return Json(new { Id = id, Name = name, Acronym = acronym, PlusPoints = plusPoints, MinusPoints = minusPoints }, JsonRequestBehavior.AllowGet);
                }
                catch(Exception e)
                {
                    // return error
                    return Json(new { Error = e.Message }, JsonRequestBehavior.AllowGet);
                }
            }

            // return invalid session
            return Json(new { Error = Strings.InvalidSession, ErrorCode = Strings.InvalidSessionCode }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region public JsonResult UpdateHabit(long id, string name, string acronym, int plusPoints, int minusPoints)
        /// <summary>
        /// Updates a habit
        /// </summary>
        /// <param name="id">id of habit to update</param>
        /// <param name="name">name of habit</param>
        /// <param name="acronym">acronym for habit</param>
        /// <param name="plusPoints">plus poitns for habit</param>
        /// <param name="minusPoints">minus points for habit</param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult UpdateHabit(long id, string name, string acronym, int plusPoints, int minusPoints)
        {
            // if we have session
            if (HasValidUserId)
            {
                try
                {
                    // invoke handler to process
                    goalsHandler.UpdateHabit(UserId, id, name, acronym, plusPoints, minusPoints);

                    // return habits for this user
                    return Json(new { Id = id, Name = name, Acronym = acronym, PlusPoints = plusPoints, MinusPoints = minusPoints }, JsonRequestBehavior.AllowGet);
                }
                catch (Exception e)
                {
                    // return error
                    return Json(new { Error = e.Message }, JsonRequestBehavior.AllowGet);
                }
            }

            // return invalid session
            return Json(new { Error = Strings.InvalidSession, ErrorCode = Strings.InvalidSessionCode }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region public JsonResult DeleteHabit(long id)
        /// <summary>
        /// Deletes a habit
        /// </summary>
        /// <param name="id">id of habit to delete</param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult DeleteHabit(long id)
        {
            // if we have session
            if (HasValidUserId)
            {
                try
                {
                    // invoke handler to process
                    goalsHandler.DeleteHabit(UserId, id);

                    // return habits for this user
                    return Json(new { Id = id}, JsonRequestBehavior.AllowGet);
                }
                catch (Exception e)
                {
                    // return error
                    return Json(new { Error = e.Message }, JsonRequestBehavior.AllowGet);
                }
            }

            // return invalid session
            return Json(new { Error = Strings.InvalidSession, ErrorCode = Strings.InvalidSessionCode }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        //
        // General Penalties
        //
        #region public JsonResult GetPenalties()
        /// <summary>
        /// Gets penalties for the given user
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public JsonResult GetPenalties()
        {
            // if we have session
            if (HasValidUserId)
            {
                // return penalties for this user
                return Json(goalsHandler.GetPenalties(UserId), JsonRequestBehavior.AllowGet);
            }

            // return invalid session
            return Json(new { Error = Strings.InvalidSession, ErrorCode = Strings.InvalidSessionCode }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region public JsonResult SetPenalties(PenaltyTypes penaltyType, double amount)
        /// <summary>
        /// Sets a penalty of given type for the given user
        /// </summary>
        /// <param name="penalties">list containing penalties</param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult SetPenalties(List<Penalty> penalties)
        {
            // if we have session
            if (HasValidUserId)
            {
                try
                {
                    // go over each one
                    foreach(var penalty in penalties)
                    {
                        // and invoke handler to process
                        goalsHandler.SetPenalty(UserId, penalty.PenaltyType, penalty.Amount);
                    }

                    // return count of penalties updated indicating success
                    return Json(new { size = penalties.Count }, JsonRequestBehavior.AllowGet);
                }
                catch (Exception e)
                {
                    // return error
                    return Json(new { Error = e.Message }, JsonRequestBehavior.AllowGet);
                }
            }

            // return invalid session
            return Json(new { Error = Strings.InvalidSession, ErrorCode = Strings.InvalidSessionCode }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region public static void RegisterRoutes(ref RouteCollection routes)
        public static void RegisterRoutes(ref RouteCollection routes)
        {
            routes.MapRoute(
                name: "Goals_Index",
                url: "{controller}/",
                defaults: new { controller = "Goals", action = "Index"}
            );

            routes.MapRoute(
                name: "Goals_GetHabits",
                url: "{controller}/{action}",
                defaults: new { controller = "Goals", action = "GetHabits" }
            );
        }
        #endregion

        //
        // Goals
        //

        #region public JsonResult GetGoals(GoalTypes goalType, DateTime date)
        /// <summary>
        /// Gets goals for the user
        /// </summary>
        /// <param name="goalType">type of goal daily / weekly</param>
        /// <param name="date">date</param>
        /// <returns></returns>
        [HttpGet]
        public JsonResult GetGoals(GoalTypes goalType, string date)
        {
            // if we have session
            if (HasValidUserId)
            {
                // return goals for this user
                return Json(goalsHandler.GetGoals(UserId, goalType, DateTimeUtilities.FromString(date, DateTimeConstants.MM_DD_YY_2)), JsonRequestBehavior.AllowGet);
            }

            // return invalid session
            return Json(new { Error = Strings.InvalidSession, ErrorCode = Strings.InvalidSessionCode }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region public JsonResult AddGoals(List<Goal> goals)
        /// <summary>
        /// Adds goals for the user
        /// </summary>
        /// <param name="goals">goals to be added</param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult AddGoals(List<Goal> goals)
        {
            // if we have session
            if (HasValidUserId)
            {
                // go over each goal
                foreach(var goal in goals)
                {
                    // process via handler
                    goal.Id = goalsHandler.AddGoal(UserId, goal);
                }

                // return added goals for this user
                return Json(goals, JsonRequestBehavior.AllowGet);
            }

            // return invalid session
            return Json(new { Error = Strings.InvalidSession, ErrorCode = Strings.InvalidSessionCode }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region public JsonResult UpdateGoal(Goal goal)
        /// <summary>
        /// Updates goal for the user
        /// </summary>
        /// <param name="goal">goals to be updated</param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult UpdateGoal(Goal goal)
        {
            // if we have session
            if (HasValidUserId)
            {
                // process via handler
                goalsHandler.UpdateGoal(UserId, goal);

                // return added goals for this user
                return Json(goal, JsonRequestBehavior.AllowGet);
            }

            // return invalid session
            return Json(new { Error = Strings.InvalidSession, ErrorCode = Strings.InvalidSessionCode }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region public JsonResult DeleteGoal(long goalId)
        /// <summary>
        /// Deletes goal for the user
        /// </summary>
        /// <param name="goal">goals to be updated</param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult DeleteGoal(long goalId)
        {
            // if we have session
            if (HasValidUserId)
            {
                // process via handler
                goalsHandler.DeleteGoal(UserId, goalId);

                // return added goals for this user
                return Json(goalId, JsonRequestBehavior.AllowGet);
            }

            // return invalid session
            return Json(new { Error = Strings.InvalidSession, ErrorCode = Strings.InvalidSessionCode }, JsonRequestBehavior.AllowGet);
        }
        #endregion

    }
}