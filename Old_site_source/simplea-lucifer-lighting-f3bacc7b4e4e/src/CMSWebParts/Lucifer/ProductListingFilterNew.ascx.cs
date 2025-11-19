using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CMS.CMSHelper;
using CMS.GlobalHelper;
using LuciferLighting;

public partial class CMSWebParts_Lucifer_ProductListingFilter : ListingFilterBase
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

        if (IsProductsByCategoryFilter)
            SetupPageTitle();
    }

    private void SetupPageTitle()
    {
        //var productCategory = ProductCbl.Items.Cast<ListItem>().FirstOrDefault(li => li.Selected);
        //string title;

        //if (productCategory == null)
        //{
        //    title = "Products";
        //}
        //else
        //{
        //    var productCategoryName = productCategory.Text;

        //    ListItem productFilter = null;
        //    string productFilterName = null;

        //    switch (productCategory.Value)
        //    {
        //        case "LightStrip":
        //            productFilter = LinearConfigCbl.Items.Cast<ListItem>().Count(li => li.Selected) == 1 ? LinearConfigCbl.Items.Cast<ListItem>().First(li => li.Selected) : null;
        //            break;

        //        case "Pathway":
        //            productFilter = PathwayOptionsCbl.Items.Cast<ListItem>().Count(li => li.Selected) == 1 ? PathwayOptionsCbl.Items.Cast<ListItem>().First(li => li.Selected) : null;
        //            break;

        //        case "SurfaceMount":
        //            productFilter = SurfaceMountCbl.Items.Cast<ListItem>().Count(li => li.Selected) == 1 ? SurfaceMountCbl.Items.Cast<ListItem>().First(li => li.Selected) : null;
        //            break;

        //        case "Puk":
        //            productFilter = PukTypeOptionsCbl.Items.Cast<ListItem>().Count(li => li.Selected) == 1 ? PukTypeOptionsCbl.Items.Cast<ListItem>().First(li => li.Selected) : null;
        //            break;

        //        case "Recessed":
        //            productFilter = IsInternational ?
        //                (ApertureFamilyIntCbl.Items.Cast<ListItem>().Count(li => li.Selected) == 1 ? ApertureFamilyIntCbl.Items.Cast<ListItem>().First(li => li.Selected) : null) :
        //                (ApertureFamilyDomCbl.Items.Cast<ListItem>().Count(li => li.Selected) == 1 ? ApertureFamilyDomCbl.Items.Cast<ListItem>().First(li => li.Selected) : null);
        //            break;
        //    }

        //    if (productFilter != null)
        //        productFilterName = HttpUtility.HtmlEncode(productFilter.Text);


        //    title = productCategoryName + (productFilterName != null ? " / " + productFilterName : "");
        //}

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
    //public override void InitializeFilterList()
    //{
    //    const string table = "Lucifer.ProductFilterOptions";
    //    _filterList.Add(new FilterSet("IsNew", table, NewCbl, "all"));
    //    _filterList.Add(new FilterSet("IsQuickShip", table, QuickShipCbl, "all"));
    //    _filterList.Add(new FilterSet("InteriorExterior", table, LocationCbl, "all"));
    //    _filterList.Add(new FilterSet("LightingApplication", table, ApplicationCbl, "all"));
    //    _filterList.Add(new FilterSet("ProductType", table, ProductCbl, "all"));
    //    _filterList.Add(new FilterSet("FixtureDepthDom", table, FixtureDepthDomCbl, "dom"));
    //    _filterList.Add(new FilterSet("FixtureDepthInt", table, FixtureDepthIntCbl, "int"));
    //    _filterList.Add(new FilterSet("TrimShape", table, TrimShapeCbl, "all"));
    //    _filterList.Add(new FilterSet("NumberOfLamps", table, NumberLampsCbl, "all"));
    //    _filterList.Add(new FilterSet("ApertureFamilyDom", table, ApertureFamilyDomCbl, "dom"));
    //    _filterList.Add(new FilterSet("ApertureFamilyInt", table, ApertureFamilyIntCbl, "int"));
    //    _filterList.Add(new FilterSet("RecessedType", table, RecessedTypeCbl, "all"));
    //    _filterList.Add(new FilterSet("SurfaceMountType", table, SurfaceMountCbl, "all"));
    //    _filterList.Add(new FilterSet("LinearConfig", table, LinearConfigCbl, "all"));
    //    _filterList.Add(new FilterSet("PathwayOptions", table, PathwayOptionsCbl, "all"));
    //    _filterList.Add(new FilterSet("LightSource", table, LightSourceCbl, "all"));
    //    _filterList.Add(new FilterSet("Energy", table, EnergyCbl, "all"));
    //    _filterList.Add(new FilterSet("PukType", table, PukTypeOptionsCbl, "all"));
    //    _filterList.Add(new FilterSet("Construction", table, ConstructionOptionsCbl, "all"));
    //}

    //public override void PreselectFilter()
    //{
    //    // Prevent a redirect loop with this check
    //    if (URLHelper.GetQuery(URLHelper.CurrentURL) != "") return;

    //    string path = CMSContext.CurrentAliasPath;
    //    var filterOptionRegex = new Regex(@"/Products/(?<filter>(\w|-)+)");
    //    var match = filterOptionRegex.Match(path);

    //    if (!match.Success) return;

    //    var matchedFilter = match.Groups["filter"].ToString();    

    //    // If it matches, a filter option has been passed. Match it against known filter path-value pairs
    //    var pathMatchesProdType = RetrievePathBasedPrefilters("ProductType");
    //    var pathMatchesApplication = RetrievePathBasedPrefilters("LightingApplication");
    //    var pathMatchesEnergy = RetrievePathBasedPrefilters("Energy");

    //    if (!String.IsNullOrEmpty(pathMatchesProdType[matchedFilter]))
    //    {
    //        var item = ProductCbl.Items.FindByValue(pathMatchesProdType[matchedFilter]);
    //        item.Selected = true;

    //        // Identified the relevant Filter Set; store selected values in querystring
    //        // Mod=1 ensures that the user can deselect the default filter config at this path
    //        var newQs = new StringBuilder();
    //        newQs.AppendFormat("?Mod=1&{0}=", "ProductType");
    //        for (int i = 0, max = ProductCbl.Items.Count; i < max; i++)
    //        {
    //            if (ProductCbl.Items[i].Selected)
    //            {
    //                newQs.AppendFormat("{0},", i);
    //            }
    //        }

    //        // Combine new Querystring with existing Querystring, cleaning up empty keys
    //        var oldQs = URLHelper.GetQuery(URLHelper.CurrentURL).Replace("%2c", ",");
    //        var completeQueryString = MergeNewQueryIntoOld(oldQs, newQs.ToString(0, newQs.Length - 1), "ProductType");

    //        // Redirect to this same path with newly-built querystring
    //        Response.Redirect(CMSContext.CurrentAliasPath + completeQueryString, false);
    //    }

    //    if (!String.IsNullOrEmpty(pathMatchesApplication[matchedFilter]))
    //    {
    //        var item = ApplicationCbl.Items.FindByValue(pathMatchesApplication[matchedFilter]);
    //        item.Selected = true;

    //        // Identified the relevant Filter Set; store selected values in querystring
    //        // Mod=1 ensures that the user can deselect the default filter config at this path
    //        var newQs = new StringBuilder();
    //        newQs.AppendFormat("?Mod=1&{0}=", "LightingApplication");
    //        for (int i = 0, max = ApplicationCbl.Items.Count; i < max; i++)
    //        {
    //            if (ApplicationCbl.Items[i].Selected)
    //            {
    //                newQs.AppendFormat("{0},", i);
    //            }
    //        }

    //        // Combine new Querystring with existing Querystring, cleaning up empty keys
    //        var oldQs = URLHelper.GetQuery(URLHelper.CurrentURL).Replace("%2c", ",");
    //        var completeQueryString = MergeNewQueryIntoOld(oldQs, newQs.ToString(0, newQs.Length - 1), "LightingApplication");

    //        // Redirect to this same path with newly-built querystring
    //        Response.Redirect(CMSContext.CurrentAliasPath + completeQueryString, false);
    //    }



    //    if (!String.IsNullOrEmpty(pathMatchesEnergy[matchedFilter]))
    //    {
    //        var item = EnergyCbl.Items.FindByValue(pathMatchesEnergy[matchedFilter]);
    //        item.Selected = true;

    //        // Identified the relevant Filter Set; store selected values in querystring
    //        // Mod=1 ensures that the user can deselect the default filter config at this path
    //        var newQs = new StringBuilder();
    //        newQs.AppendFormat("?Mod=1&{0}=", "Energy");
    //        for (int i = 0, max = EnergyCbl.Items.Count; i < max; i++)
    //        {
    //            if (EnergyCbl.Items[i].Selected)
    //            {
    //                newQs.AppendFormat("{0},", i);
    //            }
    //        }

    //        // Combine new Querystring with existing Querystring, cleaning up empty keys
    //        var oldQs = URLHelper.GetQuery(URLHelper.CurrentURL).Replace("%2c", ",");
    //        var completeQueryString = MergeNewQueryIntoOld(oldQs, newQs.ToString(0, newQs.Length - 1), "Energy");

    //        // Redirect to this same path with newly-built querystring
    //        Response.Redirect(CMSContext.CurrentAliasPath + completeQueryString, false);
    //    }
    //}
    
    public override string FilterSetWhereClause(string field, CheckBoxList filterSet, string[] onlyFor = null)
    {
        var sb = new StringBuilder();
        
        //// First, append AND statement to support AND logic between filter sets
        //sb.Append(" AND (");

        //// If onlyFor has value, add extra syntax to only apply filter restriction to applicable product types
        //if (onlyFor != null)
        //{
        //    sb.Append("((");

        //    foreach (var specificField in onlyFor)
        //    {
        //        sb.AppendFormat(" OR ProductType = '{0}'", specificField);
        //    }

        //    sb.Append(") AND (");
        //}

        //// Next, iterate through each check box in filter set
        //// Each selected check box value should be appended to the where 
        //for (int i = 0, max = filterSet.Items.Count; i < max; i++)
        //{
        //    if (!filterSet.Items[i].Selected) continue;

        //    sb.AppendFormat(" OR {0} LIKE('%{1}%')", field, filterSet.Items[i].Value);

        //    // Check for secondary product types too
        //    if (field == "ProductType")
        //    {
        //        if (IsProductsByCategoryFilter)
        //        {
        //            // we do not display product type filter on the products-by-category results page
        //            continue;
        //        }
        //        sb.AppendFormat(" OR {0} LIKE('%{1}%')", "SecondProductType", filterSet.Items[i].Value);
        //    }

        //    // Add Active Filter Flag if necessary
        //    if (_notedFilters.Contains(filterSet.Items[i].Text)) continue;

        //    ActiveFiltersWrapper.Controls.Add(new LiteralControl(
        //        "<div class='activeFilterIndicator'><span>" + filterSet.Items[i].Text + "</span>"));
        //    ActiveFiltersWrapper.Controls.Add(new LinkButton()
        //    {
        //        PostBackUrl = "javascript:__doPostBack('ActiveFilterFlagDisabler', '" + filterSet.Items[i].Text + "')",
        //        OnClientClick = "javascript:__doPostBack('ActiveFilterFlagDisabler', '" + filterSet.Items[i].Text + "')"
        //    });
        //    ActiveFiltersWrapper.Controls.Add(new LiteralControl("</div>"));
        //    _notedFilters.Add(filterSet.Items[i].Text);
        //}

        //// If onlyFor has value, add extra syntax to only apply filter restriction to applicable product types
        //if (onlyFor != null)
        //{
        //    sb.Append(")) OR (");

        //    foreach (var specificField in onlyFor)
        //    {
        //        sb.AppendFormat(" AND ProductType != '{0}'", specificField);
        //    }

        //    sb.Append(")");
        //}

        //// Then, append conclusion to AND statement started above
        //sb.Append(")");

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
        Panel pnl = new Panel();
        pnl.ID = "QuickShipSet";
        pnl.CssClass = "filter-set";
        CheckBoxList chk = new CheckBoxList();
        chk.ID = "QuickShipCbl";
        chk.SelectedIndexChanged += cbl_SelectedIndexChanged;
        chk.RepeatLayout = RepeatLayout.UnorderedList;
        chk.AutoPostBack = true;
        chk.Add(new FilterSet("IsQuickShip", table, QuickShipCbl, "all"));
        pnl.Controls.Add(chk);
        pnlContent.Controls.Add(pnl);
        /*
         <asp:Panel runat="server" ID="NewFilterSet" CssClass="filter-set">
    <div class="filterCategory ">
        <h5>NEW</h5><div class="expanderBtn"></div>
    </div>
    <div class="filterOptions">
        <asp:CheckBoxList runat="server" ID="NewCbl" AutoPostBack="True" OnSelectedIndexChanged="cbl_SelectedIndexChanged" RepeatLayout="UnorderedList" />
    </div>
</asp:Panel>*/
        // Create child controls
        SetupControl();
        base.OnInit(e);
    }

    private void cbl_SelectedIndexChanged(object sender, EventArgs e)
    {
        throw new NotImplementedException();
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
}