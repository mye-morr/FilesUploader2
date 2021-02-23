using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using FilesUploader.Constants;
using FilesUploader.DAO;
using FilesUploader.Models.Plans;
using FilesUploader.Utilities;
using static FilesUploader.Constants.PlanConstants;

namespace FilesUploader.Controllers
{
    /// <summary>
    /// Controller to render actions for /Plans
    /// </summary>
    public class PlansController : Controller
    {
        // reference to DAOs
        private readonly TablePlansAppealsDAO tablePlansAppealsDAO;
        private readonly TableOverseerAccessCodesDAO tableOverseerAccessCodesDAO;
        private readonly TablePlansDAO tablePlansDAO;
        private readonly TableLoginInfoDAO tableLoginInfoDAO;
        private readonly TableUserTimezoneDAO tableUserTimezoneDAO;

        // refernce to logger
        private readonly ILogger logger;

        #region CTOR
        public PlansController()
        {
            // instantiate DAOs
            tablePlansAppealsDAO = new TablePlansAppealsDAO();
            tableOverseerAccessCodesDAO = new TableOverseerAccessCodesDAO();
            tablePlansDAO = new TablePlansDAO();
            tableLoginInfoDAO = new TableLoginInfoDAO();
            tableUserTimezoneDAO = new TableUserTimezoneDAO();

            // instantiate logger
            logger = new Logger<PlansController>();
        }
        #endregion

        #region public ActionResult Board(Guid accessCode)
        /// <summary>
        /// Renders board for the overseer to approve / reject appeal
        /// </summary>
        /// <param name="accessCode">access code for the overseer</param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public ActionResult Board(Guid accessCode)
        {
            // get a overseer id by access code
            var overseerAccessRow = tableOverseerAccessCodesDAO.SelectByAccessCode(accessCode);

            // if we didnn't get the row
            if(overseerAccessRow == null)
            {
                // then access code is invalid
                throw new Exception();
            }

            // get id of overseer
            var overseerId = Utils.ToLong(overseerAccessRow[0][TableOverseerAccessCodesDAO.TBL_COL_OVERSEERID]);

            // get rows which are for this overseer
            var appealRows = tablePlansAppealsDAO.SelectByOverseerId(overseerId);

            // if we get any
            if(appealRows != null)
            {
                // model for view
                BoardModel boardModel = new BoardModel();

                // go over each row
                foreach (var appealRow in appealRows)
                {
                    // get id of plan
                    var appealId = Utils.ToLong(appealRow[TablePlansAppealsDAO.TBL_COL_ID]);
                    var planId = Utils.ToLong(appealRow[TablePlansAppealsDAO.TBL_COL_PLAN_ID]);
                    var failureReason = appealRow[TablePlansAppealsDAO.TBL_COL_FAILURE_REASON];
                    var appealStatus = appealRow[TablePlansAppealsDAO.TBL_COL_APPEAL_STATUS];

                    // get plan details
                    var planRow = tablePlansDAO.SelectByPlanId(planId);
                    var planName = planRow[TablePlansDAO.TBL_COL_NAME];
                    var dateDueUtc = DateTime.Parse(planRow[TablePlansDAO.TBL_COL_DT_DUE]);
                    var userId = Utils.ToLong(planRow[TablePlansDAO.TBL_COL_USER_ID]);

                    // get user details
                    var userRow = tableLoginInfoDAO.Select(userId);
                    var username = userRow[TableLoginInfoDAO.TBL_COL_USERNAME];
                    
                    // get user timezone information
                    var userTimezone = tableUserTimezoneDAO.Select(userId);

                    // get zoned date time
                    string zoneDateTime = string.Empty;

                    // if we got something
                    if(!string.IsNullOrEmpty(userTimezone))
                    {
                        zoneDateTime = DateTimeUtilities.GetDateTime(dateDueUtc, userTimezone).ToString(GeneralConstants.DATE_FORMAT_PLANS_GUI, CultureInfo.InvariantCulture);
                    }

                    // set username
                    boardModel.Username = username;

                    // add to model
                    boardModel.AppealedPlans.Add(new AppealedPlan()
                    {
                        AppealId = appealId,
                        PlanId = planId,
                        FailureReason = failureReason,
                        Status = appealStatus,
                        Name = planName,
                        DateDueUtc = dateDueUtc,
                        DateDueUserTimezone = zoneDateTime ?? dateDueUtc.ToString(GeneralConstants.DATE_FORMAT_PLANS_GUI, CultureInfo.InvariantCulture)
                    });
                }

                // Sort list by date
                boardModel.AppealedPlans.Sort((a, b) => - a.DateDueUtc.CompareTo(b.DateDueUtc));

                // set access code for use in view
                ViewBag.AccessCode = accessCode;

                // render view
                return View(boardModel);
            }

            // nothing to render if we reach here
            return null;
        }
        #endregion

        #region public ActionResult ConsiderAppeal(Guid accessCode, long appealId)
        /// <summary>
        /// Considers the appeal of user
        /// </summary>
        /// <param name="appealId"></param>
        /// <returns></returns>
        public ActionResult ConsiderAppeal(Guid accessCode, long appealId)
        {
            try
            {
                // get a overseer id by access code
                var overseerAccessRow = tableOverseerAccessCodesDAO.SelectByAccessCode(accessCode);

                // if we didnn't get the row
                if (overseerAccessRow == null)
                {
                    // then access code is invalid
                    throw new Exception();
                }

                // get row for this appeal
                var appealRow = tablePlansAppealsDAO.SelectById(appealId);

                // if we got it
                if (appealRow != null)
                {
                    // get id of plan being udpated
                    var planId = Utils.ToLong(appealRow[TablePlansAppealsDAO.TBL_COL_PLAN_ID]);

                    // get overseer id
                    var _overseerId = Utils.ToLong(appealRow[TablePlansAppealsDAO.TBL_COL_OVERSEERID]);

                    // get id of overseer
                    var overseerId = Utils.ToLong(overseerAccessRow[0][TableOverseerAccessCodesDAO.TBL_COL_OVERSEERID]);

                    if (overseerId == _overseerId)
                    {
                        // update status in database
                        tablePlansAppealsDAO.UpdateStatus(appealId, overseerId, PlanOutcomes.APPEAL_CONSIDERED);

                        // update plan status
                        tablePlansDAO.UpdateOutcome(planId, updateTimesAchieved: false, PlanOutcomes.APPEAL_CONSIDERED);

                        // log it
                        logger.Debug(nameof(LoggingConstants.LogCategories.Plan), $"appealId={appealId} for planId={planId} is considered by overseerId={overseerId}");

                        // back to same view
                        return RedirectToAction("Board");
                    }
                }

                // if we reach here, it is an error
                return Json(new { error = Strings.UnknownError });
            }
            catch (Exception e)
            {
                // return in JSON
                return Json(new { error = e.Message });
            }
        }
        #endregion

        #region public ActionResult RejectAppeal(Guid accessCode, long appealId)
        /// <summary>
        /// Rejects the appeal of user
        /// </summary>
        /// <param name="appealId">id of appeal to reject</param>
        /// <returns></returns>
        public ActionResult RejectAppeal(Guid accessCode, long appealId)
        {
            try
            {
                // get a overseer id by access code
                var overseerAccessRow = tableOverseerAccessCodesDAO.SelectByAccessCode(accessCode);

                // if we didnn't get the row
                if (overseerAccessRow == null)
                {
                    // then access code is invalid
                    throw new Exception();
                }

                // get row for this appeal
                var appealRow = tablePlansAppealsDAO.SelectById(appealId);

                // if we got it
                if (appealRow != null)
                {
                    // get id of plan being udpated
                    var planId = Utils.ToLong(appealRow[TablePlansAppealsDAO.TBL_COL_PLAN_ID]);

                    // get overseer id
                    var _overseerId = Utils.ToLong(appealRow[TablePlansAppealsDAO.TBL_COL_OVERSEERID]);

                    // get id of overseer
                    var overseerId = Utils.ToLong(overseerAccessRow[0][TableOverseerAccessCodesDAO.TBL_COL_OVERSEERID]);

                    if (overseerId == _overseerId)
                    {
                        // update status in database
                        tablePlansAppealsDAO.UpdateStatus(appealId, overseerId, PlanOutcomes.APPEAL_REJECTED);

                        // update plan status
                        tablePlansDAO.UpdateOutcome(planId, updateTimesAchieved: false, PlanOutcomes.APPEAL_REJECTED);

                        // log it
                        logger.Debug(nameof(LoggingConstants.LogCategories.Plan), $"appealId={appealId} for planId={planId} is rejected by overseerId={overseerId}");

                        // back to same view
                        return RedirectToAction("Board");
                    }
                }

                // if we reach here, it is an error
                return Json(new { error = Strings.UnknownError });
            }
            catch (Exception e)
            {
                // return in JSON
                return Json(new { error = e.Message });
            }
        }
        #endregion
    }
}