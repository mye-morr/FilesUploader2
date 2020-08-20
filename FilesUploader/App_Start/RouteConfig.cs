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
                url: "{controller}/{action}/{iconFilePath}",
                defaults: new { controller = "Home", action = "DownloadFile", iconFilePath = UrlParameter.Optional }
            );

            routes.MapRoute(
                name: "UploadFiles",
                url: "{controller}/{action}",
                defaults: new { controller = "Home", action = "UploadFiles" }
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
