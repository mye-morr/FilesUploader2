using FilesUploader.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Commands
{
    public class PingCommand : ISmsCommand
    {
        // Regular expression for this command
        public const string REGEX = @"(ping)\s*";

        // refernce to logger
        private readonly ILogger logger;

        /// <summary>
        /// Construtor
        /// </summary>
        public PingCommand() : base(SmsCommands.Ping)
        {
            logger = new Logger<PingCommand>();
        }

        // Gets command parameters for debugging
        #region public override Dictionary<string, object> GetCommandParams(...)
        public override Dictionary<string, object> GetCommandParams(List<DAO.DAO> dao) { throw new NotImplementedException(); }
        public override Dictionary<string, object> GetCommandParams(DAO.DAO dao)
        {
            Dictionary<string, object> commandParams = new Dictionary<string, object>();
            commandParams.Add("response", Strings.SmsResponseServerIsUp);
            return commandParams;
        }
        #endregion

        /// <summary>
        /// Executes the command
        /// </summary>
        /// <param name="dao">null, as we don't need DAO for command execution</param>
        /// <returns></returns>
        public override string Execute(DAO.DAO dao)
        {
            // insert a log
            logger.Debug(typeof(SmsCommands).Name, Strings.SmsResponseServerIsUp);

            // respond that we can accept commands
            return Strings.SmsResponseServerIsUp;
        }

        public override string Execute(List<DAO.DAO> dao)
        {
            throw new NotImplementedException();
        }
    }
}