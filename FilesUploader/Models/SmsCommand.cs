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

        // Command Regex
        public const string REGEX_TABLE_NAME = @"[#]([a-z]|[A-Z])+";

        // Holds concrete type of this command
        public string TYPE;

        // username which triggered this command
        protected string username;

        // placeholder for table name
        protected string tablename;

        // Constructor
        protected SmsCommand(string type) { TYPE = type; }

        // Fires this command for execution
        public abstract string Execute(UserTablesDAO userTablesDAO);

        // Sets user which triggered this command
        public void SetUser(string username) { this.username = username; }

        // Returns table name which is combination of username and tablename
        protected string GetTablename() { return GeneralUtilities.GetTableName(username, tablename); }
    }
}