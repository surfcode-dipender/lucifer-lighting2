using CMS.DocumentEngine.Types.Lucifer;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LuciferLighting.Models
{
    public class FilterDataLinks
    {
        public string KeyFileName { get; set; }
        public string KeyFilePath { get; set; }
        public string TrimShape { get; set; }
        public string Application { get; set; }
        public string LightSource { get; set; }
        public string Construction { get; set; }
        public string Regress { get; set; }
        public string FixtureType { get; set; }
        public string FlangeType { get; set; }
        public string Profile { get; set; }
        public string OpMounting { get; set; }
        public string FormFactor { get; set; }        
        public string Mounting { get; set; }
        public FilterDataLinks()
        {
            KeyFileName = "";
            TrimShape = "";
            Application = "";
            LightSource = "";
            Construction = "";
            Regress = "";
            FixtureType = "";
            FlangeType = "";
            Profile = "";
            OpMounting = "";
            FormFactor = "";
            Mounting = "";
        }
    }
    public class KeyValuePair
    {
        public string Key { get; set; }
        public string Value { get; set; }
        public KeyValuePair()
        {
            Key = "";
            Value = "";
        }
        public KeyValuePair(string eKey, string eValue)
        {
            Key = eKey;
            Value = eValue;
        }

    }
    public class FilterOptions
    {
        public string Category { get; set; }
        public string FilterOption { get; set; }
        public string FilterOptionValue { get; set; }
            public string FilterDescription { get; set; }
        public string Culture { get; set; }
        public int ItemOrder { get; set; }
        public bool IsPreSelected { get; set; }
        public FilterOptions(string eCategory, string eFilterOption, string eFilterOptionValue, string eFilterDescription, bool eIsPreSelected)
        {
            Category = eCategory;
            FilterOption = eFilterOption;
            FilterOptionValue = eFilterOptionValue;
            IsPreSelected = eIsPreSelected;
            FilterDescription = eFilterDescription;
        }
    }
    public class FilterOptionsAll
    {
        public string FilterType { get; set; }
        public string FilterLabel { get; set; }
        public List<FilterOptions> TypeFilterOptions { get; set; }
        
    }
    public class FinishesData
    {
        public string ImagUrl { get; set; }
        public string LargeImagUrl { get; set; }
        public string CodeName { get; set; }

    }
    public class ProductFamilyViewModel
    {
        public string Name { get; }
        public string NameWithSymbols { get; }
        public int ID { get; }
        public int NodeID { get; }
        public string NodeAliasPath { get; set; }
        public System.Guid NodeGUID { get; }
        public string ListingImage { get; set; }
        public string ListingDetails { get; }
        public string ProductFamilyParent { get; set; }
        public string Description { get; }
        public string FeaturedImageCategory { get; }
        public string ExcludeFromCulture { get; }
        public string FinishesCodes { get; }
        public string Category { get; set; }
        public string Videos { get; }
        public List<FilterOptionsAll> productFilterOptions { get; set; }
        public List<ProductFamilyImageViewModel> productFamilyImageVMs { get; set; }
        public List<ProductFamilySummaryViewModel> productFamilySummaryViewModel { get; set; }
        public List<string> uinqueCategory { get; set; }
        public string ImagesDownload { get; }

        public List<ProductFamilyAwardViewModel> productFamilyAwardVMs { get; set; }

        public List<FinishesData> finishes { get; set; }
        public List<string> productPhotometryLinks { get; set; }
        public List<string> productTechguideLinks { get; set; }
        public List<string> productSpecSheetLinks { get; set; }
        public List<ProductVideoViewModel> productVideoVMs { get; set; }
        public List<ExtraDownloadFileViewModel> extraDownloadFileVMs { get; set; }
        
        // Maps the data from the ProductFamily page type's fields to the view model properties
        public ProductFamilyViewModel(ProductFamily productFamilyPage)
        {
            Name = productFamilyPage.DocumentName;
            NameWithSymbols = productFamilyPage.NameWithSymbols;
            ID = productFamilyPage.Fields.ID;
            NodeID = productFamilyPage.NodeID;
            NodeAliasPath= productFamilyPage.NodeAliasPath;
            NodeGUID = productFamilyPage.NodeGUID;
            //MainImageAlt = "";// productPage.Fields.MainImageAlt;
            Description = productFamilyPage.Fields.Overview;
            ListingImage = productFamilyPage.Fields.ListingImage;
            ListingDetails = productFamilyPage.Fields.ListingDetails;
            FeaturedImageCategory = productFamilyPage.FeaturedImageCategory;
            FinishesCodes = productFamilyPage.Finishes;
            Videos = productFamilyPage.Videos;
            ExcludeFromCulture = productFamilyPage.ExcludeFromCulture;
            ImagesDownload = productFamilyPage.ImagesDownload;
        }
        public ProductFamilyViewModel()
        {

        }
    }
}
public class ProductFamilySummaryViewModel
{
    public string Name { get; set; }
    public int ID { get; set; }
    public int NodeID { get; set; }
    public string NodeAliasPath { get; set; }
    public string Category { get; set; }
}
public class ExtraDownloadFileViewModel
{
    public string CategoryName { get; set; }
    public List<DownloadLink> listDownloadLink { get; set; }
}
public class DownloadLink
{
    public string KeyFileName { get; set; }
    public string KeyFilePath { get; set; }
}