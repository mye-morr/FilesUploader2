using FilesUploader.Constants;
using FilesUploader.DAO;
using FilesUploader.Models.ComputeEngine;
using FilesUploader.Models.WebHook;
using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;
using static FilesUploader.Constants.EventConstants;

namespace FilesUploader.Utilities
{
    /// <summary>
    /// Contains all utilites for use during communication
    /// with external or internal users
    /// </summary>
    public class CommunicationUtilities
    {
        #region public static void SendEmail(string username, string toEmail, string emailSubject, string emailBody, bool isHtml = true)
        /// <summary>
        /// Sends email to user's email address
        /// </summary>
        /// <param name="toEmail">email address of user</param>
        /// <param name="emailBody">email body text</param>
        /// <param name="isHtml">true, if body is HTML</param>
        public static void SendEmail(string username, string toEmail, string emailSubject, string emailBody, bool isHtml = true)
        {
            // Send email using SMTP
            using (var mess = new MailMessage(new MailAddress(CommunicationConstants.NO_REPLY_EMAIL,
                                                              CommunicationConstants.NO_REPLY_NAME),
                                  new MailAddress(toEmail, username))
            {
                Subject = emailSubject,
                Body = emailBody,
                IsBodyHtml = isHtml
            })
            {
                new SmtpClient
                {
                    Host = CommunicationConstants.SMTP_MAIL_SERVER,
                    Port = CommunicationConstants.SMTP_MAIL_SERVER_PORT,
                    EnableSsl = CommunicationConstants.SMTP_MAIL_SERVER_SSL,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(CommunicationConstants.SMTP_MAIL_USER,
                                                        CommunicationConstants.SMTP_MAIL_PASSWORD)
                }.Send(mess);
            }
        }
        #endregion

        #region public static List<string> GetPhoneNumbers()
        /// <summary>
        /// Returns phone numbers avaialble with application except the default one
        /// </summary>
        /// <returns></returns>
        public static List<string> GetPhoneNumbers()
        {
            List<string> phoneNumbers = new List<string>(CommunicationConstants.PHONE_NUMBERS_LIST.Length);
            Array.ForEach(CommunicationConstants.PHONE_NUMBERS_LIST, phoneNum => phoneNumbers.Add(phoneNum.Trim()));
            // skip first one which is treated as default
            return phoneNumbers.GetRange(1, phoneNumbers.Count - 1);
        }
        #endregion

        #region public static List<string> GetAllPhoneNumbers()
        /// <summary>
        /// Returns all phone numbers avaialble with application
        /// </summary>
        /// <returns></returns>
        public static List<string> GetAllPhoneNumbers()
        {
            List<string> phoneNumbers = new List<string>(CommunicationConstants.PHONE_NUMBERS_LIST.Length);
            Array.ForEach(CommunicationConstants.PHONE_NUMBERS_LIST, phoneNum => phoneNumbers.Add(phoneNum.Trim()));
            // return all
            return phoneNumbers;
        }
        #endregion

        #region public static string GetDefaultPhoneNumber()
        /// <summary>
        /// Returns default phone number available with application
        /// </summary>
        /// <returns></returns>
        public static string GetDefaultPhoneNumber()
        {
            List<string> phoneNumbers = new List<string>(CommunicationConstants.PHONE_NUMBERS_LIST.Length);
            Array.ForEach(CommunicationConstants.PHONE_NUMBERS_LIST, phoneNum => phoneNumbers.Add(phoneNum.Trim()));
            // return the first phone number
            return phoneNumbers != null && phoneNumbers.Count > 0 ? phoneNumbers[0] : null;
        }
        #endregion

        //
        // SMS sending functions
        //
        #region public static void SendMessage(string to, string from, string message)
        /// <summary>
        /// Sends SMS to given number
        /// Numbers must have ISD Code 
        /// </summary>
        /// <param name="to">number to which SMS is to be sent</param>
        /// <param name="from">number from which SMS is sent</param>
        /// <param name="message">message to be sent</param>
        public static void SendMessage(string to, string from, string message)
        {
            // Send message using Twilio API
            MessageResource.Create(
                body: message,
                from: new PhoneNumber(from),
                to: new PhoneNumber(to)
            );
        }
        #endregion

        //
        // Mail Drafting Functions
        //

        #region public static string DraftScheduleSummaryMail_v2(string templateFilePath, string username, int totalMinsLogged, SortedDictionary<string, int> categoryWiseMinTotals)
        /// <summary>
        /// Builds summary of user schedules
        /// </summary>
        /// <param name="templateFilePath">path of the email template file</param>
        /// <param name="username">user name of user</param>
        /// <param name="scheduleData">schedule rows to send</param>
        /// <returns></returns>
        public static (string, string) DraftScheduleSummaryMail_v2(string templateFilePath, string dateInUserTimezone, string username, List<IUserEntry> scheduleData)
        {
            // initialize points and amount to 0
            long totalAmount = 0, totalPts = 0;

            // Load Html Email Template file
            var htmlTemplate = new HtmlDocument();
            htmlTemplate.Load(templateFilePath);

            // Populate value in username placeholder
            var usernameNode = htmlTemplate.DocumentNode.SelectSingleNode("//strong[contains(@class, 'user-name')]");
            usernameNode.InnerHtml = String.Format(usernameNode.InnerHtml, username);

            // if user has logged some time
            if (scheduleData != null && scheduleData.Count > 0)
            {
                // Get the row template
                var scheduleRow = htmlTemplate.DocumentNode.SelectSingleNode("//tr[contains(@class, 'schedule-row')]");

                // remove this template as will be append content populated rows
                var scheduleRowParent = scheduleRow.ParentNode;
                scheduleRowParent.RemoveChild(scheduleRow);

                // Go over the schedule stored
                foreach (var _evt in scheduleData)
                {
                    var evt = (_evt as UserEvent);
                    var desc = evt.Description;
                    var category = evt.Category;
                    var points = evt.Points;
                    var amountCents = evt.Amount;
                    var mins = evt.ApproxTime;
                    var type = evt.Type;

                    totalAmount += evt.Amount;
                    totalPts += evt.Points;

                    // Place in HTML
                    // Populate row with data
                    var categoryWiseSummaryIthNode = scheduleRow.CloneNode(true);
                    categoryWiseSummaryIthNode.InnerHtml = String.Format(categoryWiseSummaryIthNode.InnerHtml,
                        type.ToString(),
                        desc,
                        (amountCents > 0 ? Utils.ToDollar(amountCents).ToString() : string.Empty),
                        (amountCents == 0 ? points.ToString() : string.Empty),
                        mins > 0 ? mins.ToString() : string.Empty);

                    // and append to the parent
                    scheduleRowParent.AppendChild(categoryWiseSummaryIthNode);
                }
            }

            // Get the copyright year
            var copyrightYearNode = htmlTemplate.DocumentNode.SelectSingleNode("//span[contains(@class, 'copyright-year')]");
            var copyRightYear = $"{ DateTime.UtcNow.Year }-{ Int32.Parse(DateTime.UtcNow.Date.ToString("yy")) + 1 }";
            copyrightYearNode.InnerHtml = String.Format(copyrightYearNode.InnerHtml, copyRightYear);

            // placeholder for summary
            // Finally set the html as summary
            string schedulesSummary = htmlTemplate.DocumentNode.OuterHtml;

            // return the summary we created
            return (schedulesSummary,
                String.Format(Strings.EmailOutboundDailyScheduleSubject, Utils.ToDollar(totalAmount), totalPts)
                );
        }
        #endregion

        #region public static string DraftScheduleSummaryMail(string templateFilePath, string username, int totalMinsLogged, SortedDictionary<string, int> categoryWiseMinTotals)
        /// <summary>
        /// Builds summary of user schedules
        /// </summary>
        /// <param name="templateFilePath">path of the email template file</param>
        /// <param name="username">user name of user</param>
        /// <param name="scheduleData">schedule rows to send</param>
        /// <returns></returns>
        public static (string, string) DraftScheduleSummaryMail(string templateFilePath, string dateInUserTimezone, string username, List<ScheduleOrEvent> scheduleData)
        {
            // this is the active version (not _v2)
            // order by categories
            // this is what created the bug and necessitated null-default operator
            if (scheduleData != null)
            {
                scheduleData.Sort((x, y) => x.Category.CompareTo(y.Category));
            }

            // initialize points and amount to 0
            long totalAmount = 0, totalPts = 0;

            // Load Html Email Template file
            var htmlTemplate = new HtmlDocument();
            htmlTemplate.Load(templateFilePath);

            // Populate value in username placeholder
            var usernameNode = htmlTemplate.DocumentNode.SelectSingleNode("//strong[contains(@class, 'user-name')]");
            usernameNode.InnerHtml = String.Format(usernameNode.InnerHtml, username);

            // if user has logged some time
            if (scheduleData != null && scheduleData.Count > 0)
            {
                // Get the row template
                var scheduleRow = htmlTemplate.DocumentNode.SelectSingleNode("//tr[contains(@class, 'schedule-row')]");

                // remove this template as will be append content populated rows
                var scheduleRowParent = scheduleRow.ParentNode;
                scheduleRowParent.RemoveChild(scheduleRow);

                // Go over the schedule stored
                foreach (var evt in scheduleData)
                {
                    var desc = evt.Desc;
                    var category = evt.Category;
                    var points = evt.Points;
                    var hasAmount = evt.HasAmount;
                    var amountDollar = evt.Amount;
                    var mins = evt.Mins;
                    var type = evt.Type;

                    totalAmount += Utils.ToCents(evt.Amount);
                    totalPts += evt.Points;

                    // Place in HTML
                    // Populate row with data
                    var categoryWiseSummaryIthNode = scheduleRow.CloneNode(true);
                    categoryWiseSummaryIthNode.InnerHtml = String.Format(categoryWiseSummaryIthNode.InnerHtml,
                        category?.ToString() ?? "uncat", 
                        desc, 
                        (hasAmount ? amountDollar.ToString() : string.Empty), 
                        (!hasAmount ? points.ToString() : string.Empty),
                        mins > 0 ? mins.ToString() : string.Empty);

                    // and append to the parent
                    scheduleRowParent.AppendChild(categoryWiseSummaryIthNode);
                }

                // We have these in subject now
                // Set points and amount
                //var totalPointsCol = htmlTemplate.DocumentNode.SelectSingleNode("//td[contains(@class, 'total-points')]");
                //totalPointsCol.InnerHtml = String.Format(totalPointsCol.InnerHtml, totalPts);
                //var totalAmountCol = htmlTemplate.DocumentNode.SelectSingleNode("//td[contains(@class, 'total-amount')]");
                //totalAmountCol.InnerHtml = String.Format(totalAmountCol.InnerHtml, Utils.ToDollar(totalAmount));
            }

            // Get the copyright year
            var copyrightYearNode = htmlTemplate.DocumentNode.SelectSingleNode("//span[contains(@class, 'copyright-year')]");
            var copyRightYear = $"{ DateTime.UtcNow.Year }-{ Int32.Parse(DateTime.UtcNow.Date.ToString("yy")) + 1 }";
            copyrightYearNode.InnerHtml = String.Format(copyrightYearNode.InnerHtml, copyRightYear);

            // placeholder for summary
            // Finally set the html as summary
            string schedulesSummary = htmlTemplate.DocumentNode.OuterHtml;

            // return the summary we created
            return (schedulesSummary,
                String.Format(Strings.EmailOutboundDailyScheduleSubject, Utils.ToDollar(totalAmount), totalPts)
                );
        }
        #endregion

        #region public static string DraftAppealOverseerMail(string overseerName, string username, string planName, string viewUrl, string templateFilePath)
        /// <summary>
        /// Drafts a mail which is to be sent to overseer to view the appeal
        /// </summary>
        /// <param name="overseerName">name of overseer</param>
        /// <param name="viewUrl"></param>
        /// <param name="templateFilePath">path of template file to use</param>
        /// <returns></returns>
        public static string DraftAppealOverseerMail(string overseerName, string username, string planName, string viewUrl, string templateFilePath)
        {
            // Load Html Email Template file
            var htmlTemplate = new HtmlDocument();
            htmlTemplate.Load(templateFilePath);

            // Populate value in overseer name placeholder
            var overseerNameNode = htmlTemplate.DocumentNode.SelectSingleNode("//strong[contains(@class, 'overseer-name')]");
            overseerNameNode.InnerHtml = String.Format(overseerNameNode.InnerHtml, overseerName);

            // Populate value in appeal overview name placeholder
            var appealOverviewNode = htmlTemplate.DocumentNode.SelectSingleNode("//p[contains(@class, 'appeal-overview')]");
            appealOverviewNode.InnerHtml = String.Format(appealOverviewNode.InnerHtml, username, planName);

            // Populate value in view URL placeholder
            var accessCodeLinkNode = htmlTemplate.DocumentNode.SelectSingleNode("//a[contains(@class, 'access-code-link')]");
            accessCodeLinkNode.Attributes.AttributesWithName("href").ToList()[0].Value = viewUrl;

            // Get the copyright year
            var copyrightYearNode = htmlTemplate.DocumentNode.SelectSingleNode("//span[contains(@class, 'copyright-year')]");
            var copyRightYear = $"{ DateTime.UtcNow.Year }-{ Int32.Parse(DateTime.UtcNow.Date.ToString("yy")) + 1 }";
            copyrightYearNode.InnerHtml = String.Format(copyrightYearNode.InnerHtml, copyRightYear);

            // return what we drafted
            return htmlTemplate.DocumentNode.OuterHtml;

        }
        #endregion

        //
        // Mail Sending End-To-End Functions
        //

        #region public static string SendAppealOverseerMail(string overseerEmail, string overseerName, string username, string planName, string viewUrl)
        /// <summary>
        /// Sends a mail which is to be sent to overseer to view the appeal
        /// </summary>
        /// <param name="overseerEmail">email address of overseer</param>
        /// <param name="username">user who sent mail</param>
        /// <param name="overseerName">name of overseer</param>
        /// <param name="viewUrl"></param>
        /// <returns></returns>
        public static string SendAppealOverseerMail(string overseerEmail, string overseerName, string username, string planName, string viewUrl)
        {
            // get template file path
            var filePath = $"{AppDomain.CurrentDomain.BaseDirectory}\\{CommunicationConstants.TEMPLATE_DIR}{CommunicationConstants.TemplateFiles.APPEAL_TO_OVERSEER_EMAIL}";

            // draft the mail
            var mailBody = DraftAppealOverseerMail(overseerName, username, planName, viewUrl, filePath);

            // Send email to user
            CommunicationUtilities.SendEmail(overseerName, overseerEmail, String.Format(Strings.AppealMailToOverseerSubject, username), mailBody);

            // return mail body we sent
            return mailBody;
        }
        #endregion
    }
}