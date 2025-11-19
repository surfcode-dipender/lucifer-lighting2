using CMS.DocumentEngine.Types.Lucifer;
using Kentico.PageBuilder.Web.Mvc;
using LuciferLighting.Controllers.Widgets;
using LuciferLighting.Models.Carousel;
using LuciferLighting.Models.Widgets.Carousels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
//[assembly: RegisterWidget("HomePage.CarouselsWidget", typeof(CarouselSlideWidgetController), "Slider")]

namespace LuciferLighting.Controllers.Widgets
{

    public class CarouselSlideWidgetController : WidgetController
    {
        // GET: CarouselSlideWidget
        public ActionResult Index()
        {
            var slids = CarouselSlideProvider.GetCarouselSlides().Select(CarouselViewModel.GetViewModel).ToList();
            return PartialView("Widgets/_CarouselsWidget", new CarouselsWidgetsViewModel {  });
        }
    }
}