using Kentico.Forms.Web.Mvc;
using System.Collections.Generic;
using System.Web.Mvc;
using CMS.DocumentEngine.Types.Lucifer;
using CMS.DocumentEngine.Types.MEDIO;
using CMS.Helpers;
using CMS.SiteProvider;

using Kentico.PageBuilder.Web.Mvc;
using Kentico.Web.Mvc;

using LuciferLighting.Controllers;

[assembly: RegisterFormSection("LearningKit.FormSections.TwoColumns", typeof(TwoColumnFormSectionController), "Two columns", Description = "Organizes fields into two equal-width columns side-by-side.", IconClass = "icon-l-cols-2")]
namespace LuciferLighting.Controllers
{
    public class TwoColumnFormSectionController : Controller
    {
        
        // GET: TwoColumnFormSection
        public ActionResult Index()
        {
            return PartialView("_TwoColumnFormSection");
        }
    }
}