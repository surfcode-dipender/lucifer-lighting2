using CMS.DataEngine;
using CMS.DocumentEngine;
using CMS.DocumentEngine.Types.Lucifer;
using CMS.EventLog;
using CMS.Helpers;
using CMS.SiteProvider;
using Kentico.PageBuilder.Web.Mvc;
using Kentico.Web.Mvc;
using LuciferLighting.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
namespace LuciferLighting.Controllers
{
    public class GalleryController : Controller
    {
        string preferredCultureCode = !string.IsNullOrEmpty(CultureHelper.GetOriginalPreferredCulture()) ? CultureHelper.GetOriginalPreferredCulture() : CultureHelper.PreferredUICultureInfo.Name;
        // GET: Gallery
        int CurrentPage = QueryHelper.GetInteger("page", 0);
        int pageSize = SettingsKeyInfoProvider.GetIntValue("gallery_pagesize");

        public ActionResult Index()
        {
            preferredCultureCode = !string.IsNullOrEmpty(CultureHelper.GetOriginalPreferredCulture()) ? CultureHelper.GetOriginalPreferredCulture() : CultureHelper.PreferredUICultureInfo.Name;
            var projectType = "";
            var lightingApplications = "";   
            
            if (!string.IsNullOrEmpty(QueryHelper.GetString("projectType", string.Empty)))
            {
                projectType = QueryHelper.GetString("projectType", string.Empty);
            }
            if (!string.IsNullOrEmpty(QueryHelper.GetString("lightingApplications", string.Empty)))
            {
                lightingApplications = QueryHelper.GetString("lightingApplications", string.Empty);
            }
            if (!string.IsNullOrEmpty(QueryHelper.GetString("projectType", string.Empty)) || !string.IsNullOrEmpty(QueryHelper.GetString("lightingApplications", string.Empty)))
            {
                return View(GetLightingProjectTypesData(lightingApplications, projectType, ValidationHelper.GetString(CurrentPage, string.Empty)));
            }
            return View(GetGalleries("", CurrentPage, "false", pageSize));
        }

        //[Route("Gallery/{mainGallery}/{subGallery}")]
        public ActionResult GalleryDetail(string mainGallery, string subGallery)
        {
            try
            {
                string path = HttpContext.Request.Url.AbsolutePath; //Gallery/Corporate/Argo-Group-New-York 
                TreeProvider tree = new TreeProvider();
                var treeProvider = tree.SelectSingleNode(SiteContext.CurrentSiteName, path, preferredCultureCode);

                var projectType = treeProvider.GetStringValue("ProjectType", string.Empty).Split(',').ToList();
                var lightingApplication = treeProvider.GetStringValue("LightingApplication", string.Empty).Split(',').ToList();

                var relatedDocs = CMS.DocumentEngine.Types.Lucifer.ImageGalleryProvider.GetRelatedDocuments(treeProvider);

                string projectTypeVM = string.Empty;
                string lightingApplicationVM = string.Empty;

                if (treeProvider == null)
                {
                    return HttpNotFound();
                }
                var childrenList = treeProvider.AllChildren.ToList();

                if (projectType.Count > 0)
                {
                    foreach (var item in projectType)
                    {
                        var ProjectTypeItem = CMS.DocumentEngine.Types.Lucifer.ImageGalleryProvider.getProjectType(ValidationHelper.GetInteger(item, 0));

                        projectTypeVM += ProjectTypeItem + ",";
                    }
                    projectTypeVM = projectTypeVM.TrimEnd(',');
                }
                if (lightingApplication.Count > 0)
                {
                    foreach (var item in lightingApplication)
                    {
                        var lightingApplicationItem = CMS.DocumentEngine.Types.Lucifer.ImageGalleryProvider.getLightingApplication(ValidationHelper.GetInteger(item, 0));

                        lightingApplicationVM += lightingApplicationItem + ",";
                    }
                    lightingApplicationVM = lightingApplicationVM.TrimEnd(',');
                }

                CMS.DocumentEngine.Types.CMS.ImageGallery cmsImageGallery = CMS.DocumentEngine.Types.CMS.ImageGalleryProvider.GetImageGalleries();
                ImageGalleryImage imageGalleryImage = new ImageGalleryImage();
                CMS.DocumentEngine.Types.Lucifer.ImageGallery imageGallery = CMS.DocumentEngine.Types.Lucifer.ImageGalleryProvider.GetImageGallery(treeProvider.NodeGUID, preferredCultureCode, SiteContext.CurrentSiteName);

                GalleryViewModel galleryViewModel = new GalleryViewModel(cmsImageGallery);

                galleryViewModel.GalleryName = treeProvider.NodeName;


                if (imageGallery != null)
                {
                    galleryViewModel.galleryImageViewModel = new GalleryImageViewModel(imageGallery);
                    galleryViewModel.galleryImageViewModel.ProjectType = projectTypeVM;
                    galleryViewModel.galleryImageViewModel.LightingApplication = lightingApplicationVM;
                    if (relatedDocs.Count > 0)
                    {
                        galleryViewModel.relatedProductViewModel = new List<RelatedProductViewModel>(relatedDocs);
                    }
                }

                if (childrenList != null && childrenList.Count > 0)
                {
                    // List of images 
                    ImageGalleryImageViewModel galleryImageViewModel = new ImageGalleryImageViewModel(imageGalleryImage);
                    galleryViewModel.imageGalleryImageViewModel = new List<ImageGalleryImageViewModel>();

                    foreach (var image in childrenList)
                    {
                        var img = (ImageGalleryImage)image;
                        ImageGalleryImage imgData = ImageGalleryImageProvider.GetImageGalleryImage(img.NodeGUID, preferredCultureCode, SiteContext.CurrentSiteName);
                        if (imgData != null)
                        {
                            galleryImageViewModel = new ImageGalleryImageViewModel(imageGalleryImage);
                            galleryImageViewModel.FullSize = imgData.FullSize;
                            galleryImageViewModel.PhotoCredit = ValidationHelper.GetString(imgData.PhotoCredit, string.Empty);
                            galleryImageViewModel.PartNumber = ValidationHelper.GetString(imgData.PartNumber, string.Empty);
                            if (!string.IsNullOrEmpty(imgData.SpecSheet))
                            {
                                AttachmentInfo attachment = AttachmentInfoProvider.GetAttachmentInfo(imgData.SpecSheet, SiteContext.CurrentSiteName);
                                galleryImageViewModel.SpecSheet = AttachmentHelper.GetFileRelativePath(attachment.AttachmentGUID.ToString(), attachment.AttachmentExtension);
                            }
                            galleryViewModel.imageGalleryImageViewModel.Add(galleryImageViewModel);
                        }
                    }
                }
                return View(galleryViewModel);
            }
            catch (Exception ex)
            {
                EventLogProvider.LogEvent(EventType.INFORMATION, "GalleryController.cs > GalleryDetail", "", ex.Message);
                return null;
            }
        }

        //[Route("Gallery/General")]
        public ActionResult General()
        {
            try
            {
                string lightingApplications = QueryHelper.GetString("lightingApplications", string.Empty);
                string projectType = QueryHelper.GetString("projectType", string.Empty);
                string currentPage = QueryHelper.GetString("page", string.Empty);

                return View("Index", GetLightingProjectTypesData(lightingApplications, projectType, currentPage));
            }
            catch (Exception ex)
            {
                EventLogProvider.LogEvent(EventType.INFORMATION, "GalleryController.cs > GetGalleries", "", ex.Message);
                return null;
            }
        }

        private GalleryViewModel GetLightingProjectTypesData(string lightingApplications, string projectType, string CurrentPage = "")
        {
            // Retrieves the Gallery page using the 'GetImageGalleries' method from the page type's generated provider
            CMS.DocumentEngine.Types.CMS.ImageGallery GalleryNode = CMS.DocumentEngine.Types.CMS.ImageGalleryProvider.GetImageGalleries();
            // Returns a 404 error if retrieval is unsuccessful
            if (GalleryNode == null)
            {
                return null;
            }
            int currentPageNumber = ValidationHelper.GetInteger(CurrentPage, 0);
            // Creates a new GalleryViewModel instance based on the page data
            var galleryModel = new GalleryViewModel(GalleryNode);
            var galleryImageViewModels = new List<CMS.DocumentEngine.Types.Lucifer.ImageGallery>();
            if (currentPageNumber == 0)
            {
                currentPageNumber = 1;
            }
            galleryImageViewModels = CMS.DocumentEngine.Types.Lucifer.ImageGalleryProvider.GetLightingAndProjectTypeGalleries(currentPageNumber, pageSize, lightingApplications, projectType);
            var imageGalleryVM = new List<GalleryImageViewModel>();

            foreach (CMS.DocumentEngine.Types.Lucifer.ImageGallery item in galleryImageViewModels)
            {
                imageGalleryVM.Add(new GalleryImageViewModel
                {
                    ImageGalleryID = item.ImageGalleryID,
                    Name = item.Name,
                    Location = item.Location,
                    InteriorExterior = item.InteriorExterior,
                    ExcludeFromCulture = item.ExcludeFromCulture,
                    NodeName = item.NodeName,
                    NodeAliasPath = item.NodeAliasPath,
                    NodeGuid = item.NodeGUID,
                    TotalRecords = item.TotalRows,
                    ProjectType = (String.IsNullOrEmpty(projectType) && String.IsNullOrEmpty(lightingApplications)) ? null : item.ProjectType,
                    LightingApplication = (String.IsNullOrEmpty(projectType) && String.IsNullOrEmpty(lightingApplications)) ? null : item.LightingApplication,
                    LightingDesign = item.LightingDesign,
                    Architecture = item.Architecture,
                    InteriorDesign = item.InteriorDesign,

                });
            }

            var imageGalleryImageViewModels = ImageGalleryImageProvider.GetImageGalleryImages();
            var imageGalleryImagesVM = new List<ImageGalleryImageViewModel>();
            foreach (ImageGalleryImage galleryItem in imageGalleryImageViewModels)
            {
                imageGalleryImagesVM.Add(new ImageGalleryImageViewModel(galleryItem));
            }

            if (imageGalleryVM != null && imageGalleryVM.Count > 0)
            {
                galleryModel.listGalleryImageViewModel = imageGalleryVM;
                galleryModel.imageGalleryImageViewModel = imageGalleryImagesVM;

                galleryModel.TotalRecords = imageGalleryVM.Last().TotalRecords;
            }

            // Initializes the page builder with the DocumentID of the page
            HttpContext.Kentico().PageBuilder().Initialize(GalleryNode.DocumentID);
            return galleryModel;
        }

        [HttpPost]
        public ActionResult getGalleriesData(string searchFor, string IsFeatured)
        {
            return PartialView("_Gallery", GetGalleries(searchFor.ToLower(), CurrentPage, IsFeatured, pageSize));
        }

        private GalleryViewModel GetGalleries(string searchFor, int CurrentPage, string IsFeatured, int pageSize)
        {
            try
            {
                // Retrieves the Gallery page using the 'GetImageGalleries' method from the page type's generated provider
                CMS.DocumentEngine.Types.CMS.ImageGallery GalleryNode = CMS.DocumentEngine.Types.CMS.ImageGalleryProvider.GetImageGalleries().Culture(preferredCultureCode);

                // Returns a 404 error if retrieval is unsuccessful
                if (GalleryNode == null)
                {
                    return null;
                }

                // Creates a new GalleryViewModel instance based on the page data
                var galleryModel = new GalleryViewModel(GalleryNode);
                var galleryImageViewModels = new List<CMS.DocumentEngine.Types.Lucifer.ImageGallery>();
               
                if (CurrentPage == 0)
                {
                    CurrentPage = 1;
                }
                string isFeatured = "false";
                if (!string.IsNullOrEmpty(QueryHelper.GetString("IsFeatured", string.Empty)))
                {
                    isFeatured = QueryHelper.GetString("IsFeatured", string.Empty);
                }

                if (!string.IsNullOrEmpty(QueryHelper.GetString("searchFor", string.Empty)))
                {
                    searchFor = QueryHelper.GetString("searchFor", string.Empty);
                }
                
                if (Convert.ToBoolean(isFeatured) == true)
                {
                    galleryImageViewModels = CMS.DocumentEngine.Types.Lucifer.ImageGalleryProvider.GetGalleries(CurrentPage, pageSize, Convert.ToBoolean(isFeatured), searchFor);
                }
                else if (!string.IsNullOrEmpty(searchFor) && Convert.ToBoolean(isFeatured) == false)
                {
                    galleryImageViewModels = CMS.DocumentEngine.Types.Lucifer.ImageGalleryProvider.GetGalleries(CurrentPage, pageSize, Convert.ToBoolean(isFeatured), searchFor);
                }
                else
                {
                    galleryImageViewModels = CMS.DocumentEngine.Types.Lucifer.ImageGalleryProvider.GetAllGalleries(CurrentPage, pageSize);
                }
                var imageGalleryVM = new List<GalleryImageViewModel>();

                foreach (CMS.DocumentEngine.Types.Lucifer.ImageGallery item in galleryImageViewModels)
                {
                    imageGalleryVM.Add(new GalleryImageViewModel
                    {
                        ImageGalleryID = item.ImageGalleryID,
                        Name = item.Name,
                        Location = item.Location,
                        InteriorExterior = item.InteriorExterior,
                        ExcludeFromCulture = item.ExcludeFromCulture,
                        NodeName = item.NodeName,
                        NodeAliasPath = item.NodeAliasPath,
                        NodeGuid = item.NodeGUID,
                        TotalRecords = item.TotalRows,
                        Architecture = item.Architecture,
                        InteriorDesign = item.InteriorDesign,
                        LightingDesign = item.LightingDesign

                    });
                }


                var imageGalleryImageViewModels = ImageGalleryImageProvider.GetImageGalleryImages();
                var imageGalleryImagesVM = new List<ImageGalleryImageViewModel>();
                foreach (ImageGalleryImage galleryItem in imageGalleryImageViewModels)
                {
                    imageGalleryImagesVM.Add(new ImageGalleryImageViewModel(galleryItem));
                }
                if (imageGalleryVM != null && imageGalleryVM.Count > 0)
                {
                    galleryModel.listGalleryImageViewModel = imageGalleryVM;
                    galleryModel.imageGalleryImageViewModel = imageGalleryImagesVM;

                    galleryModel.TotalRecords = imageGalleryVM.Last().TotalRecords;
                }
                // Initializes the page builder with the DocumentID of the page
                HttpContext.Kentico().PageBuilder().Initialize(GalleryNode.DocumentID);
                return galleryModel;
            }
            catch (Exception ex)
            {
                EventLogProvider.LogEvent(EventType.INFORMATION, "GalleryController.cs > GetGalleries", "", ex.Message);
                return null;
            }
        }

        [HttpPost]
        public ActionResult getProjectTypeAndLightingApplicationGalleries(string lightingApplications, string projectType, string CurrentPage)
        {
            try
            {
                pageSize = int.MaxValue;
                return PartialView("_Gallery", GetLightingProjectTypesData(lightingApplications, projectType, CurrentPage));
            }
            catch (Exception ex)
            {
                EventLogProvider.LogEvent(EventType.INFORMATION, "GalleryController.cs > GetGalleries", "", ex.Message);
                return null;
            }
        }


        [HttpPost]
        public ActionResult getALLGalleries(string searchFor)
        {
            try
            {
                // Retrieves the Gallery page using the 'GetImageGalleries' method from the page type's generated provider
                CMS.DocumentEngine.Types.CMS.ImageGallery GalleryNode = CMS.DocumentEngine.Types.CMS.ImageGalleryProvider.GetImageGalleries();

                if (GalleryNode == null)
                {
                    return null;
                }

                // Creates a new GalleryViewModel instance based on the page data
                var galleryModel = new GalleryViewModel(GalleryNode);
                var galleryImageViewModels = new List<CMS.DocumentEngine.Types.Lucifer.ImageGallery>();

                galleryImageViewModels = CMS.DocumentEngine.Types.Lucifer.ImageGalleryProvider.GetImageGalleries().ToList();

                var imageGalleryVM = new List<GalleryImageViewModel>();

                foreach (CMS.DocumentEngine.Types.Lucifer.ImageGallery item in galleryImageViewModels)
                {
                    imageGalleryVM.Add(new GalleryImageViewModel
                    {
                        ImageGalleryID = item.ImageGalleryID,
                        Name = item.Name,
                        Location = item.Location,
                        InteriorExterior = item.InteriorExterior,
                        ExcludeFromCulture = item.ExcludeFromCulture,
                        NodeName = item.NodeName,
                        NodeAliasPath = item.NodeAliasPath,
                        NodeGuid = item.NodeGUID,
                        TotalRecords = item.TotalRows,
                        Architecture = item.Architecture,
                        InteriorDesign = item.InteriorDesign,
                        LightingDesign = item.LightingDesign

                    });
                }


                var imageGalleryImageViewModels = ImageGalleryImageProvider.GetImageGalleryImages();
                var imageGalleryImagesVM = new List<ImageGalleryImageViewModel>();
                foreach (ImageGalleryImage galleryItem in imageGalleryImageViewModels)
                {
                    imageGalleryImagesVM.Add(new ImageGalleryImageViewModel(galleryItem));
                }

                if (imageGalleryVM != null && imageGalleryVM.Count > 0)
                {
                    galleryModel.listGalleryImageViewModel = imageGalleryVM;
                    galleryModel.imageGalleryImageViewModel = imageGalleryImagesVM;

                    galleryModel.TotalRecords = imageGalleryVM.Last().TotalRecords;
                }

                // Initializes the page builder with the DocumentID of the page
                HttpContext.Kentico().PageBuilder().Initialize(GalleryNode.DocumentID);
                return PartialView("_Gallery", galleryModel);

            }
            catch (Exception ex)
            {
                EventLogProvider.LogEvent(EventType.INFORMATION, "GalleryController.cs > GetGalleries", "", ex.Message);
                return null;
            }
        }
    }
}