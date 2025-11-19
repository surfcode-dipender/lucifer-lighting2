using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CMS.CustomTables;
using CMS.DataEngine;
using CMS.DocumentEngine;
using CMS.Helpers;
using CMS.CustomTables.Types.Customtable_lucifer;
using LuciferLighting.Models;
using CMS.DocumentEngine.Types.Lucifer;
using Kentico.Web.Mvc;
using CMS.EventLog;
using CMS.SiteProvider;
using Kentico.PageBuilder.Web.Mvc;
using CMS.Search;
using CMS.Membership;
using ICSharpCode.SharpZipLib.Zip;
using System.Net;
using System.IO;

namespace LuciferLighting.Controllers
{
    public class DownloadsController : Controller
    {

        string preferredCultureCode = !string.IsNullOrEmpty(CultureHelper.GetOriginalPreferredCulture()) ? CultureHelper.GetOriginalPreferredCulture() : CultureHelper.PreferredUICultureInfo.Name;
        SearchIndexInfo index = SearchIndexInfoProvider.GetSearchIndexInfo("Products");
        UserInfo userInfo = UserInfoProvider.GetUserInfo(MembershipContext.AuthenticatedUser.UserID);
        // GET: Download
        Dictionary<string, string> downloadFilters = new Dictionary<string, string>();
        public ActionResult Index()
        {
            return View(getProductData());
        }
        //public ActionResult Index(CommonProductModel cPModel)
        //{
        //    return View(cPModel);
        //}

        public ActionResult GetSearchedProduct()
        {
            return View("Index", getProductData());
        }


        protected CommonProductModel getProductData()
        {
            try
            {
                TempData["SearchText"] = Request.QueryString["SearchText"] != null ? Request.QueryString["SearchText"] : string.Empty;
                CommonProductModel CPtModel = new CommonProductModel();
                //GetSearchedProduct(searchText)
                if (!string.IsNullOrEmpty(TempData["SearchText"].ToString()))
                {
                    var commonProductList = LuceneSearchToGetProductList(TempData["SearchText"].ToString());
                    return SearchedData(commonProductList);
                }
                else if((TempData["SearchText"]==null || string.IsNullOrEmpty(TempData["SearchText"].ToString())) && CMSHttpContext.Current.Request.QueryString.HasKeys())
                {
                    CPtModel = getProductsData();
                    return CPtModel;
                }
                else
                {
                    TempData["SearchText"] = null;
                    var currentCulture = CultureHelper.GetOriginalPreferredCulture();
                    int currentPage = 1;

                    int pageSize = SettingsKeyInfoProvider.GetIntValue("gallery_pagesize");
                    // Retrieves the Product Landing page using the 'GetProductsLanding' method from the page type's generated provider
                    ProductsLanding productsLandingNode = ProductsLandingProvider.GetProductsLanding("/Products", currentCulture, SiteContext.CurrentSiteName).Columns("DocumentName", "DocumentID");

                    if (productsLandingNode == null)
                    {
                        return null;
                    }
                    if (QueryHelper.GetInteger("page", 1) > 0)
                    {
                        currentPage = QueryHelper.GetInteger("page", 1);
                    }

                    var productsLandingVM = new ProductsLandingViewModel(productsLandingNode);

                    //Get the Pages under Products folder and categories the ProductFamilies
                    var productFamilyVMs = ProductFamilyProvider.GetProductFamilies();


                    var pModel = new List<CommonProductModel>();
                    foreach (var productFamilyVM in productFamilyVMs)
                    {
                        //Get Parent's Parent because we have parent folder with same name as of ProductFamily then parent category folder (Recessed/Surface Mount)
                        var parentTreeNode = productFamilyVM.Parent.Parent;
                        var products = productFamilyVM.AllChildren.ToList().Where(x => x.ClassName.ToLower().Equals("lucifer.productpathwaylighting") || x.ClassName.ToLower().Equals("lucifer.productpuk") || x.ClassName.ToLower().Equals("lucifer.productrecessed") || x.ClassName.ToLower().Equals("lucifer.productsurfacemount")).ToList();


                        if (products.Count > 0)
                        {
                            foreach (TreeNode node in products)
                            {
                                TreeProvider treeProvider = new TreeProvider();
                                var nodeInfo = treeProvider.SelectSingleNode(node.NodeID);
                                var specSheet = nodeInfo.Children.ToList().Where(x => x.ClassName.ToLower().Equals("lucifer.specsheets")).ToList();

                                var photometryNode = new MultiDocumentQuery().InRelationWith(nodeInfo.NodeGUID, "HasPhotometryDocument").PublishedVersion();
                                var techGuide = new MultiDocumentQuery().InRelationWith(nodeInfo.NodeGUID, "HasTechGuide").PublishedVersion();
                                var specSheetUrl = string.Empty;
                                var photometryUrl = string.Empty;
                                var techGuideUrl = string.Empty;
                                int specSheetNodeId = 0;
                                int photometryNodeId = 0;
                                int installGuideNodeId = 0;

                                if (specSheet.Count > 0)
                                {
                                    foreach (var sheet in specSheet)
                                    {
                                        TreeNode specSheetNodeInfo = treeProvider.SelectSingleNode(sheet.NodeID);
                                        if (specSheetNodeInfo != null)
                                        {
                                            specSheetNodeId = specSheetNodeInfo.NodeID;
                                            specSheetUrl = specSheetNodeInfo.GetStringValue("Sheet", string.Empty);
                                        }
                                    }
                                }
                                if (photometryNode != null)
                                {
                                    foreach (var photometry in photometryNode)
                                    {
                                        TreeNode photometryNodeInfo = treeProvider.SelectSingleNode(photometry.NodeID);
                                        if (photometryNodeInfo != null)
                                        {
                                            photometryNodeId = photometryNodeInfo.NodeID;
                                            photometryUrl = photometryNodeInfo.GetStringValue("ResourceAsset", string.Empty);
                                        }
                                    }
                                }
                                if (techGuide != null)
                                {
                                    foreach (var guide in techGuide)
                                    {
                                        TreeNode techGuideNodeInfo = treeProvider.SelectSingleNode(guide.NodeID);
                                        if (techGuideNodeInfo != null)
                                        {
                                            installGuideNodeId = techGuideNodeInfo.NodeID;
                                            techGuideUrl = techGuideNodeInfo.GetStringValue("ResourceAsset", string.Empty);
                                        }
                                    }
                                }

                                pModel.Add(new CommonProductModel
                                {
                                    Name = userInfo.PreferredUICultureCode == "en-GB" ? nodeInfo.GetStringValue("ModelNumberInt", nodeInfo.NodeName) : nodeInfo.GetStringValue("ModelNumberDom", nodeInfo.NodeName),
                                    ProductImage = !string.IsNullOrEmpty(nodeInfo.GetStringValue("FullSize", string.Empty)) ? LuciferImageResizer(nodeInfo.GetStringValue("FullSize", string.Empty), "38", "38", "crop") : nodeInfo.GetStringValue("FullSize", string.Empty),
                                    FilterOptions = nodeInfo.GetStringValue("Description", string.Empty),
                                    ProductSpecSheet = specSheetUrl,
                                    ProductPhotometry = photometryUrl,
                                    ProductInstallGuide = techGuideUrl,
                                    SpecSheetNodeId = specSheetNodeId,
                                    PhotometryNodeId = photometryNodeId,
                                    InstallGuideNodeId = installGuideNodeId,
                                });
                            }
                        }

                    }

                    CPtModel.TotalProducts = pModel.Count();
                    CPtModel.CProductVM = pModel;
                    var skip = pageSize * (currentPage - 1);
                    CPtModel.CProductVM = pModel.Skip(skip).Take(pageSize).ToList();

                    // Initializes the page builder with the DocumentID of the page
                    HttpContext.Kentico().PageBuilder().Initialize(productsLandingNode.DocumentID);
                    return CPtModel;
                }
            }
            catch (Exception ex)
            {
                EventLogProvider.LogEvent(EventType.ERROR, "DownloadController.cs > getProductData", "", ex.Message);
                return null;
            }
        }

        private List<CommonProductModel> LuceneSearchToGetProductList(string searchText)
        {
            try
            {
                string query = string.Format("+(classname:(lucifer.productpathwaylighting lucifer.productpuk lucifer.productrecessed lucifer.productsurfacemount)) AND (modelnumberdom:{0} legacymodelnumberdom:{0} modelnumberint:{0} legacymodelnumberInt:{0} description:{0})", searchText + "*");
                var productSearchResult = Search(query);
                List<CommonProductModel> commonProductList = getDataFromLuceneSearch(productSearchResult);
                return commonProductList;
            }
            catch (Exception ex)
            {
                EventLogProvider.LogEvent(EventType.ERROR, "DownloadController.cs > LuceneSearchToGetProductList", "", ex.Message);
                return null;
            }
        }
        private static string SearchWithQueryStringParameters(string searchText)
        {
            string[] searchParameters = searchText.Split('&');
            if (searchParameters != null && searchParameters.Count() > 0)
            {
                searchParameters[0] = searchParameters[0].Split('?')[1];
            }
            string searchparam = ConvertStringArrayToStringJoin(searchParameters.Where(x => !string.IsNullOrEmpty(x)).ToArray());
            searchparam = searchparam.Replace("=", ":");
            searchparam = searchparam.FirstOrDefault() == '&' ? searchparam.Substring(1) : searchparam;
            return searchparam;
        }

        static string ConvertStringArrayToStringJoin(string[] array)
        {
            // Use string Join to concatenate the string elements.
            string result = string.Join(") AND (", array);
            return result;
        }

        [HttpPost]
        public ActionResult getDownloadFiltersData(Dictionary<string, string> FiltersData)
        {
            try
            {
                CommonProductModel CPtModel = new CommonProductModel();
                if (FiltersData != null && FiltersData.Count > 0)
                {

                    TempData["SearchText"] = null;

                    int currentPage = 1;
                    int pageSize = SettingsKeyInfoProvider.GetIntValue("gallery_pagesize");
                    var strings = FiltersData.Select(kvp => string.Format("{0}={1}", kvp.Key, kvp.Value));
                    string searchText = "?" + string.Join("&", strings);
                    string stringQuery = string.Format("+(classname:(lucifer.productpathwaylighting lucifer.productpuk lucifer.productrecessed lucifer.productsurfacemount)) AND ");
                    stringQuery += " (" + SearchWithQueryStringParameters(searchText.ToLower()) + ")";
                    stringQuery = stringQuery.Replace(",", " OR ");
                    var SearchResults = Search(stringQuery);

                    List<CommonProductModel> commonProductList = getDataFromLuceneSearch(SearchResults);


                    CPtModel.TotalProducts = commonProductList.Count();
                    CPtModel.CProductVM = commonProductList;
                    var skip = pageSize * (currentPage - 1);
                    CPtModel.CProductVM = commonProductList.Skip(skip).Take(pageSize).ToList();
                }
                else
                {
                    CPtModel = getProductData();
                }
                return PartialView("_downloadProductList", CPtModel);
            }
            catch (Exception ex)
            {
                EventLogProvider.LogEvent(EventType.ERROR, "DownloadController.cs > getProductData", "", ex.Message);
                return null;
            }
        }
        public ActionResult General()
        {
            try
            {
                CommonProductModel CPtModel = getProductsData();
                return View("Index", CPtModel);
            }
            catch (Exception ex)
            {
                EventLogProvider.LogEvent(EventType.ERROR, "DownloadController.cs > General", "", ex.Message);
                return null;
            }
        }

        private CommonProductModel getProductsData()
        {
            int currentPage = 1;
            string projecttype = string.Empty;
            string apertureFamily = string.Empty;
            string surfaceMountType = string.Empty;
            string pathwayOptions = string.Empty;
            if (QueryHelper.GetInteger("page", 1) > 0)
            {
                currentPage = QueryHelper.GetInteger("page", 1);
            }
            if (!string.IsNullOrEmpty(QueryHelper.GetString("productType", string.Empty)))
            {
                projecttype = QueryHelper.GetString("productType", string.Empty);
            }
            if (!string.IsNullOrEmpty(QueryHelper.GetString("apertureFamily", string.Empty)))
            {
                apertureFamily = QueryHelper.GetString("apertureFamily", string.Empty);
            }
            if (!string.IsNullOrEmpty(QueryHelper.GetString("surfaceMountType", string.Empty)))
            {
                surfaceMountType = QueryHelper.GetString("surfaceMountType", string.Empty);
            }
            if (!string.IsNullOrEmpty(QueryHelper.GetString("pathwayOptions", string.Empty)))
            {
                pathwayOptions = QueryHelper.GetString("pathwayOptions", string.Empty);
            }
            int pageSize = SettingsKeyInfoProvider.GetIntValue("gallery_pagesize");
            var stringtext = CMSHttpContext.Current.Request.QueryString.AllKeys;
            string strings = string.Empty;

            if (!string.IsNullOrEmpty(projecttype))
            {
                strings = string.Format(" AND (producttype={0})", projecttype.ToLower());
            }
            if (!string.IsNullOrEmpty(apertureFamily))
            {
                strings = string.Format("{0} AND (aperturefamily={1})", strings, apertureFamily.ToLower());
            }
            if (!string.IsNullOrEmpty(surfaceMountType))
            {
                strings = string.Format("{0} AND (surfacemounttype={1})", strings, surfaceMountType.ToLower());
            }
            if (!string.IsNullOrEmpty(pathwayOptions))
            {
                strings = string.Format("{0} AND (pathwayoptions={1})", strings, pathwayOptions.ToLower());
            }

            string searchText = "?" + string.Join("&", strings);
            string stringQuery = string.Format("+(classname:(lucifer.productpathwaylighting lucifer.productpuk lucifer.productrecessed lucifer.productsurfacemount)) ");
            if (!string.IsNullOrEmpty(searchText) && searchText != "?&")
            {
                stringQuery += SearchWithQueryStringParameters(searchText);
            }
            stringQuery = stringQuery.Replace(",", " OR ");
            var SearchResults = Search(stringQuery);

            List<CommonProductModel> commonProductList = getDataFromLuceneSearch(SearchResults);
            CommonProductModel CPtModel = new CommonProductModel();

            CPtModel.TotalProducts = commonProductList.Count();
            CPtModel.CProductVM = commonProductList;
            var skip = pageSize * (currentPage - 1);
            CPtModel.CProductVM = commonProductList.Skip(skip).Take(pageSize).ToList();
            return CPtModel;
        }

        private static void getDocumentInformation(TreeProvider treeProvider, TreeNode nodeInfo, out string specSheetUrl, out string photometryUrl, out string techGuideUrl, out int specSheetNodeId, out int photometryNodeId, out int installGuideNodeId)
        {
            var specSheet = nodeInfo.Children.ToList().Where(x => x.ClassName.ToLower().Equals("lucifer.specsheets")).ToList();

            var photometryNode = new MultiDocumentQuery().InRelationWith(nodeInfo.NodeGUID, "HasPhotometryDocument").PublishedVersion();
            var techGuide = new MultiDocumentQuery().InRelationWith(nodeInfo.NodeGUID, "HasTechGuide").PublishedVersion();
            specSheetUrl = string.Empty;
            photometryUrl = string.Empty;
            techGuideUrl = string.Empty;
            specSheetNodeId = 0;
            photometryNodeId = 0;
            installGuideNodeId = 0;
            try
            {
                if (specSheet.Count > 0)
                {
                    foreach (var sheet in specSheet)
                    {
                        TreeNode specSheetNodeInfo = treeProvider.SelectSingleNode(sheet.NodeID);
                        if (specSheetNodeInfo != null)
                        {
                            specSheetNodeId = specSheetNodeInfo.NodeID;
                            specSheetUrl = specSheetNodeInfo.GetStringValue("Sheet", string.Empty);
                        }
                    }
                }
                if (photometryNode != null)
                {
                    foreach (var photometry in photometryNode)
                    {
                        TreeNode photometryNodeInfo = treeProvider.SelectSingleNode(photometry.NodeID);
                        if (photometryNodeInfo != null)
                        {
                            photometryNodeId = photometryNodeInfo.NodeID;
                            photometryUrl = photometryNodeInfo.GetStringValue("ResourceAsset", string.Empty);
                        }
                    }
                }
                if (techGuide != null)
                {
                    foreach (var guide in techGuide)
                    {
                        TreeNode techGuideNodeInfo = treeProvider.SelectSingleNode(guide.NodeID);
                        if (techGuideNodeInfo != null)
                        {
                            installGuideNodeId = techGuideNodeInfo.NodeID;
                            techGuideUrl = techGuideNodeInfo.GetStringValue("ResourceAsset", string.Empty);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                EventLogProvider.LogEvent(EventType.ERROR, "DownloadController.cs > getDocumentInformation", "", ex.Message);
            }
        }

        [HttpPost]
        public ActionResult GetSearchedProduct(string searchText)
        {
            try
            {
                TempData["SearchText"] = searchText;
                string query = string.Format("+(classname:(lucifer.productpathwaylighting lucifer.productpuk lucifer.productrecessed lucifer.productsurfacemount)) AND (modelnumberdom:{0} legacymodelnumberdom:{0} modelnumberint:{0} legacymodelnumberInt:{0} description:{0})", searchText + "*");
                var productSearchResult = Search(query);
                List<CommonProductModel> commonProductList = getDataFromLuceneSearch(productSearchResult);

                return PartialView("_downloadProductList", (SearchedData(commonProductList)));
            }
            catch (Exception ex)
            {
                EventLogProvider.LogEvent(EventType.ERROR, "DownloadController.cs > GetSearchedProduct", "", ex.Message);
                return null;
            }
        }

        private List<CommonProductModel> getDataFromLuceneSearch(SearchResult productSearchResult)
        {
            try
            {
                string specSheetUrl, photometryUrl, techGuideUrl;
                int specSheetNodeId, photometryNodeId, installGuideNodeId;
                CommonProductModel cPM = new CommonProductModel();
                List<CommonProductModel> commonProductList = new List<CommonProductModel>();
                ProductPUKViewModel pukVM = new ProductPUKViewModel();
                ProductPathwayLightingViewModel pplkVM = new ProductPathwayLightingViewModel();
                ProductSurfaceMountViewModel psmkVM = new ProductSurfaceMountViewModel();
                ProductRecessedViewModel prkVM = new ProductRecessedViewModel();
                foreach (SearchResultItem resultItem in productSearchResult.Items)
                {
                    string className = resultItem.Data.GetValue(nameof(TreeNode.ClassName)) != null ? resultItem.Data.GetValue(nameof(TreeNode.ClassName)).ToString() : string.Empty;
                    TreeProvider tree = new TreeProvider();
                    var treeProvider = new TreeProvider().SelectSingleNode(SiteContext.CurrentSiteName, resultItem.Data.GetValue(nameof(TreeNode.NodeAliasPath)).ToString(), preferredCultureCode);
                    if (treeProvider == null)
                        continue;
                    string nodeAliasPath = GetNodeAliasPathOfParent(resultItem, treeProvider);

                    //spec sheets, photometry and install guides
                    getDocumentInformation(tree, tree.SelectSingleNode(treeProvider.NodeID), out specSheetUrl, out photometryUrl, out techGuideUrl, out specSheetNodeId, out photometryNodeId, out installGuideNodeId);

                    cPM = new CommonProductModel();
                    cPM.Name = userInfo.PreferredUICultureCode == "en-GB" ? !string.IsNullOrEmpty(treeProvider.GetStringValue("ModelNumberInt", string.Empty)) ? treeProvider.GetStringValue("ModelNumberInt", string.Empty) : !string.IsNullOrEmpty(treeProvider.GetStringValue("ModelNumberDom", string.Empty)) ? treeProvider.GetStringValue("ModelNumberDom", string.Empty) : treeProvider.NodeName : treeProvider.NodeName;
                    cPM.ProductImage = !string.IsNullOrEmpty(treeProvider.GetStringValue("FullSize", string.Empty)) ? LuciferImageResizer(treeProvider.GetStringValue("FullSize", string.Empty), "38", "38", "crop") : treeProvider.GetStringValue("FullSize", string.Empty);
                    cPM.ProductSpecSheet = specSheetUrl;
                    cPM.ProductPhotometry = photometryUrl;
                    cPM.ProductInstallGuide = techGuideUrl;
                    cPM.InstallGuideNodeId = installGuideNodeId;
                    cPM.PhotometryNodeId = photometryNodeId;
                    cPM.SpecSheetNodeId = specSheetNodeId;
                    cPM.NodeId = treeProvider.NodeID;

                    if (className.ToLower() == "lucifer.productpathwaylighting")
                    {
                        var pathwayProduct = ProductPathwayLightingProvider.GetProductPathwayLighting((Guid)resultItem.Data.GetValue(nameof(TreeNode.NodeGUID)), preferredCultureCode, SiteContext.CurrentSiteName);
                        pplkVM = new ProductPathwayLightingViewModel(pathwayProduct);
                        cPM.MainImage = ValidationHelper.GetString(pplkVM.MainImage, "");
                        cPM.Application = ValidationHelper.GetString(pplkVM.Application, "");
                        cPM.ProductFilterQueryString = ValidationHelper.GetString(CheckIfProductHasAttributes(pplkVM.ProductFilterQueryString, nodeAliasPath), "");
                        cPM.ProductAttrbiteKeyValuePairList = pplkVM.ProductAttrbiteKeyValuePairList;
                        commonProductList.Add(cPM);
                    }
                    else if (className.ToLower() == "lucifer.productpuk")
                    {
                        var pukProduct = ProductPUKProvider.GetProductPUK((Guid)resultItem.Data.GetValue(nameof(TreeNode.NodeGUID)), preferredCultureCode, SiteContext.CurrentSiteName);

                        pukVM = new ProductPUKViewModel(pukProduct);
                        cPM.MainImage = ValidationHelper.GetString(pukVM.MainImage, "");
                        cPM.Application = ValidationHelper.GetString(pukVM.Application, "");
                        cPM.ProductFilterQueryString = ValidationHelper.GetString(CheckIfProductHasAttributes(pukVM.ProductFilterQueryString, nodeAliasPath), "");
                        cPM.ProductAttrbiteKeyValuePairList = pukVM.ProductAttrbiteKeyValuePairList;
                        commonProductList.Add(cPM);
                    }
                    else if (className.ToLower() == "lucifer.productrecessed")
                    {
                        var reccessedProduct = ProductRecessedProvider.GetProductRecessed((Guid)resultItem.Data.GetValue(nameof(TreeNode.NodeGUID)), preferredCultureCode, SiteContext.CurrentSiteName);

                        prkVM = new ProductRecessedViewModel(reccessedProduct);
                        cPM.MainImage = ValidationHelper.GetString(prkVM.MainImage, "");
                        cPM.Application = ValidationHelper.GetString(prkVM.Application, "");
                        cPM.ProductFilterQueryString = ValidationHelper.GetString(CheckIfProductHasAttributes(prkVM.ProductFilterQueryString, nodeAliasPath), "");
                        cPM.ProductAttrbiteKeyValuePairList = prkVM.ProductAttrbiteKeyValuePairList;
                        commonProductList.Add(cPM);
                    }
                    else if (className.ToLower() == "lucifer.productsurfacemount")
                    {
                        var psmProduct = ProductSurfaceMountProvider.GetProductSurfaceMount((Guid)resultItem.Data.GetValue(nameof(TreeNode.NodeGUID)), preferredCultureCode, SiteContext.CurrentSiteName);

                        psmkVM = new ProductSurfaceMountViewModel(psmProduct);

                        cPM.MainImage = ValidationHelper.GetString(psmkVM.MainImage, "");
                        cPM.Application = ValidationHelper.GetString(psmkVM.Application, "");
                        cPM.ProductFilterQueryString = ValidationHelper.GetString(CheckIfProductHasAttributes(psmkVM.ProductFilterQueryString, nodeAliasPath), "");
                        cPM.ProductAttrbiteKeyValuePairList = psmkVM.ProductAttrbiteKeyValuePairList;
                        commonProductList.Add(cPM);
                    }
                }

                return commonProductList;
            }
            catch (Exception ex)
            {
                EventLogProvider.LogEvent(EventType.ERROR, "DownloadController.cs > getDataFromLuceneSearch", "", ex.Message);
                return null;
            }
        }

        private string GetNodeAliasPathOfParent(SearchResultItem resultItem, TreeNode treeProvider)
        {
            try
            {
                string nodeAliasPath = treeProvider.Parent.Parent.NodeAliasPath;

                var treeNode = new TreeProvider().SelectSingleNode(SiteContext.CurrentSiteName, nodeAliasPath, preferredCultureCode);
                if (treeNode.ClassName == "Lucifer.ProductsFolder")
                {
                    nodeAliasPath = treeNode.Parent.NodeAliasPath;
                }
                return nodeAliasPath;
            }
            catch (Exception ex)
            {
                EventLogProvider.LogEvent(EventType.ERROR, "DownloadController.cs > GetNodeAliasPathOfParent", "", ex.Message);
                return null;
            }
        }
        private static string CheckIfProductHasAttributes(string querystring, string nodeAliasPath)
        {
            try
            {
                if (!string.IsNullOrEmpty(querystring))
                {
                    if (string.IsNullOrEmpty(querystring.Split('&')[0]))
                    {
                        querystring = querystring.Remove(0, 1);
                    }
                    querystring = nodeAliasPath + "?" + querystring;
                }
                else
                {
                    querystring = nodeAliasPath;
                }
                return querystring;
            }
            catch (Exception ex)
            {
                EventLogProvider.LogEvent(EventType.ERROR, "DownloadController.cs > CheckIfProductHasAttributes", "", ex.Message);
                return null;
            }
        }

        private CommonProductModel SearchedData(List<CommonProductModel> cPMList)
        {
            try
            {
                var pModel = new List<CommonProductModel>();
                CommonProductModel CPtModel = new CommonProductModel();
                int currentPage = 1;
                if (QueryHelper.GetInteger("page", 1) > 0)
                {
                    currentPage = QueryHelper.GetInteger("page", 1);
                }
                int pageSize = SettingsKeyInfoProvider.GetIntValue("gallery_pagesize");
                // Retrieves the Product Landing page using the 'GetProductsLanding' method from the page type's generated provider
                //ProductsLanding productsLandingNode = ProductsLandingProvider.GetProductsLanding("/Products", preferredCultureCode, SiteContext.CurrentSiteName).Columns("DocumentName", "DocumentID");

                if (cPMList != null && cPMList.Count > 0)
                {
                    foreach (var prod in cPMList)
                    {
                        TreeProvider treeProvider = new TreeProvider();
                        var nodeInfo = treeProvider.SelectSingleNode(prod.NodeId);
                        var specSheet = nodeInfo.Children.ToList().Where(x => x.ClassName.ToLower().Equals("lucifer.specsheets")).ToList();

                        var photometryNode = new MultiDocumentQuery().InRelationWith(nodeInfo.NodeGUID, "HasPhotometryDocument").PublishedVersion();
                        var techGuide = new MultiDocumentQuery().InRelationWith(nodeInfo.NodeGUID, "HasTechGuide").PublishedVersion();
                        var specSheetUrl = string.Empty;
                        var photometryUrl = string.Empty;
                        var techGuideUrl = string.Empty;
                        int specSheetNodeId = 0;
                        int photometryNodeId = 0;
                        int installGuideNodeId = 0;

                        if (specSheet.Count > 0)
                        {
                            foreach (var sheet in specSheet)
                            {
                                TreeNode specSheetNodeInfo = treeProvider.SelectSingleNode(sheet.NodeID);
                                if (specSheetNodeInfo != null)
                                {
                                    specSheetNodeId = specSheetNodeInfo.NodeID;
                                    specSheetUrl = specSheetNodeInfo.GetStringValue("Sheet", string.Empty);
                                }
                            }
                        }
                        if (photometryNode != null)
                        {
                            foreach (var photometry in photometryNode)
                            {
                                TreeNode photometryNodeInfo = treeProvider.SelectSingleNode(photometry.NodeID);
                                if (photometryNodeInfo != null)
                                {
                                    photometryNodeId = photometryNodeInfo.NodeID;
                                    photometryUrl = photometryNodeInfo.GetStringValue("ResourceAsset", string.Empty);
                                }
                            }
                        }
                        if (techGuide != null)
                        {
                            foreach (var guide in techGuide)
                            {
                                TreeNode techGuideNodeInfo = treeProvider.SelectSingleNode(guide.NodeID);
                                if (techGuideNodeInfo != null)
                                {
                                    installGuideNodeId = techGuideNodeInfo.NodeID;
                                    techGuideUrl = techGuideNodeInfo.GetStringValue("ResourceAsset", string.Empty);
                                }
                            }
                        }

                        pModel.Add(new CommonProductModel
                        {
                            Name = userInfo.PreferredUICultureCode == "en-GB" ? nodeInfo.GetStringValue("ModelNumberInt", nodeInfo.NodeName) : nodeInfo.GetStringValue("ModelNumberDom", nodeInfo.NodeName),
                            ProductImage = !string.IsNullOrEmpty(nodeInfo.GetStringValue("FullSize", string.Empty)) ? LuciferImageResizer(nodeInfo.GetStringValue("FullSize", string.Empty), "38", "38", "crop") : nodeInfo.GetStringValue("FullSize", string.Empty),
                            FilterOptions = nodeInfo.GetStringValue("Description", string.Empty),
                            ProductSpecSheet = specSheetUrl,
                            ProductPhotometry = photometryUrl,
                            ProductInstallGuide = techGuideUrl,
                            SpecSheetNodeId = specSheetNodeId,
                            PhotometryNodeId = photometryNodeId,
                            InstallGuideNodeId = installGuideNodeId,
                        });
                    }
                }

                CPtModel.TotalProducts = pModel != null && pModel.Count > 0 ? pModel.Count : 0;
                CPtModel.CProductVM = pModel;
                var skip = pageSize * (currentPage - 1);
                CPtModel.CProductVM = pModel.Skip(skip).Take(pageSize).ToList();

                return CPtModel;
            }
            catch (Exception ex)
            {
                EventLogProvider.LogEvent(EventType.ERROR, "DownloadController.cs > SearchedData", "", ex.Message);
                return null;
            }
        }

        [HttpPost]
        public void downloadSelectedFiles(string selectedItems)
        {
            try
            {
                if (!string.IsNullOrEmpty(selectedItems))
                {
                    StreamSecureFile(selectedItems.Split(',').ToList());
                }
            }
            catch (Exception ex)
            {
                EventLogProvider.LogEvent(EventType.ERROR, "DownloadController.cs > downloadSelectedFiles", "", ex.Message);
            }
        }
        public static void StreamSecureFile(List<string> files)
        {
            try
            {
                CMSHttpContext.Current.Response.AddHeader("Content-Disposition", "inline; filename=download.zip");
                CMSHttpContext.Current.Response.ContentType = "application/zip";

                using (var zipStream = new ZipOutputStream(CMSHttpContext.Current.Response.OutputStream))
                {
                    foreach (string filePath in files)
                    {
                        string file = filePath.IndexOf("?") > 0 ? CMSHttpContext.Current.Server.UrlDecode(filePath.Substring(0, filePath.LastIndexOf("?"))).Trim() : CMSHttpContext.Current.Server.UrlDecode(filePath).Trim();
                        //if (File.Exists(HttpContext.Current.Server.MapPath(file)))
                        //{
                        var fileToBeDownloaded = "http://" + CMSHttpContext.Current.Request.Url.Authority + file;

                        byte[] fileBytes;

                        using (var webClient = new WebClient())
                        {
                            fileBytes = webClient.DownloadData(fileToBeDownloaded);
                        }

                        var fileEntry = new ZipEntry(Path.GetFileName(fileToBeDownloaded))
                        {
                            Size = fileBytes.Length
                        };

                        zipStream.PutNextEntry(fileEntry);
                        zipStream.Write(fileBytes, 0, fileBytes.Length);
                        //}
                    }

                    zipStream.Flush();
                    zipStream.Close();
                }
                CMSHttpContext.Current.Response.End();
            }
            catch (Exception ex)
            {
                EventLogProvider.LogEvent(EventType.ERROR, "DownloadController.cs > StreamSecureFile", "", ex.Message);
            }
        }
        private SearchResult Search(string query, int startingPosition = 0)
        {
            try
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
            catch (Exception ex)
            {
                EventLogProvider.LogEvent(EventType.ERROR, "DownloadController.cs > Search", "", ex.Message);
                return null;
            }
        }

        public string LuciferImageResizer(string imgSrc, string width = "", string height = "", string mode = "crop", string bgcolor = "")
        {
            try
            {
                if ((String.IsNullOrEmpty(width)) || (String.IsNullOrEmpty(height)))
                {
                    return imgSrc;
                }

                if (imgSrc == null) { return ""; }

                // To use the ImageResizer plugin, we first need to strip away any Kentico image querystring info
                var newSrc = imgSrc.Split('?')[0];
                newSrc += String.Format("?width={0}&height={1}&mode={2}{3}", width, height, mode, bgcolor == "" ? "" : "&bgcolor=" + bgcolor + "&anchor=bottomcenter");
                return newSrc;
            }
            catch (Exception ex)
            {
                EventLogProvider.LogEvent(EventType.ERROR, "DownloadController.cs > LuciferImageResizer", "", ex.Message);
                return null;
            }

        }
    }
}