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