using FilesUploader.DAO;
using FilesUploader.Handlers;
using FilesUploader.Models;
using FilesUploader.Utilities;
using System;
using System.Collections.Generic;
using System.Web.Mvc;
using Twilio.AspNet.Common;
using Twilio.AspNet.Mvc;
using Twilio.TwiML;

namespace FilesUploader.Controllers
{
    [Authorize(Roles = TableRoleInfoDAO.ROLE_ADMIN)]
    public class SmsController : TwilioController
    {
        // Reference to DAOs
        private readonly TableLoginInfoDAO tableLoginInfoDAO;
        private readonly TableUserDevicesDAO tableUserDevicesDAO;
        private readonly UserTablesDAO userTablesDAO;
        private readonly TablePlansDAO tablePlansDAO;
        private readonly TableTransactionsManagementDAO tableTransactionsManagementDAO;
        private readonly TableOverseerInfoDAO tableOverseerInfoDAO;
        private readonly TablePlansAppealsDAO tablePlansAppealsDAO;
        private readonly TableOverseerAccessCodesDAO tableOverseerAccessCodesDAO;
        private readonly TableUserTimezoneDAO tableUserTimezoneDAO;
        private readonly TableEventsDAO tableEventsDAO;
        private readonly TableGoalsDAO tableGoalsDAO;
        private readonly TableHabitsDAO tableHabitsDAO;
        private readonly TableUsersWalletDAO tableUsersWalletDAO;
        private readonly TableUnplannedEventsDAO tableUnplannedEventsDAO;
        private readonly TableUsersStateDAO tableUsersStateDAO;

        // Reference to handler
        private ReceiveSmsHandler receiveSmsHandler;

        /// <summary>
        /// Just a constructor
        /// </summary>
        public SmsController()
        {
            // instantiate our DAOs
            tableLoginInfoDAO = new TableLoginInfoDAO();
            tableUserDevicesDAO = new TableUserDevicesDAO();
            userTablesDAO = new UserTablesDAO();
            tablePlansDAO = new TablePlansDAO();
            tableTransactionsManagementDAO = new TableTransactionsManagementDAO();
            tableOverseerInfoDAO = new TableOverseerInfoDAO();
            tablePlansAppealsDAO = new TablePlansAppealsDAO();
            tableOverseerAccessCodesDAO = new TableOverseerAccessCodesDAO();
            tableUserTimezoneDAO = new TableUserTimezoneDAO();
            tableEventsDAO = new TableEventsDAO();
            tableGoalsDAO = new TableGoalsDAO();
            tableUsersWalletDAO = new TableUsersWalletDAO();
            tableUnplannedEventsDAO = new TableUnplannedEventsDAO();
            tableHabitsDAO = new TableHabitsDAO();
            tableUsersStateDAO = new TableUsersStateDAO();

            // instantiate our handler
            receiveSmsHandler = new ReceiveSmsHandler(tableLoginInfoDAO, tableUserDevicesDAO, userTablesDAO, tablePlansDAO, tableEventsDAO, tableGoalsDAO, tableHabitsDAO,
                                                      tableTransactionsManagementDAO, tableOverseerInfoDAO, tablePlansAppealsDAO, tableOverseerAccessCodesDAO, tableUserTimezoneDAO,
                                                      tableUsersWalletDAO, tableUnplannedEventsDAO, tableUsersStateDAO);

            // Initialize data store for sms
            TempDataStore.Initialize();
        }

        public ActionResult Index()
        {
            // Pick data from TempData to set to ViewBag
            ViewBag.Smses = TempDataStore.GetAll();

            // Render view
            return View();
        }

        /// <summary>
        /// Invoked by Twilio when a message a received from user
        /// </summary>
        /// <param name="From">Number which sent message</param>
        /// <param name="Body">content of the message</param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public TwiMLResult ReceiveSms(SmsRequest incomingMessage)
        {
            // Form a message for historical purposes
            Sms sms = new Sms()
            {
                From = incomingMessage.From,
                Body = incomingMessage.Body,
                Reply = receiveSmsHandler.HandleRequest(incomingMessage.To, incomingMessage.From, incomingMessage.Body),
                Timestamp = DateTime.Now.ToString()
            };

            //and store it in our list
            TempDataStore.Add(sms);

            // Send the reply
            var response = new MessagingResponse();
            response.Message(sms.Reply);
            return TwiML(response);
        }

        /// <summary>
        /// Clears the sms list which contains the replied smses
        /// </summary>
        /// <returns>Redirects to the Index action</returns>
        public ActionResult Clear()
        {
            // CLear the sms list
            TempDataStore.Clear();

            // and redirect to the page where table was
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Renders Test View
        /// </summary>
        /// <returns></returns>
        public ActionResult Test()
        {
            return View();
        }
    }
}