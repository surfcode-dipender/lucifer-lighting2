using Kentico.PageBuilder.Web.Mvc;
using Kentico.PageBuilder.Web.Mvc.PageTemplates;
using LuciferLighting.Models.PageTemplates;
using LuciferLighting.Models.Sections;
using LuciferLighting.Models.Widgets;

// Widgets

[assembly: RegisterWidget("TextWidget", "Text", typeof(TextWidgetProperties), Description = "Text", IconClass = "icon-l-text")]



// Sections
[assembly: RegisterSection("LuciferLighting.SingleColumnSection", "{$LuciferLighting.section.singlecolumn.name$}", typeof(ThemeSectionProperties), Description = "{$LuciferLighting.section.singlecolumn.description$}", IconClass = "icon-square")]
[assembly: RegisterSection("LuciferLighting.TwoColumnSection", "{$LuciferLighting.section.twocolumn.name$}", typeof(ThemeSectionProperties), Description = "{$LuciferLighting.section.twocolumn.description$}", IconClass = "icon-l-cols-2")]
[assembly: RegisterSection("LuciferLighting.ThreeColumnSection", "{$LuciferLighting.section.threecolumn.name$}", typeof(ThemeSectionProperties), Description = "{$LuciferLighting.section.threecolumn.description$}", IconClass = "icon-l-cols-3")]

[assembly: RegisterSection("LuciferLighting.FormMain", "{$LuciferLighting.section.FormMain.name$}", typeof(ThemeSectionProperties), Description = "{$LuciferLighting.section.formmain.description$}", IconClass = "icon-square")]

// Page templates
[assembly: RegisterPageTemplate("LuciferLighting.LandingPageSingleColumn", "{$LuciferLighting.pagetemplate.landingpagesinglecolumn.name$}", typeof(LandingPageSingleColumnProperties), Description = "{$LuciferLighting.pagetemplate.landingpagesinglecolumn.description$}")]
