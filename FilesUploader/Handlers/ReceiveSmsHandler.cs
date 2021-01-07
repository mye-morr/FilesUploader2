using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using FilesUploader.Constants;
using FilesUploader.DAO;
using FilesUploader.Models;
using FilesUploader.Utilities;

namespace FilesUploader.Handlers
{
    /// <summary>
    /// Handles incoming SMS from the user
    /// </summary>
    public class ReceiveSmsHandler
    {
        // reference to DAO
        private TableLoginInfoDAO tableLoginInfoDAO;
        private TableUserDevicesDAO tableUserDevicesDAO;
        private UserTablesDAO userTablesDAO;
        private TablePlansDAO tablePlansDAO;
        private TableTransactionsManagementDAO tableTransactionsManagementDAO;

        /// <summary>
        /// Just a constructor
        /// </summary>
        /// <param name="tableUserInfoDAO"></param>
        public ReceiveSmsHandler(TableLoginInfoDAO tableLoginInfoDAO, TableUserDevicesDAO tableUserDevicesDAO, UserTablesDAO userTablesDAO, 
                                 TablePlansDAO tablePlansDAO, TableTransactionsManagementDAO tableTransactionsManagementDAO)
        {
            this.tableLoginInfoDAO = tableLoginInfoDAO;
            this.tableUserDevicesDAO = tableUserDevicesDAO;
            this.userTablesDAO = userTablesDAO;
            this.tablePlansDAO = tablePlansDAO;
            this.tableTransactionsManagementDAO = tableTransactionsManagementDAO;
        }

        /// <summary>
        /// Handles the incoming SMS
        /// </summary>
        /// <param name="to">number to whcih SMS is sent</param>
        /// <param name="from">mobile number which sent the SMS</param>
        /// <param name="sms">content of the SMS</param>
        /// <returns>response for this incoming SMS, only errors are transmitted back</returns>
        public string HandleRequest(string to, string from, string sms)
        {
            // placeholder for response
            string response = null;

            // STEP - 1 : Determine user of this number
            long userId = tableUserDevicesDAO.Select(from);

            // If we could find a user mapped to this number
            if (userId != -1)
            {
                try
                {
                    // STEP - 2: Find username for this userid
                    string username = tableLoginInfoDAO.GetUserName(userId);

                    // STEP - 3: Get custom tables for this user
                    string[] userTables = userTablesDAO.GetTables(username);

                    // STEP - 4: Get default insert table for this user
                    string defaultInsertTable = tableTransactionsManagementDAO.Select(userId, to);

                    // if events are to be inserted in events table, make table name null
                    // for parser to automatically handle
                    if (TableEventsDAO.TBL_FRIENDLY_NAME.Equals(defaultInsertTable))
                        defaultInsertTable = null;

                    // STEP - 4 : Parse a command
                    SmsCommand command = SmsCommandParser.Parse(sms, userTables, defaultInsertTable);

                    // set userId for it
                    command.SetUserId(userId);

                    // set user for it
                    command.SetUser(username);

                    // STEP - 5 : and excute it
                    response = command.Execute(GetDataSource(command.TYPE));
                }
                catch (Exception ex)
                {
                    // so set ex as it is as response
                    response = ex.Message;
                }
            }
            else
            {
                //  "Unauthorized: This number is not registered"
                response = UIConstants.SMS_ERRORS[0];
            }

            // send what we want to respond
            return response;
        }

        /// <summary>
        /// Gets a data source for the command based on type
        /// </summary>
        /// <returns></returns>
        private DAO.DAO GetDataSource(string commandType)
        {
            switch(commandType)
            {
                case SmsCommand.TYPE_REMAINING_PLAN:
                case SmsCommand.TYPE_ACHIEVE_PLAN: return tablePlansDAO;
                default: return userTablesDAO;
            }
        }
    }
}