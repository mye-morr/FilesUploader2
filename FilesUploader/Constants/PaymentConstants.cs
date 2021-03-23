using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace FilesUploader.Constants
{
    /// <summary>
    /// All constants related to the Payment
    /// flow or process
    /// </summary>
    public class PaymentConstants
    {
        public enum ChargeFor { Plan, ChillPill, Penalty, Testing }
        public enum ChargeType { Charge, Refund }
        public enum ChargeStatus { Pending, Succeeded, Failed, NotCharged }

        public static string CHARGE_REMARKS_NON_COMMITMENT = "Failed to meet commitment.";

        // API Keys for use by Stripe
        public static string STRIPE_PUBLISHABLE_KEY = ConfigurationManager.AppSettings["STRIPE_PUBLISHABLE_KEY"];
        public static string STRIPE_SECRET_KEY = ConfigurationManager.AppSettings["STRIPE_SECRET_KEY"];

        public const string BANK_ACCOUNT_STATUS_NEW = "new";
        public const string BANK_ACCOUNT_STATUS_VERIFIED = "verified";

        // Stripe Payment Methods
        public const string STRIPE_PAYMENT_METHOD_CARD = "card";
        public const string STRIPE_PAYMENT_METHOD_BANK = "bank";

        // Donation account
        public const string DONATION_STRIPE_ID          = "cus_donation";
        public const string DONATION_BANK_TOKEN         = "ba_donation";
    }
}