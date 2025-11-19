using CMS.DocumentEngine.Types.Lucifer;
using DynamicRouting.Kentico.MVC;
using Kentico.Web.Mvc;
using LuciferLighting.Controllers;
using System.Globalization;
using System.Web.Mvc;
using System.Web.Routing;

[assembly: DynamicRouting(typeof(ProductDetailsController), new string[] { ProductFamily.CLASS_NAME }, nameof(ProductDetailsController.Index))]
[assembly: DynamicRouting(typeof(ProductsLandingController), new string[] { ProductsLanding.CLASS_NAME }, nameof(ProductsLandingController.Index))]
[assembly: DynamicRouting(typeof(HomeController), new string[] { Home.CLASS_NAME, "CMS.Root" }, nameof(HomeController.Index))]
[assembly: DynamicRouting(typeof(GalleryController), new string[] { "CMS.ImageGallery" }, nameof(GalleryController.Index))]
[assembly: DynamicRouting(typeof(GalleryController), new string[] { "Lucifer.ImageGallery" }, nameof(GalleryController.GalleryDetail))]
[assembly: DynamicRouting(typeof(SearchController), new string[] { "Lucifer.Search" }, nameof(SearchController.SearchResults))]
[assembly: DynamicRouting(typeof(GenericController), new string[] { "Lucifer.GenericContent" }, nameof(GenericController.Index))]
[assembly: DynamicRouting(typeof(ResourcesController), new string[] { "Lucifer.LiteratureResource" }, nameof(ResourcesController.GetFile))]
[assembly: DynamicRouting(typeof(ResourcesController), new string[] { "Lucifer.PressArticles" }, nameof(ResourcesController.GetFile))]
[assembly: DynamicRouting(typeof(ResourcesController), new string[] { "Lucifer.LuciferPhotometry" }, nameof(ResourcesController.GetFile))]
[assembly: DynamicRouting(typeof(ResourcesController), new string[] { "Lucifer.TechGuide" }, nameof(ResourcesController.GetFile))]
[assembly: DynamicRouting(typeof(GenericController), new string[] { "Lucifer.CustomizedTextContent" }, nameof(GenericController.GenericText))]


namespace LuciferLighting
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {

            var defaultCulture = CultureInfo.GetCultureInfo("en-US");

            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            routes.MapMvcAttributeRoutes();
            // Maps routes to Kentico HTTP handlers and features enabled in ApplicationConfig.cs
            // Always map the Kentico routes before adding other routes. Issues may occur if Kentico URLs are matched by a general route, for example images might not be displayed on pages
            routes.Kentico().MapRoutes();

            //routes.MapRoute(
            //    name: "Default",
            //    url: "{controller}/{action}/{id}",
            //    defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
            //);  

            // If a normal MVC Route is found and it has priority, it will take it, otherwise it will bypass.
            var route = routes.MapRoute(
                 name: "DefaultIfPriority",
                 url: "{controller}/{action}/{id}",
                 defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional },
                 constraints: new { ControlIsPriority = new StaticRoutePriorityConstraint() }
             );

            // If the Page is found, will handle the routing dynamically
            route = routes.MapRoute(
                name: "DynamicRouting",
                url: "{*url}",
                defaults: new { defaultcontroller = "HttpErrors", defaultaction = "Index" },
                constraints: new { PageFound = new DynamicRouteConstraint() }
            );
            route.RouteHandler = new DynamicRouteHandler();


            routes.MapRoute(
               name: "ContactUsForm",
               url: "ContactUs",
               defaults: new { controller = "ContactUsForm", action = "Fill", id = UrlParameter.Optional }
           );

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
            );



            // Display a custom view for HTTP errors
            routes.MapRoute(
                name: "HttpErrors",
                url: "HttpErrors/{action}",
                defaults: new { controller = "HttpErrors"}
            );

        }
    }
}
