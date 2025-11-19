using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using CMS.AspNet.Platform;
using DynamicRouting.Kentico.MVC;
using Kentico.PageBuilder.Web.Mvc;
using Kentico.Web.Mvc;
using LuciferLighting.Helpers;
//using LuciferCustom;

namespace LuciferLighting
{
    public class MvcApplication : HttpApplication
    {
        protected void Application_Start()
        {
            // Enables and configures selected Kentico ASP.NET MVC integration features
            ApplicationConfig.RegisterFeatures(ApplicationBuilder.Current);
            GlobalFilters.Filters.Add(new CultureFilter());

            // Registers routes including system routes for enabled features
            RouteConfig.RegisterRoutes(RouteTable.Routes);

            // Registers enabled bundles
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            // Registers implementation to the dependency resolver
            DependencyResolverConfig.Register();
            PageBuilderFilters.PageTemplates.Add(new EmptyPageTemplateFilter());

           // FormBuilderStaticMarkupConfiguration.SetGlobalRenderingConfigurations();
        }

        /// <summary>
        /// Occurs when an unhandled exception in application is thrown.
        /// </summary>
        protected void Application_Error()
        {
            ApplicationErrorLogger.LogLastApplicationError();
            Handle404Error();
        }

        /// <summary>
        /// Handles the 404 error and setups the response for being handled by IIS (IIS behavior is specified in the "httpErrors" section in the web.config file).
        /// </summary>
        private void Handle404Error()
        {
            var error = Server.GetLastError();
            if ((error as HttpException)?.GetHttpCode() == 404)
            {
                Server.ClearError();
                Response.StatusCode = 404;

                //Response.Redirect("/Generic/NotFound");
            }
        }
    }
}
