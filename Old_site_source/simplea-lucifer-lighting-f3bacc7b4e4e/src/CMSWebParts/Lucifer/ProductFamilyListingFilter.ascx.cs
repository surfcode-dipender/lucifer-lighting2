using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CMS.CMSHelper;
using CMS.DocumentEngine;
using CMS.EventLog;
using CMS.GlobalHelper;
using LuciferLighting;

public partial class CMSWebParts_Lucifer_ProductFamilyListingFilter : ListingFilterBase
{
    private bool IsInternational;

    /// <summary>
    /// Setup the inner child controls
    /// </summary>
    private void SetupControl()
    {
        // Hide the filter if StopProcessing is enabled
        if (StopProcessing)
        {
            Visible = false;
        }

        if (CMSContext.CurrentAliasPath.IndexOf("products-by-category", StringComparison.OrdinalIgnoreCase) > -1)
        {
            IsProductsByCategoryFilter = true;
        }

        IsInternational = CMSContext.CurrentUser.PreferredCultureCode == "en-GB";

        // Initialize filter controlers
        InitializeControls();
        ResolveFilterVisibility();

		hdActiveCategoryImageFilter.Value = CMSContext.CurrentDocument.GetStringValue("FeaturedImageCategory", "");


		if (IsProductsByCategoryFilter)
            SetupPageTitle();
    }

    private void SetupPageTitle()
    {
        var productCategory = ProductCbl.Items.Cast<ListItem>().FirstOrDefault(li => li.Selected);
        string title;

        if (productCategory == null)
        {
            title = "Products";
        }
        else
        {
            var productCategoryName = productCategory.Text;

            ListItem productFilter = null;
            string productFilterName = null;

            switch (productCategory.Value)
            {
                case "LightStrip":
                    productFilter = LinearConfigCbl.Items.Cast<ListItem>().Count(li => li.Selected) == 1 ? LinearConfigCbl.Items.Cast<ListItem>().First(li => li.Selected) : null;
                    break;

                case "Pathway":
                    productFilter = PathwayOptionsCbl.Items.Cast<ListItem>().Count(li => li.Selected) == 1 ? PathwayOptionsCbl.Items.Cast<ListItem>().First(li => li.Selected) : null;
                    break;

                case "SurfaceMount":
                    productFilter = SurfaceMountCbl.Items.Cast<ListItem>().Count(li => li.Selected) == 1 ? SurfaceMountCbl.Items.Cast<ListItem>().First(li => li.Selected) : null;
                    break;

                case "Puk":
                    productFilter = PukTypeOptionsCbl.Items.Cast<ListItem>().Count(li => li.Selected) == 1 ? PukTypeOptionsCbl.Items.Cast<ListItem>().First(li => li.Selected) : null;
                    break;

                case "Recessed":
                    productFilter = IsInternational ?
                        (ApertureFamilyIntCbl.Items.Cast<ListItem>().Count(li => li.Selected) == 1 ? ApertureFamilyIntCbl.Items.Cast<ListItem>().First(li => li.Selected) : null) :
                        (ApertureFamilyDomCbl.Items.Cast<ListItem>().Count(li => li.Selected) == 1 ? ApertureFamilyDomCbl.Items.Cast<ListItem>().First(li => li.Selected) : null);
                    break;
            }

            if (productFilter != null)
                productFilterName = HttpUtility.HtmlEncode(productFilter.Text);


            title = productCategoryName + (productFilterName != null ? " / " + productFilterName : "");
        }

        lPageTitleOverride.Text = string.Format(@"<div id=""page_title_override"" style=""display:none;"" data-page-title=""{0}""></div>", title);
    }

    /// <summary>
    /// Completely hides filter sets that don't apply to a specifically-selected product type
    /// </summary>
    public void ResolveFilterVisibility()
    {
        _selectedApplications = ApplicationCbl.Items.Cast<ListItem>().Where(li => li.Selected).Select(li => li.Value).ToList();
        _selectedProducts = ProductCbl.Items.Cast<ListItem>().Where(li => li.Selected).Select(li => li.Value).ToList();

        // Skip this method if neither ProductType nor LightingApplication has any selections
        if (_selectedApplications.Count <= 0 && _selectedProducts.Count <= 0) { return; }

        // Collect all dependencies for the two relevant filter sets
        var dependencies = _filterList.Where(
            set => (set.DoctypeField == "ProductType" || set.DoctypeField == "LightingApplication"))
            .SelectMany(set => set.VisibilityDependencies)
            .ToList();

        // Find the dependencies whose qualifying set and options are currently selected
        // This will leave us with a list of the dependencies to be resolved - the others can be disregarded
        var relevantDeps = dependencies
            .Where(dep =>
                ((dep.QualifyingSet == "LightingApplication" && dep.QualifyingOptions.Intersect(_selectedApplications).Any())
                ||
                (dep.QualifyingSet == "ProductType" && dep.QualifyingOptions.Intersect(_selectedProducts).Any()))
                )
            .ToList();

        // For all relevant visibility dependencies, there are three possible effects
        // Must apply these in order as follows: SelectSome, HideSome, HideAll
        // Affected sets and options from one effect will be unaffected by subsequest effects
        // This ensures options are hidden if and only if all dependencies agree to hide them

        var affectedFilters = new List<FilterPair>();

        SelectSomeOptions(relevantDeps.Where(dep => dep.Effect == FilterVisibilityDependency.FilterDependencyEffect.SelectSome).ToList(), ref affectedFilters);
        HideSomeOptions(relevantDeps.Where(dep => dep.Effect == FilterVisibilityDependency.FilterDependencyEffect.HideSome).ToList(), ref affectedFilters);
        HideAllOptions(relevantDeps.Where(dep => dep.Effect == FilterVisibilityDependency.FilterDependencyEffect.HideAll).ToList(), affectedFilters);

        if (IsProductsByCategoryFilter)
        {
            ProductTypeFilterSet.Visible = false;
        }
    }

    #region FilterDependencyEffects

    private void SelectSomeOptions(IEnumerable<FilterVisibilityDependency> deps, ref List<FilterPair> affected)
    {
        foreach (var dep in deps)
        {
            // Get affected set
            var affectedSet = _filterList.Cast<FilterSet>().FirstOrDefault(fs => fs.DoctypeField == dep.AffectedSet);
            if (affectedSet == null) continue;

            // Copy nested foreach variable to improve compiler compatibility
            var _dep = dep;

            // Select each option explicitly listed in the dependency configuration
            foreach (var option in affectedSet.CheckBoxList.Items.Cast<ListItem>()
                .Where(option => _dep.AffectedOptions.Contains(option.Value)))
            {
                option.Selected = true;
                var panel = (Panel)affectedSet.CheckBoxList.Parent;
                if (panel.CssClass.IndexOf("open") == -1)
                {
                    panel.CssClass += " open";
                }
                affected.Add(new FilterPair(_dep.AffectedSet, option.Value));
            }
        }
    }

    private void HideSomeOptions(IEnumerable<FilterVisibilityDependency> deps, ref List<FilterPair> affected)
    {
        var optionsToHide = new List<OptionsPair>();

        foreach (var dep in deps)
        {
            var optionsToCollect = deps.Where(o => (o.AffectedSet == dep.AffectedSet) && (optionsToHide.All(p => p.Set != dep.AffectedSet)));
            if (!optionsToCollect.Any()) { continue; }

            var temp = new List<string>();
            temp = optionsToCollect.Aggregate(temp, (current, item) => current.Count == 0
                ? item.AffectedOptions
                : current.Intersect(item.AffectedOptions).ToList());
            optionsToHide.Add(new OptionsPair(dep.AffectedSet, temp));
        }

        foreach (OptionsPair newOption in optionsToHide)
        {
            // Get affected set
            var affectedSet = _filterList.Cast<FilterSet>().FirstOrDefault(fs => fs.DoctypeField == newOption.Set);
            if (affectedSet == null) continue;

            foreach (var option in affectedSet.CheckBoxList.Items.Cast<ListItem>())
            {
                // Skip options not in the optionsToRemove list
                if (!newOption.Options.Contains(option.Value)) { continue; }

                // Skip already affected options
                if (!newOption.Options.Contains(option.Value) || affected.Any(pair => pair.Option == option.Value))
                {
                    continue;
                }

                option.Attributes.CssStyle.Add("display", "none");
                option.Selected = false;
                affected.Add(new FilterPair(newOption.Set, option.Value));
            }
        }
    }

    private void HideAllOptions(IEnumerable<FilterVisibilityDependency> deps, List<FilterPair> affected)
    {
        foreach (var dep in deps)
        {
            // Only apply dependency if no more than its qualifying options are currently selected
            var hasConflict = dep.QualifyingSet == "ProductType"
                ? _selectedProducts.Count > dep.QualifyingOptions.Intersect(_selectedProducts).Count()
                : _selectedApplications.Count > dep.QualifyingOptions.Intersect(_selectedApplications).Count();
            if (hasConflict) { continue; }

            // Skip if already affected in previous filters
            if (affected.Any(pair => (pair.Set == dep.AffectedSet))) { continue; }

            // Get affected set
            var affectedSet = _filterList.Cast<FilterSet>().FirstOrDefault(fs => fs.DoctypeField == dep.AffectedSet);
            if (affectedSet == null) continue;

            // Hide the entire filter set and deselect all its options
            for (int i = 0, max = affectedSet.CheckBoxList.Items.Count; i < max; i++)
            {
                affectedSet.CheckBoxList.Items[i].Selected = false;
            }
            affectedSet.CheckBoxList.Parent.Visible = false;
        }
    }

    #endregion

    /// <summary>
    /// Loads all filter controls and their options
    /// </summary>
    public override void InitializeFilterList()
    {
        const string table = "Lucifer.ProductFilterOptions";
        string familyId = CurrentDocument["ProductFamilyGUID"] == null ? "": CurrentDocument["ProductFamilyGUID"].ToString();
        _filterList.Add(new FilterSet("IsNew", table, NewCbl, "all",null, familyId));
        _filterList.Add(new FilterSet("IsQuickShip", table, QuickShipCbl, "all", null, familyId));
        _filterList.Add(new FilterSet("InteriorExterior", table, LocationCbl, "all", null, familyId));
        _filterList.Add(new FilterSet("LightingApplication", table, LightingApplicationCbl, "all", null, familyId));
        _filterList.Add(new FilterSet("ProductType", table, ProductCbl, "all", null, familyId));
        _filterList.Add(new FilterSet("FixtureDepthDom", table, FixtureDepthDomCbl, "dom", null, familyId));
        _filterList.Add(new FilterSet("FixtureDepthInt", table, FixtureDepthIntCbl, "int", null, familyId));
        _filterList.Add(new FilterSet("TrimShape", table, TrimShapeCbl, "all", null, familyId));
        _filterList.Add(new FilterSet("NumberOfLamps", table, NumberLampsCbl, "all", null, familyId));
        _filterList.Add(new FilterSet("ApertureFamilyDom", table, ApertureFamilyDomCbl, "dom", null, familyId));
        _filterList.Add(new FilterSet("ApertureFamilyInt", table, ApertureFamilyIntCbl, "int", null, familyId));
        _filterList.Add(new FilterSet("Application", table, ApplicationCbl, "all", null, familyId));
        _filterList.Add(new FilterSet("SurfaceMountType", table, SurfaceMountCbl, "all", null, familyId));
        _filterList.Add(new FilterSet("LinearConfig", table, LinearConfigCbl, "all", null, familyId));
        _filterList.Add(new FilterSet("PathwayOptions", table, PathwayOptionsCbl, "all", null, familyId));
        _filterList.Add(new FilterSet("LightSource", table, LightSourceCbl, "all", null, familyId));
        _filterList.Add(new FilterSet("Energy", table, EnergyCbl, "all", null, familyId));
        _filterList.Add(new FilterSet("PukType", table, PukTypeOptionsCbl, "all", null, familyId));
        _filterList.Add(new FilterSet("FixtureType", table, FixtureTypeCbl, "all", null, familyId));
        _filterList.Add(new FilterSet("Regress", table, RegressCbl, "all", null, familyId));
        _filterList.Add(new FilterSet("Profile", table, ProfileCbl, "all", null, familyId));
        _filterList.Add(new FilterSet("FormFactor", table, FormFactorCbl, "all", null, familyId));
        _filterList.Add(new FilterSet("Construction", table, ConstructionOptionsCbl, "all", null, familyId));
		_filterList.Add(new FilterSet("FlangeType", table, FlangeTypeCbl, "all", null, familyId));
		_filterList.Add(new FilterSet("OpMounting", table, MountingCbl, "all", null, familyId));
	}

    public override void PreselectFilter()
    {
        //// Prevent a redirect loop with this check
        //if (URLHelper.GetQuery(URLHelper.CurrentURL) != "") return;

        //string path = CMSContext.CurrentAliasPath;
        //var filterOptionRegex = new Regex(@"/Products/(?<filter>(\w|-)+)");
        //var match = filterOptionRegex.Match(path);

        //if (!match.Success) return;

        //var matchedFilter = match.Groups["filter"].ToString();

        //// If it matches, a filter option has been passed. Match it against known filter path-value pairs
        //var pathMatchesProdType = RetrievePathBasedPrefilters("ProductType");
        //var pathMatchesApplication = RetrievePathBasedPrefilters("LightingApplication");
        //var pathMatchesEnergy = RetrievePathBasedPrefilters("Energy");

        //if (!String.IsNullOrEmpty(pathMatchesProdType[matchedFilter]))
        //{
        //    var item = ProductCbl.Items.FindByValue(pathMatchesProdType[matchedFilter]);
        //    item.Selected = true;

        //    // Identified the relevant Filter Set; store selected values in querystring
        //    // Mod=1 ensures that the user can deselect the default filter config at this path
        //    var newQs = new StringBuilder();
        //    newQs.AppendFormat("?Mod=1&{0}=", "ProductType");
        //    for (int i = 0, max = ProductCbl.Items.Count; i < max; i++)
        //    {
        //        if (ProductCbl.Items[i].Selected)
        //        {
        //            newQs.AppendFormat("{0},", i);
        //        }
        //    }

        //    // Combine new Querystring with existing Querystring, cleaning up empty keys
        //    var oldQs = URLHelper.GetQuery(URLHelper.CurrentURL).Replace("%2c", ",");
        //    var completeQueryString = MergeNewQueryIntoOld(oldQs, newQs.ToString(0, newQs.Length - 1), "ProductType");

        //    // Redirect to this same path with newly-built querystring
        //    Response.Redirect(CMSContext.CurrentAliasPath + completeQueryString, false);
        //}

        //if (!String.IsNullOrEmpty(pathMatchesApplication[matchedFilter]))
        //{
        //    var item = ApplicationCbl.Items.FindByValue(pathMatchesApplication[matchedFilter]);
        //    item.Selected = true;

        //    // Identified the relevant Filter Set; store selected values in querystring
        //    // Mod=1 ensures that the user can deselect the default filter config at this path
        //    var newQs = new StringBuilder();
        //    newQs.AppendFormat("?Mod=1&{0}=", "LightingApplication");
        //    for (int i = 0, max = ApplicationCbl.Items.Count; i < max; i++)
        //    {
        //        if (ApplicationCbl.Items[i].Selected)
        //        {
        //            newQs.AppendFormat("{0},", i);
        //        }
        //    }

        //    // Combine new Querystring with existing Querystring, cleaning up empty keys
        //    var oldQs = URLHelper.GetQuery(URLHelper.CurrentURL).Replace("%2c", ",");
        //    var completeQueryString = MergeNewQueryIntoOld(oldQs, newQs.ToString(0, newQs.Length - 1), "LightingApplication");

        //    // Redirect to this same path with newly-built querystring
        //    Response.Redirect(CMSContext.CurrentAliasPath + completeQueryString, false);
        //}



        //if (!String.IsNullOrEmpty(pathMatchesEnergy[matchedFilter]))
        //{
        //    var item = EnergyCbl.Items.FindByValue(pathMatchesEnergy[matchedFilter]);
        //    item.Selected = true;

        //    // Identified the relevant Filter Set; store selected values in querystring
        //    // Mod=1 ensures that the user can deselect the default filter config at this path
        //    var newQs = new StringBuilder();
        //    newQs.AppendFormat("?Mod=1&{0}=", "Energy");
        //    for (int i = 0, max = EnergyCbl.Items.Count; i < max; i++)
        //    {
        //        if (EnergyCbl.Items[i].Selected)
        //        {
        //            newQs.AppendFormat("{0},", i);
        //        }
        //    }

        //    // Combine new Querystring with existing Querystring, cleaning up empty keys
        //    var oldQs = URLHelper.GetQuery(URLHelper.CurrentURL).Replace("%2c", ",");
        //    var completeQueryString = MergeNewQueryIntoOld(oldQs, newQs.ToString(0, newQs.Length - 1), "Energy");

        //    // Redirect to this same path with newly-built querystring
        //    Response.Redirect(CMSContext.CurrentAliasPath + completeQueryString, false);
        //}
    }

    public override string FilterSetWhereClause(string field, CheckBoxList filterSet, string[] onlyFor = null)
    {
        var sb = new StringBuilder();

        // First, append AND statement to support AND logic between filter sets
        sb.Append(" AND (");

        // If onlyFor has value, add extra syntax to only apply filter restriction to applicable product types
        if (onlyFor != null)
        {
            sb.Append("((");

            foreach (var specificField in onlyFor)
            {
                sb.AppendFormat(" OR ProductType = '{0}'", specificField);
            }

            sb.Append(") AND (");
        }

        // Next, iterate through each check box in filter set
        // Each selected check box value should be appended to the where 
        for (int i = 0, max = filterSet.Items.Count; i < max; i++)
        {
            if (!filterSet.Items[i].Selected) continue;

            sb.AppendFormat(" OR {0} LIKE('%{1}%')", field, filterSet.Items[i].Value);

            // Check for secondary product types too
            if (field == "ProductType")
            {
                if (IsProductsByCategoryFilter)
                {
                    // we do not display product type filter on the products-by-category results page
                    continue;
                }
                sb.AppendFormat(" OR {0} LIKE('%{1}%')", "SecondProductType", filterSet.Items[i].Value);
            }

            // Add Active Filter Flag if necessary
            if (_notedFilters.Contains(filterSet.Items[i].Text)) continue;

            ActiveFiltersWrapper.Controls.Add(new LiteralControl(
                "<div class='activeFilterIndicator'><span>" + filterSet.Items[i].Text + "</span>"));
            ActiveFiltersWrapper.Controls.Add(new LinkButton()
            {
                PostBackUrl = "javascript:__doPostBack('ActiveFilterFlagDisabler', '" + filterSet.Items[i].Text + "')",
                OnClientClick = "javascript:__doPostBack('ActiveFilterFlagDisabler', '" + filterSet.Items[i].Text + "')"
            });
            ActiveFiltersWrapper.Controls.Add(new LiteralControl("</div>"));
            _notedFilters.Add(filterSet.Items[i].Text);
        }

        // If onlyFor has value, add extra syntax to only apply filter restriction to applicable product types
        if (onlyFor != null)
        {
            sb.Append(")) OR (");

            foreach (var specificField in onlyFor)
            {
                sb.AppendFormat(" AND ProductType != '{0}'", specificField);
            }

            sb.Append(")");
        }

        // Then, append conclusion to AND statement started above
        sb.Append(")");

        // Finally, clean up improper syntax caused by first OR/AND statement inside any () statement
        var wherePhrase = Regex.Replace(sb.ToString(), @"\( OR ", "(");
        wherePhrase = Regex.Replace(wherePhrase, @"\( AND ", "(");

        return wherePhrase;
    }

    #region StandardKenticoEventMethods

    /// <summary>
    /// Init event handler
    /// </summary>
    protected override void OnInit(EventArgs e)
    {
        // Create child controls
        SetupControl();
        base.OnInit(e);
    }


    /// <summary>
    /// PreRender event handler
    /// </summary>
    protected override void OnPreRender(EventArgs e)
    {
        // Dismiss filter if necessary
        if ((Request.Form["__EVENTTARGET"] == "ActiveFilterFlagDisabler") && (Request.Form["__EVENTARGUMENT"].Trim() != ""))
        {
            RemoveFilter(Request.Form["__EVENTARGUMENT"].Trim());
        }

        // Apply the filter to the displayed data
        SetFilter();
        base.OnPreRender(e);
    }

	#endregion

	//protected void lbDownload_Click(object sender, EventArgs e)
	//{
	//	phNoDownloads.Visible = false;

	//	// Get Spec sheets
	//	var tree = new TreeProvider();
	//	var sheetCount = 0;
	//	var currentProductFamily = tree.SelectSingleNode(CMSContext.CurrentDocument.NodeID);

	//	// Create where clauses
	//	SetFilter();

	//	//EventLogInfo newEvent = new EventLogInfo();

	//	//newEvent.EventType = "I";
	//	//newEvent.EventDescription = WhereCondition;
	//	//newEvent.EventCode = "ProductFamilyFilterDownload";
	//	//newEvent.EventTime = DateTime.Now;
	//	//newEvent.Source = "Product Family Filter";

	//	//newEvent.SiteID = CMSContext.CurrentSiteID;
	//	//EventLogProvider eventLog = new EventLogProvider();
	//	//eventLog.LogEvent(newEvent);
	//	var docTypes = "Lucifer.ProductLightStrip;Lucifer.ProductPathway;Lucifer.ProductPuk;Lucifer.ProductRecessed;Lucifer.ProductSurface;Lucifer.Product";
	//	var products = tree.SelectNodes(CMSContext.CurrentSiteName, CMSContext.CurrentDocument.NodeAliasPath + "/%", CMSContext.CurrentUser.PreferredCultureCode, false, docTypes, WhereCondition, null, -1, true);

	//	if (products == null || products.Count() == 0)
	//	{
	//		phNoDownloads.Visible = true;
	//		return;
	//	}

	//	//EventLogInfo newEvent = new EventLogInfo();

	//	//newEvent.EventType = "I";
	//	//newEvent.EventDescription = "Number of products returned: " + products.Count().ToString();
	//	//newEvent.EventCode = "ProductFamilyFilterDownload";
	//	//newEvent.EventTime = DateTime.Now;
	//	//newEvent.Source = "Product Family Filter";

	//	//newEvent.SiteID = CMSContext.CurrentSiteID;
	//	//EventLogProvider eventLog = new EventLogProvider();
	//	//eventLog.LogEvent(newEvent);

	//	List<string> specSheetPaths = new List<string>();

	//	if (cbSpecSheetFilter.Checked)
	//	{
	//		foreach (CMS.DocumentEngine.TreeNode product in products)
	//		{
	//			switch (CMSContext.CurrentUser.PreferredCultureCode)
	//			{
	//				case "en-US":

	//					var usSpecSheets = new[]
	//					{
	//						new Tuple<string, string>("SpecSheetDom", "DOWNLOAD {0} SPECIFICATION SHEET"),
	//						new Tuple<string, string>("SpecSheetDom2Series", "DOWNLOAD {0} 2 SERIES SPECIFICATION SHEET"),
	//						new Tuple<string, string>("SpecSheetDomTitle24", "DOWNLOAD {0} TITLE 24 SPECIFICATION SHEET"),
	//						new Tuple<string, string>("SpecSheetDom2", "DOWNLOAD {0} WARM-DIM SPECIFICATION SHEET"),
	//						new Tuple<string, string>("SpecSheetDomArchive", "DOWNLOAD {0} ARCHIVED SPECIFICATION SHEET"),
	//						new Tuple<string, string>("SpecSheetDomMicroFlange", "DOWNLOAD {0} MICRO FLANGE SPECIFICATION SHEET"),
	//						new Tuple<string, string>("SpecSheetDomMicroFlangeTransitional", "DOWNLOAD {0} MICRO FLANGE TRANSITIONAL SPECIFICATION SHEET"),
	//						new Tuple<string, string>("SpecSheetDomStandartFlange", "DOWNLOAD {0} STANDARD FLANGE SPECIFICATION SHEET"),
	//						new Tuple<string, string>("SpecSheetDomStandartFlangeTrans", "DOWNLOAD {0} STANDARD FLANGE TRANSITIONAL SPECIFICATION SHEET"),
	//						new Tuple<string, string>("SpecSheetDomTrimpless", "DOWNLOAD {0} TRIMLESS SPECIFICATION SHEET"),
	//						new Tuple<string, string>("SpecSheetDomTrimplessTrans", "DOWNLOAD {0} TRIMLESS TRANSITIONAL SPECIFICATION SHEET"),
	//						new Tuple<string, string>("SpecSheetDomRemodel", "DOWNLOAD {0} REMODEL SPECIFICATION SHEET"),
	//						new Tuple<string, string>("SpecSheetDomRemodelTrimless", "DOWNLOAD {0} TRIMLESS REMODEL SPECIFICATION SHEET"),
	//						new Tuple<string, string>("SpecSheetDomRemodelMicroFlange", "DOWNLOAD {0} MICRO FLANGE REMODEL SPECIFICATION SHEET"),
	//						new Tuple<string, string>("SpecSheetDomRemodelStandard", "DOWNLOAD {0} STANDARD REMODEL SPECIFICATION SHEET"),
	//						 new Tuple<string, string>("SpecSheetDomRemodelWarmDim", "DOWNLOAD {0} WARM DIM REMODEL SPECIFICATION SHEET"),
	//						new Tuple<string, string>("SpecSheetDomShallow", "DOWNLOAD {0} SHALLOW SPECIFICATION SHEET"),
	//						new Tuple<string, string>("SpecSheetDomZeroSightline", "DOWNLOAD {0} ZERO ZIGHTLINE SPECIFICATION SHEET"),
	//						new Tuple<string, string>("SpecSheetDomFixed", "DOWNLOAD {0} FIXED SPECIFICATION SHEET"),
	//						new Tuple<string, string>("SpecSheetDomAdjustable", "DOWNLOAD {0} ADJUSTABLE SPECIFICATION SHEET"),
	//						new Tuple<string, string>("SpecSheetDomColorTuning", "DOWNLOAD {0} COLOR TUNING SPECIFICATION SHEET")
	//					};

	//					foreach (var usSpecSheet in usSpecSheets)
	//					{
	//						var sheetURL = product[usSpecSheet.Item1];
	//						if (sheetURL != null && !String.IsNullOrEmpty(sheetURL.ToString()))
	//						{
	//							specSheetPaths.Add(sheetURL.ToString());
	//						}
	//					}
	//					break;

	//				case "en-GB":

	//					var intSpecSheets = new[]
	//					{
	//						new Tuple<string, string>("SpecSheetInt", "DOWNLOAD {0} SPECIFICATION SHEET"),
	//						new Tuple<string, string>("SpecSheetInt2Series", "DOWNLOAD {0} 2 SERIES SPECIFICATION SHEET"),
	//						new Tuple<string, string>("SpecSheetInt2", "DOWNLOAD {0} WARM-DIM SPECIFICATION SHEET"),
	//						new Tuple<string, string>("SpecSheetIntArchive", "DOWNLOAD {0} ARCHIVED SPECIFICATION SHEET"),
	//						new Tuple<string, string>("SpecSheetIntMicroFlange", "DOWNLOAD {0} MICRO FLANGE SPECIFICATION SHEET"),
	//						new Tuple<string, string>("SpecSheetIntMicroFlangeTransitional", "DOWNLOAD {0} MICRO FLANGE TRANSITIONAL SPECIFICATION SHEET"),
	//						new Tuple<string, string>("SpecSheetIntStandartFlange", "DOWNLOAD {0} STANDARD FLANGE SPECIFICATION SHEET"),
	//						new Tuple<string, string>("SpecSheetIntStandartFlangeTrans", "DOWNLOAD {0} STANDARD FLANGE TRANSITIONAL SPECIFICATION SHEET"),
	//						new Tuple<string, string>("SpecSheetIntTrimless", "DOWNLOAD {0} TRIMLESS SPECIFICATION SHEET"),
	//						new Tuple<string, string>("SpecSheetIntTrimlessTrans", "DOWNLOAD {0} TRIMLESS TRANSITIONAL SPECIFICATION SHEET"),
	//						new Tuple<string, string>("SpecSheetIntShallow", "DOWNLOAD {0} SHALLOW SPECIFICATION SHEET"),
	//						 new Tuple<string, string>("SpecSheetIntZeroSightline", "DOWNLOAD {0} ZERO SIGHTLINE SPECIFICATION SHEET"),
	//						  new Tuple<string, string>("SpecSheetIntAdjustable", "DOWNLOAD {0} ADJUSTABLE SPECIFICATION SHEET"),
	//						   new Tuple<string, string>("SpecSheetIntFixed", "DOWNLOAD {0} FIXED SPECIFICATION SHEET"),
	//						new Tuple<string, string>("SpecSheetIntColorTuning", "DOWNLOAD {0} COLOR TUNING SPECIFICATION SHEET")
	//					};

	//					foreach (var intSpecSheet in intSpecSheets)
	//					{
	//						var sheetURL = product[intSpecSheet.Item1];
	//						if (sheetURL != null && !String.IsNullOrEmpty(sheetURL.ToString()))
	//						{
	//							specSheetPaths.Add(sheetURL.ToString());
	//						}
	//					}
	//					break;
	//			}
	//		}
	//	}


	//	// Install Guides
	//	List<string> installGuidePaths = new List<string>();
	//	if (cbInstallationFilter.Checked)
	//	{
	//		foreach (CMS.DocumentEngine.TreeNode product in products)
	//		{
	//			var provider = new TreeProvider();

	//			// Prepare parameters
	//			var siteName = "LuciferLighting";
	//			var aliasPath = "/Resources/Tech-Guides/%";
	//			var cultureCode = "en-us";
	//			var combineWithDefaultCulture = false;
	//			var classNames = "Lucifer.TechGuide";
	//			string relationName = "HasTechGuide";
	//			string currentCulture = CMSContext.CurrentUser.PreferredCultureCode;
	//			string where = string.Format("(ExcludeFromCulture NOT LIKE '%{0}%' OR ExcludeFromCulture IS NULL OR ExcludeFromCulture = '')", currentCulture);
	//			// Get documents
	//			var docs = DocumentHelper.GetDocuments(siteName, aliasPath, cultureCode, combineWithDefaultCulture, classNames, where, "", 1, true, product.NodeGUID, relationName, true, 10, null, tree);
	//			if (docs != null)
	//			{
	//				foreach (var doc in docs)
	//				{
	//					if (!installGuidePaths.Contains(doc["ResourceAsset"].ToString()))
	//					{
	//						installGuidePaths.Add(doc["ResourceAsset"].ToString());
	//					}
	//				}
	//			}
	//		}
	//	}


	//	// Photometry
	//	List<string> photometryPaths = new List<string>();
	//	if (cbPhotometryFilter.Checked)
	//	{
	//		foreach (CMS.DocumentEngine.TreeNode product in products)
	//		{
	//			var provider = new TreeProvider();

	//			// Prepare parameters
	//			var siteName = "LuciferLighting";
	//			var aliasPath = "/Resources/Photometry/%";
	//			var cultureCode = "en-us";
	//			var combineWithDefaultCulture = false;
	//			var classNames = "Lucifer.Photometry";
	//			var relationName = "HasPhotometryDocument";
	//			var currentCulture = CMSContext.CurrentUser.PreferredCultureCode;
	//			var where = string.Format("(ExcludeFromCulture NOT LIKE '%{0}%' OR ExcludeFromCulture IS NULL OR ExcludeFromCulture = '')", currentCulture);
	//			// Get documents
	//			var docs = DocumentHelper.GetDocuments(siteName, aliasPath, cultureCode, combineWithDefaultCulture, classNames, where, "", 1, true, product.NodeGUID, relationName, true, 10, null, tree);
	//			List<string> links = new List<string>();
	//			if (docs != null)
	//			{
	//				foreach (var doc in docs)
	//				{
	//					if (!photometryPaths.Contains(doc["ResourceAsset"].ToString()))
	//					{
	//						photometryPaths.Add(doc["ResourceAsset"].ToString());
	//					}
	//				}
	//			}
	//		}
	//	}

	//	//Response.Clear();
	//	//Response.ClearContent();
	//	//Response.ClearHeaders();
	//	//Response.ContentType = "application/zip";
	//	//Response.AddHeader("content-disposition", "attachment;filename=LuciferLightingProductInfo.zip");

	//	//using (var memoryStream = new MemoryStream())
	//	//{
	//	//	using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
	//	//	{
	//	//		// Spec Sheets
	//	//		foreach (var filePath in specSheetPaths)
	//	//		{
	//	//			//EventLogInfo newEvent = new EventLogInfo();

	//	//			//newEvent.EventType = "I";
	//	//			//newEvent.EventDescription = "File: " + filePath;
	//	//			//newEvent.EventCode = "ProductFamilyFilterDownload";
	//	//			//newEvent.EventTime = DateTime.Now;
	//	//			//newEvent.Source = "Product Family Filter";

	//	//			//newEvent.SiteID = CMSContext.CurrentSiteID;
	//	//			//EventLogProvider eventLog = new EventLogProvider();
	//	//			//eventLog.LogEvent(newEvent);

	//	//			var fileString = HttpUtility.UrlDecode(filePath);
	//	//			if (filePath.Contains('?'))
	//	//			{
	//	//				fileString = HttpUtility.UrlDecode(filePath.Remove(filePath.IndexOf('?')));
	//	//			}
	//	//			FileInfo fi = new FileInfo(Server.MapPath(fileString));
	//	//			FileStream fs = File.Open(Server.MapPath(fileString), FileMode.Open, FileAccess.Read);
	//	//			var entry = archive.CreateEntry("Spec Sheets/" + fi.Name, CompressionLevel.Fastest);
	//	//			using (var entryStream = entry.Open())
	//	//			{
	//	//				fs.CopyTo(entryStream);
	//	//			}
	//	//			fs.Close();
	//	//		}

	//	//		// Install Guides
	//	//		foreach (var filePath in installGuidePaths)
	//	//		{
	//	//			//EventLogInfo newEvent = new EventLogInfo();

	//	//			//newEvent.EventType = "I";
	//	//			//newEvent.EventDescription = "File: " + filePath;
	//	//			//newEvent.EventCode = "ProductFamilyFilterDownload";
	//	//			//newEvent.EventTime = DateTime.Now;
	//	//			//newEvent.Source = "Product Family Filter";

	//	//			//newEvent.SiteID = CMSContext.CurrentSiteID;
	//	//			//EventLogProvider eventLog = new EventLogProvider();
	//	//			//eventLog.LogEvent(newEvent);

	//	//			var fileString = HttpUtility.UrlDecode(filePath);
	//	//			if (filePath.Contains('?'))
	//	//			{
	//	//				fileString = HttpUtility.UrlDecode(filePath.Remove(filePath.IndexOf('?')));
	//	//			}
	//	//			FileInfo fi = new FileInfo(Server.MapPath(fileString));
	//	//			FileStream fs = File.Open(Server.MapPath(fileString), FileMode.Open, FileAccess.Read);
	//	//			var entry = archive.CreateEntry("Install Guides/" + fi.Name, CompressionLevel.Fastest);
	//	//			using (var entryStream = entry.Open())
	//	//			{
	//	//				fs.CopyTo(entryStream);
	//	//			}
	//	//			fs.Close();
	//	//		}

	//	//		// Photometry
	//	//		foreach (var filePath in photometryPaths)
	//	//		{
	//	//			//EventLogInfo newEvent = new EventLogInfo();

	//	//			//newEvent.EventType = "I";
	//	//			//newEvent.EventDescription = "File: " + filePath;
	//	//			//newEvent.EventCode = "ProductFamilyFilterDownload";
	//	//			//newEvent.EventTime = DateTime.Now;
	//	//			//newEvent.Source = "Product Family Filter";

	//	//			//newEvent.SiteID = CMSContext.CurrentSiteID;
	//	//			//EventLogProvider eventLog = new EventLogProvider();
	//	//			//eventLog.LogEvent(newEvent);

	//	//			var fileString = HttpUtility.UrlDecode(filePath);
	//	//			if (filePath.Contains('?'))
	//	//			{
	//	//				fileString = HttpUtility.UrlDecode(filePath.Remove(filePath.IndexOf('?')));
	//	//			}
	//	//			FileInfo fi = new FileInfo(Server.MapPath(fileString));
	//	//			FileStream fs = File.Open(Server.MapPath(fileString), FileMode.Open, FileAccess.Read);
	//	//			var entry = archive.CreateEntry("Photometry/" + fi.Name, CompressionLevel.Fastest);
	//	//			using (var entryStream = entry.Open())
	//	//			{
	//	//				fs.CopyTo(entryStream);
	//	//			}
	//	//			fs.Close();
	//	//		}
	//	//	}

	//	//	using (var fileStream = Response.OutputStream)
	//	//	{
	//	//		memoryStream.Seek(0, SeekOrigin.Begin);
	//	//		memoryStream.CopyTo(fileStream);
	//	//		Response.End();
	//	//	}
	//	//}


	//}
}