using CMS.DocumentEngine.Types.Lucifer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LuciferLighting.Models.Carousel
{
    public class CarouselViewModel
    {
        public string ForegroundImage { get; }
        public string BackgroundImage { get; }
        public string LinkUrl { get; }
        public string ExcludeFromCulture { get; }

        public CarouselViewModel(CarouselSlide slide)
        {
            ForegroundImage = slide.Fields.ForegroundImage;
            BackgroundImage = slide.Fields.BackgroundImage;
            LinkUrl = slide.Fields.LinkUrl;
            ExcludeFromCulture = slide.Fields.ExcludeFromCulture;
        }
        public static CarouselViewModel GetViewModel(CarouselSlide slide)
        {
           return new CarouselViewModel(slide);
        }
    }
}