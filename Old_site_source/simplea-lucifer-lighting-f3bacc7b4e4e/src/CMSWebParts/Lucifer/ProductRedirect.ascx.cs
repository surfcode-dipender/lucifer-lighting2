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
using System.Collections.Specialized;

public partial class CMSWebParts_Lucifer_ProductRedirect : CMSAbstractWebPart

{
    protected void Page_Load(object sender, EventArgs e)
    {
        string url = "/";
        if (true/*CurrentDocument.NodeClassName == "lucifer.Product"*/) {
            var parrent = CurrentDocument.Parent;
            while (parrent!=null) {
                if (parrent.NodeClassName.ToLower() == "lucifer.productfamily") {
                    break;
                }
                parrent = parrent.Parent;
            }
            if (parrent!=null) {
                url = parrent.NodeAliasPath;
            }
        }

		URLHelper.Redirect(url + "?" + GetQueryStringWithOutParameter("aliaspath"));
    }

	public static string GetQueryStringWithOutParameter(string parameter)
	{
		var nameValueCollection = System.Web.HttpUtility.ParseQueryString(HttpContext.Current.Request.QueryString.ToString());
		nameValueCollection.Remove(parameter);
		return nameValueCollection.ToString();
	}
}