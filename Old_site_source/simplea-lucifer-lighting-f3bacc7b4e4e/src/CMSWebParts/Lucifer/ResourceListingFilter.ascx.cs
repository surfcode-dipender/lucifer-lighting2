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

public partial class CMSWebParts_Lucifer_ResourceListingFilter : ListingFilterBase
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
    }

    /// <summary>
    /// Completely hides filter sets that don't apply to a specifically-selected product type
    /// </summary>
    public void ResolveFilterVisibility()
    {
        _selectedApplications = new List<string>();  ApplicationCbl.Items.Cast<ListItem>().Where(li => li.Selected).Select(li => li.Value).ToList();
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
        _filterList.Add(new FilterSet("LightingApplication", table, ApplicationCbl, "all"));
        _filterList.Add(new FilterSet("ProductType", table, ProductCbl, "all"));
        _filterList.Add(new FilterSet("ApertureFamilyDom", table, ApertureFamilyDomCbl, "dom"));
        _filterList.Add(new FilterSet("ApertureFamilyInt", table, ApertureFamilyIntCbl, "int"));
        _filterList.Add(new FilterSet("SurfaceMountType", table, SurfaceMountCbl, "all"));
        _filterList.Add(new FilterSet("PathwayOptions", table, PathwayOptionsCbl, "all"));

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
}