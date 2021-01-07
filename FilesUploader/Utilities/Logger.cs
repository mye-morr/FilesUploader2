using FilesUploader.DAO;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace FilesUploader.Utilities
{
    /// <summary>
    /// Simple database logger
    /// </summary>
    public class Logger
    {
        private static Logger instance;
        public static string CATEGORY_PAYMENT_FAILURE = "Payment.Failure";
        public static string CATEGORY_DEBUG = "Debug";
        public static bool LOG_DEBUG = bool.Parse(ConfigurationManager.AppSettings["LOG_DEBUG"]);

        // reference to DAO
        private TableErrorsDAO tableErrorsDAO;

        // Constructor
        public Logger()
        {
            tableErrorsDAO = new TableErrorsDAO();
        }

        /// <summary>
        /// Gets an instance of this class
        /// </summary>
        /// <returns></returns>
        public static Logger GetInstance()
        {
            if (instance == null)
                instance = new Logger();

            return instance;
        }

        /// <summary>
        /// Stores error in database
        /// </summary>
        /// <param name="category">category of error</param>
        /// <param name="msg">error text</param>
        /// <param name="clob">Extra information to store</param>
        public void Error(string category, string msg, string clob, string extraInfo = "")
        {
            // store via DAO
            tableErrorsDAO.Insert(category, msg, clob, extraInfo);
        }

        /// <summary>
        /// Inserts a debug log
        /// </summary>
        /// <param name="msg">debug text</param>
        public void Debug(string msg, string clob = "", string extraInfo = "")
        {
            // if debug is turned on
            if(LOG_DEBUG)
            {
                // store via DAO
                tableErrorsDAO.Insert(CATEGORY_DEBUG, msg, clob, extraInfo);
            }
        }
    }
}