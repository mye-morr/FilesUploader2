using FilesUploader.DAO;
using FilesUploader.Utilities;
using NodaTime;
using NodaTime.Text;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using static FilesUploader.Constants.LoggingConstants;
using static FilesUploader.Constants.PlanConstants;

namespace FilesUploader.Commands
{
    /// <summary>
    /// Command for inserting plans via SMS
    /// </summary>
    public class InsertPlanCommand : ISmsCommand
    {
        // refernce to logger
        private readonly ILogger logger;

        // Regular expression for this command
        public const string REGEX = @"plan(.*)(?:(\d{1,2}\/\d{1,2}\s*\d{1,2}(?:am|pm))|(\s\d*))(\s\d*\.?\d*$)";
        //                                ----    ----------------------------------  OR -----  -------------
        //                                Name                 Time                       Mins     Amount
        //                                Group-0              Group-1                    Grp-2    Group-3
        //                                Value-0              Value-1                    Val-2    Value-3
        //  Possible Inputs                 ✓                   ✓                                   ✓
        //                                  ✓                                               ✓       ✓

        protected string name;
        protected DateTime committedDate;
        protected long committedAmount;
        protected string[] groups;

        // Constuctor
        public InsertPlanCommand(string[] groups) : base(SmsCommands.InsertPlan)
        {
            this.groups = groups;
            this.tablename = TablePlansDAO.TBL_NAME;
            logger = new Logger<InsertPlanCommand>();
        }

        // Gets command parameters for debugging
        #region public override Dictionary<string, object> GetCommandParams(...)
        public override Dictionary<string, object> GetCommandParams(DAO.DAO dao) { throw new NotImplementedException(); }
        public override Dictionary<string, object> GetCommandParams(List<DAO.DAO> dao)
        {
            Dictionary<string, object> commandParams = new Dictionary<string, object>();

            try
            {
                // get DAOs
                TableUserTimezoneDAO tableUserTimezoneDAO = (TableUserTimezoneDAO)dao[0];
                TablePlansDAO tablePlansDAO = (TablePlansDAO)dao[1];

                // parse values from the groups into class variables
                ParseCommandValues(groups, tableUserTimezoneDAO.Select(userId));

                commandParams.Add("planName", name);
                commandParams.Add("committedDate", committedDate);
                commandParams.Add("committedAmount", Utils.ToDollar(committedAmount));
                commandParams.Add("response", null);
            }
            catch(Exception e)
            {
                commandParams.Add("response", e.Message);
            }
            
            return commandParams;
        }
        #endregion

        /// <summary>
        /// Parses the values for the command
        /// </summary>
        /// <param name="groups">
        ///     group[0]     -       Name
        ///     group[1]     -       Absolute Date / Time
        ///     group[2]     -       Minutes from now
        ///     group[3]     -       Amount
        /// </param>
        protected void ParseCommandValues(string[] groups, string userTimezoneName)
        {
            // plan abc def 200 .5
            // plan <name may have space> <DeadlineInMinutesFromNow> <CommittmentAmount>

            // plan abc def 4/24 3pm .5'
            // plan <name may have space> <absolute date time> <CommittmentAmount>

            // if not in syntax, throw

            // since we expect four groups
            // we can't move ahead, if this is not the case
            if (groups.Length != 4)
                throw new Exception(Strings.SmsCommandInvalid);

            // get name from command
            name = groups[0];

            // If date is not given
            if(string.IsNullOrEmpty(groups[1]))
            {
                // means user has provided minutes from now
                committedDate = DateTime.UtcNow.AddMinutes(Utils.ToInt(groups[2]));
            }
            else
            {
                // format in which user will provide date/time
                var formatString = "M/d h:mtt";

                // if time separator is not present
                if (!groups[1].Contains(":"))
                {
                    // the consider only hour parsing
                    formatString = "M/d htt";
                }

                committedDate = DateTime.ParseExact(groups[1], formatString, CultureInfo.InvariantCulture);
                // if time zone is not empty
                if (!string.IsNullOrEmpty(userTimezoneName))
                    committedDate = DateTimeUtilities.ToUtc(committedDate, userTimezoneName);
                else
                    committedDate = committedDate.ToUniversalTime();    // consider user timezone as server timezone
            }

            // get the amount committed by the user
            committedAmount = Utils.ToCents(Utils.ToDouble(groups[3]).Value);
        }

        public override string Execute(DAO.DAO dao)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Core function of this command
        /// </summary>
        /// <param name="dao"></param>
        /// <returns></returns>
        public override string Execute(List<DAO.DAO> dao)
        {
            // get DAOs
            TableUserTimezoneDAO tableUserTimezoneDAO = (TableUserTimezoneDAO)dao[0];
            TablePlansDAO tablePlansDAO = (TablePlansDAO)dao[1];

            // parse values from the groups into class variables
            ParseCommandValues(groups, tableUserTimezoneDAO.Select(userId));

            // now that we have everything, let us save the plan in database
            tablePlansDAO.InsertRow(name, committedDate, timesPlanned: 1, userId, PlanOutcomes.IN_PROGRESS, committedAmount);

            // insert log
            logger.Debug(nameof(LogCategories.Plan), $"Plan Created via SMS for userId={ userId }, name={ name }, committedDateUtc={ committedDate }, amount={ committedAmount }");

            // we have nothing to return
            return null;
        }
    }
}