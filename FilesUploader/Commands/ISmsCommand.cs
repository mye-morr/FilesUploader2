using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using FilesUploader.DAO;
using FilesUploader.Utilities;

namespace FilesUploader.Commands 
{ 

    #region public enum SmsCommands
    public enum SmsCommands
    {
        InsertRow,
        SchemaQuery,
        AchievePlan,
        InsertPlan,
        RemainingPlan,
        InsertEvent,
        AppealCharge,
        Ping,
        DidChore,
        FailedChore,
        HealthyHabit,
        UnhealthyHabit,
        Progress
    }
    #endregion

    /// <summary>
    /// Skeleton of the command
    /// </summary>
    public abstract class ISmsCommand
    {
        // Holds concrete type of this command
        public SmsCommands Type { get; set; }

        // username which triggered this command
        protected string username;

        //userId which triggered this command
        protected long userId;

        // placeholder for table name
        protected string tablename;

        // Constructor
        protected ISmsCommand(SmsCommands type) { Type = type; }

        // Fires this command for execution
        public abstract string Execute(DAO.DAO dao);

        // Fires this command for execution
        public abstract string Execute(List<DAO.DAO> dao);

        // Sets user which triggered this command
        public void SetUser(string username) { this.username = username; }

        // Sets userId which triggered this command
        public void SetUserId(long userId) { this.userId = userId; }

        // Returns table name which is combination of username and tablename
        protected string GetTablename() { return GeneralUtilities.GetTableName(username, tablename); }

        public abstract Dictionary<string, object> GetCommandParams(List<DAO.DAO> daos);
        public abstract Dictionary<string, object> GetCommandParams(DAO.DAO dao);
    }
}