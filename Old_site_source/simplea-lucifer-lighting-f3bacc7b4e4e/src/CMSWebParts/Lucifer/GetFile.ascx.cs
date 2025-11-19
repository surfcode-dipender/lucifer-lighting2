using CMS.PortalControls;
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Web;
using CMS.GlobalHelper;
using CMS.DocumentEngine;
using CMS.CMSHelper;
using System.Collections.Generic;

public partial class CMSWebParts_Lucifer_GetFile : CMSAbstractWebPart

{
    protected void Page_Load(object sender, EventArgs e)
    {
        int nodeId = -1;
        int.TryParse(URLHelper.GetUrlParameter(HttpContext.Current.Request.Url.AbsoluteUri,"nodeid"), out nodeId);
        if (nodeId != -1) {
            var tree = new TreeProvider(CMSContext.CurrentUser);
            var thisProduct = tree.SelectSingleNode(nodeId);

            bool cultureIsInt = CMSContext.CurrentUser.PreferredCultureCode == "en-GB";
            List<string> files = new List<string>();
            /////////SpecSheet//////////
            files.Add(cultureIsInt ? thisProduct["SpecSheetInt"].ToString() : thisProduct["SpecSheetDom"].ToString());
            
            if (CMSContext.CurrentUser.PreferredCultureCode == "en-US" && !string.IsNullOrEmpty(thisProduct["SpecSheetDom2"] as string))
            {
                files.Add(thisProduct["SpecSheetDom2"].ToString());                
            }

            if (cultureIsInt && !string.IsNullOrEmpty(thisProduct["SpecSheetInt2"] as string))
            {
                files.Add(thisProduct["SpecSheetInt2"].ToString());               
            }
            /////////TechGuides/////////
            var resources = tree.SelectNodes(CMSContext.CurrentSiteName, "/Resources/Tech-Guides/%",
                CMSContext.CurrentUser.PreferredCultureCode, true,
                "Lucifer.TechGuide",
                "(ExcludeFromCulture NOT LIKE '%" + CMSContext.PreferredCultureCode + "%' OR ExcludeFromCulture IS NULL OR ExcludeFromCulture = '')", "", -1, true, thisProduct.NodeGUID, "HasTechGuide", true);

            if (resources!=null)
            {
                foreach (var resource in resources)
                {
                    files.Add(resource["ResourceAsset"].ToString());                   
                }
            }
            ////////////Photometry////////////////
            resources = tree.SelectNodes(CMSContext.CurrentSiteName, "/Resources/Photometry/%",
               CMSContext.CurrentUser.PreferredCultureCode, true,
               "Lucifer.Photometry",
               "(ExcludeFromCulture NOT LIKE '%" + CMSContext.PreferredCultureCode + "%' OR ExcludeFromCulture IS NULL OR ExcludeFromCulture = '')", "", -1, true, thisProduct.NodeGUID, "HasPhotometryDocument", true);

            if (resources != null)
            {
                foreach (var resource in resources)
                {
                    files.Add(resource["ResourceAsset"].ToString());                    
                }
            }
            FileDownloadHelper.StreamSecureFile(files);
        }        
       
    }
}