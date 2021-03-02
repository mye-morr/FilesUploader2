using FilesUploader.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace FilesUploader
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            /*****************************************
             *             HOME CONTROLLER
             ******************************************/

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Topics", id = UrlParameter.Optional }
            );

            routes.MapRoute(
                name: "Home_Tables",
                url: "{controller}/{action}/{tablename}",
                defaults: new { controller = "Home", action = "Tables"}
            );

            routes.MapRoute(
                name: "Home_FormFile",
                url: "{controller}/{action}",
                defaults: new { controller = "Home", action = "FormFile" }
            );

            routes.MapRoute(
                name: "DownloadFiles",
                url: "{controller}/{action}/{id}/{dirName}",
                defaults: new { controller = "Home", action = "DownloadFiles", id = UrlParameter.Optional, dirName = UrlParameter.Optional }
            );

            routes.MapRoute(
                name: "DownloadFile",
                url: "{controller}/{action}/{filePath}",
                defaults: new { controller = "Home", action = "DownloadFile", filePath = UrlParameter.Optional }
            );

            routes.MapRoute(
                name: "UploadFiles",
                url: "{controller}/{action}",
                defaults: new { controller = "Home", action = "UploadFiles" }
            );

            routes.MapRoute(
                name: "MoveFile",
                url: "{controller}/{action}",
                defaults: new { controller = "Home", action = "MoveFile" }
            );

            routes.MapRoute(
                name: "DeleteFile",
                url: "{controller}/{action}",
                defaults: new { controller = "Home", action = "DeleteFile" }
            );

            routes.MapRoute(
                name: "CreatePlan",
                url: "{controller}/{action}/{name}/{dtDue}",
                defaults: new { controller = "Home", action = "Plan" }
            );

            routes.MapRoute(
                name: "Home_Schedule",
                url: "{controller}/{action}",
                defaults: new { controller = "Home", action = "Schedule" }
            );

            routes.MapRoute(
                name: "Home_GetSchedule",
                url: "{controller}/{action}/{start}/{end}",
                defaults: new { controller = "Home", action = "GetSchedule" }
            );

            routes.MapRoute(
                name: "Home_GetEvents",
                url: "{controller}/{action}/{start}",
                defaults: new { controller = "Home", action = "GetEvents" }
            );

            /*****************************************
             *             ACCOUNT CONTROLLER
             ******************************************/

            routes.MapRoute(
                name: "Login",
                url: "{controller}/{action}/{r}",
                defaults: new { controller = "Account", action = "Login", r = UrlParameter.Optional}
            );

            routes.MapRoute(
                name: "Create",
                url: "{controller}/{action}",
                defaults: new { controller = "Account", action = "Create"}
            );

            /*****************************************
             *             USERS CONTROLLER
             ******************************************/

            routes.MapRoute(
                name: "UsersManagement",
                url: "{controller}/{action}",
                defaults: new { controller = "Users", action = "Management" }
            );

            routes.MapRoute(
                name: "UserDetails",
                url: "{controller}/{action}/{username}",
                defaults: new { controller = "Users", action = "Detail", username = UrlParameter.Optional}
            );

            /*****************************************
             *             SMS CONTROLLER
             ******************************************/

            routes.MapRoute(
                name: "Sms_Index",
                url: "{controller}/{action}",
                defaults: new { controller = "Sms", action = "Index" }
            );

            routes.MapRoute(
                name: "Sms_ReceiveSms",
                url: "{controller}/{action}",
                defaults: new { controller = "Sms", action = "ReceiveSms" }
            );

            routes.MapRoute(
                name: "Sms_Clear",
                url: "{controller}/{action}",
                defaults: new { controller = "Sms", action = "Clear" }
            );

            routes.MapRoute(
                name: "Sms_Test",
                url: "{controller}/{action}",
                defaults: new { controller = "Sms", action = "Test" }
            );

            /*****************************************
             *          SETTINGS CONTROLLER
             ******************************************/

            routes.MapRoute(
                name: "Settings_All",
                url: "{controller}/{action}",
                defaults: new { controller = "Settings", action = "All" }
            );

            /*****************************************
             *          WEBHOOK CONTROLLER
             ******************************************/

            routes.MapRoute(
                name: "WebHook_ChargeNotification",
                url: "{controller}/{action}",
                defaults: new { controller = "WebHook", action = "ChargeNotification" }
            );

            routes.MapRoute(
                name: "WebHook_CheckForExpiredPlans",
                url: "{controller}/{action}",
                defaults: new { controller = "WebHook", action = "CheckForExpiredPlans" }
            );

            routes.MapRoute(
                name: "WebHook_UploadSessions",
                url: "{controller}/{action}",
                defaults: new { controller = "WebHook", action = "UploadSessions" }
            );

            routes.MapRoute(
                name: "WebHook_SendDailyScheduleMail",
                url: "{controller}/{action}",
                defaults: new { controller = "WebHook", action = "SendDailyScheduleMail" }
            );

            /*****************************************
             *          LOGS CONTROLLER
             ******************************************/

            routes.MapRoute(
                name: "Logs_Index",
                url: "{controller}/{action}",
                defaults: new { controller = "Logs", action = "Index" }
            );

            GoalsController.RegisterRoutes(ref routes);
        }
    }
}
