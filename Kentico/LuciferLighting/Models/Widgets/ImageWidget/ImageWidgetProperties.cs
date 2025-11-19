using System;
using System.Reflection.Emit;
using Kentico.Forms.Web.Mvc;
using Kentico.PageBuilder.Web.Mvc;

namespace LuciferLighting.Models.Widgets
{
    /// <summary>
    /// Properties of Image widget.
    /// </summary>
    public class ImageWidgetProperties : IWidgetProperties
    {
        /// <summary>
        /// Guid of an image to be displayed.
        /// </summary>
        public Guid ImageGuid { get; set; }
        [EditingComponent(TextInputComponent.IDENTIFIER, Order = 0, Label = "Click URL")]
        public string ImageClickUrl { get; set; }
        [EditingComponent(TextInputComponent.IDENTIFIER, Order = 1, Label = "Add CSS Class")]
        public string ImageCssClass { get; set; }
        [EditingComponent(CheckBoxComponent.IDENTIFIER, Order = 2, Label = "Open In New Tab")]
        public bool OpenInNewTab { get; set; }
    }
}