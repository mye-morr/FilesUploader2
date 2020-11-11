using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using FilesUploader.DAO;
using FilesUploader.Utilities;

namespace FilesUploader.Models
{
    /// <summary>
    /// Skeleton of the command
    /// </summary>
    public abstract class SmsCommand
    {
        // Possible commands
        public const string TYPE_INSERT_ROW = "Insert";
        public const string TYPE_SCHEMA_QUERY = "SchemaQuery";
        public const string TYPE_ACHIEVE_PLAN = "AchievePlan";
        public const string TYPE_REMAINING_PLAN = "RemainingPlan";
        public const string TYPE_INSERT_EVENT = "InsertEvent";

        // Command Regex
        public const string REGEX_TABLE_NAME = @"[#]([a-z]|[A-Z])+";

        // Holds concrete type of this command
        public string TYPE;

        // username which triggered this command
        protected string username;

        //userId which triggered this command
        protected long userId;

        // placeholder for table name
        protected string tablename;

        // Constructor
        protected SmsCommand(string type) { TYPE = type; }

        // Fires this command for execution
        public abstract string Execute(DAO.DAO dao);

        // Sets user which triggered this command
        public void SetUser(string username) { this.username = username; }

        // Sets userId which triggered this command
        public void SetUserId(long userId) { this.userId = userId; }

        // Returns table name which is combination of username and tablename
        protected string GetTablename() { return GeneralUtilities.GetTableName(username, tablename); }
    }
}