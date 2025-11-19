using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using CMS.CMSHelper;
using CMS.DocumentEngine;
using CMS.EventLog;
using CMS.GlobalHelper;
using CMS.SettingsProvider;
using CMS.SiteProvider;
using Google.Apis.Util;

namespace CMS.Controls
{
    public partial class CMSTransformation : CMSAbstractTransformation
    {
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
                EventLogProvider.LogException("Lucifer-Transformation-Method", "ImgUrlParse", ex);
                return imgSrc;
            }
        }

        public string LuciferImageResizerPadPortrait(string imgSrc, string width = "", string height = "", string bgcolor = "")
        {
            try
            {
                if ((String.IsNullOrEmpty(width)) || (String.IsNullOrEmpty(height)))
                {
                    return imgSrc;
                }

                Regex widthRegex = new Regex("width=(?<width>[0-9]+)"),
                    heightRegex = new Regex("height=(?<height>[0-9]+)");

                Match matchWidth = widthRegex.Match(imgSrc),
                    matchHeight = heightRegex.Match(imgSrc);

                string mode;

                if (matchWidth.Success && matchHeight.Success)
                {
                    var test = matchWidth.Groups["width"].Value;
                    mode = (Int32.Parse(matchWidth.Groups["width"].Value) > Int32.Parse(matchHeight.Groups["height"].Value)) ? "crop" : "pad";
                }
                else
                {
                    return imgSrc;
                }

                // To use the ImageResizer plugin, we first need to strip away any Kentico image querystring info
                var newSrc = imgSrc.Split('?')[0];
                newSrc += String.Format("?width={0}&height={1}&mode={2}{3}", width, height, mode, bgcolor == "" ? "" : "&bgcolor=" + bgcolor + "&anchor=bottomcenter");
                return newSrc;
            }
            catch (Exception ex)
            {
                EventLogProvider.LogException("Lucifer-Transformation-Method", "ImgUrlParse", ex);
                return imgSrc;
            }
        }

        public string LuciferResourceSearchResultRow()
        {
            try
            {
                // First, determine the type of search item we're dealing with, culture code, and relevant parameters
                var type = GetSearchQueryValue("ClassName").ToString();
                string href = String.Empty,
                    prettyResourceType = LuciferResourceSearchResultPrettyClass(GetSearchQueryValue("ClassName")),
                    resourceName = String.Empty,
                    culture = CMSContext.CurrentUser.PreferredCultureCode,
                    ssDom2 = GetSearchQueryValue("SpecSheetDom2"),
                    ssInt2 = GetSearchQueryValue("SpecSheetInt2"),
                    ssDomTitle24 = GetSearchQueryValue("SpecSheetDomTitle24");

                if (type.IndexOf("Product") > -1)
                {
                    href = culture == "en-GB"
                        ? GetSearchQueryValue("SpecSheetInt")
                        : GetSearchQueryValue("SpecSheetDom");
                    resourceName = GetSearchQueryValue("DocumentName");
                }
                else
                {
                    href = GetSearchQueryValue("ResourceAsset");
                    resourceName = GetSearchQueryValue("ResourceName");
                }

                var sb = new StringBuilder();
                sb.Append("<div class='result-row'>");
                sb.AppendFormat("<a target='_blank' {0} href='{1}'>", type.IndexOf("Photometry") > -1 ? "download" : "", href);
                sb.AppendFormat("{0} - {1}</a>", prettyResourceType, resourceName);
                if (ssDom2 != "" && culture == "en-US")
                {
                    sb.AppendFormat("<a target='_blank' href='{0}' style='font-size: 11px;margin-left: 30px;'>Warm-Dim Information Sheet</a>", ssDom2);
                }
                if (ssInt2 != "" && culture == "en-GB")
                {
                    sb.AppendFormat("<a target='_blank' href='{0}' style='font-size: 11px;margin-left: 30px;'>Warm-Dim Information Sheet</a>", ssInt2);
                }
                if (ssDomTitle24 != "" && culture == "en-US")
                {
                    sb.AppendFormat("<a target='_blank' href='{0}' style='font-size: 11px;margin-left: 30px;'>Title 24 Specification Sheet</a>", ssDomTitle24);
                }
                sb.AppendFormat("<a target='_blank' {0} class='download-arrow-btn' href='{1}'>", type.IndexOf("Photometry") > -1 ? "download" : "", href);
                sb.Append("</div>");

                return sb.ToString();
            }
            catch (Exception ex)
            {
                EventLogProvider.LogException("Lucifer-Transformation-Method", "LuciferResourceSearchResultRow", ex);
                return "";
            }
        }

        private string GetSearchQueryValue(string columnName)
        {
            // Get id of the current row
            var id = ValidationHelper.GetString(Eval("id"), String.Empty);

            // Get Datarows for current results
            var resultRows = RequestStockHelper.GetItem(SearchHelper.RESULTS_KEY) as Hashtable;

            // Check whether id and datarow collection exists
            if ((id != String.Empty) && (resultRows != null))
            {
                // Get current datarow
                var dr = resultRows[id] as DataRow;

                // Check whether datarow exists and contains required column
                if ((dr != null) && (dr.Table.Columns.Contains(columnName)))
                {
                    // Return column value
                    return dr[columnName].ToString();
                }
            }

            return "";
        }

        public string LuciferFullProductType(string typeCode)
        {
            switch (typeCode)
            {
                case "Recessed":
                case "Puk":
                    return typeCode;
                case "LightStrip":
                    return "Light Strips";
                case "Pathway":
                    return "Pathway Lighting";
                case "SurfaceMount":
                    return "Surface Mount";
                default:
                    return "";
            }
        }

        public string LuciferCultureAgnostic(string path)
        {
            // Strip away the culture indicator from the url path.
            // This is mostly used in repeaters, where GetDocumentUrl() automatically appends the culture
            var cultures = new Regex("/(dom|int)/");
            var qsCultures = new Regex(@"(&)?lang=[A-z\-]+");
            var trailingQsMark = new Regex(@"\?$");
            path = cultures.Replace(path, "/");
            path = qsCultures.Replace(path, "");
            return trailingQsMark.Replace(path, "");
        }

        public string LuciferProductFinishes(string finishCodes)
        {
            try
            {
                // Look up Product Finish custom table
                var finishes = finishCodes.Split('|');

                // Creates a new Custom table item provider
                var customTableProvider = new CustomTableItemProvider(CMSContext.CurrentUser);
                const string customTableClassName = "Lucifer.ProductFinishes";

                // Checks if Custom table exists
                var customTable = DataClassInfoProvider.GetDataClass(customTableClassName);
                if (customTable == null) return "";

                // Prepare the parameters
                var codeSb = new StringBuilder();
                foreach (var code in finishes)
                {
                    codeSb.AppendFormat(@"'{0}', ", code);
                }
                var where = String.Format("CodeName IN ({0})", codeSb.ToString().Substring(0, codeSb.Length - 2));
                const string columns = "CodeName, DisplayName";

                // Gets the data set according to the parameters
                var dataSet = customTableProvider.GetItems(customTableClassName, @where, null, -1, columns);
                if (DataHelper.DataSourceIsEmpty(dataSet)) return "";

                // Build the finish display
                var sb = new StringBuilder();
                foreach (DataRow row in dataSet.Tables[0].Rows)
                {
                    sb.Append("<div class='finish-thumb'>");
                    sb.AppendFormat(
                        "<img title='Click for enlarged view' src='/LuciferLighting/media/Lucifer-Lighting/Product%20Finish%20Images/{0}.jpg' />",
                        row["CodeName"]);
                    sb.AppendFormat(
                        "<div title='Click to close view' class='large' style='background-image: url(\"/LuciferLighting/media/Lucifer-Lighting/Product%20Finish%20Images/{0}-lg.jpg\")'></div>",
                        row["CodeName"]);
                    sb.AppendFormat("<small>{0}</small>", row["DisplayName"]);
                    sb.Append("</div>");
                }
                return sb.ToString();
            }
            catch (Exception ex)
            {
                EventLogProvider.LogException("Lucifer-Transformation-Method", "ProductFinishHtmlCreator", ex);
                return "";
            }
        }

		public string LuciferVideos(string videos)
		{
			try
			{
				// Look up Product Video custom table
				var videoIds = videos.Split('|');

				// Creates a new Custom table item provider
				var customTableProvider = new CustomTableItemProvider(CMSContext.CurrentUser);
				const string customTableClassName = "Lucifer.ProductVideos";

				// Checks if Custom table exists
				var customTable = DataClassInfoProvider.GetDataClass(customTableClassName);
				if (customTable == null) return "";

				// Prepare the parameters
				var codeSb = new StringBuilder();
				foreach (var code in videoIds)
				{
					codeSb.AppendFormat(@"{0}, ", code);
				}
				var where = String.Format("ItemId IN ({0})", codeSb.ToString().Substring(0, codeSb.Length - 2));
				const string columns = "ItemId, DisplayName, VideoURL, VideoThumbnail";

				// Gets the data set according to the parameters
				var dataSet = customTableProvider.GetItems(customTableClassName, @where, null, -1, columns);
				if (DataHelper.DataSourceIsEmpty(dataSet)) return "";

				// Build the video items display
				var sb = new StringBuilder();
				sb.Append("<div class=\"sp-thumbnails\">");
				foreach (DataRow row in dataSet.Tables[0].Rows)
				{
					sb.Append("<img class='sp-thumbnail' width=\"100\" src=\"" + row["VideoThumbnail"] + "\" />");
				}
				sb.Append("</div>");
				sb.Append("<div class=\"sp-slides\">");
				foreach (DataRow row in dataSet.Tables[0].Rows)
				{
					sb.Append("<div class='sp-slide'>");
					sb.Append("<iframe class=\"sp-video\" src=\"http://www.youtube.com/embed/" + row["VideoURL"] + "?rel=0&amp;enablejsapi=1&amp;wmode=opaque&amp;modestbranding=1\" width=\"500\" height=\"350\" frameborder=\"0\" allowfullscreen=\"1\"></iframe>");
					sb.Append("</div>");
				}
				sb.Append("</div>");
				
				return sb.ToString();
			}
			catch (Exception ex)
			{
				EventLogProvider.LogException("Lucifer-Transformation-Method", "ProductVideoHtmlCreator", ex);
				return "";
			}
		}

		public string LuciferGalleryFirstImage(int nodeId)
        {
            try
            {
                var tree = new TreeProvider(CMSContext.CurrentUser);
                var gallery = tree.SelectSingleNode(nodeId);
                var images = tree.SelectNodes(CMSContext.CurrentSiteName, gallery.NodeAliasPath + "/%",
                    CMSContext.CurrentUser.PreferredCultureCode, true, "Lucifer.ImageGalleryImage", null, "NodeOrder");
                return images == null ? "" : LuciferImageResizer(images.First()["FullSize"].ToString(), "147", "147");
            }
            catch (Exception ex)
            {
                EventLogProvider.LogException("Lucifer-Transformation-Method", "LuciferGalleryFirstImageSelector", ex);
                return "";
            }
        }

        public string LuciferProductsInImage(int nodeId, int index)
        {
            try
            {
                var tree = new TreeProvider(CMSContext.CurrentUser);
                var thisPhoto = tree.SelectSingleNode(nodeId);
                var products = tree.SelectNodes(CMSContext.CurrentSiteName, "/Products/%",
                    CMSContext.CurrentUser.PreferredCultureCode, true,
                    "Lucifer.ProductSurface;Lucifer.ProductRecessed;Lucifer.ProductPuk;Lucifer.ProductPathway;Lucifer.ProductLightStrip",
                    "(ExcludeFromCulture NOT LIKE '%" + CMSContext.PreferredCultureCode + "%' OR ExcludeFromCulture IS NULL OR ExcludeFromCulture = '')", "", -1, true, thisPhoto.NodeGUID, "IsPhotoFeaturingProduct", true);
                if (products == null) return "";

                // Related products found; build the Fixtures component of this gallery image
                var sb = new StringBuilder();
                sb.AppendFormat("<p class='carousel-slide-tagalong{0}' data-tagalong-index='{1}'><strong>Fixtures: </strong>",
                    index == 0 ? " current" : "",
                    index);
                var modelColumn = CMSContext.CurrentUser.PreferredCultureCode == "en-GB"
                    ? "ModelNumberInt"
                    : "ModelNumberDom";
                foreach (var product in products)
                {
                    sb.AppendFormat("<a class='dinbold' href='{0}'>{1}</a>, ", product.NodeAliasPath, product[modelColumn]);
                }
                // Remove the trailing extraneous comma
                sb.Remove(sb.Length - 2, 2);
                sb.Append("</p>");
                return sb.ToString();
            }
            catch (Exception ex)
            {
                EventLogProvider.LogException("Lucifer-Transformation-Method", "LuciferProductsInImage", ex);
                return "";
            }
        }

        public string LuciferRelatedPhotometry(int nodeId, int index)
        {
            try
            {
                var tree = new TreeProvider(CMSContext.CurrentUser);
                var thisProduct = tree.SelectSingleNode(nodeId);

                var resources = tree.SelectNodes(CMSContext.CurrentSiteName, "/Resources/Photometry/%",
                    CMSContext.CurrentUser.PreferredCultureCode, true,
                    "Lucifer.Photometry",
                    "(ExcludeFromCulture NOT LIKE '%" + CMSContext.PreferredCultureCode + "%' OR ExcludeFromCulture IS NULL OR ExcludeFromCulture = '')", "", -1, true, thisProduct.NodeGUID, "HasPhotometryDocument", true);

                // Related resources found; build the row component of this product's resources
                var sb = new StringBuilder();
                sb.AppendFormat("<div class='result-row'><a class='link--expander' data-expands='#photometry-set-{0}' href=''>{1} PHOTOMETRY</a>",
                    index,
                    CMSContext.CurrentUser.PreferredCultureCode == "en-GB" ?
                        thisProduct["ModelNumberInt"] :
                        thisProduct["ModelNumberDom"]);
                sb.AppendFormat("<div class='expandee' id='photometry-set-{0}'>", index);
                if (resources.IsNullOrEmpty())
                {
                    sb.Append("<p>No Photometry files available for this product.</p>");
                }
                else
                {
                    foreach (var resource in resources)
                    {
                        sb.AppendFormat("<a target='_blank' download href='{0}'>{1}</a>", resource["ResourceAsset"],
                            resource["ResourceName"]);
                    }
                }
                sb.Append("</div></div>");
                return sb.ToString();
            }
            catch (Exception ex)
            {
                EventLogProvider.LogException("Lucifer-Transformation-Method", "LuciferRelatedPhotometry", ex);
                return "";
            }
        }

        public string LuciferRelatedTechGuides(int nodeId, int index)
        {
            try
            {
                var tree = new TreeProvider(CMSContext.CurrentUser);
                var thisProduct = tree.SelectSingleNode(nodeId);

                var resources = tree.SelectNodes(CMSContext.CurrentSiteName, "/Resources/Tech-Guides/%",
                    CMSContext.CurrentUser.PreferredCultureCode, true,
                    "Lucifer.TechGuide",
                    "(ExcludeFromCulture NOT LIKE '%" + CMSContext.PreferredCultureCode + "%' OR ExcludeFromCulture IS NULL OR ExcludeFromCulture = '')", "", -1, true, thisProduct.NodeGUID, "HasTechGuide", true);

                // Related resources found; build the row component of this product's resources
                var sb = new StringBuilder();
                sb.AppendFormat("<div class='result-row'><a class='link--expander' data-expands='#tech-guide-set-{0}' href=''>{1} TECH GUIDES</a>",
                    index,
                    CMSContext.CurrentUser.PreferredCultureCode == "en-GB" ?
                        thisProduct["ModelNumberInt"] :
                        thisProduct["ModelNumberDom"]);
                sb.AppendFormat("<div class='expandee' id='tech-guide-set-{0}'>", index);
                if (resources.IsNullOrEmpty())
                {
                    sb.Append("<p>No Tech Guides available for this product.</p>");
                }
                else
                {
                    foreach (var resource in resources)
                    {
                        sb.AppendFormat("<a target='_blank' href='{0}'>{1}</a>", resource["ResourceAsset"],
                            resource["ResourceName"]);
                    }
                }
                sb.Append("</div></div>");
                return sb.ToString();
            }
            catch (Exception ex)
            {
                EventLogProvider.LogException("Lucifer-Transformation-Method", "LuciferRelatedTechGuides", ex);
                return "";
            }
        }

        public string LuciferProductDownloads(int nodeId, int index)
        {
            try
            {
                var tree = new TreeProvider(CMSContext.CurrentUser);
                var thisProduct = tree.SelectSingleNode(nodeId);

                var sb = new StringBuilder();
                sb.AppendFormat("<div class='result-row'><a class='link--expander' data-expands='#download-set-{0}' href=''>{1}<img src=\"{2}\" style=\"border:solid 1px #fff;margin-left: 20px;\"/></a>",
                    index,
                    CMSContext.CurrentUser.PreferredCultureCode == "en-GB" ?
                        thisProduct["ModelNumberInt"] :
                        thisProduct["ModelNumberDom"],
                    LuciferImageResizer(thisProduct["FullSize"].ToString(), "38", "38", "crop"));
                sb.AppendFormat("<div class='expandee' id='download-set-{0}'>", index);

                sb.Append(GetSpecSheet(thisProduct));

                var techGuides = GetTechGuides(tree, thisProduct).ToArray();
                if (techGuides.Length > 0)
                    sb.Append("<br/>" + string.Join("", techGuides));

                var photometry = GetPhotometry(tree, thisProduct).ToArray();
                if (photometry.Length > 0)
                    sb.Append("<br/>" + string.Join("", photometry));

                sb.Append("</div></div>");
                return sb.ToString();
            }
            catch (Exception ex)
            {
                EventLogProvider.LogException("Lucifer-Transformation-Method", "LuciferProductDownloads", ex);
                return "";
            }
        }

        private string GetSpecSheet(TreeNode thisProduct)
        {
            bool cultureIsInt = CMSContext.CurrentUser.PreferredCultureCode == "en-GB";
            string file = cultureIsInt ? thisProduct["SpecSheetInt"].ToString() : thisProduct["SpecSheetDom"].ToString();
            var result = string.Format(@"
                <a class=""download-{2}"" target=""_blank"" href=""{0}"">{1} Specification Sheet (Spec Sheet)</a>
                ",
                file,
                cultureIsInt ? thisProduct["ModelNumberInt"] : thisProduct["ModelNumberDom"],
                file.Substring(file.LastIndexOf(".") + 1)
                );

            if (CMSContext.CurrentUser.PreferredCultureCode == "en-US" && !string.IsNullOrEmpty(thisProduct["SpecSheetDom2"] as string))
            {
                file = thisProduct["SpecSheetDom2"].ToString();
                result += string.Format(@"<div class=""result-row""><a class=""download-{2}""  target=""_blank"" href=""{0}"">{1} Warm-Dim Specification Sheet (Spec Sheet)</a></div>",
                    thisProduct["SpecSheetDom2"],
                    thisProduct["ModelNumberDom"],
                    file.Substring(file.LastIndexOf(".") + 1)
                    );
            }

            if (cultureIsInt && !string.IsNullOrEmpty(thisProduct["SpecSheetInt2"] as string))
            {
                file = thisProduct["SpecSheetInt2"].ToString();
                result += string.Format(@"<div class=""result-row""><a class=""download-{2}""  target=""_blank"" href=""{0}"">{1} Warm-Dim Specification Sheet (Spec Sheet)</a></div>",
                    thisProduct["SpecSheetInt2"],
                    thisProduct["ModelNumberInt"],
                    file.Substring(file.LastIndexOf(".") + 1)
                    );
            }

            return result;
        }

        private IEnumerable<string> GetTechGuides(TreeProvider tree, TreeNode thisProduct)
        {
            var resources = tree.SelectNodes(CMSContext.CurrentSiteName, "/Resources/Tech-Guides/%",
                CMSContext.CurrentUser.PreferredCultureCode, true,
                "Lucifer.TechGuide",
                "(ExcludeFromCulture NOT LIKE '%" + CMSContext.PreferredCultureCode + "%' OR ExcludeFromCulture IS NULL OR ExcludeFromCulture = '')", "", -1, true, thisProduct.NodeGUID, "HasTechGuide", true);

            if (resources.IsNullOrEmpty())
            {
                yield break;
            }

            foreach (var resource in resources)
            {
                yield return string.Format("<a class='download-{2}' target='_blank' href='{0}'>{1} (Install Guide)</a>", resource["ResourceAsset"], resource["ResourceName"], resource["ResourceAsset"].ToString().Substring(resource["ResourceAsset"].ToString().LastIndexOf(".") + 1));
            }
        }

        private IEnumerable<string> GetPhotometry(TreeProvider tree, TreeNode thisProduct)
        {
            var resources = tree.SelectNodes(CMSContext.CurrentSiteName, "/Resources/Photometry/%",
                CMSContext.CurrentUser.PreferredCultureCode, true,
                "Lucifer.Photometry",
                "(ExcludeFromCulture NOT LIKE '%" + CMSContext.PreferredCultureCode + "%' OR ExcludeFromCulture IS NULL OR ExcludeFromCulture = '')", "", -1, true, thisProduct.NodeGUID, "HasPhotometryDocument", true);

            if (resources.IsNullOrEmpty())
            {
                yield break;
            }

            foreach (var resource in resources)
            {
                yield return string.Format("<a class='download-{2}' target='_blank' href='{0}'>{1} (Photometry File)</a>", resource["ResourceAsset"], resource["ResourceName"], resource["ResourceAsset"].ToString().Substring(resource["ResourceAsset"].ToString().LastIndexOf(".") + 1));
            }
        }

        public string LuciferResourceSearchResultPrettyClass(string className)
        {
            switch (className)
            {
                case "Lucifer.ProductRecessed":
                case "Lucifer.ProductSurface":
                case "Lucifer.ProductLightStrip":
                case "Lucifer.ProductPathway":
                case "Lucifer.ProductPuk":
                    return "Specification Sheet";
                case "Lucifer.Photometry":
                    return "Photometry";
                case "Lucifer.TechGuide":
                    return "Tech Guide";
                case "Lucifer.LiteratureResource":
                    return "Literature";
                default:
                    return "Resource";
            }
        }
    }
}