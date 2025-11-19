using System;
using System.Data;
using CMS.CMSHelper;
using CMS.Controls;
using CMS.DocumentEngine;
using CMS.EventLog;
using CMS.GlobalHelper;
using CMS.PortalControls;

public partial class CMSWebParts_Lucifer_SpecSheetResultsCount : CMSAbstractWebPart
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
            var actualCount = dv.Count;
            actualCount += GetSecondarySpecSheetCount(dv);
            actualCount += GetTitle24SpecSheetCount(dv);
            ResultLabel.Text = actualCount == 1 ? DataResultLabelSingle : DataResultLabelMany;
            ResultLabel.Text += " FOUND";
            ResultsCount.Text = actualCount.ToString();
        }
        else
        {
            ResultLabel.Text = "";
            ResultsCount.Text = "";
        }
    }

    private int GetSecondarySpecSheetCount(DataView dv)
    {
        // Find all products with at least one alternate spec sheet
        var tp = new TreeProvider();
        var products = tp.SelectNodes(CMSContext.CurrentSiteName,
            "/Products/%",
            CMSContext.PreferredCultureCode,
            false,
            "Lucifer.ProductSurface;Lucifer.ProductRecessed;Lucifer.ProductPuk;Lucifer.ProductPathway;Lucifer.ProductLightStrip",
            "((SpecSheetDom2 IS NOT NULL AND SpecSheetDom2 != '') OR (SpecSheetInt2 IS NOT NULL AND SpecSheetInt2 != ''))",
            "", -1, true, -1, "DocumentGUID");

        // Now for each product with at least one alternate spec sheet, count how many of those are returned by the user's search query
        var count = 0;
        foreach (var product in products)
        {
            dv.RowFilter = String.Format("DocumentGUID = '{0}'", product["DocumentGUID"]);
            if (dv.Count == 1)
            {
                count++;
            }
        }

        // Remember to reset the dataview filter so we return to the user their original query
        dv.RowFilter = "";

        // Return this count so it can be added to the count we have already (a product count), for the total number of spec sheets
        return count;
    }

    private int GetTitle24SpecSheetCount(DataView dv)
    {
        // Find all products with at least one alternate spec sheet
        var tp = new TreeProvider();
        var products = tp.SelectNodes(CMSContext.CurrentSiteName,
            "/Products/%",
            CMSContext.PreferredCultureCode,
            false,
            "Lucifer.ProductSurface;Lucifer.ProductRecessed;Lucifer.ProductPuk;Lucifer.ProductPathway;Lucifer.ProductLightStrip",
            "(SpecSheetDomTitle24 IS NOT NULL AND SpecSheetDomTitle24 != '')",
            "", -1, true, -1, "DocumentGUID");

        // Now for each product with at least one title 24 spec sheet, count how many of those are returned by the user's search query
        var count = 0;
        foreach (var product in products)
        {
            dv.RowFilter = String.Format("DocumentGUID = '{0}'", product["DocumentGUID"]);
            if (dv.Count == 1)
            {
                count++;
            }
        }

        // Remember to reset the dataview filter so we return to the user their original query
        dv.RowFilter = "";

        // Return this count so it can be added to the count we have already (a product count), for the total number of spec sheets
        return count;
    }
}