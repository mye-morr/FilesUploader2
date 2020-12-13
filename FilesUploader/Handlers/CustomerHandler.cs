using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using FilesUploader.Constants;
using FilesUploader.DAO;
using Stripe;

namespace FilesUploader.Handlers
{
    /// <summary>
    /// Contains APIs to communicate with Stripe 
    /// for functions like creating customer
    /// </summary>
    public class CustomerHandler
    {
        // Reference to DAOs
        private TableUserBankAccountsDAO tableUserBankAccountsDAO;

        // Constructor
        public CustomerHandler(TableUserBankAccountsDAO tableUserBankAccountsDAO)
        {
            // instantiate our DAOs
            this.tableUserBankAccountsDAO = tableUserBankAccountsDAO;
        }

        /// <summary>
        /// Creates a customer account on Stripe
        /// </summary>
        /// <param name="userId">user id of the user</param>
        /// <param name="userName">user name of the user</param>
        /// <param name="userEmail">email of the user</param>
        /// <returns>id of the customer created</returns>
        public string CreateAccount(StripeClient stripeClient, long userId, string userName, string userEmail)
        {
            // Create customer on Stripe with these details
            var options = new CustomerCreateOptions
            {
                Name = userName,
                Description = "Created by FilesUploader",
                Email = userEmail
            };

            var service = new CustomerService(stripeClient);
            var customer = service.Create(options);

            // return id of customer created
            return customer.Id;
        }
    }
}