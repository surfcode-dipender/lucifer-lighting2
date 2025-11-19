using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using CMS.CMSHelper;
using CMS.DocumentEngine;
using CMS.EventLog;
using CMS.SettingsProvider;
using CMS.GlobalHelper;
using DocumentFormat.OpenXml.Drawing;

/// <summary>
/// Summary description for CustomMacroMethods
/// </summary>
public class CustomMacroMethods
{
	public CustomMacroMethods()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    /// <summary>
    /// Get the current Lucifer-specific culture name
    /// </summary>
    public static string LuciferCultureString(bool allCaps)
    {
        var culture = CMSContext.CurrentUser.PreferredCultureCode == "en-US" ? "U.S. + Canada" : "International";
        return allCaps ? culture.ToUpper() : culture;
    }

    /// <summary>
    /// Get the current Lucifer-specific culture name
    /// </summary>
    /// <param name="parameters">Parameters of the method</param>
    public static object LuciferCultureString(params object[] parameters)
    {
        switch (parameters.Length)
        {
            case 1:
                return LuciferCultureString(ValidationHelper.GetBoolean(parameters[0], true));
            default:
                throw new NotSupportedException();
        }
    }

    /// <summary>
    /// Selects the provided value based on users current culture
    /// </summary>
    public static object LuciferSelectDomOrIntCulture(params object[] parameters)
    {
        return CMSContext.CurrentUser.PreferredCultureCode == "en-US" ? ValidationHelper.GetString(parameters[0], "") : ValidationHelper.GetString(parameters[1], "");
    }

    /// <summary>
    /// Get the current Lucifer-specific culture name
    /// </summary>
    public static string LuciferHeadingWithBreadcrumb(int currentNodeId)
    {
        if (currentNodeId == -1) { return ""; }

        var headingText = "";

        try
        {
            var tree = new TreeProvider();
            var currentDocument = tree.SelectSingleNode(currentNodeId);

            if (currentDocument.Parent.DocumentName != "")
            {
                headingText += currentDocument.Parent.DocumentName.ToUpper() + "/";
            }

            headingText += currentDocument.DocumentName.ToUpper();
            return headingText;
        }
        catch (Exception ex)
        {
            EventLogProvider.LogException("LuciferHeadingMacro", "CurrentDocumentParentFinder", ex);
            return "";
        }
    }

    /// <summary>
    /// Get the current Lucifer-specific culture name
    /// </summary>
    /// <param name="parameters">Parameters of the method</param>
    public static object LuciferHeadingWithBreadcrumb(params object[] parameters)
    {
        switch (parameters.Length)
        {
            case 1:
                return LuciferHeadingWithBreadcrumb(ValidationHelper.GetInteger(parameters[0], -1));
            default:
                throw new NotSupportedException();
        }
    }

    /// <summary>
    /// Get a list of a product's spec sheets. Appropriate for single Product page
    /// </summary>
    public static string LuciferSpecSheetDownloadList(int currentProductNodeId)
    {
        if (currentProductNodeId == -1) { return ""; }

        var sb = new StringBuilder();

        try
        {
            var tree = new TreeProvider();
            var sheetCount = 0;
            var currentProduct = tree.SelectSingleNode(currentProductNodeId);
            const string downloadTemplate = "<a class='link--download' target='_blank' href='{0}' data-trimshape='{2}' data-application='{3}' data-lightsource='{4}' data-construction='{5}' data-regress='{6}' data-fixturetype='{7}' data-flangetype='{8}' data-profile='{9}' data-opmounting='{10}'>{1}</a>";
            const string downloadTemplateWrapper = "<a class='link--download link--expander' data-expands='#spec-sheets-links' href=''>DOWNLOAD SPEC SHEETS</a><div class='expandee' id='spec-sheets-links'>";

            // Build out download string based on current culture
            switch (CMSContext.CurrentUser.PreferredCultureCode)
            {
                case "en-US":

                    var usSpecSheets = new []
                    {
                        new Tuple<string, string>("SpecSheetDom", "DOWNLOAD {0} SPECIFICATION SHEET"),
                        new Tuple<string, string>("SpecSheetDom2Series", "DOWNLOAD {0} 2 SERIES SPECIFICATION SHEET"),
                        new Tuple<string, string>("SpecSheetDomTitle24", "DOWNLOAD {0} TITLE 24 SPECIFICATION SHEET"),
                        new Tuple<string, string>("SpecSheetDom2", "DOWNLOAD {0} WARM-DIM SPECIFICATION SHEET"),
                        new Tuple<string, string>("SpecSheetDomArchive", "DOWNLOAD {0} ARCHIVED SPECIFICATION SHEET"),
                        new Tuple<string, string>("SpecSheetDomMicroFlange", "DOWNLOAD {0} MICRO FLANGE SPECIFICATION SHEET"),
                        new Tuple<string, string>("SpecSheetDomMicroFlangeTransitional", "DOWNLOAD {0} MICRO FLANGE TRANSITIONAL SPECIFICATION SHEET"),
                        new Tuple<string, string>("SpecSheetDomStandartFlange", "DOWNLOAD {0} STANDARD FLANGE SPECIFICATION SHEET"),
                        new Tuple<string, string>("SpecSheetDomStandartFlangeTrans", "DOWNLOAD {0} STANDARD FLANGE TRANSITIONAL SPECIFICATION SHEET"),
                        new Tuple<string, string>("SpecSheetDomTrimpless", "DOWNLOAD {0} TRIMLESS SPECIFICATION SHEET"),
                        new Tuple<string, string>("SpecSheetDomTrimplessTrans", "DOWNLOAD {0} TRIMLESS TRANSITIONAL SPECIFICATION SHEET"),
                        new Tuple<string, string>("SpecSheetDomRemodel", "DOWNLOAD {0} REMODEL SPECIFICATION SHEET"),
                        new Tuple<string, string>("SpecSheetDomRemodelTrimless", "DOWNLOAD {0} TRIMLESS REMODEL SPECIFICATION SHEET"),
                        new Tuple<string, string>("SpecSheetDomRemodelMicroFlange", "DOWNLOAD {0} MICRO FLANGE REMODEL SPECIFICATION SHEET"),
                        new Tuple<string, string>("SpecSheetDomRemodelStandard", "DOWNLOAD {0} STANDARD REMODEL SPECIFICATION SHEET"),
                         new Tuple<string, string>("SpecSheetDomRemodelWarmDim", "DOWNLOAD {0} WARM DIM REMODEL SPECIFICATION SHEET"),
                        new Tuple<string, string>("SpecSheetDomShallow", "DOWNLOAD {0} SHALLOW SPECIFICATION SHEET"),
                        new Tuple<string, string>("SpecSheetDomZeroSightline", "DOWNLOAD {0} ZERO ZIGHTLINE SPECIFICATION SHEET"),
                        new Tuple<string, string>("SpecSheetDomFixed", "DOWNLOAD {0} FIXED SPECIFICATION SHEET"),
                        new Tuple<string, string>("SpecSheetDomAdjustable", "DOWNLOAD {0} ADJUSTABLE SPECIFICATION SHEET"),                       
                        new Tuple<string, string>("SpecSheetDomColorTuning", "DOWNLOAD {0} COLOR TUNING SPECIFICATION SHEET")
                    };

                    foreach (var usSpecSheet in usSpecSheets)
                    {
                        var sheet = currentProduct[usSpecSheet.Item1];
                        if (sheet != null && !String.IsNullOrEmpty(sheet.ToString()))
                        {
							string trimShape = GetProductOptionValue(currentProduct, "TrimShape");
							string application = GetProductOptionValue(currentProduct, "Application");
							string lightSource = GetProductOptionValue(currentProduct, "LightSource");
							string construction = GetProductOptionValue(currentProduct, "Construction");
							string regress = GetProductOptionValue(currentProduct, "Regress");
							string fixtureType = GetProductOptionValue(currentProduct, "FixtureType");
							string flangeType = GetProductOptionValue(currentProduct, "FlangeType");
							string profile = GetProductOptionValue(currentProduct, "Profile");
							string mounting = GetProductOptionValue(currentProduct, "OpMounting");
							sb.Append(String.Format(downloadTemplate, sheet, sheet.ToString().Split('/').Last().Split('.')[0], trimShape, application, lightSource, construction, regress, fixtureType, flangeType, profile, mounting));
                            sheetCount++;                            
                        }
                    }
                    break;

                case "en-GB":

                    var intSpecSheets = new []
                    {
                        new Tuple<string, string>("SpecSheetInt", "DOWNLOAD {0} SPECIFICATION SHEET"),
                        new Tuple<string, string>("SpecSheetInt2Series", "DOWNLOAD {0} 2 SERIES SPECIFICATION SHEET"),
                        new Tuple<string, string>("SpecSheetInt2", "DOWNLOAD {0} WARM-DIM SPECIFICATION SHEET"),
                        new Tuple<string, string>("SpecSheetIntArchive", "DOWNLOAD {0} ARCHIVED SPECIFICATION SHEET"),
                        new Tuple<string, string>("SpecSheetIntMicroFlange", "DOWNLOAD {0} MICRO FLANGE SPECIFICATION SHEET"),
                        new Tuple<string, string>("SpecSheetIntMicroFlangeTransitional", "DOWNLOAD {0} MICRO FLANGE TRANSITIONAL SPECIFICATION SHEET"),
                        new Tuple<string, string>("SpecSheetIntStandartFlange", "DOWNLOAD {0} STANDARD FLANGE SPECIFICATION SHEET"),
                        new Tuple<string, string>("SpecSheetIntStandartFlangeTrans", "DOWNLOAD {0} STANDARD FLANGE TRANSITIONAL SPECIFICATION SHEET"),
                        new Tuple<string, string>("SpecSheetIntTrimless", "DOWNLOAD {0} TRIMLESS SPECIFICATION SHEET"),
                        new Tuple<string, string>("SpecSheetIntTrimlessTrans", "DOWNLOAD {0} TRIMLESS TRANSITIONAL SPECIFICATION SHEET"),
                        new Tuple<string, string>("SpecSheetIntShallow", "DOWNLOAD {0} SHALLOW SPECIFICATION SHEET"),
                         new Tuple<string, string>("SpecSheetIntZeroSightline", "DOWNLOAD {0} ZERO SIGHTLINE SPECIFICATION SHEET"),
                          new Tuple<string, string>("SpecSheetIntAdjustable", "DOWNLOAD {0} ADJUSTABLE SPECIFICATION SHEET"),
                           new Tuple<string, string>("SpecSheetIntFixed", "DOWNLOAD {0} FIXED SPECIFICATION SHEET"),
                        new Tuple<string, string>("SpecSheetIntColorTuning", "DOWNLOAD {0} COLOR TUNING SPECIFICATION SHEET")
                    };

                    foreach (var intSpecSheet in intSpecSheets)
                    {
                        var sheet = currentProduct[intSpecSheet.Item1];
                        if (sheet != null && !String.IsNullOrEmpty(sheet.ToString()))
                        {
							string trimShape = GetProductOptionValue(currentProduct, "TrimShape");
							string application = GetProductOptionValue(currentProduct, "Application");
							string lightSource = GetProductOptionValue(currentProduct, "LightSource");
							string construction = GetProductOptionValue(currentProduct, "Construction");
							string regress = GetProductOptionValue(currentProduct, "Regress");
							string fixtureType = GetProductOptionValue(currentProduct, "FixtureType");
							string flangeType = GetProductOptionValue(currentProduct, "FlangeType");
							string profile = GetProductOptionValue(currentProduct, "Profile");
							string mounting = GetProductOptionValue(currentProduct, "OpMounting");
							sb.Append(String.Format(downloadTemplate, sheet, sheet.ToString().Split('/').Last().Split('.')[0], trimShape, application, lightSource, construction, regress, fixtureType, flangeType, profile, mounting));
                            sheetCount++;
                        }
                    }
                    break;
            }

            if (sheetCount == 0)
            {
                //sb.Append("NO SPEC SHEET AVAILABLE");
            }
            if (sheetCount >= 1)
            {
                sb.Replace("class='link--download'", "class=''");
                //sb.Insert(0, downloadTemplateWrapper);
                //sb.Append("</div>");
            }

            return sb.ToString();
        }
        catch (Exception ex)
        {
            EventLogProvider.LogException("LuciferSpecSheetDownloadListMacro", "Parse this product's properties", ex);
            return "";
        }
    }

	protected static string GetProductOptionValue(TreeNode product, string category)
	{
		string option = string.Empty;
		if (product[category] != null)
		{
			option = product[category].ToString();
		}
		return option;
	}


    /// <summary>
    /// Get a list of a product's spec sheets. Appropriate for single Product page
    /// </summary>
    /// <param name="parameters">Parameters of the method</param>
    public static object LuciferSpecSheetDownloadList(params object[] parameters)
    {
        switch (parameters.Length)
        {
            case 1:
                return LuciferSpecSheetDownloadList(ValidationHelper.GetInteger(parameters[0], -1));
            default:
                throw new NotSupportedException();
        }
    }
    /// <summary>
    /// Get a list of a product's guides. Appropriate for single Product page
    /// </summary>
    public static string LuciferGuidesDownloadList(Guid currentProductNodeGUID, int currentProductNodeId, bool isTech)
    {
        if (currentProductNodeGUID == null || currentProductNodeGUID == Guid.Empty) { return ""; }

        var sb = new StringBuilder();

        try
        {

            // Create instance of provider
            var provider = new TreeProvider();

            // Prepare parameters
            var siteName = "LuciferLighting";
            var aliasPath = isTech ? "/Resources/Tech-Guides/%" : "/Resources/Photometry/%";
            var cultureCode = "en-us";
            var combineWithDefaultCulture = false;
            var classNames = isTech ? "Lucifer.TechGuide" : "Lucifer.Photometry";
            TreeProvider tree = new TreeProvider();
            string relationName = isTech ? "HasTechGuide" : "HasPhotometryDocument";
            string currentCulture = CMSContext.CurrentUser.PreferredCultureCode;
            string where = string.Format("(ExcludeFromCulture NOT LIKE '%{0}%' OR ExcludeFromCulture IS NULL OR ExcludeFromCulture = '')", currentCulture);
			var currentProduct = tree.SelectSingleNode(currentProductNodeId);
			// Get documents
			var docs = DocumentHelper.GetDocuments(siteName, aliasPath, cultureCode, combineWithDefaultCulture, classNames, where, "", 9, true, currentProductNodeGUID, relationName, true, 10, null, tree);
            List<string> links = new List<string>();
			if (currentProductNodeGUID == new Guid("797de018-8c62-451e-9bf8-9af99d2a1a09"))
			{
				string test = "1";
			}
            if(docs!=null)
            foreach (var doc in docs)
            {
				string trimShape = GetProductOptionValue(currentProduct, "TrimShape");
				string application = GetProductOptionValue(currentProduct, "Application");
				string lightSource = GetProductOptionValue(currentProduct, "LightSource");
				string construction = GetProductOptionValue(currentProduct, "Construction");
				string regress = GetProductOptionValue(currentProduct, "Regress");
				string fixtureType = GetProductOptionValue(currentProduct, "FixtureType");
				string flangeType = GetProductOptionValue(currentProduct, "FlangeType");
				string mounting = GetProductOptionValue(currentProduct, "OpMounting");
					string link = string.Format("<a target=\"_blank\" href=\"{0}\" data-trimshape='{2}' data-application='{3}' data-lightsource='{4}' data-construction='{5}' data-regress='{6}' data-fixturetype='{7}' data-flangetype='{8}' data-opmounting='{9}'>{1}</a>", doc["ResourceAsset"], doc["ResourceAsset"].ToString().Split('/').Last().Split('.')[0], trimShape, application, lightSource, construction, regress, fixtureType, flangeType, mounting);
                if (!links.Contains(link))
                {
                    links.Add(link);
                    sb.Append(link);
                }
            }

            

            return sb.ToString();
        }
        catch (Exception ex)
        {
            EventLogProvider.LogException("LuciferGuidesDownloadListMacro", "Parse this product's properties", ex);
            return "";
        }
    }
    /// <summary>
    /// Get a list of a product's spec sheets. Appropriate for single Product page
    /// </summary>
    /// <param name="parameters">Parameters of the method</param>
    public static object LuciferGuidesDownloadList(params object[] parameters)
    {
        switch (parameters.Length)
        {
            case 1:
                return LuciferGuidesDownloadList(ValidationHelper.GetGuid(parameters[0], Guid.Empty),true);
            case 2:
                return LuciferGuidesDownloadList(ValidationHelper.GetGuid(parameters[0], Guid.Empty), ValidationHelper.GetBoolean(parameters[1], true));
			case 3:
				return LuciferGuidesDownloadList(ValidationHelper.GetGuid(parameters[0], Guid.Empty), ValidationHelper.GetInteger(parameters[1], 0), ValidationHelper.GetBoolean(parameters[2], true));
			default:
                throw new NotSupportedException();
        }
    }
    public static void RegisterMethods()
    {
        MacroMethod luciferCultureString = new MacroMethod("LuciferCultureString", LuciferCultureString)
        {
            Comment = "Get the current Lucifer-specific culture name",
            Type = typeof(string),
            AllowedTypes = new List<Type>() { typeof(string) },
            MinimumParameters = 1
        };
        luciferCultureString.AddParameter("allCaps", typeof(bool), "Return string in all-caps?");
        MacroMethods.RegisterMethod(luciferCultureString);


        MacroMethod luciferSelectDomOrIntCulture = new MacroMethod("LuciferSelectDomOrIntCulture", LuciferSelectDomOrIntCulture)
        {
            Comment = "Returns the first provided value for DOM users, else returns the second value for INT users",
            Type = typeof(string),
            AllowedTypes = new List<Type>() { typeof(string) },
            MinimumParameters = 2
        };
        luciferSelectDomOrIntCulture.AddParameter("domValue", typeof(string), "Value for Domestic users");
        luciferSelectDomOrIntCulture.AddParameter("intValue", typeof(string), "Value for International users");
        MacroMethods.RegisterMethod(luciferSelectDomOrIntCulture);
 

        MacroMethod luciferHeadingWithBreadcrumb = new MacroMethod("LuciferHeadingWithBreadcrumb", LuciferHeadingWithBreadcrumb)
        {
            Comment = "Get the current Lucifer-specific culture name",
            Type = typeof(string),
            AllowedTypes = new List<Type>() { typeof(string) },
            MinimumParameters = 1
        };
        luciferHeadingWithBreadcrumb.AddParameter("currentNodeId", typeof(int), "Current Document NodeID");
        MacroMethods.RegisterMethod(luciferHeadingWithBreadcrumb);

        MacroMethod luciferSpecSheetDownloadList = new MacroMethod("LuciferSpecSheetDownloadList", LuciferSpecSheetDownloadList)
        {
            Comment = "Get a list of a product's spec sheets. Appropriate for single Product page",
            Type = typeof(string),
            AllowedTypes = new List<Type>() { typeof(string) },
            MinimumParameters = 1
        };
        luciferSpecSheetDownloadList.AddParameter("currentProductNodeId", typeof(int), "Current Product NodeID");

        MacroMethods.RegisterMethod(luciferSpecSheetDownloadList);
        MacroMethod luciferGuidesDownloadList = new MacroMethod("LuciferGuidesDownloadList", LuciferGuidesDownloadList)
        {
            Comment = "Get a list of a product's spec sheets. Appropriate for single Product page",
            Type = typeof(string),
            AllowedTypes = new List<Type>() { typeof(string) },
            MinimumParameters = 2
        };
        luciferGuidesDownloadList.AddParameter("currentProductNodeGUID", typeof(Guid), "Current Product NodeID");
        luciferGuidesDownloadList.AddParameter("isTEch", typeof(bool), "Is Tech");
        MacroMethods.RegisterMethod(luciferGuidesDownloadList);
    }
}