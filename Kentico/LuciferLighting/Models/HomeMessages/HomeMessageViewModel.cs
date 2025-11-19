using CMS.DocumentEngine.Types.Lucifer;
using LuciferLighting.Models.Carousel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LuciferLighting.Models
{
    public class HomeMessageViewModel
    {
        public string Title { get; }
        public string Image { get; }
        public string href { get; }

        public HomeMessageViewModel(HomeMessage homeMessage)
        {
            Title = homeMessage.Fields.Title;
            Image = homeMessage.Fields.Image;
            href =  homeMessage.Fields.href;
        }
    }
    public class HomeMessagesViewModel
    {
       public List<HomeMessagesViewModel> homeMessagesViewModel { get; set; }
    }
}