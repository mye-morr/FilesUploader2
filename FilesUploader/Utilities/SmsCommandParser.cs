using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using FilesUploader.Constants;
using FilesUploader.DAO;
using FilesUploader.Models;

namespace FilesUploader.Utilities
{
    /// <summary>
    /// Parses the user specified sms into a command
    /// </summary>
    public class SmsCommandParser
    {
        // Possible Commands
        // ----------------------------------------
        // #tablename ?
        // #tablename col1-data, col2-data ...

        /// <summary>
        /// Parses the user specified sms and instantiates a sms command object
        /// </summary>
        /// <param name="command">command text</param>
        /// <returns>SmsCommand object</returns>
        public static SmsCommand Parse(string command)
        {
            // Check if this is Achieve Plan Command
            Regex commandRegex = new Regex(AchievePlanCommand.REGEX);
            if (commandRegex.IsMatch(command))
            {
                // return the object of that command
                return new AchievePlanCommand(command.Substring("done".Length).Trim());
            }

            // Check if this is Schema Query Command
            commandRegex = new Regex(SchemaQueryCommand.REGEX);
            if (commandRegex.IsMatch(command))
            {
                // return the object of that command
                return new SchemaQueryCommand(command.Substring("what".Length).Trim());
            }

            // Check if this is Insert Row Command
            commandRegex = new Regex(InsertRowCommand.REGEX);
            if (commandRegex.IsMatch(command))
            {
                // Get the name of table specified in command
                string tablename = command.Split(' ')[1].Trim();

                // extract values to be inserted
                string[] valuesToInsert = command.Substring(command.IndexOf(tablename) + tablename.Length).Trim().Trim().Split(',');

                // return object of this command
                return new InsertRowCommand(tablename, valuesToInsert);
            }

            // Check if this is Remaining Plan Command
            commandRegex = new Regex(RemainingPlanCommand.REGEX);
            if(commandRegex.IsMatch(command))
            {
                // return the object of that command
                return new RemainingPlanCommand(command.Substring("remaining".Length).Trim());
            }

            // If we reach here, means nothing is matching
            // so insert the command data in events table
            return new InsertEventCommand(command.Trim().Split(','));

            // This is no longer a valid case
            // If we reach here, the command is not valid, so throw exception
            // throw new Exception(UIConstants.SMS_ERRORS[2]);
        }
    }
}