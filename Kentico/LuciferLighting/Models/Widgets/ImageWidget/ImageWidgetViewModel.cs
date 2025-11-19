using CMS.DocumentEngine;

namespace LuciferLighting.Models.Widgets
{
    /// <summary>
    /// View model for Image widget.
    /// </summary>
    public class ImageWidgetViewModel
    {
        /// <summary>
        /// Image.
        /// </summary>
        public DocumentAttachment Image { get; set; }
        public string ImageClickUrl { get; set; }
        public string ImageCssClass { get; set; }
        public bool OpenInNewTab { get; set; }
    }
}