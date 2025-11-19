using CMS.DocumentEngine.Types.Lucifer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LuciferLighting.Models
{
    public class ProductsLandingViewModel
    {
        // Defines the properties of the productsLandingPage view model
        public string DocumentName { get; }

        public List<ProductFamilyViewModel> productFamilyDDLVM { get; set; }
        public List<ProductFamilyViewModel> productFamilyVM { get; set; }
        
        // Maps the data from the productsLandingPage page type's fields to the view model properties
        public ProductsLandingViewModel(ProductsLanding productsLandingPage)
        {
            DocumentName = productsLandingPage.DocumentName;
        }
    }
}