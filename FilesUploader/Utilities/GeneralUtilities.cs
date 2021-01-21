using FilesUploader.Constants;
using FilesUploader.DAO;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;

namespace FilesUploader.Utilities
{
    /// <summary>
    /// Contains miscellenous functions for general purposes
    /// to be used across application
    /// </summary>
    public class GeneralUtilities
    {
        /// <summary>
        /// Computes the SHA256 hash of the given data
        /// </summary>
        /// <param name="data">data for which hash is to be generated</param>
        /// <returns>hash of the data</returns>
        public static string ComputeSha256Hash(string data)
        {
            // Create a SHA256   
            using (SHA256 sha256Hash = SHA256.Create())
            {
                // ComputeHash - returns byte array  
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(data));

                // Convert byte array to a string   
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        /// <summary>
        /// Gets the highest role among a list of roles
        /// </summary>
        /// <param name="roles">roles assigned to user</param>
        /// <returns>Highest privilege role</returns>
        public static string GetHighestRole(string[] roles)
        {
            // assume no role to be highest;
            string highestRole = TableRoleInfoDAO.ROLE_NO_ROLE;
            int highestRoleNum = TableRoleInfoDAO.ROLE_PRIORITY[highestRole];

            // go over all roles supplied
            if (roles != null)
            {
                foreach (string role in roles)
                {
                    // and if we found a higher role
                    if (highestRoleNum < TableRoleInfoDAO.ROLE_PRIORITY[role])
                    {
                        // pick that
                        highestRoleNum = TableRoleInfoDAO.ROLE_PRIORITY[role];
                        highestRole = role;
                    }
                }
            }
            // return what we found out to be highest role
            return highestRole;
        }

        /// <summary>
        /// Gets the css color class for the user
        /// </summary>
        /// <param name="role">role assigned to user</param>
        /// <returns>CSS class name</returns>
        public static string GetRoleBkColorClass(string role)
        {
            // assume nothing
            string colorClass = string.Empty;

            // If we have a valid role
            if (TableRoleInfoDAO.ROLE_PRIORITY[role] > 0)
            {
                switch (role)
                {
                    case TableRoleInfoDAO.ROLE_ADMIN: colorClass = "b-darkmagenta"; break;
                    case TableRoleInfoDAO.ROLE_SUPERUSER: colorClass = "b-darkred"; break;
                    case TableRoleInfoDAO.ROLE_USER: colorClass = "b-light-gray"; break;
                }
            }

            // finally return what we found
            return colorClass;
        }

        /// <summary>
        /// Gets the css color class for the user
        /// </summary>
        /// <param name="role">role assigned to user</param>
        /// <returns>CSS class name</returns>
        public static string GetRoleColorClass(string role)
        {
            // assume nothing
            string colorClass = string.Empty;

            // If we have a valid role
            if (TableRoleInfoDAO.ROLE_PRIORITY[role] > 0)
            {
                switch (role)
                {
                    case TableRoleInfoDAO.ROLE_ADMIN: colorClass = "c-white"; break;
                    case TableRoleInfoDAO.ROLE_SUPERUSER: colorClass = "c-white"; break;
                    case TableRoleInfoDAO.ROLE_USER: colorClass = "c-black"; break;
                }
            }

            // finally return what we found
            return colorClass;
        }

        /// <summary>
        /// Gets the table name by concatenating username and tablename
        /// </summary>
        /// <param name="username">username of the user</param>
        /// <param name="tablename">tablename given by user</param>
        /// <returns>username + _ + tablename </returns>
        public static string GetTableName(string username, string tablename)
        {
            return username + "_" + tablename;
        }

        /// <summary>
        /// Checks if a datatype given is a valid one
        /// </summary>
        /// <param name="datatype">datatype given by user</param>
        /// <returns>true in case of valid data type</returns>
        public static bool IsValidDataType(string datatype)
        {
            // assume not valid initially
            bool validDataType = false;

            // go over possible data types
            foreach(string dtype in DbConstants.DATA_TYPES)
            {
                // and check if this datatype starts with any of those
                if(datatype.StartsWith(dtype))
                {
                    validDataType = true;
                    break;
                }
            }

            // return what we found
            return validDataType;
        }

        /// <summary>
        /// Sends email to user's email address
        /// </summary>
        /// <param name="toEmail">email address of user</param>
        /// <param name="emailBody">email body text</param>
        /// <param name="isHtml">true, if body is HTML</param>
        public static void SendEmail(string username, string toEmail, string emailSubject, string emailBody, bool isHtml = true)
        {
            // Send email using SMTP
            using (var mess = new MailMessage(new MailAddress(GeneralConstants.NO_REPLY_EMAIL, 
                                                              GeneralConstants.NO_REPLY_NAME), 
                                  new MailAddress(toEmail, username))
            {
                Subject = emailSubject,
                Body = emailBody,
                IsBodyHtml = isHtml                
            })
            {
                new SmtpClient
                {
                    Host = GeneralConstants.SMTP_MAIL_SERVER,
                    Port = GeneralConstants.SMTP_MAIL_SERVER_PORT,
                    EnableSsl = GeneralConstants.SMTP_MAIL_SERVER_SSL,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(GeneralConstants.SMTP_MAIL_USER,
                                                        GeneralConstants.SMTP_MAIL_PASSWORD)
                }.Send(mess);
            }
        }

        /// <summary>
        /// Returns phone numbers avaialble with application except the default one
        /// </summary>
        /// <returns></returns>
        public static List<string> GetPhoneNumbers()
        {
            List<string> phoneNumbers = new List<string>(GeneralConstants.PHONE_NUMBERS_LIST.Length);
            Array.ForEach(GeneralConstants.PHONE_NUMBERS_LIST, phoneNum => phoneNumbers.Add(phoneNum.Trim()));
            // skip first one which is treated as default
            return phoneNumbers.GetRange(1, phoneNumbers.Count - 1);
        }

        /// <summary>
        /// Returns all phone numbers avaialble with application
        /// </summary>
        /// <returns></returns>
        public static List<string> GetAllPhoneNumbers()
        {
            List<string> phoneNumbers = new List<string>(GeneralConstants.PHONE_NUMBERS_LIST.Length);
            Array.ForEach(GeneralConstants.PHONE_NUMBERS_LIST, phoneNum => phoneNumbers.Add(phoneNum.Trim()));
            // return all
            return phoneNumbers;
        }

        /// <summary>
        /// Returns default phone number available with application
        /// </summary>
        /// <returns></returns>
        public static string GetDefaultPhoneNumber()
        {
            List<string> phoneNumbers = new List<string>(GeneralConstants.PHONE_NUMBERS_LIST.Length);
            Array.ForEach(GeneralConstants.PHONE_NUMBERS_LIST, phoneNum => phoneNumbers.Add(phoneNum.Trim()));
            // return the first phone number
            return phoneNumbers != null && phoneNumbers.Count > 0 ? phoneNumbers[0] : null;
        }
    }
}