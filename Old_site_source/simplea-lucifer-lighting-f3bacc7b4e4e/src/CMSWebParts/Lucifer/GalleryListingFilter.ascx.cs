using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;
using CMS.CMSHelper;
using CMS.GlobalHelper;
using LuciferLighting;

public partial class CMSWebParts_Lucifer_GalleryListingFilter : ListingFilterBase
{   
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

        // Initialize filter controlers
        InitializeControls();
    }

    /// <summary>
    /// Loads all filter controls and their options
    /// </summary>
    public override void InitializeFilterList()
    {
        _filterList.Add(new FilterSet("InteriorExterior", "Lucifer.GalleryFilterOptions", LocationCbl, "all"));
        _filterList.Add(new FilterSet("ProjectType", "Lucifer.GalleryFilterOptions", ProjectCbl, "all"));
        _filterList.Add(new FilterSet("LightingApplication", "Lucifer.GalleryFilterOptions", ApplicationCbl, "all"));
    }

    public override void PreselectFilter()
    {
        // Prevent a redirect loop with this check
        if (URLHelper.GetQuery(URLHelper.CurrentURL) != "") return;

        string path = CMSContext.CurrentAliasPath;
        var filterOptionRegex = new Regex(@"/Gallery/(?<filter>(\w|-)+)");
        var match = filterOptionRegex.Match(path);

        if (!match.Success) return;
        
        // If it matches, a filter option has been passed. Match it against known filter path-value pairs
        var pathMatchesProjType = RetrievePathBasedPrefilters("ProjectType");
        var pathMatchesApplication = RetrievePathBasedPrefilters("LightingApplication");

        if (!String.IsNullOrEmpty(pathMatchesProjType[match.Groups["filter"].ToString()]))
        {
            var item = ProjectCbl.Items.FindByValue(pathMatchesProjType[match.Groups["filter"].ToString()]);
            item.Selected = true;

            // Identified the relevant Filter Set; store selected values in querystring
            // Mod=1 ensures that the user can deselect the default filter config at this path
            var newQs = new StringBuilder();
            newQs.AppendFormat("?Mod=1&{0}=", "ProjectType");
            for (int i = 0, max = ProjectCbl.Items.Count; i < max; i++)
            {
                if (ProjectCbl.Items[i].Selected)
                {
                    newQs.AppendFormat("{0},", i);
                }
            }

            // Combine new Querystring with existing Querystring, cleaning up empty keys
            var oldQs = URLHelper.GetQuery(URLHelper.CurrentURL).Replace("%2c", ",");
            var completeQueryString = MergeNewQueryIntoOld(oldQs, newQs.ToString(0, newQs.Length - 1), "ProjectType");

            // Redirect to this same path with newly-built querystring
            Response.Redirect(CMSContext.CurrentAliasPath + completeQueryString, false);
        }

        if (!String.IsNullOrEmpty(pathMatchesApplication[match.Groups["filter"].ToString()]))
        {
            var item = ApplicationCbl.Items.FindByValue(pathMatchesApplication[match.Groups["filter"].ToString()]);
            item.Selected = true;

            // Identified the relevant Filter Set; store selected values in querystring
            // Mod=1 ensures that the user can deselect the default filter config at this path
            var newQs = new StringBuilder();
            newQs.AppendFormat("?Mod=1&{0}=", "LightingApplication");
            for (int i = 0, max = ApplicationCbl.Items.Count; i < max; i++)
            {
                if (ApplicationCbl.Items[i].Selected)
                {
                    newQs.AppendFormat("{0},", i);
                }
            }

            // Combine new Querystring with existing Querystring, cleaning up empty keys
            var oldQs = URLHelper.GetQuery(URLHelper.CurrentURL).Replace("%2c", ",");
            var completeQueryString = MergeNewQueryIntoOld(oldQs, newQs.ToString(0, newQs.Length - 1), "LightingApplication");

            // Redirect to this same path with newly-built querystring
            Response.Redirect(CMSContext.CurrentAliasPath + completeQueryString, false);
        }
    }

    public override string FilterSetWhereClause(string field, CheckBoxList filterSet, string[] onlyFor)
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
                sb.AppendFormat(" OR ProjectType = '{0}'", specificField);
            }

            sb.Append(") AND (");
        }

        // Next, iterate through each check box in filter set
        // Each selected check box value should be appended to the where 
        for (int i = 0, max = filterSet.Items.Count; i < max; i++)
        {
            if (!filterSet.Items[i].Selected) continue;

            sb.AppendFormat(" OR {0} LIKE('%{1}%')", field, filterSet.Items[i].Value);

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
                sb.AppendFormat(" AND ProjectType != '{0}'", specificField);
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