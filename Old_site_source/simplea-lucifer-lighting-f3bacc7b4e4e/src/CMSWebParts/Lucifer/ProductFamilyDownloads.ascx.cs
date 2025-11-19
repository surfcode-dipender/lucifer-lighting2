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
using CMS.PortalControls;
using LuciferLighting;

public partial class CMSWebParts_Lucifer_ProductFamilyDownloads : CMSAbstractWebPart
{ 
    private void SetupControl()
    {
        // Hide the filter if StopProcessing is enabled
        if (StopProcessing)
        {
            Visible = false;
        }
    }

    /// <summary>
    /// Init event handler
    /// </summary>
    protected override void OnInit(EventArgs e)
    {
        // Create child controls
        SetupControl();
        base.OnInit(e);
    }
}