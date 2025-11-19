using Kentico.Activities.Web.Mvc;
using Kentico.CampaignLogging.Web.Mvc;
using Kentico.Content.Web.Mvc;
using Kentico.Content.Web.Mvc.Routing;
using Kentico.Newsletters.Web.Mvc;
using Kentico.OnlineMarketing.Web.Mvc;
using Kentico.PageBuilder.Web.Mvc;
using Kentico.Web.Mvc;
using LuciferLighting.PageTemplatesFilters;

namespace LuciferLighting
{
    public class ApplicationConfig
    {
        public static void RegisterFeatures(IApplicationBuilder builder)
        {
            // Enable required Kentico features

            // Uncomment the following to use the Page builder feature
            builder.UseResourceSharingWithAdministration();
            builder.UsePreview();
            builder.UsePageBuilder();
            builder.UseDataAnnotationsLocalization();
            builder.UseResourceSharingWithAdministration();
            builder.UseCampaignLogger();
            builder.UseActivityTracking();
            builder.UseABTesting();
            builder.UseEmailTracking(new EmailTrackingOptions());
            builder.UsePageRouting(new PageRoutingOptions
            {
                EnableAlternativeUrls = true
            });

            PageBuilderFilters.PageTemplates.Add(new LandingPageTemplatesFilter());
        }
    }
}