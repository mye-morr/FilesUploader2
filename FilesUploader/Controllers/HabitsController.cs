using FilesUploader.DAO;
using FilesUploader.Handlers;
using FilesUploader.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace FilesUploader.Controllers
{
    [Authorize(Roles = TableRoleInfoDAO.ROLE_USER_SUPERUSER_ADMIN)]
    public class HabitsController : BaseController
    {
        // reference to DAOs
        private readonly TableHabitsDAO tableHabitsDAO;

        // reference to handler
        private readonly HabitsHandler habitsHandler;

        #region CTOR
        public HabitsController()
        {
            // instantiate DAOs
            tableHabitsDAO = new TableHabitsDAO();

            // instantiate handler
            habitsHandler = new HabitsHandler(tableHabitsDAO);
        }
        #endregion

        #region public ActionResult Index()
        public ActionResult Index()
        {
            // if we have valid session
            if (HasValidUserId)
            {
                // populate menu items
                base.PopulateViewBag("Goals");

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
            if (HasValidUserId)
            {
                // return habits for this user
                return Json(habitsHandler.GetHabits(UserId), JsonRequestBehavior.AllowGet);
            }

            // return invalid session
            return Json(new { Error = Strings.InvalidSession, ErrorCode = Strings.InvalidSessionCode }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region public JsonResult AddHabit(string name, string acronym, int plusPoints, string category)
        /// <summary>
        /// Adds a habit
        /// </summary>
        /// <param name="name">name of habit</param>
        /// <param name="acronym">acronym for habit</param>
        /// <param name="plusPoints">plus poitns for habit</param>
        /// <param name="minusPoints">minus points for habit</param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult AddHabit(string name, string acronym, int plusPoints, string category)
        {
            // if we have session
            if (HasValidUserId)
            {
                try
                {
                    // invoke handler to process
                    var id = habitsHandler.AddHabit(UserId, name, acronym, plusPoints, category);

                    // return habits for this user
                    return Json(new { Id = id, Name = name, Acronym = acronym, PlusPoints = plusPoints, Category = category }, JsonRequestBehavior.AllowGet);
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

        #region public JsonResult UpdateHabit(long id, string name, string acronym, int plusPoints, string category)
        /// <summary>
        /// Updates a habit
        /// </summary>
        /// <param name="id">id of habit to update</param>
        /// <param name="name">name of habit</param>
        /// <param name="acronym">acronym for habit</param>
        /// <param name="plusPoints">plus poitns for habit</param>
        /// <param name="minusPoints">minus points for habit</param>
        /// <param name="category">category for habit</param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult UpdateHabit(long id, string name, string acronym, int plusPoints, string category)
        {
            // if we have session
            if (HasValidUserId)
            {
                try
                {
                    // invoke handler to process
                    habitsHandler.UpdateHabit(UserId, id, name, acronym, plusPoints, category);

                    // return habits for this user
                    return Json(new { Id = id, Name = name, Acronym = acronym, PlusPoints = plusPoints }, JsonRequestBehavior.AllowGet);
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
                    habitsHandler.DeleteHabit(UserId, id);

                    // return habits for this user
                    return Json(new { Id = id }, JsonRequestBehavior.AllowGet);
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


    }
}
