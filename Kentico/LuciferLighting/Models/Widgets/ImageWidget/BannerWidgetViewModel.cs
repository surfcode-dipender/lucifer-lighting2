using CMS.DocumentEngine;

namespace LuciferLighting.Models.Widgets
{
    /// <summary>
    /// View model for Image widget.
    /// </summary>
    public class BannerWidgetViewModel
    {
        /// <summary>
        /// Image.
        /// </summary>
        public DocumentAttachment Image { get; set; }
        public string Title { get; set; }
        public string TitleFontSize { get; set; }
        public string MobileTitleFontSize { get; set; }
        public string SubTitle { get; set; }
        public string SubTitleFontSize { get; set; }
        public string MobileSubTitleFontSize { get; set; }
        public string BGColor { get; set; } 
        public string BGPositionH { get; set; }
        public string BGPositionV { get; set; }
        public string BGMobileSize { get; set; }
        public string Height { get; set; }
        public string TextPosition { get; set; }
        public bool FullWidth { get; set; }
        public bool TxtOnlyBanner { get; set; }
        public string ImageClickUrl { get; set; }
        public string ImageCssClass { get; set; }
        public bool OpenInNewTab { get; set; }
        public bool RestrictTextOver { get; set; }
        public bool AddLeftGap { get; set; }
        public bool AddRightGap { get; set; }
    }
}