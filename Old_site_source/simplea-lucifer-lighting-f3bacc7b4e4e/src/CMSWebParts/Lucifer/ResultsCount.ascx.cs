using System;
using System.Activities.Statements;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web.DynamicData;
using System.Web.UI.WebControls;
using CMS.Controls;
using CMS.EventLog;
using CMS.GlobalHelper;
using CMS.PortalControls;

public partial class CMSWebParts_Lucifer_ResultsCount : CMSAbstractWebPart
{
    private CMSBaseDataSource _dataSourceControl;

    #region "Public properties"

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

    /// <summary>
    /// Gets or sets name of a singular result item. Defaults to 'RESULT'
    /// </summary>
    public string DataResultLabelSingle
    {
        get
        {
            return ValidationHelper.GetString(GetValue("DataResultLabelSingle"), "RESULT");
        }
        set
        {
            SetValue("DataResultLabelSingle", value);
        }
    }

    /// <summary>
    /// Gets or sets name of a singular result item. Defaults to 'RESULT'
    /// </summary>
    public string DataResultLabelMany
    {
        get
        {
            return ValidationHelper.GetString(GetValue("DataResultLabelMany"), "RESULTS");
        }
        set
        {
            SetValue("DataResultLabelMany", value);
        }
    }

    #endregion

    /// <summary>
    /// Content loaded event handler.
    /// </summary>
    public override void OnContentLoaded()
    {
        base.OnContentLoaded();
        SetupControl();
    }


    /// <summary>
    /// Initializes the control properties.
    /// </summary>
    protected void SetupControl()
    {
        if (StopProcessing)
        {
            // Do nothing
            return;
        }

        try
        {
            _dataSourceControl = CMSControlsHelper.GetFilter(DataSourceName) as CMSBaseDataSource;

            if (_dataSourceControl == null)
            {
                throw new Exception("No data source set.");    
            }
            else
            {
                _dataSourceControl.OnFilterChanged += dataSourceControl_OnFilterChanged;
            }
        }
        catch (Exception ex)
        {
            EventLogProvider.LogException("LuciferResultsCountWebPart", "GetDataSourceCount", ex);
        }
    }

    protected void dataSourceControl_OnFilterChanged()
    {
        var dsc = _dataSourceControl;
        var dv = dsc.DataSource as DataView;

        if (dv != null)
        {
            ResultLabel.Text = dv.Count == 1 ? DataResultLabelSingle : DataResultLabelMany;
            ResultLabel.Text += " FOUND";
            ResultsCount.Text = dv.Count.ToString();
        }
        else if (dsc.TotalRecords != 0)
        {
            ResultLabel.Text = dsc.TotalRecords == 1 ? DataResultLabelSingle : DataResultLabelMany;
            ResultLabel.Text += " FOUND";
            ResultsCount.Text = dsc.TotalRecords.ToString();
        }
        else
        {
            ResultLabel.Text = "";
            ResultsCount.Text = "";
        }
    }
}