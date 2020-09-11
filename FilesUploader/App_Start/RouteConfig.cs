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

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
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
                name: "Login",
                url: "{controller}/{action}/{r}",
                defaults: new { controller = "Account", action = "Login", r = UrlParameter.Optional}
            );

            routes.MapRoute(
                name: "Create",
                url: "{controller}/{action}",
                defaults: new { controller = "Account", action = "Create"}
            );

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

            /*
            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
            ); */
        }
    }
}
