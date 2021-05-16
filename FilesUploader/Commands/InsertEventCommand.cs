using FilesUploader.Constants;
using FilesUploader.DAO;
using FilesUploader.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Commands
{
    /// <summary>
    /// Command for inserting values in TblEvents
    /// </summary>
    public class InsertEventCommand : ISmsCommand
    {
        // placeholders
        private List<string> values;

        private ILogger logger;

        /// <summary>
        /// Construtor
        /// </summary>
        /// <param name="valuesToInsert">values to be inserted</param>
        public InsertEventCommand(string[] valuesToInsert) : base(SmsCommands.InsertEvent)
        {
            logger = new Logger<InsertEventCommand>();
            this.tablename = TableEventsDAO.TBL_NAME;
            this.values = new List<string>(valuesToInsert);
        }

        // Gets command parameters for debugging
        #region public override Dictionary<string, object> GetCommandParams(...)
        public override Dictionary<string, object> GetCommandParams(DAO.DAO dao) { throw new NotImplementedException(); }
        public override Dictionary<string, object> GetCommandParams(List<DAO.DAO> daos)
        {
            Dictionary<string, object> commandParams = new Dictionary<string, object>();

            try
            {
                UserTablesDAO userTablesDAO = daos[0] as UserTablesDAO;
                TableGoalsDAO tableGoalsDAO = daos[1] as TableGoalsDAO;
                TableEventsDAO tableEventsDAO = daos[2] as TableEventsDAO;

                // placeholder for value to return
                string returnValue = null;


                for (int i = 0; i < values.Count; i++)
                {
                    commandParams.Add($"value[{i}]", values[i]);
                }

                // find if user has any daily errands
                var errands = tableGoalsDAO.Select(userId,
                                Models.Goals.GoalTypes.Daily,
                                DateTime.UtcNow.Date.StartOfWeek(DayOfWeek.Monday),
                                Models.Goals.GoalCategories.Errand,
                                errandTxt: values[1]);

                // if we got any daily errand goal for this errand
                if (errands != null)
                {
                    // query database to find this errand entry for today
                    var errandToday = tableEventsDAO.SelectAll(userId, DateTime.UtcNow, values[1]);

                    var errandGoalCommittedCount = Utils.ToInt(errands[0][TableGoalsDAO.TBL_COL_DURATION]);
                    var errandSoFarInADay = errandToday?.Count;
                    var timesRemaining = (errandGoalCommittedCount - errandSoFarInADay);

                    // if errand is remaining
                    if (timesRemaining > 0)
                    {
                        // send reply
                        commandParams.Add($"response", String.Format(Strings.SmsOutboundEventInsertErrandRemaining, timesRemaining));
                    }
                    else
                    {
                        // send reply
                        commandParams.Add($"response", Strings.SmsOutboundEventInsertErrandAchieved);
                    }
                }

                // A errand may be set for daily as well as weeky
                // hence if we didn't reach to conclusion above, then 
                // query weekly data
                if (returnValue == null)
                {
                    // query if we have any weekly errand goal for this errand
                    errands = tableGoalsDAO.Select(userId,
                                Models.Goals.GoalTypes.Weekly,
                                DateTime.UtcNow.Date.StartOfWeek(DayOfWeek.Monday).Date,
                                Models.Goals.GoalCategories.Errand,
                                errandTxt: values[1]);

                    // if we got any goal for week for this errand
                    if (errands != null)
                    {
                        // get week start / end
                        var weekStart = DateTime.UtcNow.Date.StartOfWeek(DayOfWeek.Monday).Date;
                        var weekEnd = weekStart.AddDays(6);

                        // query database to find this errand entry for this week
                        var errandWeekly = tableEventsDAO.SelectAll(userId, weekStart, weekEnd, values[1]);

                        var errandGoalCommittedCount = Utils.ToInt(errands[0][TableGoalsDAO.TBL_COL_DURATION]);
                        var errandSoFarInADay = errandWeekly?.Count;
                        var timesRemaining = (errandGoalCommittedCount - errandSoFarInADay);

                        // if errand is remaining
                        if (timesRemaining > 0)
                        {
                            // send reply
                            commandParams.Add($"response", String.Format(Strings.SmsOutboundEventInsertErrandRemaining, timesRemaining));
                        }
                        else
                        {
                            // send reply
                            commandParams.Add($"response", Strings.SmsOutboundEventInsertErrandAchieved);
                        }
                    }
                }

            }
            catch (Exception e)
            {
                commandParams.Add("response", e.Message);
            }

            return commandParams;
        }
        #endregion

        public override string Execute(List<DAO.DAO> daos)
        {
            // placeholder for value to return
            string returnValue = null;

            // If we have a valid table name 
            if (!string.IsNullOrEmpty(tablename) &&
                // and values
                (values != null && values.Count > 0))
            {
                UserTablesDAO userTablesDAO = daos[0] as UserTablesDAO;
                TableGoalsDAO tableGoalsDAO = daos[1] as TableGoalsDAO;
                TableEventsDAO tableEventsDAO = daos[2] as TableEventsDAO;

                // invoke overridden function
                Execute(userTablesDAO);

                // find if user has any daily errands
                var errands = tableGoalsDAO.Select(userId, 
                                Models.Goals.GoalTypes.Daily, 
                                DateTime.UtcNow.Date.StartOfWeek(DayOfWeek.Monday), 
                                Models.Goals.GoalCategories.Errand,
                                errandTxt: values[1]);

                // if we got any daily errand goal for this errand
                if(errands != null)
                {
                    // query database to find this errand entry for today
                    var errandToday = tableEventsDAO.SelectAll(userId, DateTime.UtcNow, values[1]);

                    var errandGoalCommittedCount = Utils.ToInt(errands[0][TableGoalsDAO.TBL_COL_DURATION]);
                    var errandSoFarInADay = errandToday?.Count;
                    var timesRemaining= (errandGoalCommittedCount - errandSoFarInADay);

                    // if errand is remaining
                    if(timesRemaining > 0)
                    {
                        // send reply
                        returnValue = String.Format(Strings.SmsOutboundEventInsertErrandRemaining, timesRemaining);
                        logger.Debug(typeof(InsertEventCommand).Name, $"Sending response={returnValue} as found daily errand");
                    }
                    else
                    {
                        // send reply
                        returnValue = Strings.SmsOutboundEventInsertErrandAchieved;
                        logger.Debug(typeof(InsertEventCommand).Name, $"Sending response={returnValue} as found daily errand");
                    }
                }
                
                // A errand may be set for daily as well as weeky
                // hence if we didn't reach to conclusion above, then 
                // query weekly data
                if(returnValue == null)
                {
                    // query if we have any weekly errand goal for this errand
                    errands = tableGoalsDAO.Select(userId,
                                Models.Goals.GoalTypes.Weekly,
                                DateTime.UtcNow.Date.StartOfWeek(DayOfWeek.Monday).Date,
                                Models.Goals.GoalCategories.Errand,
                                errandTxt: values[1]);

                    // if we got any goal for week for this errand
                    if(errands != null)
                    {
                        // get week start / end
                        var weekStart = DateTime.UtcNow.Date.StartOfWeek(DayOfWeek.Monday).Date;
                        var weekEnd = weekStart.AddDays(6);

                        // query database to find this errand entry for this week
                        var errandWeekly= tableEventsDAO.SelectAll(userId, weekStart, weekEnd, values[1]);

                        var errandGoalCommittedCount = Utils.ToInt(errands[0][TableGoalsDAO.TBL_COL_DURATION]);
                        var errandSoFarInADay = errandWeekly?.Count;
                        var timesRemaining = (errandGoalCommittedCount - errandSoFarInADay);

                        // if errand is remaining
                        if (timesRemaining > 0)
                        {
                            // send reply
                            returnValue = String.Format(Strings.SmsOutboundEventInsertErrandRemaining, timesRemaining);
                            logger.Debug(typeof(InsertEventCommand).Name, $"Sending response={returnValue} as found weekly errand");
                        }
                        else
                        {
                            // send reply
                            returnValue = Strings.SmsOutboundEventInsertErrandAchieved;
                            logger.Debug(typeof(InsertEventCommand).Name, $"Sending response={returnValue} as found daily errand");
                        }
                    }
                }

            }

            // return what we found
            return returnValue;
        }

        public override string Execute(DAO.DAO dao)
        {
            // If we have a valid table name 
            if (!string.IsNullOrEmpty(tablename) &&
                // and values
                (values != null && values.Count > 0))
            {
                UserTablesDAO userTablesDAO = dao as UserTablesDAO;

                // first get columns in this table
                string[] colnames = userTablesDAO.GetColumns(tablename);

                // placeholder for insert query col names for values
                string valsInsertStr = string.Empty;

                // placeholder for insert query col names
                string colsInsertStr = string.Empty;

                // add userId to values
                values.Insert(0, userId.ToString());

                // go over each column, value of this table, skip first column
                for (int valueInx = 0, colInx = 1; valueInx < values.Count; valueInx++, colInx++)
                {
                    // append name to cols value string
                    colsInsertStr += "[" + colnames[colInx] + "],";

                    // append name to cols value string
                    valsInsertStr += "@" + colnames[colInx] + ",";

                    // trim value
                    if (values[valueInx] != null)
                        values[valueInx] = values[valueInx].Trim();
                }

                // remove last comma
                valsInsertStr = valsInsertStr.Trim(',');
                colsInsertStr = colsInsertStr.Trim(',');

                // and fire it
                int rowsInserted = userTablesDAO.Insert(tablename, colsInsertStr, valsInsertStr, values.ToArray<string>());

                // If row could not be inserted
                if (rowsInserted != 1)
                {
                    // then set appropriate code
                    // "Error: Failed to insert row"
                    throw new Exception(UIConstants.SMS_ERRORS[3]);
                }
            }

            return null;
        }
    }
}