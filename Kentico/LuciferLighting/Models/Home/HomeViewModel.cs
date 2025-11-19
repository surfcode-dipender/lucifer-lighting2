using CMS.DocumentEngine.Types.Lucifer;
using CMS.DocumentEngine.Types.MEDIO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LuciferLighting.Models
{
    public class HomeViewModel
    {
        // Defines the properties of the Home view model
        public string DocumentName { get; }
        public string HomeHeader { get; }
        public string HomeTextHeading { get; }
        public string HomeText { get; }
        public List<HomeMessageViewModel> homeMessagesViewModel { get; set; }

        // Maps the data from the Home page type's fields to the view model properties
        public HomeViewModel(Home homePage)
        {
            DocumentName = homePage.DocumentName;
            HomeHeader = homePage.Fields.Header;
            HomeTextHeading = homePage.Fields.TextHeading;
            HomeText = homePage.Fields.Text;
        }
    }
}