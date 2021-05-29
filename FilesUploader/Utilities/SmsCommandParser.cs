using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using FilesUploader.Constants;
using FilesUploader.DAO;
using FilesUploader.Models;
using FilesUploader.Commands;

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
        /// <param name="userTables">custom tables of this user</param>
        /// <param name="insertTableName">name of the table where inserts should go if mapped to phone number</param>
        /// <returns>SmsCommand object</returns>
        public static ISmsCommand Parse(string command, string[] userTables, string insertTableName, bool sentToDefaultNumber)
        {
            // -------------------------------------------------------------------------------------
            // We will insert the command the user's mapped table, if table insert name is given
            // -------------------------------------------------------------------------------------
            if (insertTableName != null)
            {
                // if name is that of events table
                if (insertTableName.Equals(TableEventsDAO.TBL_FRIENDLY_NAME))
                {
                    // -----------------------------------------------------------------------------
                    // we will insert the command in the TblEvents table
                    // -----------------------------------------------------------------------------

                    // so insert the command data in events table
                    return new InsertEventCommand(command);
                }
                else
                {
                    // extract values to be inserted
                    string[] valuesToInsert = command.Trim().Split(',').Select(value => value.Trim()).ToArray();

                    // insert into custom table
                    return new InsertRowCommand(insertTableName, valuesToInsert);
                }
            }
            else
            {
                // -----------------------------------------------------------------------------
                // If the first word of the command is a reserved keyword, we must process
                // accordingly. So let us start with checking if first word is reserved or not
                // For this we will match command with commands (regex) we have
                // -----------------------------------------------------------------------------

                // Check if this is a Ping Command only if the message is sent to the default number
                Regex commandRegex = new Regex(PingCommand.REGEX);
                if (sentToDefaultNumber && commandRegex.IsMatch(command))
                {
                    // return the object of that command
                    return new PingCommand();
                }

                // Check if this is Progress command
                commandRegex = new Regex(ProgressCommand.REGEX);
                if (commandRegex.IsMatch(command))
                {
                    // return the object of that command
                    return new ProgressCommand();
                }

                // Check if this is Insert Plan Command
                commandRegex = new Regex(InsertPlanCommand.REGEX);
                if (commandRegex.IsMatch(command))
                {
                    // return the object of that command
                    return new InsertPlanCommand(Utils.ToArray(commandRegex.Match(command).Groups));
                }

                // Check if this is Achieve Plan Command
                commandRegex = new Regex(AchievePlanCommand.REGEX);
                if (commandRegex.IsMatch(command))
                {
                    // return the object of that command
                    return new AchievePlanCommand(command.Substring("completed".Length).Trim());
                }

                // Check if this is Schema Query Command
                commandRegex = new Regex(SchemaQueryCommand.REGEX);
                if (commandRegex.IsMatch(command))
                {
                    // return the object of that command
                    return new SchemaQueryCommand(command.Substring("what".Length).Trim());
                }

                // Check if this is Remaining Plan Command
                commandRegex = new Regex(RemainingPlanCommand.REGEX);
                if (commandRegex.IsMatch(command))
                {
                    // return the object of that command
                    return new RemainingPlanCommand(command.Substring("remaining".Length).Trim());
                }

                // Check if this is Appeal Plan Command
                commandRegex = new Regex(AppealPlanCommand.REGEX);
                if (commandRegex.IsMatch(command))
                {
                    string NAME_REGEX = @"appeal?(\s+[\w\d]+[\w\d\s]+?)for?[\w\d\s]*";
                    var nameRegex = new Regex(NAME_REGEX);
                    var match = nameRegex.Match(command);
                    string overseerName = match.Groups[1].Value.Trim();

                    string PLAN_NAME_REGEX = @"appeal?[\w\d\s]+?for?(\s+[\w\d]+?[\w\d\s]+?)reason?[\w\d\s]*";
                    var planNameRegex = new Regex(PLAN_NAME_REGEX);
                    match = planNameRegex.Match(command);
                    string planName = match.Groups[1].Value.Trim();

                    string REASON_REGEX = @"appeal?[\w\d\s]+?for[\w\d\s]+?reason?(\s+[\w\d]+?[\w\d\s]+)";
                    var reasonRegex = new Regex(REASON_REGEX);
                    match = reasonRegex.Match(command);
                    string failureReason = match.Groups[1].Value.Trim();

                    // return the object of that command
                    return new AppealPlanCommand(overseerName, planName, failureReason);
                }

                // -----------------------------------------------------------------------------
                // If we reach here, means none of the above matched, so now check if the first 
                // word of the command is one of the user tables
                // -----------------------------------------------------------------------------

                // try getting first word of this command, it's name matches with any user tables
                string userTablename = GetFirstWordIfUserTable(userTables, command);

                // if we could get that first word is a tablename of custom table
                if (userTablename != null)
                {
                    // Check if this is Insert Row Command
                    commandRegex = new Regex(InsertRowCommand.REGEX.Replace("TBL", userTablename));
                    if (commandRegex.IsMatch(command))
                    {
                        // Get the name of table specified in command
                        string tablename = userTablename;

                        // extract values to be inserted
                        string[] valuesToInsert = command.Substring(command.IndexOf(tablename) + tablename.Length).Trim().Trim().Split(',').Select(value => value.Trim()).ToArray();

                        // return object of this command
                        return new InsertRowCommand(tablename, valuesToInsert);
                    }
                }

                // -----------------------------------------------------------------------------
                // Now that nothing matched, we will insert the command in the TblEvents table
                // -----------------------------------------------------------------------------

                // If we reach here, means nothing is matching
                // so insert the command data in events table
                return new InsertEventCommand(command);
            }

            // If we reach here, the command is not valid, so throw exception
            //throw new Exception(UIConstants.SMS_ERRORS[2]);
        }

        #region private static string GetFirstWordIfUserTable(string[] userTables, string command)
        /// <summary>
        /// Checks if the first word of command matches any user table's name
        /// </summary>
        /// <param name="userTables">array of user tables</param>
        /// <param name="command">command text</param>
        /// <returns></returns>
        private static string GetFirstWordIfUserTable(string[] userTables, string command)
        {
            // split command based on space
            string[] words = command.Split(' ');

            // placeholder for first word
            string firstWord = command;

            // if we could split words
            if(words != null && words.Length > 0)
            {
                // pick first word
                firstWord = words[0];
            }

            // go over each tablename
            foreach(var userTable in userTables)
            {
                // if they match
                if (firstWord.ToLower().Equals(userTable.ToLower()))
                    return firstWord;
            }

            // if we reach here, if couldn't find a match
            return null;
        }
        #endregion

    }
}