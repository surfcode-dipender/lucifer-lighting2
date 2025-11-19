using System.Collections.Generic;

namespace LuciferLighting.Models
{
    public class SearchViewModel
    {
        public List<ProductFamilyViewModel> ProductFamilyList { get; set; }
        public List<GalleryViewModel> ProjectList { get; set; }
        public List<LiteratureResourcesViewModel> LiteratureResourcesList { get; set; }
        public List<TechGuideResourcesViewModel> TechGuideResourcesList { get; set; }
        public List<PressResourcesViewModel> PressResourcesList { get; set; }
        public List<PhotometryResourcesViewModel> PhotometryResourcesList { get; set; }
        public List<ProductPathwayLightingViewModel> PathwayProductList { get; set; }
        public List<ProductRecessedViewModel> RecessedProductList { get; set; }
        public List<ProductPUKViewModel> PUKProductList { get; set; }
        public List<ProductSurfaceMountViewModel> SMProductList { get; set; }
        public List<CommonProductModel> CommonProductList { get; set; }
        public List<CommonResourceModel> CommonResourceList { get; set; }
        public int ProductCount { get; set; }
        public int GalleryCount { get; set; }
        public int ResourceCount { get; set; }
        public int MediaCount { get; set; }
        public string SearchText { get; set; }
    }
    public class CommonProductModel
    {
        public string ProductFilterQueryString { get; set; }
        public string Application { get; set; }
        public string MainImage { get; set; }
        public string Name { get; set; }
        public List<KeyValuePair<string, string>> ProductAttrbiteKeyValuePairList { get; set; }

        public string ProductImage { get; set; }
        public string ProductSpecSheet { get; set; }
        public string ProductInstallGuide { get; set; }
        public string ProductPhotometry { get; set; }
        public string FilterOptions { get; set; }
        public int SpecSheetNodeId { get; set; }
        public int PhotometryNodeId { get; set; }
        public int InstallGuideNodeId { get; set; }
        public int TotalProducts { get; set; }
        public int NodeId { get; set; }
        public string SearchResultsDescription { get; set; }
        public string SearchText { get; set; }
        public List<CommonProductModel> CProductVM { get; set; }
    }
}