using CMS.CMSHelper;
using CMS.Controls;
using CMS.DocumentEngine;
using CMS.EventLog;
using CMS.GlobalHelper;
using CMS.PortalControls;
using CMS.SettingsProvider;
using LuciferLighting;
using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;

public partial class CMSWebParts_Lucifer_DownloadProductList : CMSAbstractWebPart
{
    #region "Variables"

    // Base datasource instance
    private CMSBaseDataSource mDataSourceControl = null;
    private ListingFilterBase mFilterControl = null;
    private int _currentPage = 1;
    private PagedDataSource _dataSource = new PagedDataSource();
    private static int pageNumber = 0;

    // Indicates whether control was binded
    //private bool binded = false;
    // BasicRepeter instance
    //private BasicRepeater BasicRepeater = new BasicRepeater();
    // Indicates whether current control was added to the filter collection
    private bool mFilterControlAdded = false;

    #endregion
    #region "Public properties"
    public static Dictionary<string, DownloadSettings> downloadSettings = null;
    /// <summary>
    /// Gets or sets name of source.
    /// </summary>
    public string DataSourceName
    {
        get
        {
            return ValidationHelper.GetString(GetValue("DataSourceName"), "");
        }
        set
        {
            SetValue("DataSourceName", value);
        }
    }

    public int PageSize {
        get {
            return ValidationHelper.GetInteger(GetValue("PageSize"), 9);
        }
        set {
            SetValue("DataSourceName", value);
        }
    }

    private bool LogEvent(string text)
    {
        // Create new event object
        EventLogInfo newEvent = new EventLogInfo();

        // Set the properties
        newEvent.EventType = "I";
        newEvent.EventDescription = text;
        newEvent.EventCode = "LUCIFER";
        newEvent.EventTime = DateTime.Now;
        newEvent.Source = "LUCIFER";
        newEvent.SiteID = CMSContext.CurrentSiteID;

        // Create new instance of event log provider
        EventLogProvider eventLog = new EventLogProvider();

        // Log the event
        eventLog.LogEvent(newEvent);

        return true;
    }
    /// <summary>
    /// Control with data source.
    /// </summary>
    public CMSBaseDataSource DataSourceControl
    {
        get
        {
            // Check if control is empty and load it with the data
            if (mDataSourceControl == null)
            {
                if (!String.IsNullOrEmpty(DataSourceName))
                {
                    mDataSourceControl = CMSControlsHelper.GetFilter(DataSourceName) as CMSBaseDataSource;
                }
            }

            return mDataSourceControl;
        }
        set
        {
            mDataSourceControl = value;
        }
    }
    public ListingFilterBase FilterControl
    {
        get
        {
            if (mFilterControl == null)
            {
                mFilterControl = CMSControlsHelper.GetFilter("ResourceListingFilter") as ListingFilterBase;
            }

            return mFilterControl;
        }
    }




    #endregion
    #region "Methods"

    /// <summary>
    /// On content loaded override.
    /// </summary>
    public override void OnContentLoaded()
    {
        base.OnContentLoaded();
        SetupControl();
    }


    protected override void OnInit(EventArgs e)
    {
        base.OnInit(e);
    }


    /// <summary>
    /// Initializes the control properties.
    /// </summary>
    protected void SetupControl()
    {
        if (StopProcessing)
        {
            //    // Do nothing
        }
        else
        {
            if (DataSourceControl != null&& DataSourceControl.DataSource!=null)
            {


                DataView dataset = (System.Data.DataView)DataSourceControl.DataSource;
                //((System.Data.DataView)dataset).Table.Rows[0]["NodeID"];
                if (downloadSettings == null || downloadSettings.Count == 0)
                {
                    downloadSettings = new Dictionary<string, DownloadSettings>();
                    foreach (DataRow rows in dataset.Table.Rows)
                    {
                        if (!downloadSettings.ContainsKey(rows["NodeID"].ToString()))
                            downloadSettings.Add(rows["NodeID"].ToString(), new DownloadSettings(false, false, false));
                    }
                }
                

                BindData(dataset);

            }
           
        }
        DisableDownloadButton();
    }

    
    /// <summary>
    /// Loads and setups web part.
    /// </summary>
    protected override void OnLoad(EventArgs e)
    {
        if (!IsPostBack)
        {
            if(pageNumber == _currentPage)
            clearAll();
        }
        pageNumber = _currentPage;
        base.OnLoad(e);
        
    }

    /// <summary>
    /// Reload data.
    /// </summary>
    public override void ReloadData()
    {
        SetupControl();
        base.ReloadData();
    }

    public void BindData(DataView ds)
    {
        if (ds != null)
        {
            DataView dw = new DataView(ds.Table);
            string where = FilterControl.GetWhereCondition();

            this.btnDownloadAll.Enabled = !string.IsNullOrEmpty(where.Trim());
            btnDownloadAll.CssClass = string.IsNullOrEmpty(where.Trim()) ? "link--download-disabled" : "link--download";
            bool viewAll = false;
            bool.TryParse(URLHelper.GetUrlParameter(HttpContext.Current.Request.Url.AbsoluteUri, "ViewAll"), out viewAll);
            int.TryParse(URLHelper.GetUrlParameter(HttpContext.Current.Request.Url.AbsoluteUri, "page"), out _currentPage);
            dw.RowFilter = where;
            _dataSource.DataSource = dw;
            _dataSource.AllowPaging = !viewAll;
            _dataSource.PageSize = PageSize;
            if (_currentPage * PageSize > dw.Count) _currentPage = 0;
            _dataSource.CurrentPageIndex = _currentPage > 0 ? _currentPage - 1 : 0;
            rptProducts.DataSource = _dataSource;
            rptProducts.DataBind();
        }
    }


    public string LuciferImageResizer(string imgSrc, string width = "", string height = "", string mode = "crop", string bgcolor = "")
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
    #endregion;

    protected void download_CheckedChanged(object sender, EventArgs e)
    {
        string text = sender.ToString();
        CheckBox chk = (CheckBox)sender;
        string nodeid = ((HiddenField)chk.Parent.FindControl("hiddenId")).Value;
        switch (chk.ID)
        {
            case "chkSpecSheet":
                downloadSettings[nodeid].SpecSheet = chk.Checked;
                break;
            case "chkInstallGuides":
                downloadSettings[nodeid].InstallGuides = chk.Checked;
                break;
            case "chkPhotometry":
                downloadSettings[nodeid].Photometry = chk.Checked;
                break;
        }
        DisableDownloadButton();
    }

    protected void btnDownloadSelected_Click(object sender, EventArgs e)
    {
        List<string> files = new List<string>();
        DataView dw = (DataView)_dataSource.DataSource;
        foreach (DataRow row in dw.ToTable().Rows)
        {
            string nodeID = row["NodeId"].ToString();

            if (downloadSettings.ContainsKey(nodeID) && downloadSettings[nodeID].HaveSelected())
            {
                getDownloadFile(ref files, int.Parse(nodeID), downloadSettings[nodeID].SpecSheet, downloadSettings[nodeID].InstallGuides, downloadSettings[nodeID].Photometry);
            }
        }
        if(files.Count>0)
        FileDownloadHelper.StreamSecureFile(files);
    }  

    protected void btnDownloadAll_Click(object sender, EventArgs e)
    {
        List<string> files = new List<string>();
        DataView dw = (DataView)_dataSource.DataSource;
        foreach (DataRow row in dw.ToTable().Rows)
        {
            string nodeID = row["NodeId"].ToString();
            getDownloadFile(ref files, int.Parse(nodeID), true, false, false);
        }
        if(files.Count>0)
        FileDownloadHelper.StreamSecureFile(files);
    }

    public void getDownloadFile(ref List<string> files, int nodeId, bool spec, bool guides, bool phonometry)
    {
        var tree = new TreeProvider(CMSContext.CurrentUser);
        var thisProduct = tree.SelectSingleNode(nodeId);

        bool cultureIsInt = CMSContext.CurrentUser.PreferredCultureCode == "en-GB";

        /////////SpecSheet//////////
        if (spec)
        {
            files.Add(cultureIsInt ? thisProduct["SpecSheetInt"].ToString() : thisProduct["SpecSheetDom"].ToString());

            if (CMSContext.CurrentUser.PreferredCultureCode == "en-US" && !string.IsNullOrEmpty(thisProduct["SpecSheetDom2"] as string))
            {
                files.Add(thisProduct["SpecSheetDom2"].ToString());
            }

            if (cultureIsInt && !string.IsNullOrEmpty(thisProduct["SpecSheetInt2"] as string))
            {
                files.Add(thisProduct["SpecSheetInt2"].ToString());
            }
        }
        /////////TechGuides/////////
        if (guides)
        {
            var resources = tree.SelectNodes(CMSContext.CurrentSiteName, "/Resources/Tech-Guides/%",
                CMSContext.CurrentUser.PreferredCultureCode, true,
                "Lucifer.TechGuide",
                "(ExcludeFromCulture NOT LIKE '%" + CMSContext.PreferredCultureCode + "%' OR ExcludeFromCulture IS NULL OR ExcludeFromCulture = '')", "", -1, true, thisProduct.NodeGUID, "HasTechGuide", true);

            if (resources != null)
            {
                foreach (var resource in resources)
                {
                    files.Add(resource["ResourceAsset"].ToString());
                }
            }
        }
        ////////////Photometry////////////////
        if (phonometry)
        {
            var resourcesP = tree.SelectNodes(CMSContext.CurrentSiteName, "/Resources/Photometry/%",
CMSContext.CurrentUser.PreferredCultureCode, true,
"Lucifer.Photometry",
"(ExcludeFromCulture NOT LIKE '%" + CMSContext.PreferredCultureCode + "%' OR ExcludeFromCulture IS NULL OR ExcludeFromCulture = '')", "", -1, true, thisProduct.NodeGUID, "HasPhotometryDocument", true);

            if (resourcesP != null)
            {
                foreach (var resource in resourcesP)
                {
                    files.Add(resource["ResourceAsset"].ToString());
                }
            }
        }


    }

    protected void btnClearAll_Click(object sender, EventArgs e)
    {
        clearAll();
    }
    private void clearAll() {
        if (downloadSettings != null)
        {
            foreach (var item in downloadSettings.Values)
            {
                item.ClearSelection();
            }
            if (DataSourceControl != null)
            {
                BindData((DataView)DataSourceControl.DataSource);
            }
        }
        DisableDownloadButton();
    }
    private bool HasSelected()
    {
        if (downloadSettings != null)
        {
            foreach (var item in downloadSettings.Values)
            {
                if (item.HaveSelected()) return true;
            }
        }

        return false;
    }
    private void DisableDownloadButton() {
        bool hasSelected = HasSelected();
        this.btnDownloadSelected.Enabled = hasSelected;
        btnDownloadSelected.CssClass = !hasSelected ? "link--download-disabled" : "link--download";
    }
    public string GetProductFamilyurl(int documentId)
    {
        var document = CMS.CMSHelper.TreeHelper.SelectSingleNode(documentId);
        while (document != null)
        {
            if (document.ClassName.ToLower() == "lucifer.productfamily")
                return document.NodeAliasPath;
            document = document.Parent;
        }
        return "/";
    }
}
public class DownloadSettings
{
    public DownloadSettings(bool specSheet, bool installGuides, bool photometry)
    {
        SpecSheet = specSheet;
        InstallGuides = installGuides;
        Photometry = photometry;
    }
    public bool SpecSheet { get; set; }
    public bool InstallGuides { get; set; }
    public bool Photometry { get; set; }
    public void ClearSelection()
    {
        SpecSheet = false;
        InstallGuides = false;
        Photometry = false;
    }
    public bool HaveSelected() {
        return SpecSheet || InstallGuides || Photometry;
    }

    

}

