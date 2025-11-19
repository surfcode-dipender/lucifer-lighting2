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

[assembly: RegisterFormSection("LearningKit.FormSections.HeardAboutUs", typeof(HeardAboutUsFormSectionController), "Heard About Us", Description = "Organizes fields into one equal-width column.", IconClass = "icon-l-cols-1")]
namespace LuciferLighting.Controllers
{
    public class HeardAboutUsFormSectionController : Controller
    {
        // GET: OneColumnFormSection
        public ActionResult Index()
        {
            return PartialView("Index");
        }
    }
}