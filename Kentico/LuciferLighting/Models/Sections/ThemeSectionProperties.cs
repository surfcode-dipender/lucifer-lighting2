using Kentico.Forms.Web.Mvc;
using Kentico.PageBuilder.Web.Mvc;

namespace LuciferLighting.Models.Sections
{
    /// <summary>
    /// Section properties to define the theme.
    /// </summary>
    public class ThemeSectionProperties : ISectionProperties
    {
        /// <summary>
        /// Theme of the section.
        /// </summary>
        [EditingComponent(DropDownComponent.IDENTIFIER, Label = "{$LuciferLighting.Section.ColorScheme.Label$}", Order = 1)]
        [EditingComponentProperty(nameof(DropDownProperties.DataSource), ";{$LuciferLighting.Section.ColorScheme.None$}\r\nsection-gray;{$LuciferLighting.Section.ColorScheme.LightGray$}\r\nsection-red;{$LuciferLighting.Section.ColorScheme.Red$}")]
        public string Theme { get; set; }
    }
}