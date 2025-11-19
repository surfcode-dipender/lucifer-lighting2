using System;
using System.Reflection.Emit;
using Kentico.Forms.Web.Mvc;
using Kentico.PageBuilder.Web.Mvc;

namespace LuciferLighting.Models.Widgets
{
    /// <summary>
    /// Properties of Image widget.
    /// </summary>
    public class BannerWidgetProperties : IWidgetProperties
    {
        /// <summary>
        /// Guid of an image to be displayed.
        /// </summary>
        public Guid ImageGuid { get; set; }
        [EditingComponent(TextInputComponent.IDENTIFIER, Order = 0, Label = "Click URL")]
        public string ImageClickUrl { get; set; }
        [EditingComponent(TextInputComponent.IDENTIFIER, Order = 1, Label = "Title")]
        public string Title { get; set; }
        [EditingComponent(DropDownComponent.IDENTIFIER, Order = 2, Label = "Title Font Size")]
        [EditingComponentProperty(nameof(DropDownProperties.DataSource), " ;Default\r\nfont-xl;Font XL\r\nfont-l;Font L\r\nfont-m;Font M\r\nfont-sm;Font S\r\nfont-xs;Font XS")]
        public string TitleFontSize { get; set; }
        [EditingComponent(DropDownComponent.IDENTIFIER, Order = 3, Label = "Mobile Title Font Size (max-767px)")]
        [EditingComponentProperty(nameof(DropDownProperties.DataSource), " ;Default\r\nfont-xl-mobile;Font XL\r\nfont-l-mobile;Font L\r\nfont-m-mobile;Font M\r\nfont-sm-mobile;Font S\r\nfont-xs-mobile;Font XS")]
        public string MobileTitleFontSize { get; set; }
        [EditingComponent(TextInputComponent.IDENTIFIER, Order = 4, Label = "Sub Title")]
        public string SubTitle { get; set; }
        [EditingComponent(DropDownComponent.IDENTIFIER, Order = 5, Label = "Sub Title Font Size")]
        [EditingComponentProperty(nameof(DropDownProperties.DataSource), " ;Default\r\nfont-xl;Font XL\r\nfont-l;Font L\r\nfont-m;Font M\r\nfont-sm;Font S\r\nfont-xs;Font XS")]
        public string SubTitleFontSize { get; set; }
        [EditingComponent(DropDownComponent.IDENTIFIER, Order = 6, Label = "Mobile Sub Title Font Size (max-767px)")] 
        [EditingComponentProperty(nameof(DropDownProperties.DataSource), " ;Default\r\nfont-xl-mobile;Font XL\r\nfont-l-mobile;Font L\r\nfont-m-mobile;Font M\r\nfont-sm-mobile;Font S\r\nfont-xs-mobile;Font XS")]
        public string MobileSubTitleFontSize { get; set; }
        [EditingComponent(TextInputComponent.IDENTIFIER, Order = 7, Label = "BG Color")]
        public string BGColor { get; set; }
        [EditingComponent(TextInputComponent.IDENTIFIER, Order = 8, Label = "BG Position H")]
        public string BGPositionH { get; set; }
        [EditingComponent(TextInputComponent.IDENTIFIER, Order = 9, Label = "BBG Position V")]
        public string BGPositionV { get; set; }

        [EditingComponent(DropDownComponent.IDENTIFIER, Order = 10, Label = "BG Mobile size")]
        [EditingComponentProperty(nameof(DropDownProperties.DataSource), " ;Default\r\nbs-90;90%\r\nbs-80;80%\r\nbs-70;70%\r\nbs-60;60%\r\nbs-50;50%\r\nbs-40;40%\r\n")]

        public string BGMobileSize { get; set; }
        [EditingComponent(TextInputComponent.IDENTIFIER, Order = 11, Label = "Height")]
        public string Height { get; set; }

        [EditingComponent(DropDownComponent.IDENTIFIER, Order = 12, Label = "Text Position")]
        [EditingComponentProperty(nameof(DropDownProperties.DataSource), "widget-top-text;Top Text\r\nwidget-bottom-text;Bottom Text")]
        public string TextPosition { get; set; }

        [EditingComponent(CheckBoxComponent.IDENTIFIER, Order = 13, Label = "Full width Banner")]
        public bool FullWidth { get; set; }

        [EditingComponent(CheckBoxComponent.IDENTIFIER, Order = 14, Label = "Text only Banner")]
        public bool TxtOnlyBanner { get; set; }

        [EditingComponent(CheckBoxComponent.IDENTIFIER, Order = 15, Label = "Restrict Text Over")]
        public bool RestrictTextOver { get; set; }

        [EditingComponent(CheckBoxComponent.IDENTIFIER, Order = 16, Label = "Add Left Gap")]
        public bool AddLeftGap { get; set; }

        [EditingComponent(CheckBoxComponent.IDENTIFIER, Order = 17, Label = "Add Right Gap")]
        public bool AddRightGap { get; set; }

        [EditingComponent(TextInputComponent.IDENTIFIER, Order = 18, Label = "Add CSS Class")]
        public string ImageCssClass { get; set; }
        [EditingComponent(CheckBoxComponent.IDENTIFIER, Order = 19, Label = "Open In New Tab")]
        public bool OpenInNewTab { get; set; }

        
    }
}