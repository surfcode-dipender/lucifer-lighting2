using System.Collections.Generic;
using System.Web.Mvc;
using CMS.DocumentEngine.Types.Lucifer;
using CMS.SiteProvider;
using Kentico.PageBuilder.Web.Mvc;
using Kentico.Web.Mvc;
using LuciferLighting.Models;
using CMS.CustomTables.Types.Customtable_lucifer;
using CMS.CustomTables;
using System;
using System.Text;
using CMS.DataEngine;
using CMS.Helpers;
using CMS.DocumentEngine;
using CMS.MediaLibrary;
using CMS.EventLog;
using System.Linq;
using System.Text.RegularExpressions;

namespace LuciferLighting.Controllers
{
    public class ProductDetailsController : Controller
    {
        string preferredCultureCode = !string.IsNullOrEmpty(CultureHelper.GetOriginalPreferredCulture()) ? CultureHelper.GetOriginalPreferredCulture() : CultureHelper.PreferredUICultureInfo.Name;
       // [Route("Products/{category}/{series}/{productFamily}")]
        public ActionResult Index()
        {
            try
            {
                ViewBag.IsdetailPage = true;
                List<string> queryParams = new List<string>();
              foreach(var key in  Request.QueryString.AllKeys)
                {
                    var values = Convert.ToString(Request.QueryString[key]).ToLower().Split('|');
                    foreach (var value in values)
                    {
                        queryParams.Add(key.ToString().ToLower()+"_"+ Convert.ToString(value).ToLower());
                    }
                    //var param = new QueryStringParam(key.ToString().ToLower(), Convert.ToString(Request.QueryString[key]).ToLower());
                }

                string path = HttpContext.Request.Url.AbsolutePath;//"Products/Recessed/2-Series/2-SERIES";//
                var isInterNational = Convert.ToString(Request.QueryString["int"]) == "true" ? true : false ;
                preferredCultureCode = isInterNational ?  "en-GB" : preferredCultureCode;
                var treeProvider = new TreeProvider().SelectSingleNode(SiteContext.CurrentSiteName, path, preferredCultureCode);
                string currentCulture = !string.IsNullOrEmpty(CultureHelper.GetOriginalPreferredCulture()) ? CultureHelper.GetOriginalPreferredCulture() : CultureHelper.PreferredUICultureInfo.Name;
                currentCulture = isInterNational ? "en-GB" : currentCulture;
                ProductFamily productFamilyNode = ProductFamilyProvider.GetProductFamily(treeProvider.NodeGUID, currentCulture, SiteContext.CurrentSiteName);
               
                if (productFamilyNode == null)
                {
                    return HttpNotFound();
                }
               // productFamilyNode.
               
                var productFamilyVM = new ProductFamilyViewModel(productFamilyNode);
                ViewBag.MailToLink = String.Format("mailto:?subject={0} {1}&body={2} {3}", SiteContext.CurrentSiteName, productFamilyVM.Name, Request.Url.AbsoluteUri, SiteContext.CurrentSiteName);
                var productFamilyImagesVMs = ProductFamilyImagesProvider.GetProductFamilyImages().Culture(currentCulture).OrderBy("ItemOrder");//.WhereEquals("",).WhereEquals("NodeParentID", productFamilyVM.NodeID).OrderBy("ItemOrder");
                var productFamilyAwardsVMs = ProductFamilyAwardsProvider.GetProductFamilyAwards().Culture(currentCulture).OrderBy("ItemOrder");
                // productFamilyNode.AllChildren.ToList()
                //var productFamilyImagesVMs = productFamilyNode.AllChildren.ToList().Where(x => x.ClassName.ToLower().Equals("lucifer.productfamilyimages")).ToList();//.OrderBy(x => x.ColumnNames["ItemOrder"]);
                //var productFamilyAwardsVMs = productFamilyNode.AllChildren.ToList().Where(x => x.ClassName.ToLower().Equals("lucifer.productfamilyawards")).ToList();//.OrderBy("ItemOrder");

                var pfImagesVM = new List<ProductFamilyImageViewModel>();
                var pfAwardsVM = new List<ProductFamilyAwardViewModel>();
                foreach (var productFamilyImagesVM in productFamilyImagesVMs)
                {
                    //Get images under current ProductFamily only
                    if (productFamilyImagesVM.Parent.NodeParentID == productFamilyVM.NodeID)
                    {
                        if (productFamilyImagesVM.Parent.DocumentName.Trim().ToUpper() == "IMAGES")//Images from Images Folder
                        {

                            //pfImagesVM.Add(new ProductFamilyImageViewModel((ProductFamilyImages) productFamilyImagesVM));
                            pfImagesVM.Add(new ProductFamilyImageViewModel(productFamilyImagesVM));

                        }
                    }
                }
                foreach (var productFamilyAwardsVM in productFamilyAwardsVMs)
                {
                    //Get images under current ProductFamily only
                    if (productFamilyAwardsVM.Parent.NodeParentID == productFamilyVM.NodeID)
                    {
                        if (productFamilyAwardsVM.Parent.DocumentName.Trim().ToUpper() == "AWARDS")// Images from Awards
                        {
                            // pfAwardsVM.Add(new ProductFamilyAwardViewModel((ProductFamilyAwards)productFamilyAwardsVM));
                            pfAwardsVM.Add(new ProductFamilyAwardViewModel(productFamilyAwardsVM));
                        }
                    }
                }
                productFamilyVM.productFamilyImageVMs = pfImagesVM;
                productFamilyVM.productFamilyAwardVMs = pfAwardsVM;
                
                List<FilterOptionsAll> productFilterOptions = new List<FilterOptionsAll>();

                var productFilterCategories = new List<KeyValuePair>();
                //Get ProductFilterOptions for this ProductFamily
                // "customtable_lucifer_ProductFilterCategories" code name is // "customtable_lucifer.ProductFilterCategories";;
                string tableNameFilterCategories = "customtable_lucifer.ProductFilterCategories";
                // Gets the custom table
                DataClassInfo customTableProductFilterCategories = DataClassInfoProvider.GetDataClassInfo(tableNameFilterCategories);
                if (customTableProductFilterCategories != null)
                {
                    //var whereClause = "ItemID>0";
                    //pass order by also
                    var records = CustomTableItemProvider.GetItems(tableNameFilterCategories).OrderBy("ItemOrder");
                    var uniqueCatg = new List<string>();
                    //Get Unieque categories from ProductFilterOptions for this ProductFamily
                    if (records.Count > 0)
                    {
                        foreach (var record in records)
                        {
                                productFilterCategories.Add(new KeyValuePair(Convert.ToString(record["FilterCategoryCode"]), Convert.ToString(record["FilterCategory"])));
                        }
                    }
                }
                    //Get ProductFilterOptions for this ProductFamily
                    // "customtable_lucifer_ProductFilterOptions" code name is // "customtable_lucifer.ProductFilterOptions";;
                    string customTableClassName = ProductFilterOptionsItem.CLASS_NAME;
                // Gets the custom table
                DataClassInfo customTable = DataClassInfoProvider.GetDataClassInfo(customTableClassName);
                if (customTable != null)
                {
                    var whereClause = "ProductFamilies like '%" + productFamilyVM.NodeGUID.ToString() + "%'";
                    whereClause += isInterNational ? "AND Culture='int'" : " AND IsNull(Culture,'') <> 'int'";
                    //pass order by also
                    var records = CustomTableItemProvider.GetItems(customTableClassName, whereClause, "FilterCategory, FilterOrder  ASC");
                    var uniqueCatgForPF = new List<string>();
                    //Get Unieque categories from ProductFilterOptions for this ProductFamily
                    if (records.Count > 0)
                    {
                        foreach (var record in records)
                        {
                            var cat = Convert.ToString(record["FilterCategory"]);
                            if (uniqueCatgForPF.IndexOf(cat) < 0)
                                uniqueCatgForPF.Add(Convert.ToString(record["FilterCategory"]));
                        }
                    }
                    //Get filter checkboxes for Unieque categories from ProductFilterOptions for this ProductFamily
                    foreach (var catg in productFilterCategories)
                    {
                        if (uniqueCatgForPF.Contains(catg.Key))//this category is selected for current ProductFamily
                        {
                            FilterOptionsAll cFilterOptions = new FilterOptionsAll();
                            cFilterOptions.FilterType = catg.Key;
                            cFilterOptions.TypeFilterOptions = new List<FilterOptions>();
                            foreach (var record in records)
                            {
                                if (Convert.ToString(record["FilterCategory"]) == catg.Key)
                                {
                                    string thisFilter = catg.Key.ToLower() + "_" + Convert.ToString(record["FilterOptionValue"]).ToLower();
                                    //if this filter is in QueryString then mark it preSelected
                                    if (queryParams.Contains(thisFilter))
                                    { cFilterOptions.TypeFilterOptions.Add(new FilterOptions(Convert.ToString(record["FilterCategory"]), Convert.ToString(record["FilterOption"]), Convert.ToString(record["FilterOptionValue"]), Convert.ToString(record["FilterDescription"]), true)); }
                                    else
                                    { cFilterOptions.TypeFilterOptions.Add(new FilterOptions(Convert.ToString(record["FilterCategory"]), Convert.ToString(record["FilterOption"]), Convert.ToString(record["FilterOptionValue"]), Convert.ToString(record["FilterDescription"]), false)); }

                                }
                            }
                            cFilterOptions.FilterLabel = catg.Value;// ResHelper.GetString("LL_" + catg);
                            productFilterOptions.Add(cFilterOptions);
                        }
                        productFamilyVM.productFilterOptions = productFilterOptions;
                    }
                }

                //ProductFamily has Parent folder with PFName and then Product Category
               // var parentTreeNode = productFamilyNode.Parent.Parent;
                List<string> pLinks = new List<string>();
                List<string> tLinks = new List<string>();
                List<string> sLinks = new List<string>();

                List<FilterDataLinks> pDatalinks = new List<FilterDataLinks>();
                List<FilterDataLinks> sDatalinks = new List<FilterDataLinks>();
                List<FilterDataLinks> tDatalinks = new List<FilterDataLinks>();

                var products = productFamilyNode.AllChildren.ToList().Where(x => x.ClassName.ToLower().Equals("lucifer.productpathwaylighting") || x.ClassName.ToLower().Equals("lucifer.productpuk") || x.ClassName.ToLower().Equals("lucifer.productrecessed") || x.ClassName.ToLower().Equals("lucifer.productsurfacemount")).ToList();

                var relatedDoument = productFamilyNode.RelatedDocuments.Where(e => e.Name.IndexOf("ExtraDownloadFiles", StringComparison.OrdinalIgnoreCase) >= 0).ToList();
                var listRelations = relatedDoument.Select(e => e.Name).Distinct().ToList();

                productFamilyVM.extraDownloadFileVMs = new List<ExtraDownloadFileViewModel>();
                foreach (var rel in listRelations)
                {
                    var currentProductNodeId = productFamilyNode.NodeID;
                    var retDownloadCag =  FillExtraDownloadFilesData(currentCulture,  productFamilyNode.NodeGUID, productFamilyNode.NodeID, currentProductNodeId, rel);
                    productFamilyVM.extraDownloadFileVMs.Add(retDownloadCag);
                }
                foreach (var product in products)
                {
                    var currentProductNodeId = product.NodeID;
                    FillLinksData(currentCulture,  pDatalinks, sDatalinks, tDatalinks, product.NodeGUID, product.NodeID, currentProductNodeId);
                }
                //Photometries
                foreach (var pt in pDatalinks)
                {
                    pLinks.Add(string.Format("<a target=\"_blank\" href=\"{0}\" data-trimshape='{2}' data-application='{3}' data-lightsource='{4}' data-construction='{5}' data-regress='{6}' data-fixturetype='{7}' data-flangetype='{8}' data-opmounting='{9}' data-profile='{10}' data-formfactor='{11}'>{1}</a>", pt.KeyFilePath, pt.KeyFileName, pt.TrimShape, pt.Application, pt.LightSource, pt.Construction, pt.Regress, pt.FixtureType, pt.FlangeType, pt.OpMounting, pt.Profile, pt.FormFactor));
                }
               //Spec Sheets
                foreach (var tg in sDatalinks)
                {
                    sLinks.Add(string.Format("<a target=\"_blank\" href=\"{0}\" data-trimshape='{2}' data-application='{3}' data-lightsource='{4}' data-construction='{5}' data-regress='{6}' data-fixturetype='{7}' data-flangetype='{8}' data-opmounting='{9}' data-profile='{10}' data-formfactor='{11}'>{1}</a>", tg.KeyFilePath, tg.KeyFileName, tg.TrimShape, tg.Application, tg.LightSource, tg.Construction, tg.Regress, tg.FixtureType, tg.FlangeType, tg.OpMounting, tg.Profile, tg.FormFactor));
                }
                //Tech Guides
                foreach (var tg in tDatalinks)
                {
                    tLinks.Add(string.Format("<a target=\"_blank\" href=\"{0}\" data-trimshape='{2}' data-application='{3}' data-lightsource='{4}' data-construction='{5}' data-regress='{6}' data-fixturetype='{7}' data-flangetype='{8}' data-opmounting='{9}' data-profile='{10}' data-formfactor='{11}'>{1}</a>", tg.KeyFilePath, tg.KeyFileName, tg.TrimShape, tg.Application, tg.LightSource, tg.Construction, tg.Regress, tg.FixtureType, tg.FlangeType, tg.OpMounting, tg.Profile, tg.FormFactor));
                }

                productFamilyVM.productPhotometryLinks = pLinks;
                productFamilyVM.productTechguideLinks = tLinks;
                productFamilyVM.productSpecSheetLinks = sLinks;
                productFamilyVM.finishes = GetProductFamilyFinishes(productFamilyVM.FinishesCodes);
                // to display all ProductFamilies in Footer Area on Product Details Page
                //productFamilyVM.productFamilySummaryViewModel = GetProductSummaryData();
                productFamilyVM.uinqueCategory = new List<string> {
                   "RECESSED",
                   "SURFACE MOUNT",
                   "PATHWAY LIGHTING",
                   "PUK"
            };

                var productVideoVMsTmp = new List<ProductVideoViewModel>();
                //Get ProducFamilyVideos
                if (productFamilyVM.Videos.Trim() != "")
                {
                    // Look up ProducFamilyVideos custom table
                    var videoIDs = productFamilyVM.Videos.Split('|');
                    // "customtable_lucifer.ProductFilterOptions";;customtable_lucifer.ProductVideos
                    string customTableClassName1 = "customtable_lucifer.ProductVideos";
                    // Gets the custom table
                    DataClassInfo customTableProductVideos = DataClassInfoProvider.GetDataClassInfo(customTableClassName1);
                    if (customTableProductVideos != null)
                    {
                        // Prepare the parameters
                        var codeSb = new StringBuilder();
                        foreach (var videoID in videoIDs)
                        {
                            codeSb.AppendFormat(@"'{0}', ", videoID);
                        }
                        var where = String.Format("ItemID IN ({0})", codeSb.ToString().Substring(0, codeSb.Length - 2));
                        const string columns = "ItemID, DisplayName, VideoURL, VideoThumbnail";
                        // Gets the data set according to the parameters
                        var videos = CustomTableItemProvider.GetItems(customTableClassName1, @where, null, -1, columns);
                        if (videos.Count > 0)
                        {

                            foreach (var video in videos)
                            {
                                var videoVM = new ProductVideoViewModel();
                                videoVM.ID = Convert.ToInt32(video["ItemID"]);
                                videoVM.DisplayName = Convert.ToString(video["DisplayName"]);
                                videoVM.VideoURL = Convert.ToString(video["VideoURL"]);// "https://www.youtube.com/embed/" + Convert.ToString(video["VideoURL"]) + "?autoplay=1 ";
                                videoVM.VideoThumbnail = Convert.ToString(video["VideoThumbnail"]);
                                productVideoVMsTmp.Add((ProductVideoViewModel)videoVM);
                            }
                        }
                    }
                }
                productFamilyVM.productVideoVMs = productVideoVMsTmp;
                // Initializes the page builder with the DocumentID of the page
                HttpContext.Kentico().PageBuilder().Initialize(productFamilyNode.DocumentID);
                return View(productFamilyVM);
            }
            catch (Exception ex)
            {
                EventLogProvider.LogEvent(EventType.INFORMATION, "ProductDetailsController.cs > Index", "", ex.Message);
                return null;
            }
        }
        // to display all ProductFamilies in Footer Area on Product Details Page
        //private List<ProductFamilySummaryViewModel> GetProductSummaryData()
        //{
        //    var retList = new List<ProductFamilySummaryViewModel>();
        //    var productFamilyVMs = ProductFamilyProvider.GetProductFamilies();           
        //    foreach (var productFamilyVM in productFamilyVMs)
        //    {
        //        //Get Parent's Parent because we have parent folder with same name as of ProductFamily then parent category folder (Recessed/Surface Mount)
        //        var parentTreeNode = productFamilyVM.Parent.Parent;
        //         ProductFamilySummaryViewModel tPFVM = new ProductFamilySummaryViewModel();
        //            tPFVM.Category = parentTreeNode.DocumentName.ToUpper().Trim();
        //            tPFVM.NodeID = productFamilyVM.NodeID;
        //            tPFVM.NodeAliasPath = productFamilyVM.NodeAliasPath;
        //            tPFVM.Name = productFamilyVM.DocumentName;
        //            tPFVM.ID = productFamilyVM.Fields.ID;
        //            retList.Add(tPFVM);

        //    }
        //    return retList;
        //}
        public List<FinishesData> GetProductFamilyFinishes(string finishCodes)
        {
            try
            {
                var results = new List<FinishesData>();
                // Look up Product Finish custom table
                var finishes = finishCodes.Split('|');
                // "customtable_lucifer.ProductFilterOptions";;customtable_lucifer.ProductFinishes
                string customTableClassName = "customtable_lucifer.ProductFinishes";
                // Gets the custom table
                DataClassInfo customTable = DataClassInfoProvider.GetDataClassInfo(customTableClassName);
                if (customTable == null) return results;
                // Prepare the parameters
                var codeSb = new StringBuilder();
                foreach (var code in finishes)
                {
                    codeSb.AppendFormat(@"'{0}', ", code);
                }
                var where = String.Format("CodeName IN ({0})", codeSb.ToString().Substring(0, codeSb.Length - 2));
                const string columns = "CodeName, DisplayName";
                // Gets the data set according to the parameters
                var records = CustomTableItemProvider.GetItems(customTableClassName, @where, null, -1, columns).OrderBy("ItemOrder");
                // Build the finish display
                
                ///////////////
                MediaLibraryInfo mediaLibrary = MediaLibraryInfoProvider.GetMediaLibraryInfo("Lucifer-Lighting", SiteContext.CurrentSiteName);
                // Gets a collection of media files with the .jpg extension from the media library

                IEnumerable<MediaFileInfo> mediaLibraryFiles = MediaFileInfoProvider.GetMediaFiles()
                .WhereEquals("FileLibraryID", mediaLibrary.LibraryID)
                .WhereEquals("FileExtension", ".jpg");
                if (records.Count > 0)
                {
                    var cMSBaseUrl = SettingsKeyInfoProvider.GetValue(SiteContext.CurrentSiteName + ".CMSBaseUrl");
                    foreach (var record in records)
                    {
                        string str = SiteContext.CurrentSiteName;
                        string imageURL = "", imageName = record["CodeName"].ToString();
                        foreach (var ml in mediaLibraryFiles)
                        {
                            if (ml.FileName == imageName)
                            {
                                var finishItem = new FinishesData();
                                imageURL = String.Format("{0}/{1}/{2}/{3}/{4}", cMSBaseUrl, SiteContext.CurrentSiteName, "Media", mediaLibrary.LibraryName, ml.FilePath, record["CodeName"].ToString());
                                finishItem.ImagUrl = imageURL;
                                var largeImageURL = String.Format("{0}-lg.{1}", ml.FilePath.Split('.')[0], ml.FilePath.Split('.')[1]);
                                finishItem.LargeImagUrl = String.Format("{0}/{1}/{2}/{3}/{4}", cMSBaseUrl, SiteContext.CurrentSiteName, "Media", mediaLibrary.LibraryName, largeImageURL, record["CodeName"].ToString());
                                finishItem.CodeName = record["DisplayName"].ToString();
                                results.Add(finishItem);
                                break;
                            }
                        }
                        
                    }
                }
                return results;
            }
            catch (Exception ex)
            {
                EventLogProvider.LogEvent(EventType.INFORMATION, "ProductDetailsController.cs > GetProductFinishes", "", ex.Message);
                return null;
            }
        }
        private static void FillLinksData(string currentCulture, List<FilterDataLinks> pDatalinks, List<FilterDataLinks> sDatalinks, List<FilterDataLinks> tDatalinks, Guid nodeGUID, int nodeId, int currentProductNodeId)
        {
            try
            {
                TreeProvider tree = new TreeProvider();
                var currentProduct = tree.SelectSingleNode(currentProductNodeId);
                string trimShape = GetProductOptionValue(currentProduct, "TrimShape");
                string application = GetProductOptionValue(currentProduct, "Application");
                string lightSource = GetProductOptionValue(currentProduct, "LightSource");
                string construction = GetProductOptionValue(currentProduct, "Construction");
                string regress = GetProductOptionValue(currentProduct, "Regress");
                string fixtureType = GetProductOptionValue(currentProduct, "FixtureType");
                string flangeType = GetProductOptionValue(currentProduct, "FlangeType");
                string profile = GetProductOptionValue(currentProduct, "Profile");
                string opMounting = GetProductOptionValue(currentProduct, "OpMounting");
                string formFactor = GetProductOptionValue(currentProduct, "FormFactor");
                FilterDataLinks p = new FilterDataLinks();
                //p.KeyFileName = specSheet.DocumentName;
                //p.KeyFilePath = specSheet.Sheet;
                p.TrimShape = trimShape;
                p.Application = application;
                p.LightSource = lightSource;
                p.Construction = construction;
                p.Regress = regress;
                p.FixtureType = fixtureType;
                p.FlangeType = flangeType;
                p.Profile = profile;
                p.OpMounting = opMounting;
                p.FormFactor = formFactor;

                //get Photometry
                string where = string.Format("(ExcludeFromCulture NOT LIKE '%{0}%' OR ExcludeFromCulture IS NULL OR ExcludeFromCulture = '')", currentCulture);
                var docs = DocumentHelper.GetDocuments(SiteContext.CurrentSiteName, "/Resources/Photometry/%", currentCulture, false, "Lucifer.LuciferPhotometry", where, "", 100, true, nodeGUID, "HasPhotometryDocument", true, 100, null, tree);

                foreach (var doc in docs)
                {
                    var arrRA = doc["ResourceAsset"].ToString().Split('/');
                    var resourceAsset = arrRA[arrRA.Length - 1].Split('.')[0];
                    p.KeyFileName = resourceAsset;
                    p.KeyFilePath = doc["ResourceAsset"].ToString();
                    FilterLinksAdd(pDatalinks, p);
                }

                //get techguides
                where = string.Format("(ExcludeFromCulture NOT LIKE '%{0}%' OR ExcludeFromCulture IS NULL OR ExcludeFromCulture = '')", currentCulture);
                docs = DocumentHelper.GetDocuments(SiteContext.CurrentSiteName, "/Resources/Tech-Guides/%", currentCulture, false, "Lucifer.TechGuide", where, "", 100, true, nodeGUID, "HasTechGuide", true, 100, null, tree);

                foreach (var doc in docs)
                {
                    var arrRA = doc["ResourceAsset"].ToString().Split('/');
                    var resourceAsset = arrRA[arrRA.Length - 1].Split('.')[0];
                        p.KeyFileName = resourceAsset;
                        p.KeyFilePath = doc["ResourceAsset"].ToString();
                    FilterLinksAdd(tDatalinks, p);
                }
                //get spec sheets
                var specSheets = SpecSheetsProvider.GetSpecSheets().OnSite(SiteContext.CurrentSiteName).Culture(currentCulture).WhereEquals("NodeParentID", nodeId);
                foreach (var specSheet in specSheets)
                {
                    if (specSheet != null && !String.IsNullOrEmpty(specSheet.ToString()))
                    {
                        p.KeyFileName = specSheet.DocumentName;
                        p.KeyFilePath = specSheet.Sheet;
                        FilterLinksAdd(sDatalinks, p);
                    }
                }
            }
            catch (Exception ex)
            {
                EventLogProvider.LogEvent(EventType.INFORMATION, "ProductDetailsController.cs > FillLinksData", "", ex.Message);
            }
        }
        private ExtraDownloadFileViewModel FillExtraDownloadFilesData(string currentCulture, Guid nodeGUID, int nodeId, int currentProductNodeId, string relationShipName)
        {
            var extraDownloadFileViewModel = new ExtraDownloadFileViewModel();
            extraDownloadFileViewModel.CategoryName = ResHelper.GetString("DOWNLOAD_" + relationShipName); 
            extraDownloadFileViewModel.listDownloadLink = new List<DownloadLink>();
            try
            {
                TreeProvider tree = new TreeProvider();
                string where = string.Format("(ExcludeFromCulture NOT LIKE '%{0}%' OR ExcludeFromCulture IS NULL OR ExcludeFromCulture = '')", currentCulture);
                var docs = DocumentHelper.GetDocuments(SiteContext.CurrentSiteName, "/Resources/%", currentCulture, false, "Lucifer.ExtraDownloadFiles", where, "", 100, true, nodeGUID, relationShipName, true, 100, null, tree);
                foreach (var doc in docs)
                {
                    var arrRA = doc["ResourceAsset"].ToString().Split('/');
                    var resourceAsset = arrRA[arrRA.Length - 1].Split('.')[0];
                    extraDownloadFileViewModel.listDownloadLink.Add(new DownloadLink()
                    {
                        KeyFileName = resourceAsset,
                        KeyFilePath = doc["ResourceAsset"].ToString()
                    });
                }
                

            }
            catch (Exception ex)
            {
                EventLogProvider.LogEvent(EventType.INFORMATION, "ProductDetailsController.cs > FillLinksData", "", ex.Message);
            }
            return extraDownloadFileViewModel;
        }
        protected static void FilterLinksAdd(List<FilterDataLinks> allLinks,  FilterDataLinks filterDataLinks)
        {
            FilterDataLinks p= allLinks.FirstOrDefault(x => x.KeyFileName == filterDataLinks.KeyFileName);
            if (p == null)//FileName not already in list, create new
            {
                p = new FilterDataLinks();
                p.KeyFileName = filterDataLinks.KeyFileName;
                p.KeyFilePath = filterDataLinks.KeyFilePath;
                FilterLinksSetData(p, filterDataLinks);
                allLinks.Add(p);
            }
            else//if already there then update the filter data in pipes
            {
                FilterLinksSetData(p, filterDataLinks);
            }
        }
        protected static void FilterLinksSetData(FilterDataLinks exValue, FilterDataLinks newValue)
        {
                exValue.TrimShape = FilterLinksSetValue(exValue.TrimShape.Trim(), newValue.TrimShape.Trim());

                exValue.Application = FilterLinksSetValue(exValue.Application.Trim() , newValue.Application.Trim());

                exValue.LightSource = FilterLinksSetValue(exValue.LightSource.Trim() , newValue.LightSource.Trim());

                exValue.Construction = FilterLinksSetValue(exValue.Construction.Trim() , newValue.Construction.Trim());

                exValue.Regress = FilterLinksSetValue(exValue.Regress.Trim() , newValue.Regress.Trim());

                exValue.FixtureType = FilterLinksSetValue(exValue.FixtureType.Trim() , newValue.FixtureType.Trim());

                exValue.FlangeType = FilterLinksSetValue(exValue.FlangeType.Trim(), newValue.FlangeType.Trim());

                exValue.Profile = FilterLinksSetValue(exValue.Profile.Trim() , newValue.Profile.Trim());

                exValue.OpMounting = FilterLinksSetValue(exValue.OpMounting.Trim() , newValue.OpMounting.Trim());

                exValue.FormFactor = FilterLinksSetValue(exValue.FormFactor.Trim(), newValue.FormFactor.Trim());
        }
        protected static string FilterLinksSetValue(string exValue, string newValue)
        {
            if (exValue.Trim() == "")//First value
                exValue = newValue.Trim();
            else
            {
                string[] nValues = newValue.Split('|');//split values and check if already exists
                foreach (string nValue in nValues)
                {
                    if (!(ExactMatch(exValue.Trim(), nValue.Trim())))
                        exValue = exValue.Trim() + "|" + nValue.Trim();
                }
            }
            return exValue;
        }
        static bool ExactMatch(string input, string match)
        {
            return Regex.IsMatch(input, string.Format(@"\b{0}\b", Regex.Escape(match)));
        }
        protected static string GetProductOptionValue(TreeNode tproductRecessed, string category)
        {
            string option = string.Empty;
            if (tproductRecessed[category] != null)
            {
                option = tproductRecessed[category].ToString();
            }
            return option;
        }

    }
}