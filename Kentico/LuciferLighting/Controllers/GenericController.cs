using CMS.DocumentEngine.Types.Lucifer;
using CMS.Helpers;
using CMS.SiteProvider;
using Kentico.PageBuilder.Web.Mvc.PageTemplates;
using LuciferLighting.Infrastructure;
using LuciferLighting.Repositories;
using System.Web.Mvc;

namespace LuciferLighting.Controllers
{
    public class GenericController : Controller
    {
        string culture = string.IsNullOrEmpty(CultureHelper.GetPreferredCulture()) ? CultureHelper.DefaultUICultureCode : CultureHelper.GetPreferredCulture();

        private readonly IGenericRepository mRepository;
        private readonly IOutputCacheDependencies mOutputCacheDependencies;


        public GenericController(IGenericRepository repository, IOutputCacheDependencies outputCacheDependencies)
        {
            mRepository = repository;
            mOutputCacheDependencies = outputCacheDependencies;
        }

        public ActionResult Index(string pageAlias)
        {

            //GenericContent genericContent = GenericContentProvider.GetGenericContent(303, culture, SiteContext.CurrentSiteName);            
           // return View(genericContent); 
 
            if (string.IsNullOrEmpty(pageAlias))
            {
                var url = HttpContext.Request.Url.AbsolutePath;
                pageAlias = url.Substring(url.LastIndexOf('/') + 1);
            }

            var landingPage = mRepository.GetLandingPage(pageAlias);
            if (landingPage == null)
            {
                return HttpNotFound();
            }

            mOutputCacheDependencies.AddDependencyOnPage<GenericContent>(landingPage.DocumentID);
            return new TemplateResult(landingPage.DocumentID); ;
        }

        public ActionResult GenericText()
        {
            var url = HttpContext.Request.Url.AbsolutePath;

            CustomizedTextContent cutomizedTextContent = CustomizedTextContentProvider.GetCustomizedTextContent(url, culture, SiteContext.CurrentSiteName);

            return View(cutomizedTextContent);
        }

    }
}