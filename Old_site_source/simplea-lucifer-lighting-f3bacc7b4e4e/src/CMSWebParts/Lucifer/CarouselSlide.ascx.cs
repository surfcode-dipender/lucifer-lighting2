using CMS.GlobalHelper;
using CMS.PortalControls;

public partial class CMSWebParts_Lucifer_CarouselSlide : CMSAbstractWebPart
{
    #region "Properties"


    /// <summary>
    /// Gets or sets the background image source
    /// </summary>
    public string BackgroundImage
    {
        get
        {
            return HTMLHelper.ResolveUrls(ValidationHelper.GetString(GetValue("BackgroundImage"), linkImage.ImageUrl), null);
        }
        set
        {
            SetValue("BackgroundImage", value);
            linkImage.ImageUrl = value;
        }
    }

    /// <summary>
    /// Gets or sets the foreground image source
    /// </summary>
    public string ForegroundImage
    {
        get
        {
            return HTMLHelper.ResolveUrls(ValidationHelper.GetString(GetValue("ForegroundImage"), linkImage.ImageUrl), null);
        }
        set
        {
            SetValue("ForegroundImage", value);
            linkImage.ImageUrl = value;
        }
    }

    /// <summary>
    /// Gets or sets the Link Url
    /// </summary>
    public string LinkUrl
    {
        get
        {
            return HTMLHelper.ResolveUrls(ValidationHelper.GetString(GetValue("LinkUrl"), linkImage.NavigateUrl), null);
        }
        set
        {
            SetValue("LinkUrl", value);
            linkImage.NavigateUrl = value;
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
            linkImage.ImageUrl = ForegroundImage;
            slideImage.ImageUrl = ForegroundImage;
            slideBgImage.ImageUrl = BackgroundImage;
            linkImage.NavigateUrl = LinkUrl;

            slideBgImage.Visible = BackgroundImage != "";

            // Determine which is displayed; default to image alone if no link is provided
            if (LinkUrl.Trim() == "")
            {
                linkImage.Visible = false;
            }
            else
            {
                slideImage.Visible = false;
            }
        }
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