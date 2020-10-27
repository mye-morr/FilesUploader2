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
                return new AchievePlanCommand(command.Substring(6).Trim());
            }

            // Check if this is Schema Query Command
            commandRegex = new Regex(SchemaQueryCommand.REGEX);
            if (commandRegex.IsMatch(command))
            {
                // return the object of that command
                return new SchemaQueryCommand(GetTableName(command));
            }

            // Check if this is Insert Row Command
            commandRegex = new Regex(InsertRowCommand.REGEX);
            if (commandRegex.IsMatch(command))
            {
                // Get the name of table specified in command
                string tablename = GetTableName(command);

                // extract values to be inserted
                string[] valuesToInsert = command.Substring(tablename.Length + 1).Trim().Split(';');

                // return object of this command
                return new InsertRowCommand(tablename, valuesToInsert);
            }

            // If we reach here, the command is not valid, so throw exception
            throw new Exception(UIConstants.SMS_ERRORS[2]);
        }

        /// <summary>
        /// Gets a table name form the command
        /// </summary>
        /// <param name="command">command as given by user</param>
        /// <returns>table name from command</returns>
        private static string GetTableName(string command)
        {
            // extract table name from the command i.e. after #
            return new Regex(SmsCommand.REGEX_TABLE_NAME).Match(command).Value.Substring(1).Trim();
        }
    }
}