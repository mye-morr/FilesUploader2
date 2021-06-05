using FilesUploader.Constants;
using FilesUploader.DAO;
using FilesUploader.Models.Dashboard;
using FilesUploader.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using static FilesUploader.Constants.EventConstants;

namespace FilesUploader.Controllers
{
    [Authorize(Roles = TableRoleInfoDAO.ROLE_ADMIN_SUPERUSER)]
    public class DashboardController : BaseController
    {
        #region DAOs
        private readonly TableEventsDAO tableEventsDAO;
        private readonly TableUsersWalletDAO tableUsersWalletDAO;
        private readonly TableUserTimezoneDAO tableUserTimezoneDAO;
        #endregion

        #region CTOR
        public DashboardController()
        {
            tableEventsDAO = new TableEventsDAO();
            tableUsersWalletDAO = new TableUsersWalletDAO();
            tableUserTimezoneDAO = new TableUserTimezoneDAO();
        }
        #endregion

        #region public ActionResult Index()
        /// <summary>
        /// Renders view for the given date
        /// </summary>
        /// <param name="date">mm/dd/yyyy</param>
        /// <returns></returns>
        public ActionResult Index(string date)
        {
            // if user is logged in 
            if (HasValidUserId)
            {
                // populate menu items
                base.PopulateViewBag("Dashboard");

                // get date object
                var dateObj = !string.IsNullOrEmpty(date) ? DateTimeUtilities.ToDateTime(date, DateTimeConstants.MM_DD_YY) : DateTime.Now;

                // instantiate the model
                DashboardModel dashboardModel = new DashboardModel() { Date = DateTimeUtilities.ToDate(dateObj) };

                // get events for this date
                var events = tableEventsDAO.SelectAll(UserId, dateObj);

                // if we got something
                if(events?.Count > 0)
                {
                    // go over each one
                    foreach(var evt in events)
                    {
                        var desc = evt[TableEventsDAO.TBL_COL_DESC];
                        var category = evt[TableEventsDAO.TBL_COL_CATEGORY];
                        var points = Utils.ToInt(evt[TableEventsDAO.TBL_COL_POINTS]);
                        var hasAmount = evt[TableEventsDAO.TBL_COL_AMOUNT] == null ? false : true;
                        var amount = Utils.ToLong(evt[TableEventsDAO.TBL_COL_AMOUNT]);
                        var amountDollar = Utils.ToDollar(amount);
                        var mins = Utils.ToInt(evt[TableEventsDAO.TBL_COL_APPROX_TIME]);
                        var type = (EventTypes)Enum.Parse(typeof(EventTypes), evt[TableEventsDAO.TBL_COL_TYPE]);

                        switch(type)
                        {
                            case EventTypes.Session:
                            case EventTypes.Unplanned:
                            case EventTypes.Planned:
                                {
                                    if(hasAmount)
                                    {
                                        dashboardModel.EventsRows.Add(new AmountEventRow()
                                        {
                                            Desc = desc,
                                            Amount = amountDollar,
                                            Type = type
                                        });
                                    }
                                    else
                                    {
                                        dashboardModel.EventsRows.Add(new PointsEventRow()
                                        {
                                            Desc = desc,
                                            Points = points,
                                            Type = type
                                        });
                                    }


                                    break;
                                }

                            default:
                            case EventTypes.Timed:
                                {
                                    dashboardModel.EventsRows.Add(new ScheduleEventRow()
                                    {
                                        Desc = desc,
                                        Category = category,
                                        Time = mins,
                                        Type = type
                                    });
                                    break;
                                }
                        }
                    }
                }

                // get timezone of user
                var userTimezone = tableUserTimezoneDAO.Select(UserId);

                // get wallet rows
                var walletRows = tableUsersWalletDAO.Select(UserId);

                // if we got something
                if(walletRows?.Count > 0)
                {
                    // go over each one
                    long balance = 0;
                    foreach(var walletRow in walletRows)
                    {
                        var desc = walletRow[TableUsersWalletDAO.TBL_COL_DESCR];
                        var amount = Utils.ToLong(walletRow[TableUsersWalletDAO.TBL_COL_AMOUNT]);
                        var dt = DateTimeUtilities.ToDateTime(walletRow[TableUsersWalletDAO.TBL_COL_DATETIME]);
                        balance += amount;
                        // add the row
                        dashboardModel.WalletRows.Add(new WalletRow()
                        {
                            AmountCents = amount,
                            Amount = Utils.ToDollar(amount),
                            DateTime = DateTimeUtilities.ToString(DateTimeUtilities.GetDateTime(dt, userTimezone).ToDateTime()),
                            Desc = desc
                        });
                    }

                    // set to model
                    dashboardModel.WalletBalance = Utils.ToDollar(balance);
                }

                return View(dashboardModel);
            }
            else
            {
                // send to login
                return RedirectToLoginPage();
            }
        }
        #endregion

        #region public ActionResult History()
        /// <summary>
        /// Renders the history page
        /// </summary>
        /// <returns></returns>
        public ActionResult History()
        {
            // if we have session
            if(HasValidUserId)
            {
                // populate menu items
                base.PopulateViewBag("Dashboard");

                // instantitate the model
                var historyModel = new HistoryModel();
                
                // get timezone of user
                var userTimezone = tableUserTimezoneDAO.Select(UserId);

                // select all events for user ordered by date, time desc
                var events = tableEventsDAO.SelectAllWithAmtOrPoints(UserId);

                // if we got something
                if(events?.Count > 0)
                {
                    // go over aech one
                    foreach(var evt in events)
                    {
                        var desc = evt[TableEventsDAO.TBL_COL_DESC];
                        var category = evt[TableEventsDAO.TBL_COL_CATEGORY];
                        var points = Utils.ToInt(evt[TableEventsDAO.TBL_COL_POINTS]);
                        var hasAmount = evt[TableEventsDAO.TBL_COL_AMOUNT] == null ? false : true;
                        var amount = Utils.ToLong(evt[TableEventsDAO.TBL_COL_AMOUNT]);
                        var amountDollar = Utils.ToDollar(amount);
                        var mins = Utils.ToInt(evt[TableEventsDAO.TBL_COL_APPROX_TIME]);
                        var date = evt[TableEventsDAO.TBL_COL_DATE];
                        var time = evt[TableEventsDAO.TBL_COL_TIME];
                        var dateTime = DateTimeUtilities.GetStartDate(date, time);
                        var dateTimeInUserTimeZone = DateTimeUtilities.GetDateTime(dateTime, userTimezone).ToDateTime();
                        var type = (EventTypes)Enum.Parse(typeof(EventTypes), evt[TableEventsDAO.TBL_COL_TYPE]);

                        switch (type)
                        {
                            case EventTypes.Session:
                            case EventTypes.Unplanned:
                            case EventTypes.Planned:
                                {
                                    if (hasAmount)
                                    {
                                        historyModel.EventsRows.Add(new AmountEventRow()
                                        {
                                            Date = dateTimeInUserTimeZone,
                                            Desc = desc,
                                            Amount = amountDollar,
                                            Type = type
                                        });
                                    }
                                    else
                                    {
                                        historyModel.EventsRows.Add(new PointsEventRow()
                                        {
                                            Date = dateTimeInUserTimeZone,
                                            Desc = desc,
                                            Points = points,
                                            Type = type
                                        });
                                    }

                                    break;
                                }
                        }
                    }
                }

                // render view
                return View(historyModel);
            }
            else
            {
                return RedirectToLoginPage();
            }
        }
        #endregion
    }
}