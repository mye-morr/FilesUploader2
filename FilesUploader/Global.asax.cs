using FilesUploader.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using Twilio;

namespace FilesUploader
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            // Instantiate Twilio Client - used for sending messages
            TwilioClient.Init(CommunicationConstants.TWILIO_ACC_SID, CommunicationConstants.TWILIO_AUTH_TOKEN);
        }
    }
}
