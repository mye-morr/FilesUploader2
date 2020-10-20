using FilesUploader.Constants;
using FilesUploader.DAO;
using Stripe;
using Stripe.Checkout;
using System.Collections.Generic;
using System.Web;

namespace FilesUploader.Handlers
{
    /// <summary>
    /// Handles all the activites related to 
    /// debiting account, charging card of a 
    /// user
    /// </summary>
    public class PaymentHandler
    {
        // Reference to DAOs
        private TableUserBankAccountsDAO tableUserBankAccountsDAO;
        private TableUserBankAccountsDetailDAO tableUserBankAccountsDetailDAO;

        // Constructor
        public PaymentHandler(TableUserBankAccountsDAO tableUserBankAccountsDAO, TableUserBankAccountsDetailDAO tableUserBankAccountsDetailDAO)
        {
            // instantiate our DAOs
            this.tableUserBankAccountsDAO = tableUserBankAccountsDAO;
            this.tableUserBankAccountsDetailDAO = tableUserBankAccountsDetailDAO;
        }


        /// <summary>
        /// Creates a charge on user's card or bank account
        /// </summary>
        /// <param name="stripeClient">instance of stripe client which is used for communication</param>
        /// <param name="domain">domain of the application (website URL)</param>
        /// <param name="userId">user id of user</param>
        /// <param name="username">username of user</param>
        /// <param name="chargeItemName">name of item being charged</param>
        /// <param name="chargeItemPrice">price of item being charged</param>
        /// <param name="chargeItemImgUrl">image url of item being charged</param>
        /// <param name="chargePaymentMethod">payment method - bank / card</param>
        public void Charge(StripeClient stripeClient, string domain, long userId, string username, string chargeItemName, 
                           long chargeItemPrice, string chargeItemImgUrl, string chargePaymentMethod)
        {
            // Get customer Id from database
            string stripeCustomerId = tableUserBankAccountsDAO.GetStripeCustomerId(userId);

            // If we didnt get stripe customer id, then we can't continue
            if(string.IsNullOrEmpty(stripeCustomerId))
            {
                throw new System.Exception("This user does not have Stripe customer Id. Cannot proceed with payment.");
            }

            // Operate based on payment type
            switch (chargePaymentMethod)
            {
                // For payment type card, we create a session on Stripe, 
                // which redirects to Stripe payment page
                case GeneralConstants.STRIPE_PAYMENT_METHOD_CARD:
                    {
                        // Options for stripe
                        var options = new SessionCreateOptions
                        {
                            PaymentMethodTypes = new List<string> { GeneralConstants.STRIPE_PAYMENT_METHOD_CARD, },
                            LineItems = new List<SessionLineItemOptions> {
                                new SessionLineItemOptions {
                                    PriceData = new SessionLineItemPriceDataOptions {
                                        UnitAmount = chargeItemPrice,            // in cents
                                        Currency = "usd",
                                        ProductData = new SessionLineItemPriceDataProductDataOptions {
                                            Name = chargeItemName,
                                            Images = new List<string>() { chargeItemImgUrl }
                                        },
                                    },
                                    Quantity = 1,
                                },
                            },

                            Mode = "payment",
                            PaymentIntentData = new SessionPaymentIntentDataOptions
                            {
                                ReceiptEmail = username + GeneralConstants.SUFFIX_DUMMY_EMAIL,
                                Description = chargeItemName
                            },
                            Customer = stripeCustomerId,
                            SuccessUrl = domain + "/Home/PaymentSuccess?session_id={CHECKOUT_SESSION_ID}",
                            CancelUrl = domain + "/Home/PaymentCancel",
                        };

                        // Create session and return
                        var service = new SessionService();
                        Session session = service.Create(options);
                        
                        // TODO: Will be decided in future

                        break;
                    }

                // For payment type bank, we need a pre-authorized bank
                // account on which we directly create a charge
                case GeneralConstants.STRIPE_PAYMENT_METHOD_BANK:
                    {
                        var options = new ChargeCreateOptions
                        {
                            Amount = chargeItemPrice,            // in cents,
                            Currency = "usd",
                            Customer = stripeCustomerId,
                            Description = chargeItemName,
                            ReceiptEmail = username + GeneralConstants.SUFFIX_DUMMY_EMAIL
                        };
                        var service = new ChargeService(stripeClient);
                        var charge = service.Create(options);

                        // TODO: Will be decided in future

                        break;
                    }

                default:
                    throw new System.Exception("The application doesn't support the given payment method.");

            }
        }
    }
}