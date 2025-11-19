using System;
using System.Linq;
using System.Web.Mvc;

using CMS.DocumentEngine;

using Kentico.PageBuilder.Web.Mvc;

using LuciferLighting.Controllers.Widgets;
using LuciferLighting.Models.Widgets;
using LuciferLighting.Infrastructure;

[assembly: RegisterWidget("General.Banner", typeof(BannerWidgetController), "Banner", Description = "Banner", IconClass = "icon-picture")]

namespace LuciferLighting.Controllers.Widgets
{
    public class BannerWidgetController : WidgetController<BannerWidgetProperties>
    {
        private IOutputCacheDependencies outputCacheDependencies;

        /// <summary>
        /// Creates an instance of <see cref="BannerWidgetController"/> class.
        /// </summary>
        /// <param name="outputCacheDependencies">Output cache dependencies.</param>
        //public ImageWidgetController(IOutputCacheDependencies outputCacheDependencies)
        //{
        //    this.outputCacheDependencies = outputCacheDependencies;
        //}


        /// <summary>
        /// Creates an instance of <see cref="BannerWidgetController"/> class.
        /// </summary>
        /// <param name="propertiesRetriever">Retriever for widget properties.</param>
        /// <param name="currentPageRetriever">Retriever for current page where is the widget used.</param>
        /// <param name="outputCacheDependencies">Output cache dependencies.</param>
        /// <remarks>Use this constructor for tests to handle dependencies.</remarks>
        //public ImageWidgetController(IComponentPropertiesRetriever<ImageWidgetProperties> propertiesRetriever, ICurrentPageRetriever currentPageRetriever, IOutputCacheDependencies outputCacheDependencies) 
        //    : base(propertiesRetriever, currentPageRetriever)
        //{
        //    this.outputCacheDependencies = outputCacheDependencies;
        //}


        public ActionResult Index()
        {
            var properties = GetProperties();
            var image = GetImage(properties);

            //outputCacheDependencies.AddDependencyOnPageAttachmnent(image?.AttachmentGUID ?? Guid.Empty);

            return PartialView("Widgets/_BannerWidget", new BannerWidgetViewModel
            {
                Image = image,
                ImageClickUrl = properties.ImageClickUrl,
                Title = properties.Title,
                TitleFontSize = properties.TitleFontSize,
                MobileTitleFontSize = properties.MobileTitleFontSize,
                SubTitle = properties.SubTitle,
                SubTitleFontSize = properties.SubTitleFontSize,
                MobileSubTitleFontSize = properties.MobileSubTitleFontSize,
                BGColor = properties.BGColor,
                BGPositionH = properties.BGPositionH,
                BGPositionV = properties.BGPositionV,
                BGMobileSize = properties.BGMobileSize,
                FullWidth = properties.FullWidth,
                TxtOnlyBanner = properties.TxtOnlyBanner, 
                Height = properties.Height,
                TextPosition = properties.TextPosition,
                ImageCssClass = properties.ImageCssClass,
                OpenInNewTab = properties.OpenInNewTab,
                RestrictTextOver = properties.RestrictTextOver,
                AddLeftGap = properties.AddLeftGap,
                AddRightGap = properties.AddRightGap
            });
        }


        private DocumentAttachment GetImage(BannerWidgetProperties properties)
        {
            var page = GetPage();
            return page?.AllAttachments.FirstOrDefault(x => x.AttachmentGUID == properties.ImageGuid);            
        }
    } 
}