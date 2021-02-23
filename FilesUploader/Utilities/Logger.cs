using FilesUploader.DAO;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace FilesUploader.Utilities
{
    #region public interface ILogger
    public interface ILogger
    {
        void Debug(string category, string msg, string clob = "", string extraInfo = "");
        void Error(string category, string msg, string clob = "", string extraInfo = "");
        void Info(string category, string msg, string clob = "", string extraInfo = "");
        void Verbose(string category, string msg, string clob = "", string extraInfo = "");
    }
    #endregion

    #region public enum LoggingLevels
    public enum LoggingLevels
    {
        Off = 0,
        Error = 1,
        Info = 2,
        Debug = 3,
        Verbose = 4
    }
    #endregion

    /// <summary>
    /// Simple database logger
    /// </summary>
    public class Logger<T> : ILogger
    {
        // reference to DAO
        private readonly TblLogsDAO tblLogs;
        private readonly string LOG_LEVEL = ConfigurationManager.AppSettings["LOG_LEVEL"];
        private readonly LoggingLevels logLevel;
        private readonly string loggerClass;

        // Constructor
        public Logger()
        {
            tblLogs = new TblLogsDAO();
            Enum.TryParse(LOG_LEVEL, out logLevel);
            loggerClass = typeof(T).FullName;
        }

        /// <summary>
        /// Inserts a error log
        /// </summary>
        /// <param name="msg">debug text</param>
        public void Error(string category, string msg, string clob = "", string extraInfo = "")
        {
            // store via DAO
            WriteLog(LoggingLevels.Error, category, msg, clob, extraInfo);
        }

        /// <summary>
        /// Inserts a info log
        /// </summary>
        /// <param name="msg">debug text</param>
        public void Info(string category, string msg, string clob = "", string extraInfo = "")
        {
            // store via DAO
            WriteLog(LoggingLevels.Info, category, msg, clob, extraInfo);
        }

        /// <summary>
        /// Inserts a debug log
        /// </summary>
        /// <param name="msg">debug text</param>
        public void Debug(string category, string msg, string clob = "", string extraInfo = "")
        {
            // store via DAO
            WriteLog(LoggingLevels.Debug, category, msg, clob, extraInfo);
        }

        /// <summary>
        /// Inserts a verbose log
        /// </summary>
        /// <param name="msg">debug text</param>
        public void Verbose(string category, string msg, string clob = "", string extraInfo = "")
        {
            // store via DAO
            WriteLog(LoggingLevels.Verbose, category, msg, clob, extraInfo);
        }

        /// <summary>
        /// Inserts a debug log
        /// </summary>
        /// <param name="msg">debug text</param>
        public void WriteLog(LoggingLevels level, string category, string msg, string clob = "", string extraInfo = "")
        {
            // If logging at this level is ON
            if (level <= logLevel)
            {
                // store via DAO
                tblLogs.Insert(level.ToString(), loggerClass, category, msg, clob, extraInfo);
            }
        }
    }
}