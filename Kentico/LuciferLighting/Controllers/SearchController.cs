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
using CMS.Search;
using System.Data;
using CMS.Membership;
using CMS.DataEngine;
using CMS.EventLog;

namespace LuciferLighting.Controllers
{
    public class SearchController : Controller
    {
        SearchIndexInfo index = SearchIndexInfoProvider.GetSearchIndexInfo("CombinedIndex");
        static string queryString = string.Empty;
        static string searchTerm = string.Empty;
        static List<KeyValuePair<string, string>> queryStringKeyValue = new List<KeyValuePair<string, string>>();
        static string searchParam = "(resourcename:{0} description:{0} title:{0} name:{0} modelnumberdom:{0} legacymodelnumberdom:{0} modelnumberint:{0} legacymodelnumberint:{0} series:{0} keyword:{0} architecture:{0} lightingdesign:{0} interiordesign:{0})";
        static string classNames = "lucifer.imagegallery lucifer.literatureresource lucifer.pressarticles lucifer.productpathwaylighting lucifer.productpuk lucifer.productrecessed lucifer.productsurfacemount lucifer.productfamily";
        //lucifer.techguide lucifer.luciferphotometry 
        string preferredCultureCode = !string.IsNullOrEmpty(CultureHelper.GetOriginalPreferredCulture()) ? CultureHelper.GetOriginalPreferredCulture() : CultureHelper.PreferredUICultureInfo.Name;
        static List<KeyValuePair<string, string>> defaultKeyValue = new List<KeyValuePair<string, string>> {
                new KeyValuePair<string, string>("TrimShape",""),
                new KeyValuePair<string, string>("Application",""),
                new KeyValuePair<string, string>("LightSource",""),
                new KeyValuePair<string, string>("Construction",""),
                new KeyValuePair<string, string>("Regress",""),
                new KeyValuePair<string, string>("FixtureType",""),
                new KeyValuePair<string, string>("FlangeType",""),
                new KeyValuePair<string, string>("ProductType",""),
                new KeyValuePair<string, string>("Profile",""),
                new KeyValuePair<string, string>("OpMounting",""),
                new KeyValuePair<string, string>("FormFactor",""),
                new KeyValuePair<string, string>("ApertureFamilyDom","")
        };
        int pageSize = SettingsKeyInfoProvider.GetIntValue("search_pagesize");
        // GET: Gallery
        public ActionResult Index()
        {            
            return View();
        }

        [Route("Search-Results")]
        [Route("Search-Results/{searchtext}")]
        public ActionResult SearchResults(string searchText="")
        {
            queryStringKeyValue = new List<KeyValuePair<string, string>>();
            TempData["searchtext"] = Request.QueryString["searchtext"] != null ? Request.QueryString["searchtext"] : string.Empty;
            SearchResult searchResult = new SearchResult();

            foreach (var cookieKey in Request.QueryString)
            {
                if (!(queryStringKeyValue.Any(n => n.Key == cookieKey.ToString() && n.Value == Request.QueryString[cookieKey.ToString()])))
                {
                    queryStringKeyValue.Add(new KeyValuePair<string, string>(cookieKey.ToString(), Request.QueryString[cookieKey.ToString()]));
                }
            }
            string currentTab = Request.QueryString["currenttab"];
            if (Request.QueryString["currenttab"] == null || Request.QueryString["currenttab"] == "null")
            {
                TempData["CurrentTab"] = null;
                return View(SearchProductResults(queryStringKeyValue, classNames));
            }
            else if (Request.QueryString["currenttab"] != null && !string.IsNullOrEmpty(currentTab) && currentTab == "project")
            {
                TempData["CurrentTab"] = currentTab;
                return View(GetDataFromLucene(Request.Url.Query, "projecttab", requirePageNumber: true));
            }
            else if (Request.QueryString["currenttab"] != null && !string.IsNullOrEmpty(currentTab) && currentTab == "resource")
            {
                TempData["CurrentTab"] = currentTab;
                return View(GetDataFromLucene(Request.Url.Query, "resourcetab", requirePageNumber: true));
            }
            else
            {
                return null;
            }
        }

        private string SearchTerm(string searchText)
        {            
            if (!string.IsNullOrEmpty(queryString) && !string.IsNullOrEmpty(searchText))
            {
                searchText += queryString ;
            }
            else if (!string.IsNullOrEmpty(queryString))
            {
                searchText = queryString;
            }

            return searchText;
        }

        private string GetPagedData(SearchViewModel searchViewModel, int numberOfItemsToShow, int skip, string absoluteUri,string currentTabName)
        {
            if (currentTabName.ToLower() == "projecttab")
            {
                if ((Request.QueryString["viewall"] != null || searchViewModel.GalleryCount > numberOfItemsToShow) && Request.QueryString["viewall"] == null)
                {
                    searchViewModel.ProjectList = searchViewModel.ProjectList.Skip(skip).Take(numberOfItemsToShow).ToList();
                    TempData["ViewAll"] = null;
                }
            }
            else if (currentTabName.ToLower() == "resourcetab")
            {
                if ((Request.QueryString["viewall"] != null || searchViewModel.ResourceCount > numberOfItemsToShow) && Request.QueryString["viewall"] == null)
                {
                    searchViewModel.CommonResourceList = searchViewModel.CommonResourceList.Skip(skip).Take(numberOfItemsToShow).ToList();
                    TempData["ViewAll"] = null;
                }
            }
            else
            {
                if ((Request.QueryString["viewall"] != null || searchViewModel.MediaCount > numberOfItemsToShow) && Request.QueryString["viewall"] == null)
                {
                    searchViewModel.TechGuideResourcesList = searchViewModel.TechGuideResourcesList.Skip(skip).Take(numberOfItemsToShow).ToList();
                    TempData["ViewAll"] = null;
                }
            }



            if (Request.QueryString["viewall"] != null)
            {
                absoluteUri = absoluteUri.Remove(absoluteUri.LastIndexOf("&"));
                TempData["ViewAll"] = "viewall";
            }
            else
            {
                TempData["ViewAll"] = null;
            }

            return absoluteUri;
        }

        private static void SearchObjects(List<KeyValuePair<string, string>> searchTextKeyValue, string classNames, out SearchResult searchResult, out SearchViewModel searchViewModel, out string query)
        {
            string searchText = string.Empty;
            searchResult = new SearchResult();
            searchViewModel = new SearchViewModel();
            query = !string.IsNullOrEmpty(classNames) ? "+(classname:(" + classNames + ")) " : string.Empty;
           // query += " AND (ispublished:true)";
            if (searchTextKeyValue!=null && searchTextKeyValue.Count>0)
            {
                if (queryStringKeyValue == null || queryStringKeyValue.Count<=0)
                    queryStringKeyValue = searchTextKeyValue;
                //var queryStringArray = searchText.Split('?');
                var onlyContainsPageKeyInQueryString = ValidationHelper.GetBoolean((from kvp in queryStringKeyValue where kvp.Key == "page" select kvp.Value).FirstOrDefault(), true);
                
                var pageKeyValue = queryStringKeyValue.FirstOrDefault(x => x.Key=="page");
                var stKeyValue = queryStringKeyValue.FirstOrDefault(x => x.Key == "searchtext");
                var viewAllKeyValue = queryStringKeyValue.FirstOrDefault(x => x.Key == "viewall");
                var currenttabKeyValue = queryStringKeyValue.FirstOrDefault(x => x.Key == "currenttab");
                var keyValueWithoutPageKey = queryStringKeyValue;

                keyValueWithoutPageKey.Remove(pageKeyValue);

                keyValueWithoutPageKey.Remove(stKeyValue);

                keyValueWithoutPageKey.Remove(currenttabKeyValue);

                keyValueWithoutPageKey.Remove(viewAllKeyValue);

                var strings = keyValueWithoutPageKey.Select(kvp => string.Format("{0}={1}", kvp.Key, kvp.Value));
                searchText = "?"+string.Join("&", strings);
               
                if (!string.IsNullOrEmpty(searchText) && searchText!="?")
                {
                    if (!string.IsNullOrEmpty(query))
                    {
                        query += " AND (" + SearchWithQueryStringParameters(searchText) + ")";
                        query = query.Replace("|", " OR ");
                    }
                    else
                    {
                        query += " (" + SearchWithQueryStringParameters(searchText) + ")";
                    }
                }

                if (!string.IsNullOrEmpty(stKeyValue.Value))
                {
                    if (!string.IsNullOrEmpty(query))
                    {
                        query += " AND (" + String.Format(searchParam, stKeyValue.Value.Replace("+"," ").Replace("%20"," ") + "*") + ")";
                    }
                    else
                    {
                        query += String.Format(searchParam, stKeyValue.Value + "*");
                    }                    
                }
            }

            searchViewModel.ProjectList = new List<GalleryViewModel>();
            searchViewModel.TechGuideResourcesList = new List<TechGuideResourcesViewModel>();
            searchViewModel.PhotometryResourcesList = new List<PhotometryResourcesViewModel>();
            searchViewModel.CommonResourceList = new List<CommonResourceModel>();
        }

        private static string SearchWithQueryStringParameters(string searchText)
        {
            string[] searchParameters = searchText.Split('&');
            if (searchParameters != null && searchParameters.Count() > 0)
            {
                searchParameters[0] = searchParameters[0].Split('?')[1];
            }
            string searchparam = ConvertStringArrayToStringJoin(searchParameters.Where(x => !string.IsNullOrEmpty(x)).ToArray());
            searchparam = searchparam.Replace("=", " : ");
            searchparam = searchparam.FirstOrDefault() == '&' ? searchparam.Substring(1) : searchparam;
            return searchparam;
        }

        static string ConvertStringArrayToStringJoin(string[] array)
        {
            // Use string Join to concatenate the string elements.
            string result = string.Join(") AND (", array);
            return result;
        }

        private SearchViewModel SearchProductResults(List<KeyValuePair<string,string>> searchTextKeyValue, string classNames = "")
        {
            SearchResult searchResult;
            SearchViewModel searchViewModel;
            string query;
            int numberOfItemsToShow = pageSize;
            int sposition = ValidationHelper.GetInteger((from kvp in queryStringKeyValue where kvp.Key == "page" select kvp.Value).FirstOrDefault(), 0);
                        
            var skip = numberOfItemsToShow * (sposition - 1);
            string absoluteUri = HttpContext.Request.Url.AbsoluteUri;
            SearchObjects(searchTextKeyValue, classNames, out searchResult, out searchViewModel, out query);
            //var stKeyValue = queryStringKeyValue.FirstOrDefault(x => x.Key == "searchtext");
         
            if (index != null)
            {
                searchResult = Search(query, 0);

                GalleryViewModel galleryViewModel = new GalleryViewModel();
                searchViewModel.ProductFamilyList = new List<ProductFamilyViewModel>();
                searchViewModel.CommonProductList = new List<CommonProductModel>();
                ProductPUKViewModel pukVM = new ProductPUKViewModel();
                ProductPathwayLightingViewModel pplkVM = new ProductPathwayLightingViewModel();
                ProductSurfaceMountViewModel psmkVM = new ProductSurfaceMountViewModel();
                ProductRecessedViewModel prkVM = new ProductRecessedViewModel();
                CommonProductModel cPM = new CommonProductModel();

                ProductFamilyViewModel tPFVM = new ProductFamilyViewModel();

                var productSearchResult= searchResult.Items.Where(
                   x => x.Data.GetValue(nameof(TreeNode.ClassName)).ToString().ToLower() == "lucifer.productpathwaylighting"
                   || x.Data.GetValue(nameof(TreeNode.ClassName)).ToString().ToLower() == "lucifer.productpuk"
                   || x.Data.GetValue(nameof(TreeNode.ClassName)).ToString().ToLower() == "lucifer.productrecessed"
                   || x.Data.GetValue(nameof(TreeNode.ClassName)).ToString().ToLower() == "lucifer.productsurfacemount"
                   || x.Data.GetValue(nameof(TreeNode.ClassName)).ToString().ToLower() == "lucifer.productfamily"
                   );
                searchViewModel.GalleryCount = searchResult.Items.Where(
                    x => x.Data.GetValue(nameof(TreeNode.ClassName)).ToString().ToLower() == "lucifer.imagegallery"
                    ).ToList().Count;

                searchViewModel.ResourceCount = searchResult.Items.Where(
                   x => x.Data.GetValue(nameof(TreeNode.ClassName)).ToString().ToLower() == "lucifer.literatureresource"
                   || x.Data.GetValue(nameof(TreeNode.ClassName)).ToString().ToLower() == "lucifer.pressarticles"
                  ).ToList().Count;

                searchViewModel.MediaCount = 0;//searchResult.Items.Where(
                //  x => x.Data.GetValue(nameof(TreeNode.ClassName)).ToString().ToLower() == "lucifer.techguide"
                // ).ToList().Count;

                foreach (SearchResultItem resultItem in productSearchResult)
                {

                    string className = resultItem.Data.GetValue(nameof(TreeNode.ClassName)) != null ? resultItem.Data.GetValue(nameof(TreeNode.ClassName)).ToString() : string.Empty;

                    // Product Family and Products
                    if (className.ToLower() == "lucifer.productfamily")
                    {
                        var treeProvider = new TreeProvider().SelectSingleNode((Guid)resultItem.Data.GetValue(nameof(TreeNode.NodeGUID)), preferredCultureCode, SiteContext.CurrentSiteName);
                        if(treeProvider != null)
                        {
                            tPFVM = new ProductFamilyViewModel();
                            tPFVM.ProductFamilyParent = treeProvider.Parent.Parent.DocumentName.ToUpper().Trim();
                            tPFVM.Category = treeProvider.DocumentName.ToUpper().Trim();
                            tPFVM.ListingImage = resultItem.Data.GetStringValue("ListingImage", "").ToString();
                            tPFVM.NodeAliasPath = treeProvider.NodeAliasPath;
                            searchViewModel.ProductFamilyList.Add(tPFVM);
                        }
                       
                    }
                    else if (
                                (
                                    className.ToLower() == "lucifer.productpathwaylighting"
                                    || className.ToLower() == "lucifer.productpuk"
                                    || className.ToLower() == "lucifer.productrecessed"
                                    || className.ToLower() == "lucifer.productsurfacemount"
                                )
                                &&
                                    ((TempData["searchtext"]!=null && TempData["searchtext"].ToString().Length > 1) || (TempData["searchtext"]==null || TempData["searchtext"].ToString()==string.Empty))
                            )
                    {
                        var treeProvider = new TreeProvider().SelectSingleNode(SiteContext.CurrentSiteName, resultItem.Data.GetValue(nameof(TreeNode.NodeAliasPath)).ToString(), preferredCultureCode);

                        string nodeAliasPath = GetNodeAliasPathOfParent(resultItem, treeProvider);
                        cPM = new CommonProductModel();
                        if (className.ToLower() == "lucifer.productpathwaylighting" && !String.IsNullOrEmpty(nodeAliasPath))
                        {
                            var pathwayProduct = ProductPathwayLightingProvider.GetProductPathwayLighting((Guid)resultItem.Data.GetValue(nameof(TreeNode.NodeGUID)), preferredCultureCode, SiteContext.CurrentSiteName);

                            pplkVM = new ProductPathwayLightingViewModel(pathwayProduct);

                            cPM.Name = ValidationHelper.GetString(pplkVM.Name, "");
                            cPM.MainImage = ValidationHelper.GetString(pplkVM.MainImage, "");
                            cPM.Application = ValidationHelper.GetString(pplkVM.Application,"");
                            cPM.ProductFilterQueryString = ValidationHelper.GetString(CheckIfProductHasAttributes(pplkVM.ProductFilterQueryString, nodeAliasPath), "");
                            cPM.ProductAttrbiteKeyValuePairList = pplkVM.ProductAttrbiteKeyValuePairList;
                            cPM.SearchResultsDescription= ValidationHelper.GetString(pplkVM.SearchResultsDescription, "");
                            searchViewModel.CommonProductList.Add(cPM);
                        }
                        else if (className.ToLower() == "lucifer.productpuk")
                        {
                            var pukProduct = ProductPUKProvider.GetProductPUK((Guid)resultItem.Data.GetValue(nameof(TreeNode.NodeGUID)), preferredCultureCode, SiteContext.CurrentSiteName);
                            if (pukProduct != null && pukProduct.Count > 0)
                            {
                                pukVM = new ProductPUKViewModel(pukProduct);

                                cPM.Name = ValidationHelper.GetString(pukVM.Name, "");
                                cPM.MainImage = ValidationHelper.GetString(pukVM.MainImage, "");
                                cPM.Application = ValidationHelper.GetString(pukVM.Application, "");
                                cPM.ProductFilterQueryString = ValidationHelper.GetString(CheckIfProductHasAttributes(pukVM.ProductFilterQueryString, nodeAliasPath), "");
                                cPM.ProductAttrbiteKeyValuePairList = pukVM.ProductAttrbiteKeyValuePairList;
                                cPM.SearchResultsDescription = ValidationHelper.GetString(pukVM.SearchResultsDescription, "");
                                searchViewModel.CommonProductList.Add(cPM);
                            }
                        }
                        else if (className.ToLower() == "lucifer.productrecessed")
                        {
                            var reccessedProduct = ProductRecessedProvider.GetProductRecessed((Guid)resultItem.Data.GetValue(nameof(TreeNode.NodeGUID)), preferredCultureCode, SiteContext.CurrentSiteName);
                            if (reccessedProduct != null && reccessedProduct.Count > 0)
                            {
                                prkVM = new ProductRecessedViewModel(reccessedProduct);

                                cPM.Name = ValidationHelper.GetString(prkVM.Name, "");
                                cPM.MainImage = ValidationHelper.GetString(prkVM.MainImage, "");
                                cPM.Application = ValidationHelper.GetString(prkVM.Application, "");
                                cPM.ProductFilterQueryString = ValidationHelper.GetString(CheckIfProductHasAttributes(prkVM.ProductFilterQueryString, nodeAliasPath), "");
                                cPM.ProductAttrbiteKeyValuePairList = prkVM.ProductAttrbiteKeyValuePairList;
                                cPM.SearchResultsDescription = ValidationHelper.GetString(prkVM.SearchResultsDescription, "");
                                searchViewModel.CommonProductList.Add(cPM);
                            }
                        }
                        else if (className.ToLower() == "lucifer.productsurfacemount")
                        {
                            var psmProduct = ProductSurfaceMountProvider.GetProductSurfaceMount((Guid)resultItem.Data.GetValue(nameof(TreeNode.NodeGUID)), preferredCultureCode, SiteContext.CurrentSiteName);
                            if (psmProduct != null && psmProduct.Count > 0)
                            {
                                psmkVM = new ProductSurfaceMountViewModel(psmProduct);

                                cPM.Name = ValidationHelper.GetString(psmkVM.Name, "");
                                cPM.MainImage = ValidationHelper.GetString(psmkVM.MainImage, "");
                                cPM.Application = ValidationHelper.GetString(psmkVM.Application, "");
                                cPM.ProductFilterQueryString = ValidationHelper.GetString(CheckIfProductHasAttributes(psmkVM.ProductFilterQueryString, nodeAliasPath), "");
                                cPM.ProductAttrbiteKeyValuePairList = psmkVM.ProductAttrbiteKeyValuePairList;
                                cPM.SearchResultsDescription = ValidationHelper.GetString(psmkVM.SearchResultsDescription, "");
                                searchViewModel.CommonProductList.Add(cPM);
                            }
                        }

                    }
                }                

                searchViewModel.ProductCount = ValidationHelper.GetInteger(searchViewModel.CommonProductList.Count, 0);
                if ((Request.QueryString["viewall"] != null || searchViewModel.CommonProductList.Count > numberOfItemsToShow) && Request.QueryString["viewall"] == null)
                {
                    searchViewModel.CommonProductList = searchViewModel.CommonProductList.Skip(skip).Take(numberOfItemsToShow).ToList();
                    TempData["ViewAll"] = null;
                }
                else if(Request.QueryString["viewall"]!=null)
                {
                    absoluteUri=absoluteUri.Remove(absoluteUri.LastIndexOf("&"));
                    TempData["ViewAll"] = "viewall";
                }
                else
                {
                    TempData["ViewAll"] = null;
                }
            }
            int idx = searchTerm.LastIndexOf("&");
            searchViewModel.SearchText = absoluteUri; 
            if (idx >-1 && Request.QueryString["page"] != null)
            {
                searchViewModel.SearchText = searchTerm.Substring(0, idx);
            }

            return searchViewModel;
        }

        private static string CheckIfProductHasAttributes(string querystring, string nodeAliasPath)
        {
            if (!string.IsNullOrEmpty(querystring))
            {
                if (string.IsNullOrEmpty(querystring.Split('&')[0]))
                {
                    querystring=querystring.Remove(0,1);
                }
                querystring = nodeAliasPath + "?" + querystring;
            }
            else
            {
                querystring = nodeAliasPath;
            }
            return querystring;
        }

        private string GetNodeAliasPathOfParent(SearchResultItem resultItem, TreeNode treeProvider)
        {
            if (treeProvider == null)
                return "";
            string nodeAliasPath = treeProvider.Parent.Parent.NodeAliasPath;

            var treeNode = new TreeProvider().SelectSingleNode(SiteContext.CurrentSiteName, nodeAliasPath, preferredCultureCode);
            if (treeNode !=null && treeNode.ClassName == "Lucifer.ProductsFolder")
            {
                nodeAliasPath = treeNode.Parent.NodeAliasPath;
            }
            return nodeAliasPath;
        }

        private SearchResult Search(string query,int startingPosition=0)
        {
            SearchResult searchResult;
            SearchParameters parameters1 = new SearchParameters()
            {
                SearchFor = query,
                SearchSort = "##SCORE##",
                Path = "/%",
                CurrentCulture = "EN-US",
                DefaultCulture = CultureHelper.EnglishCulture.IetfLanguageTag,
                CombineWithDefaultCulture = false,
                CheckPermissions = false,
                SearchInAttachments = false,
                User = (UserInfo)MembershipContext.AuthenticatedUser,
                SearchIndexes = index.IndexName,
                StartingPosition = startingPosition,
                DisplayResults = 100,
                NumberOfProcessedResults = 100,
                NumberOfResults = 100,
                AttachmentWhere = String.Empty,
                AttachmentOrderBy = String.Empty,
                ClassNames = "",

            };

            searchResult = SearchHelper.Search(parameters1);
            return searchResult;
        }

        [HttpPost]
        public ActionResult GetProjectData(string searchFor)
        {
            string className = "lucifer.imagegallery";
            queryStringKeyValue = new List<KeyValuePair<string, string>>();
            string[] strArray = Uri.UnescapeDataString(searchFor).Split('&');
            foreach (var str in strArray)
            {
                string[] array = str.Split('=');
                if (array != null && array.Count() > 0 && !(queryStringKeyValue.Any(n => n.Key == array[0] && n.Value == array[1])) && array[0] != "page" && array[0] != "viewall")
                {
                    queryStringKeyValue.Add(new KeyValuePair<string, string>(array[0], array[1]));
                }
            }
            //searchFor = SearchTerm(searchFor);
            var obj = GetSearchResults(queryStringKeyValue, className, "projecttab", requirePageNumber:false);
            if (obj.GalleryCount > 0)
            {
                return PartialView("_AllProjects", obj);
            }
            return null;
        }

        [HttpPost]
        public ActionResult GetResourceData(string searchFor)
        {
            queryStringKeyValue = new List<KeyValuePair<string, string>>();
            string[] strArray = searchFor.Split('&');
            foreach (var str in strArray)
            {
                string[] array = str.Split('=');
                if (array != null && array.Count() > 0 && !(queryStringKeyValue.Any(n => n.Key == array[0] && n.Value == array[1])) && array[0] != "page" && array[0] != "viewall")
                {
                    queryStringKeyValue.Add(new KeyValuePair<string, string>(array[0], array[1]));
                }
            }
            string className = "lucifer.literatureresource lucifer.pressarticles";
            //searchFor = SearchTerm(searchFor);
            var obj = GetSearchResults(queryStringKeyValue, className,"resourcetab", requirePageNumber: false);
            if (obj.ResourceCount > 0)
            {
                return PartialView("_AllResources", obj);
            }
            return null;
        }

        [HttpPost]
        public ActionResult GetMediaData(string searchFor)
        {
            string className = "lucifer.techguide";
            searchFor = SearchTerm(searchFor);
            var obj = GetSearchResults(queryStringKeyValue, className);
            if (obj.MediaCount > 0)
            {
                return PartialView("_AllMedia", obj);
            }
            return null;
        }

        private SearchViewModel GetSearchResults(List<KeyValuePair<string, string>> searchTextKeyValue, string classNames = "", string CurrentTabName = "", bool requirePageNumber = true)
        {
            SearchResult searchResult;
            SearchViewModel searchViewModel;
            string query;
            int startingPosition = ValidationHelper.GetInteger(Request.QueryString["page"], 0);
            SearchObjects(searchTextKeyValue, classNames, out searchResult, out searchViewModel, out query);

            if (index != null)
            {
                searchResult = Search(query);

                GalleryViewModel galleryViewModel = new GalleryViewModel();

                searchViewModel.ProductCount = searchResult.Items.Where(
                    x => x.Data.GetValue(nameof(TreeNode.ClassName)).ToString().ToLower() == "lucifer.productpathwaylighting"
                    || x.Data.GetValue(nameof(TreeNode.ClassName)).ToString().ToLower() == "lucifer.productpuk"
                    || x.Data.GetValue(nameof(TreeNode.ClassName)).ToString().ToLower() == "lucifer.productrecessed"
                    || x.Data.GetValue(nameof(TreeNode.ClassName)).ToString().ToLower() == "lucifer.productsurfacemount"
                    ).ToList().Count;

                var searchResultOtherThanProduct = searchResult.Items.Where(
                   x => x.Data.GetValue(nameof(TreeNode.ClassName)).ToString().ToLower() == "lucifer.imagegallery"
                   || x.Data.GetValue(nameof(TreeNode.ClassName)).ToString().ToLower() == "lucifer.pressarticles"
                   || x.Data.GetValue(nameof(TreeNode.ClassName)).ToString().ToLower() == "lucifer.literatureresource"
                   || x.Data.GetValue(nameof(TreeNode.ClassName)).ToString().ToLower() == "lucifer.techguide"
                   );



                foreach (SearchResultItem resultItem in searchResultOtherThanProduct)
                {

                    string className = resultItem.Data.GetValue(nameof(TreeNode.ClassName)) != null ? resultItem.Data.GetValue(nameof(TreeNode.ClassName)).ToString() : string.Empty;
                    // Gallery Items
                    if (className.ToLower() == "lucifer.imagegallery")
                    {
                        galleryViewModel = new GalleryViewModel();
                        var treeProvider = new TreeProvider().SelectSingleNode(SiteContext.CurrentSiteName, resultItem.Data.GetValue(nameof(TreeNode.NodeAliasPath)).ToString(), preferredCultureCode);

                        if (treeProvider == null)
                        {
                            continue;
                        }

                        galleryViewModel.GalleryName = treeProvider.Parent.GetValue(nameof(TreeNode.NodeName)) != null ? treeProvider.Parent.GetValue(nameof(TreeNode.NodeName)).ToString() : string.Empty;

                        galleryViewModel.galleryImageViewModel = new GalleryImageViewModel();

                        galleryViewModel.galleryImageViewModel.NodeName = resultItem.Data.GetValue(nameof(TreeNode.NodeName)) != null ? resultItem.Data.GetValue(nameof(TreeNode.NodeName)).ToString() : string.Empty;
                        galleryViewModel.galleryImageViewModel.NodeAliasPath = resultItem.Data.GetValue(nameof(TreeNode.NodeAliasPath)) != null ? resultItem.Data.GetValue(nameof(TreeNode.NodeAliasPath)).ToString() : string.Empty;

                        var childrenList = treeProvider.AllChildren.ToList();
                        if (childrenList != null && childrenList.Count > 0)
                        {
                            // List of images 
                            ImageGalleryImageViewModel galleryImageViewModel = new ImageGalleryImageViewModel();
                            galleryViewModel.imageGalleryImageViewModel = new List<ImageGalleryImageViewModel>();
                            ImageGalleryImage imgData = new ImageGalleryImage();
                            foreach (var image in childrenList)
                            {
                                var img = (ImageGalleryImage)image;
                                imgData = ImageGalleryImageProvider.GetImageGalleryImage(img.NodeGUID, preferredCultureCode, SiteContext.CurrentSiteName);
                                if (imgData != null)
                                {
                                    galleryImageViewModel = new ImageGalleryImageViewModel();
                                    galleryImageViewModel.FullSize = imgData.FullSize;
                                    galleryViewModel.imageGalleryImageViewModel.Add(galleryImageViewModel);
                                    break;
                                }
                            }
                        }
                        searchViewModel.ProjectList.Add(galleryViewModel);

                    }
                    // Resource Items
                    else if (className.ToLower() == "lucifer.literatureresource"||className.ToLower() == "lucifer.pressarticles")
                    {
                        if (className.ToLower() == "lucifer.literatureresource")
                        {
                            var treeProvider = new TreeProvider().SelectSingleNode(SiteContext.CurrentSiteName, resultItem.Data.GetValue(nameof(TreeNode.NodeAliasPath)).ToString(), preferredCultureCode);

                            if (treeProvider == null)
                            {
                                continue;
                            }

                            LiteratureResourcesViewModel ltrViewModel = new LiteratureResourcesViewModel();
                            CommonResourceModel commonResourceModel = new CommonResourceModel();
                            var literatureResources = LiteratureResourceProvider.GetLiteratureResource(resultItem.Data.GetValue(nameof(TreeNode.NodeAliasPath)).ToString(), preferredCultureCode, SiteContext.CurrentSiteName).FirstOrDefault();
                            if (literatureResources != null)
                            {
                                commonResourceModel.ResourceParent = treeProvider.Parent.GetValue(nameof(TreeNode.NodeName)) != null ? treeProvider.Parent.GetValue(nameof(TreeNode.NodeName)).ToString() : string.Empty;

                                commonResourceModel.Name = resultItem.Data.GetValue(nameof(TreeNode.NodeName)) != null ? resultItem.Data.GetValue(nameof(TreeNode.NodeName)).ToString() : string.Empty;

                                commonResourceModel.Image = resultItem.Data.GetValue(nameof(TreeNode.Thumbnail)) != null ? resultItem.Data.GetValue(nameof(TreeNode.Thumbnail)).ToString() : string.Empty;


                                if (literatureResources != null
                                    &&
                                        (
                                         string.IsNullOrEmpty(literatureResources.ResourceAsset)
                                         ||
                                         !literatureResources.ExcludedFromCulture.ToLower().Contains(preferredCultureCode)
                                        )
                                    )
                                {
                                    commonResourceModel.ResourceAsset = literatureResources.ResourceAsset;
                                }

                                searchViewModel.CommonResourceList.Add(commonResourceModel);
                            }
                        }
                        else if (className.ToLower() == "lucifer.pressarticles")
                        {
                            var treeProvider = new TreeProvider().SelectSingleNode(SiteContext.CurrentSiteName, resultItem.Data.GetValue(nameof(TreeNode.NodeAliasPath)).ToString(), preferredCultureCode);

                            if (treeProvider == null)
                            {
                                continue;
                            }

                            PressResourcesViewModel pressVM = new PressResourcesViewModel();

                            var press = PressArticlesProvider.GetPressArticles(resultItem.Data.GetValue(nameof(TreeNode.NodeAliasPath)).ToString(), preferredCultureCode, SiteContext.CurrentSiteName).FirstOrDefault();

                            if (press != null)
                            {
                                CommonResourceModel commonResourceModel = new CommonResourceModel();


                                commonResourceModel.ResourceParent = treeProvider.Parent.GetValue(nameof(TreeNode.NodeName)) != null ? treeProvider.Parent.GetValue(nameof(TreeNode.NodeName)).ToString() : string.Empty;

                                commonResourceModel.Name = resultItem.Data.GetValue(nameof(TreeNode.NodeName)) != null ? resultItem.Data.GetValue(nameof(TreeNode.NodeName)).ToString() : string.Empty;

                                if (press != null)
                                {
                                    commonResourceModel.ResourceAsset = press.Link;
                                    commonResourceModel.LinkText = press.LinkText;
                                    commonResourceModel.Image = press.Image;
                                }
                                searchViewModel.CommonResourceList.Add(commonResourceModel);
                            }
                        }
                    }

                    else if (className.ToLower() == "lucifer.techguide")
                    {
                        var treeProvider = new TreeProvider().SelectSingleNode(SiteContext.CurrentSiteName, resultItem.Data.GetValue(nameof(TreeNode.NodeAliasPath)).ToString(), preferredCultureCode);

                        if (treeProvider == null)
                        {
                            continue;
                        }

                        TechGuideResourcesViewModel techGuideVM = new TechGuideResourcesViewModel();

                        var techGuide = TechGuideProvider.GetTechGuide(resultItem.Data.GetValue(nameof(TreeNode.NodeAliasPath)).ToString(), preferredCultureCode, SiteContext.CurrentSiteName).FirstOrDefault();

                        techGuideVM.ResourceParent = treeProvider.Parent.GetValue(nameof(TreeNode.NodeName)) != null ? treeProvider.Parent.GetValue(nameof(TreeNode.NodeName)).ToString() : string.Empty;

                        techGuideVM.ResourceName = resultItem.Data.GetValue(nameof(TreeNode.NodeName)) != null ? resultItem.Data.GetValue(nameof(TreeNode.NodeName)).ToString() : string.Empty;



                        if (techGuide != null
                            &&
                                (
                                 string.IsNullOrEmpty(techGuide.ResourceAsset)
                                 ||
                                 !techGuide.ExcludeFromCulture.ToLower().Contains(CultureHelper.GetPreferredCulture().ToLower())
                                )
                            )
                        {
                            techGuideVM.ResourceAsset = techGuide.ResourceAsset;
                        }
                        searchViewModel.TechGuideResourcesList.Add(techGuideVM);
                    }
                }

                searchViewModel.GalleryCount = searchViewModel.ProjectList.Count;

                searchViewModel.ResourceCount = ValidationHelper.GetInteger(searchViewModel.CommonResourceList.Count, 0);                

                searchViewModel.MediaCount = ValidationHelper.GetInteger(searchViewModel.TechGuideResourcesList.Count, 0);

                int numberOfItemsToShow = pageSize;
             
                var skip = requirePageNumber? numberOfItemsToShow * (startingPosition - 1):0;
                string absoluteUri = HttpContext.Request.Url.AbsoluteUri;
               
                absoluteUri = GetPagedData(searchViewModel, numberOfItemsToShow, skip, absoluteUri, CurrentTabName);
            }
            searchViewModel.SearchText = searchTerm;
            return searchViewModel;
        }

        public SearchViewModel GetDataFromLucene(string searchFor,string currentTab,bool requirePageNumber)
        {
            queryStringKeyValue = new List<KeyValuePair<string, string>>();
            string[] strArray = searchFor.Split('&');
            foreach (var str in strArray)
            {
                string[] array = str.Split('=');
                if (array != null && array.Count() > 0 && !(queryStringKeyValue.Any(n => n.Key == array[0] && n.Value == array[1])) && array[0] != "page" && array[0] != "viewall" && array[0] != "currenttab")
                {
                    queryStringKeyValue.Add(new KeyValuePair<string, string>(array[0].Replace("?", ""), array[1]));
                }
            }            
            
            return GetSearchResults(queryStringKeyValue, classNames,CurrentTabName: currentTab, requirePageNumber: requirePageNumber);

        }
        [HttpPost]
        public JsonResult GetProductUniqueAttributeKeyValue(string searchText)
        {            
            var classNames = "lucifer.productpathwaylighting lucifer.productpuk lucifer.productrecessed lucifer.productsurfacemount";
            searchText = searchText.Replace("?", "");
            pageSize = int.MaxValue;
            queryStringKeyValue = new List<KeyValuePair<string, string>>();
            var qsKeyValue = new List<KeyValuePair<string, string>>();
            if (String.IsNullOrEmpty(searchText))
                return Json(qsKeyValue, JsonRequestBehavior.AllowGet);
           
            foreach (var parm in searchText.Split('&'))
            {
                qsKeyValue.Add(new KeyValuePair<string, string>(parm.Split('=')[0], parm.Split('=')[1]));
            }
            //?lightingsource=led&application=regress
            var searchViewModel = SearchProductResults(qsKeyValue, classNames);            
            Dictionary<string, string> keyValues = new Dictionary<string, string>();
            if (searchViewModel.CommonProductList != null && searchViewModel.CommonProductList.Count > 0)
            {               
                foreach (var prod in searchViewModel.CommonProductList)
                {
                    if (prod.ProductAttrbiteKeyValuePairList != null && prod.ProductAttrbiteKeyValuePairList.Count > 0)
                    {
                        foreach (var kv in prod.ProductAttrbiteKeyValuePairList)
                        {
                            if (keyValues.ContainsKey(kv.Key))
                            {
                                if(!keyValues[kv.Key].Contains(kv.Value))
                                    keyValues[kv.Key] = keyValues[kv.Key] + "|" + kv.Value;
                            }
                            else
                                keyValues.Add(kv.Key, kv.Value);
                        }
                    }
                }
            }
            if (keyValues.Count == 0)
            {
                foreach(var kv in qsKeyValue)
                {
                    if (!keyValues.ContainsKey(kv.Key.ToLower()))
                        keyValues.Add(kv.Key.ToLower(), kv.Value);
                }
                foreach(var kv in defaultKeyValue)
                {
                    if (!keyValues.ContainsKey(kv.Key.ToLower()))
                        keyValues.Add(kv.Key.ToLower(), kv.Value);
                }
            }
            return Json(keyValues, JsonRequestBehavior.AllowGet);
        }
    }
}