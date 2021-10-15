using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using FilesUploader.Constants;
using FilesUploader.DAO;
using FilesUploader.Models;
using FilesUploader.Utilities;
using FilesUploader.Commands;

namespace FilesUploader.Handlers
{
    /// <summary>
    /// Handles incoming SMS from the user
    /// </summary>
    public class ReceiveSmsHandler
    {
        // reference to DAO
        private readonly TableLoginInfoDAO tableLoginInfoDAO;
        private readonly TableUserDevicesDAO tableUserDevicesDAO;
        private readonly UserTablesDAO userTablesDAO;
        private readonly TablePlansDAO tablePlansDAO;
        private readonly TableEventsDAO tableEventsDAO;
        private readonly TableTransactionsManagementDAO tableTransactionsManagementDAO;
        private readonly TableOverseerInfoDAO tableOverseerInfoDAO;
        private readonly TablePlansAppealsDAO tablePlansAppealsDAO;
        private readonly TableUserTimezoneDAO tableUserTimezoneDAO;
        private readonly TableGoalsDAO tableGoalsDAO;
        private readonly TableOverseerAccessCodesDAO tableOverseerAccessCodesDAO;
        private readonly TableUsersWalletDAO tableUsersWalletDAO;
        private readonly TableUnplannedEventsDAO tableUnplannedEventsDAO;
        private readonly TableHabitsDAO tableHabitsDAO;
        private readonly TableUsersStateDAO tableUsersStateDAO;

        /// <summary>
        /// Just a constructor
        /// </summary>
        public ReceiveSmsHandler(TableLoginInfoDAO tableLoginInfoDAO, TableUserDevicesDAO tableUserDevicesDAO, UserTablesDAO userTablesDAO, 
                                 TablePlansDAO tablePlansDAO, TableEventsDAO tableEventsDAO, TableGoalsDAO tableGoalsDAO, TableHabitsDAO tableHabitsDAO,
                                 TableTransactionsManagementDAO tableTransactionsManagementDAO,
                                 TableOverseerInfoDAO tableOverseerInfoDAO, TablePlansAppealsDAO tablePlansAppealsDAO, TableOverseerAccessCodesDAO tableOverseerAccessCodesDAO,
                                 TableUserTimezoneDAO tableUserTimezoneDAO, TableUsersWalletDAO tableUsersWalletDAO, TableUnplannedEventsDAO tableUnplannedEventsDAO,
                                 TableUsersStateDAO tableUsersStateDAO)
        {
            this.tableLoginInfoDAO = tableLoginInfoDAO;
            this.tableUserDevicesDAO = tableUserDevicesDAO;
            this.userTablesDAO = userTablesDAO;
            this.tablePlansDAO = tablePlansDAO;
            this.tableHabitsDAO = tableHabitsDAO;
            this.tableEventsDAO = tableEventsDAO;
            this.tableGoalsDAO = tableGoalsDAO;
            this.tableTransactionsManagementDAO = tableTransactionsManagementDAO;
            this.tableOverseerInfoDAO = tableOverseerInfoDAO;
            this.tablePlansAppealsDAO = tablePlansAppealsDAO;
            this.tableOverseerAccessCodesDAO = tableOverseerAccessCodesDAO;
            this.tableUserTimezoneDAO = tableUserTimezoneDAO;
            this.tableUsersWalletDAO = tableUsersWalletDAO;
            this.tableUnplannedEventsDAO = tableUnplannedEventsDAO;
            this.tableUsersStateDAO = tableUsersStateDAO;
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

                    // STEP - 4 : Parse a command
                    ISmsCommand command = SmsCommandParser.Parse(sms, userTables, defaultInsertTable, CommunicationUtilities.GetDefaultPhoneNumber().Equals(to));

                    // set userId for it
                    command.SetUserId(userId);

                    // set user for it
                    command.SetUser(username);

                    if(command is AppealPlanCommand)
                    {
                        // STEP - 5 : and excute it
                        response = command.Execute(new List<DAO.DAO> { tablePlansDAO, tableOverseerInfoDAO, tablePlansAppealsDAO, tableOverseerAccessCodesDAO });
                    }
                    else if(command is InsertPlanCommand)
                    {
                        // STEP - 5 : and execute it
                        response = command.Execute(new List<DAO.DAO> { tableUserTimezoneDAO, tablePlansDAO });
                    }
                    else if (command is InsertEventCommand)
                    {
                        // STEP - 5 : and execute it
                        response = command.Execute(new List<DAO.DAO> { userTablesDAO, tableGoalsDAO, tableEventsDAO, tableUsersWalletDAO, tableHabitsDAO, tableUserTimezoneDAO, tableUsersStateDAO });
                    }
                    else if(command is ProgressCommand)
                    {
                        // STEP - 5 : and execute it
                        response = command.Execute(new List<DAO.DAO> { tableEventsDAO, tableUserTimezoneDAO });
                    }
                    else
                    {
                        // STEP - 5 : and excute it
                        response = command.Execute(GetDataSource(command.Type));
                    }

                    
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
        private DAO.DAO GetDataSource(SmsCommands commandType)
        {
            switch(commandType)
            {
                case SmsCommands.Ping: return null;
                case SmsCommands.RemainingPlan:
                case SmsCommands.AchievePlan: return tablePlansDAO;
                case SmsCommands.DidChore:
                case SmsCommands.FailedChore:    return tableUsersWalletDAO;
                case SmsCommands.HealthyHabit:
                case SmsCommands.UnhealthyHabit: return tableUnplannedEventsDAO;
                default: return userTablesDAO;
            }
        }
    }
}