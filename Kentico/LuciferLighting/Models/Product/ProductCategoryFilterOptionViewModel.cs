using CMS.DocumentEngine.Types.Lucifer;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LuciferLighting.Models
{
    
   public class ProductCategoryFilterOptionViewModel
    {
        public string FilterCategory { get; set; }
        public string FilterCategoryDisplayName { get; set; }
        public List<ProductFilterOptionViewModel> FilterOptions { get; set; }
    }
        public class ProductFilterOptionViewModel
    {
        public int ItemID { get; set; }
        // public int NodeID { get; set; }
        // public System.Guid GUID { get; set; }
        public string FilterCategory { get; set; }
        public string FilterCategoryDisplayName { get; set; }
        public string FilterOption { get; set; }
        public string FilterOptionValue { get; set; }
        public string FilterOptionImage { get; set; }
        public string Culture { get; set; }
        public string ProductFamilies { get; set; }
        //
        //public ProductFilterOptionViewModel(int eID, string eCategory, string eFilterOption, string eFilterOptionValue)
        //{
        //}
    }
}