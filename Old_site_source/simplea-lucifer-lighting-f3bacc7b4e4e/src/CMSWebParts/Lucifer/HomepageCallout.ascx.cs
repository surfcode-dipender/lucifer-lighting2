using System;
using System.Data;
using System.Collections;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

using CMS.ExtendedControls;
using CMS.GlobalHelper;
using CMS.PortalControls;
using DocumentFormat.OpenXml.Drawing;

public partial class CMSWebParts_Lucifer_HomepageCallout : CMSAbstractWebPart
{
    #region "Properties"

    /// <summary>
    /// Gets or sets the header text to be displayed.
    /// </summary>
    public string HeaderText
    {
        get
        {
            return HTMLHelper.ResolveUrls(ValidationHelper.GetString(GetValue("HeaderText"), litHeader.Text), null);
        }
        set
        {
            SetValue("HeaderText", value);
            litHeader.Text = EncodeText ? HTMLHelper.HTMLEncode(value) : value;
        }
    }

    /// <summary>
    /// Gets or sets the subheader text to be displayed.
    /// </summary>
    public string SubheaderText
    {
        get
        {
            return HTMLHelper.ResolveUrls(ValidationHelper.GetString(GetValue("SubheaderText"), litSubheader.Text), null);
        }
        set
        {
            SetValue("SubheaderText", value);
            litSubheader.Text = EncodeText ? HTMLHelper.HTMLEncode(value) : value;
        }
    }

    /// <summary>
    /// Gets or sets the description text to be displayed.
    /// </summary>
    public string DescriptionText
    {
        get
        {
            return HTMLHelper.ResolveUrls(ValidationHelper.GetString(GetValue("DescriptionText"), litDescription.Text), null);
        }
        set
        {
            SetValue("DescriptionText", value);
            litDescription.Text = EncodeText ? HTMLHelper.HTMLEncode(value) : value;
        }
    }

    /// <summary>
    /// Gets or sets the callout image source
    /// </summary>
    public string ImageSrc
    {
        get
        {
            return HTMLHelper.ResolveUrls(ValidationHelper.GetString(GetValue("ImageSrc"), linkImage.ImageUrl), null);
        }
        set
        {
            SetValue("ImageSrc", value);
            linkImage.ImageUrl = value;
        }
    }

    /// <summary>
    /// Gets or sets the CTA Link Target
    /// </summary>
    public string LinkTarget
    {
        get
        {
            return HTMLHelper.ResolveUrls(ValidationHelper.GetString(GetValue("LinkTarget"), linkCta.Target), null);
        }
        set
        {
            SetValue("LinkTarget", value);
            linkImage.NavigateUrl = value;
            linkCta.NavigateUrl = value;
        }
    }

    /// <summary>
    /// Gets or sets whether the links should open in a new tab
    /// </summary>
    public bool OpenInNewTab
    {
        get
        {
            return ValidationHelper.GetBoolean(GetValue("OpenInNewTab"), false);
        }
        set
        {
            SetValue("OpenInNewTab", value);
        }
    }

    /// <summary>
    /// Gets or sets the CTA Link Text
    /// </summary>
    public string LinkText
    {
        get
        {
            return HTMLHelper.ResolveUrls(ValidationHelper.GetString(GetValue("LinkText"), linkCta.Text), null);
        }
        set
        {
            SetValue("LinkText", value);
            linkImage.Text = value;
            linkCta.Text = value;
        }
    }

    /// <summary>
    /// Gets or sets whether or not this homepage callout should always be shown (in other words, not subject to randomness)
    /// </summary>
    public bool AlwaysShow
    {
        get
        {
            return ValidationHelper.GetBoolean(GetValue("AlwaysShow"), false);
        }
        set
        {
            SetValue("AlwaysShow", value);  
        }
    }

    /// <summary>
    /// Enables or disables HTML encoding of text.
    /// </summary>
    public bool EncodeText
    {
        get
        {
            return ValidationHelper.GetBoolean(GetValue("EncodeText"), false);
        }
        set
        {
            SetValue("EncodeText", value);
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
            // Do not process
        }
        else
        {
            // Fill in the data
            HomepageCallout.CssClass = AlwaysShow ? "homepageCallout col-xs-6 always-show" : "homepageCallout col-xs-6";
            litHeader.Text = TextWithEncodingChoice(HeaderText);
            litHeader.NavigateUrl = LinkTarget;
            litHeader.Target = OpenInNewTab ? "_blank" : "";
            litSubheader.Text = TextWithEncodingChoice(SubheaderText);
            litSubheader.NavigateUrl = LinkTarget;
            litSubheader.Target = OpenInNewTab ? "_blank" : "";
            litDescription.Text = DescriptionText;
            linkImage.NavigateUrl = LinkTarget;
            linkImage.ImageUrl = ImageSrc;
            linkImage.Target = OpenInNewTab ? "_blank" : "";
            linkImage.ImageHeight = 136;
            linkImage.ImageWidth = 212;
            linkCta.NavigateUrl = LinkTarget;
            linkCta.Target = OpenInNewTab ? "_blank" : "";
            linkCta.Text = LinkText;
        }
    }

    protected string TextWithEncodingChoice(string text)
    {
        return EncodeText ? HTMLHelper.HTMLEncode(text) : text;
    }

    /// <summary>
    /// Reloads the control data.
    /// </summary>
    public override void ReloadData()
    {
        base.ReloadData();

        SetupControl();
    }
}