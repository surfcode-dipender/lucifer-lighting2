using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CMS.CMSHelper;
using CMS.Controls;
using CMS.EventLog;
using CMS.GlobalHelper;
using CMS.SettingsProvider;
using CMS.SiteProvider;

namespace LuciferLighting
{
    public abstract class ListingFilterBase : CMSAbstractDataFilterControl
    {
        #region Properties

        protected List<FilterSet> _filterList = new List<FilterSet>();
        protected bool _isInitialized = false;
        protected List<string> _notedFilters = new List<string>();
        protected Panel _activeFiltersWrapper;
        protected List<string> _selectedApplications;
        protected List<string> _selectedProducts;

        // Indicates whether this filter is being used on the new Products By Category results,
        // which has some filter options disabled (can't change selected product type) compared to the Product Search results.
        protected bool IsProductsByCategoryFilter { get; set; }

        #endregion

        #region Init Methods

        /// <summary>
        /// Loads all filter controls and their options
        /// </summary>
        public void InitializeControls()
        {
            try
            {
                InitializeFilterList();

                _isInitialized = true;

                foreach (var filterSet in _filterList)
                {
                    HideCulturalSpecificFilters(filterSet);
                    RetrieveFilterOptions(filterSet);
                    LoadQueryStringState(filterSet);
                    EnsureRelevantSetsAreOpen(filterSet);
                }

                PreselectFilter();
            }
            catch (Exception ex)
            {
                EventLogProvider.LogException("ResourceListingFilterWebPart", "InitializeControls", ex);
            }
        }

        /// <summary>
        /// Loads all filter controls and their options
        /// </summary>
        public virtual void InitializeFilterList()
        {
            // Inheriting classes must set this explicitly
        }

        /// <summary>
        /// On initial visit to page, reads Alias Path to find filter options and preselects them accordingly
        /// </summary>
        public virtual void PreselectFilter()
        {
            // Allow inheriting classes to define behavior - not all filters will need this
        }

        /// <summary>
        /// Hides filter set if it doesn't belong in the current user's selected culture
        /// </summary>
        public void HideCulturalSpecificFilters(FilterSet set)
        {
            if (set.Culture == "all") return;

            var currentCulture = CMSContext.CurrentUser.PreferredCultureCode;

            if ((set.Culture == "dom") && (currentCulture != "en-US"))
            {
                set.CheckBoxList.Parent.Visible = false;
            }

            if ((set.Culture == "int") && (currentCulture != "en-GB"))
            {
                set.CheckBoxList.Parent.Visible = false;
            }
        }

        /// <summary>
        /// Pulls this set's filter options from a custom table
        /// </summary>
        public void RetrieveFilterOptions(FilterSet filterSet)
        {
            try
            {
                if (String.IsNullOrEmpty(filterSet.FilterOptionsTable))
                {
                    throw new Exception("Must provide name of custom table that contains filter options.");
                }

                if (String.IsNullOrEmpty(filterSet.DoctypeField))
                {
                    throw new Exception("Must provide category of filter options.");
                }

                // Creates a new Custom table item provider
                var tableProvider = new CustomTableItemProvider(CMSContext.CurrentUser);

                // Checks if Custom table exists
                var customTable = DataClassInfoProvider.GetDataClass(filterSet.FilterOptionsTable);

                if (customTable == null)
                {
                    throw new Exception(String.Format("Custom table {0} could not be found", filterSet.FilterOptionsTable));
                }
                string where;
                if (filterSet.FilterOptionsTable != "Lucifer.GalleryFilterOptions")
                {
                    // Prepares the parameters
                    where = String.Format("FilterCategory = N'{0}' AND (Culture = N'{1}' OR Culture IS NULL OR Culture = '') AND (ProductFamilies like '%{2}%')",
                        filterSet.DoctypeField,
                        CMSContext.PreferredCultureCode == "en-GB" ? "int" : "dom",
                        filterSet.ProductFamily);
                }
                else {
                    where = String.Format("FilterCategory = N'{0}' AND (Culture = N'{1}' OR Culture IS NULL OR Culture = '')",
                        filterSet.DoctypeField,
                        CMSContext.PreferredCultureCode == "en-GB" ? "int" : "dom");
                }
                const string columns = "FilterOption, FilterOptionValue, Culture, ItemOrder";

                // Gets the data set according to the parameters
                var dataSet = tableProvider.GetItems(filterSet.FilterOptionsTable, @where, "ItemOrder ASC", -1, columns);

                if (DataHelper.DataSourceIsEmpty(dataSet)) {
                    filterSet.CheckBoxList.Parent.Visible = false;
                    return;
                }

                filterSet.CheckBoxList.RepeatDirection = RepeatDirection.Vertical;
                filterSet.CheckBoxList.RepeatLayout = RepeatLayout.UnorderedList;
                filterSet.CheckBoxList.DataSource = dataSet.Tables[0];
                filterSet.CheckBoxList.DataTextField = "FilterOption";
                filterSet.CheckBoxList.DataValueField = "FilterOptionValue";
                filterSet.CheckBoxList.DataBind();
            }
            catch (Exception ex)
            {
                EventLogProvider.LogException("LuciferFilterSetUserControl", "RetrieveFilterOptions", ex);
            }
        }

        /// <summary>
        /// Pulls this set's filter options from a custom table
        /// </summary>
        public NameValueCollection RetrievePathBasedPrefilters(string section)
        {
            try
            {
                if (String.IsNullOrEmpty(section))
                {
                    throw new Exception("Must provide name of custom table that contains path-based prefilters.");
                }

                // Creates a new Custom table item provider
                var tableProvider = new CustomTableItemProvider(CMSContext.CurrentUser);

                // Checks if Custom table exists
                var customTable = DataClassInfoProvider.GetDataClass("Lucifer.PathBasedPrefilters");

                if (customTable == null)
                {
                    throw new Exception("Custom table 'Lucifer.PathBasedPrefilters' could not be found");
                }

                // Prepares the parameters
                var where = String.Format("Section = N'{0}'", section);
                const string columns = "Path, Value";

                // Gets the data set according to the parameters
                var dataSet = tableProvider.GetItems("Lucifer.PathBasedPrefilters", @where, null, -1, columns);

                var nvc = new NameValueCollection();
                
                if (DataHelper.DataSourceIsEmpty(dataSet))
                {
                    return nvc;
                }

                foreach (DataRow row in dataSet.Tables[0].Rows)
                {
                    nvc[row["Path"].ToString()] = row["Value"].ToString();
                }
                return nvc;
            }
            catch (Exception ex)
            {
                EventLogProvider.LogException("LuciferFilterBase", "RetrievePathBasedPrefilters", ex);
                return new NameValueCollection();
            }
        }

        /// <summary>
        /// Gets the querystring value for the relevant filter set and checks selected options accordingly
        /// </summary>
        public void LoadQueryStringState(FilterSet filterSet)
        {
            // Checkbox selections are passed in querystring
            // Grab these values and configure the filter set accordingly
            if (String.IsNullOrEmpty(Request.QueryString[filterSet.DoctypeField])) return;

            string[] selectedOptions = Request.QueryString[filterSet.DoctypeField].Split(',');
            foreach (var selectedOption in selectedOptions)
            {
                int max = filterSet.CheckBoxList.Items.Count, index;
                if ((int.TryParse(selectedOption, out index)) && (index < max))
                {
                    var option = filterSet.CheckBoxList.Items[index];
                    option.Selected = true;
                }
            }
        }

        /// <summary>
        /// Checks the filter set. If one or more items in set are selected, ensures the set is open
        /// </summary>
        public void EnsureRelevantSetsAreOpen(FilterSet filterSet)
        {
            // Ensure filter set is open if at least one of its options is selected
            var hasSelection = filterSet.CheckBoxList.Items.Cast<ListItem>().Any(item => item.Selected);
            if (hasSelection)
            {
                var ctl = (Panel)filterSet.CheckBoxList.Parent;
                if (ctl.CssClass.IndexOf("open") == -1)
                {
                    ctl.CssClass += " open";
                }
            }
        }

        #endregion

        #region Filter Methods

        /// <summary>
        /// Builds the entire where clause for the dataview based on chosen filter options
        /// </summary>
        public void SetFilter()
        {
            try
            {
                if (!_isInitialized)
                {
                    InitializeControls();
                }

                var where = new StringBuilder();
                where.Append("(");

                // Check each filter set for selections
                foreach (var filterSet in _filterList)
                {
                    if (filterSet.CheckBoxList.SelectedIndex != -1)
                    {
                        // Filter set has one or more options selected; iterate over it and add to where clause
                        where.Append(FilterSetWhereClause(filterSet.DoctypeField, filterSet.CheckBoxList));
                    }
                }

                // Set where condition, after cleaning up improper syntax caused by first AND operator
                var whereClause = Regex.Replace(where.ToString(), @"^\( AND \(", "(");
                WhereCondition = whereClause == "(" ? String.Empty : whereClause;

                // Raise the filter changed event
                RaiseOnFilterChanged();
            }
            catch (Exception ex)
            {
                EventLogProvider.LogException("ResourceListingFilterWebPart", "SetFilter", ex);
            }
        }

        /// <summary>
        /// Builds portion of where clause for this filter set
        /// </summary>
        public virtual string FilterSetWhereClause(string field, CheckBoxList filterSet, string[] onlyFor = null)
        {
            var sb = new StringBuilder();

            // First, append AND statement to support AND logic between filter sets
            sb.Append(" AND (");

            // Next, iterate through each check box in filter set
            // Each selected check box value should be appended to the where 
            for (int i = 0, max = filterSet.Items.Count; i < max; i++)
            {
                if (!filterSet.Items[i].Selected) continue;

                sb.AppendFormat(" OR {0} LIKE('%{1}%')", field, filterSet.Items[i].Value);

                // Add Active Filter Flag if necessary
                if (_notedFilters.Contains(filterSet.Items[i].Text)) continue;

                _activeFiltersWrapper.Controls.Add(new LiteralControl(
                    "<div class='activeFilterIndicator'><span>" + filterSet.Items[i].Text + "</span>"));
                _activeFiltersWrapper.Controls.Add(new LinkButton()
                {
                    PostBackUrl = "javascript:__doPostBack('ActiveFilterFlagDisabler', '" + filterSet.Items[i].Text + "')",
                    OnClientClick = "javascript:__doPostBack('ActiveFilterFlagDisabler', '" + filterSet.Items[i].Text + "')"
                });
                _activeFiltersWrapper.Controls.Add(new LiteralControl("</div>"));
                _notedFilters.Add(filterSet.Items[i].Text);
            }

            // Then, append conclusion to AND statement started above
            sb.Append(")");

            // Finally, clean up improper syntax caused by first OR/AND statement inside any () statement
            var wherePhrase = Regex.Replace(sb.ToString(), @"\( OR ", "(");
            wherePhrase = Regex.Replace(wherePhrase, @"\( AND ", "(");

            return wherePhrase;
        }

        #endregion

        #region User Interaction Methods

        public void RemoveFilter(string filterValue)
        {
            try
            {
                InitializeFilterList();

                // Find the filter option that owns this active filter flag
                foreach (var set in _filterList.Where(set => set.CheckBoxList.Items.FindByText(filterValue) != null))
                {
                    set.CheckBoxList.Items.FindByText(filterValue).Selected = false;


                    // Redirect to this same path with newly-built querystring
                    // Combine new Querystring with existing Querystring, cleaning up empty keys
                    var newQs = new StringBuilder();
                    newQs.AppendFormat("?{0}=", set.DoctypeField);
                    for (int i = 0, max = set.CheckBoxList.Items.Count; i < max; i++)
                    {
                        if (set.CheckBoxList.Items[i].Selected)
                        {
                            newQs.AppendFormat("{0},", i);
                        }
                    }

                    var oldQs = URLHelper.GetQuery(URLHelper.CurrentURL).Replace("%2c", ",");
                    var completeQueryString = MergeNewQueryIntoOld(oldQs, newQs.ToString(0, newQs.Length - 1),
                        set.DoctypeField);

                    Response.Redirect(CMSContext.CurrentAliasPath + completeQueryString);
                }
            }
            catch (ThreadAbortException ex)
            {
                // No need to log
            }
            catch (Exception ex)
            {
                EventLogProvider.LogException("ResourceListingFilterWebPart", "RemoveActiveFilter", ex);
            }
        }

        public void cbl_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                // Verify a CheckBoxList sent this event
                if ((sender as CheckBoxList) == null)
                {
                    return;
                }

                var cbl = (CheckBoxList)sender;

                // Identify the filter set that owns this checkbox
                if (_filterList.Count < 1)
                {
                    InitializeFilterList();
                }

                foreach (var filterSet in _filterList)
                {
                    if (filterSet.CheckBoxList.ID != cbl.ID) continue;

                    // Identified the relevant Filter Set; store selected values in querystring
                    var newQs = new StringBuilder();
                    newQs.AppendFormat("?{0}=", filterSet.DoctypeField);
                    for (int i = 0, max = cbl.Items.Count; i < max; i++)
                    {
                        if (cbl.Items[i].Selected)
                        {
                            newQs.AppendFormat("{0},", i);
                        }
                    }

                    // Combine new Querystring with existing Querystring, cleaning up empty keys
                    var oldQs = URLHelper.GetQuery(URLHelper.CurrentURL).Replace("%2c", ",");
                    var completeQueryString = MergeNewQueryIntoOld(oldQs, newQs.ToString(0, newQs.Length - 1), filterSet.DoctypeField);

                    // Redirect to this same path with newly-built querystring
                    Response.Redirect(CMSContext.CurrentAliasPath + completeQueryString);
                }
            }
            catch (ThreadAbortException ex)
            {
                // No need to log
            }
            catch (Exception ex)
            {
                EventLogProvider.LogException("ResourceListingFilterWebPart", "CheckBoxSelectedIndexChanged", ex);
            }
        }

        #endregion

        #region Utility Methods

        public string MergeNewQueryIntoOld(string oldQs, string newQs, string key)
        {
            try
            {
                if (string.IsNullOrEmpty(oldQs) || string.IsNullOrEmpty(newQs))
                {
                    return oldQs + newQs;
                }
                var combinedQs = oldQs;

                // Grab the new QS values
                var nvc = HttpUtility.ParseQueryString(newQs);

                // Replace at matching key
                var parameterRegex = new Regex(key + "=(?<value>(([0-9]+(,)?)+))");
                foreach (string parameterName in nvc)
                {
                    if (parameterRegex.IsMatch(oldQs))
                    {
                        combinedQs = parameterRegex.Replace(combinedQs,
                            String.Format("{0}={1}",
                                key,
                                String.IsNullOrEmpty(parameterName) ? "" : nvc[parameterName]));
                    }
                    else
                    {
                        combinedQs = oldQs + newQs.Replace("?", "&");
                    }
                }

                // Remove empty query keys
                var emptyRegex = new Regex(String.Format("({0}=&)|((&)?{0}=$)|(&$)", key));
                combinedQs = emptyRegex.Replace(combinedQs, "");

                // Return final querystring (or nothing if all keys have been removed)
                return combinedQs == "?" ? "" : combinedQs;
            }
            catch (Exception ex)
            {
                EventLogProvider.LogException("ResourceListingFilterWebPart", "MergeOldAndNewQuerystrings", ex);
                return "";
            }
        }

        public string GetWhereCondition() {
            SetFilter();
            return WhereCondition;
        }
        
        #endregion
    }

    public class FilterSet
    {
        public string DoctypeField { get; set; }
        public string ProductFamily { get; set; }
        public string FilterOptionsTable { get; set; }
        public CheckBoxList CheckBoxList { get; set; }
        public string Culture { get; set; }
        public string[] OnlyForType { get; set; }
        public bool Visible { get; set; }
        public List<FilterVisibilityDependency> VisibilityDependencies { get; private set; }

        public FilterSet(string doctypeField, string filterOptionsTable, CheckBoxList cbl, string culture, string[] onlyFor = null, string family=null)
        {
            DoctypeField = doctypeField;
            FilterOptionsTable = filterOptionsTable;
            CheckBoxList = cbl;
            Culture = culture;
            OnlyForType = onlyFor;
            ProductFamily = family;
            VisibilityDependencies = FindVisibilityDependencies();
            Visible = true;
        }

        private List<FilterVisibilityDependency> FindVisibilityDependencies()
        {
            try
            {
                // Creates a new Custom table item provider
                var tableProvider = new CustomTableItemProvider(CMSContext.CurrentUser);

                // Checks if Custom table exists
                var customTable = DataClassInfoProvider.GetDataClass("Lucifer.ProductFilterVisibilityDependencies");

                if (customTable == null)
                {
                    throw new Exception("Custom table 'Lucifer.ProductFilterVisibilityDependencies' could not be found");
                }

                // Prepares the parameters
                var where = String.Format("AffectingFilterSet = N'{0}'", DoctypeField);
                const string columns = "AffectingFilterSet, AffectedFilterSet, Effect, AffectingFilterOption, AffectedFilterOption";

                // Gets the data set according to the parameters
                var dataSet = tableProvider.GetItems("Lucifer.ProductFilterVisibilityDependencies", @where, null, -1, columns);

                var dependencies = new List<FilterVisibilityDependency>();

                if (DataHelper.DataSourceIsEmpty(dataSet))
                {
                    return new List<FilterVisibilityDependency>();
                }

                foreach (DataRow row in dataSet.Tables[0].Rows)
                {
                    dependencies.Add(new FilterVisibilityDependency(
                        row["AffectingFilterSet"].ToString(),
                        row["AffectingFilterOption"].ToString(),
                        row["AffectedFilterSet"].ToString(),
                        row["AffectedFilterOption"].ToString(),
                        row["Effect"].ToString()
                    ));
                }

                return dependencies;
            }
            catch (Exception ex)
            {
                EventLogProvider.LogException("LuciferFilterBase", "RetrievePathBasedPrefilters", ex);
                return new List<FilterVisibilityDependency>();
            }
        }
    }

    public class FilterVisibilityDependency
    {
        public string QualifyingSet { get; set; }
        public List<string> QualifyingOptions { get; set; }
        public string AffectedSet { get; set; }
        public List<string> AffectedOptions { get; set; } 
        public FilterDependencyEffect Effect { get; set; }

        public enum FilterDependencyEffect { HideAll, HideSome, SelectSome }

        public FilterVisibilityDependency(string qualifyingSet, string qualifyingOptions, string affectedSet, string affectedOptions, string effect)
        {
            QualifyingSet = qualifyingSet;
            QualifyingOptions = qualifyingOptions.Split('|').ToList();
            AffectedSet = affectedSet;
            AffectedOptions = affectedOptions.Split('|').ToList();
            FilterDependencyEffect parsedEffect;
            Effect = Enum.TryParse(effect, true, out parsedEffect) ? parsedEffect : FilterDependencyEffect.HideAll;
        }
    }

    public class FilterPair
    {
        public string Set { get; set; }
        public string Option { get; set; }

        public FilterPair(string set, string option)
        {
            Set = set;
            Option = option;
        }
    }

    public class OptionsPair
    {
        public string Set { get; set; }
        public IEnumerable<string> Options { get; set; }

        public OptionsPair(string set, IEnumerable<string> options)
        {
            Set = set;
            Options = options;
        }
    }

}