using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CMS.DocumentEngine.Types.Lucifer;
using CMS.DocumentEngine.Types.MEDIO;
using CMS.SiteProvider;

using Kentico.PageBuilder.Web.Mvc;
using Kentico.Web.Mvc;

using LuciferLighting.Models;
using CMS.DocumentEngine.Types.CMS;
using CMS.DocumentEngine;
using CMS.Helpers;
using System.IO;
using CMS.MediaLibrary;
using LuciferLighting.Repositories;
using LuciferLighting.Infrastructure;
using Kentico.PageBuilder.Web.Mvc.PageTemplates;
using System.Net;

namespace LuciferLighting.Controllers
{
    public class ResourcesController : Controller
    {
        // GET: Resource
        string culture = string.IsNullOrEmpty(CultureHelper.GetPreferredCulture())?CultureHelper.DefaultUICultureCode: CultureHelper.GetPreferredCulture();

        private readonly IGenericRepository mRepository;
        private readonly IOutputCacheDependencies mOutputCacheDependencies;


        public ResourcesController(IGenericRepository repository, IOutputCacheDependencies outputCacheDependencies)
        {
            mRepository = repository;
            mOutputCacheDependencies = outputCacheDependencies;
        }

        public ActionResult Index()
        {
            var treeNode = DocumentContext.CurrentAliasPath;
            GenericContent genericContent = GenericContentProvider.GetGenericContent(treeNode, culture, SiteContext.CurrentSiteName);
            // Returns a 404 error if retrieval is unsuccessful
            if (genericContent == null)
            {
                return HttpNotFound();
            }

            HttpContext.Kentico().PageBuilder().Initialize(genericContent.DocumentID);

            return View(genericContent);
        }

        [Route("Resources/Full-Warranty")]
        public ActionResult FullWarranty()
        {
            var url = HttpContext.Request.Url.AbsolutePath;
            var pageAlias = url.Substring(url.LastIndexOf('/') + 1);

            var landingPage = mRepository.GetLandingPage(pageAlias);
            if (landingPage == null)
            {
                return HttpNotFound();
            }

            mOutputCacheDependencies.AddDependencyOnPage<GenericContent>(landingPage.DocumentID);
            return new TemplateResult(landingPage.DocumentID); ;
        }

        [Route("Resources/Press")]
        public ActionResult Press()
        {
            // We are using files only for demonstration.
            // The whole conversion process will be done in memory.
            var url = HttpContext.Request.Url.AbsolutePath;
            var treeProvider = new TreeProvider().SelectSingleNode(SiteContext.CurrentSiteName, url, culture);
            var pressArticles = PressArticlesProvider.GetPressArticles().OrderBy(x=>x.NodeOrder).ToList();
            PressResourcesViewModel prViewModel = new PressResourcesViewModel();
            if (treeProvider == null)
            {
                return null;
            }
            prViewModel.Title = treeProvider.NodeName;
            prViewModel.listPressResourcesViewModel = new List<PressResourcesViewModel>();
            if (pressArticles != null && pressArticles.Count>0)
            {
                foreach (var pa in pressArticles)
                {
                    prViewModel.pressResourcesViewModel = new PressResourcesViewModel();
                    prViewModel.pressResourcesViewModel.Title = pa.Title;
                    prViewModel.pressResourcesViewModel.Name = pa.Name;
                    prViewModel.pressResourcesViewModel.Date = string.Format("{0:MMMM yyyy}", pa.Date) ;
                    prViewModel.pressResourcesViewModel.LinkText = pa.LinkText;
                    prViewModel.pressResourcesViewModel.Link = pa.Link;
                    prViewModel.pressResourcesViewModel.Image = pa.Image;

                    prViewModel.listPressResourcesViewModel.Add(prViewModel.pressResourcesViewModel);
                }               
            }
            return View(prViewModel);
        }

        [Route("Resources/Literature")]
        public ActionResult Literature()
        {
            var url = HttpContext.Request.Url.AbsolutePath;
            var treeProvider = new TreeProvider().SelectSingleNode(SiteContext.CurrentSiteName, url, culture);
            if (treeProvider == null)
            {
                return null;
            }

            var literatureResources = LiteratureResourceProvider.GetLiteratureResources().OrderBy(x => x.NodeOrder).ToList();
            LiteratureResourcesViewModel ltrViewModel = new LiteratureResourcesViewModel();
            ltrViewModel.ResourceName = treeProvider.NodeName;

            ltrViewModel.listLiteratureResourcesViewModel = new List<LiteratureResourcesViewModel>();
            if (literatureResources != null && literatureResources.Count > 0)
            {
                foreach (var pa in literatureResources)
                {
                    ltrViewModel.literatureResourcesViewModel = new LiteratureResourcesViewModel();
                    ltrViewModel.literatureResourcesViewModel.ResourceName = !String.IsNullOrEmpty(pa.ResourceNameWithSymbols) ? pa.ResourceNameWithSymbols: pa.ResourceName;
                    ltrViewModel.literatureResourcesViewModel.Thumbnail = pa.Thumbnail1;
                    if (
                        string.IsNullOrEmpty(pa.ResourceAsset)
                        ||
                        !pa.ExcludedFromCulture.ToLower().Contains(culture)
                        )
                    {
                        ltrViewModel.literatureResourcesViewModel.ResourceAsset = pa.ResourceAsset;
                    }
                    ltrViewModel.literatureResourcesViewModel.Category = pa.Category;
                    ltrViewModel.literatureResourcesViewModel.Description = pa.Description;
                    ltrViewModel.literatureResourcesViewModel.ExcludeFromCulture = pa.ExcludedFromCulture;

                    ltrViewModel.listLiteratureResourcesViewModel.Add(ltrViewModel.literatureResourcesViewModel);
                }
            }
            return View(ltrViewModel);
        }

        public ActionResult GetFile()
        {
            try
            {
                var url = HttpContext.Request.Url.AbsolutePath;
                var urlAuthority = HttpContext.Request.Url.Authority;
                var pageAlias = url.Substring(url.LastIndexOf('/') + 1);
                var treeProvider = new TreeProvider().SelectSingleNode(SiteContext.CurrentSiteName, url, culture);

                string resourceAsset = treeProvider.GetStringValue("resourceasset", "");
                if (string.IsNullOrEmpty(resourceAsset))
                {
                    resourceAsset = treeProvider.GetStringValue("link", "");
                }

                if (!string.IsNullOrEmpty(resourceAsset))
                {
                    resourceAsset = resourceAsset.Substring(1);
                    string protocolText = urlAuthority.Contains("http://") ? string.Empty : "http://";
                    string strURL = protocolText + urlAuthority + resourceAsset;

                    return Redirect(strURL);
                }
                return null;
               
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}