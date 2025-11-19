using CMS.DocumentEngine.Types.Lucifer;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LuciferLighting.Models
{
	public class ProductRecessedViewModel
	{
        public string Name { get; }
        public int ID { get; }
        public int NodeID { get; }
        public System.Guid GUID { get; }
        public string MainImage { get; }
        public string NodeAliasPath { get; }
        public string MainImageAlt { get; }
        public string Description { get; }
        public string Type { get; }
        public string Source { get; }
        public string Depth { get; }
        public string ApretureSize { get; }
        public string Wattage { get; }
        public string DeliveredLumens { get; }
        public string BeamSpread { get; }
        public string OpticalDistribution { get; }
        public string ProductRelationships { get; }
        public string ProductFilterQueryString { get; set; }
        public string LightingApplication { get; set; }
        public string Application { get; set; }
        public string TrimShape { get; set; }
        public string Construction { get; set; }
        public string FormFactor { get; set; }
        public string FlangeType { get; set; }
        public string Regress { get; set; }
        public bool NodeHasChildren { get; }
        public string FixtureType { get; set; }
        public string LightSource { get; set; }
        public string Profile { get; set; }
        public string OpMounting { get; set; }
        public string ModelNumber { get; set; }
        public string SearchResultsDescription { get; set; }
        public List<KeyValuePair<string, string>> ProductAttrbiteKeyValuePairList { get; set; }
        public CMS.DocumentEngine.TreeNodeCollection Children { get; }
        // Maps the data from the Recessed page type's fields to the view model properties
        //ProductRecessed productPage
        public ProductRecessedViewModel(ProductRecessed productPage)
        {
            Name = productPage.DocumentName;
            ID = productPage.Fields.ID;
            NodeID = productPage.NodeID;
            GUID = productPage.NodeGUID;
            //NodeAliasPath
            NodeAliasPath = productPage.NodeAliasPath;
            MainImage = productPage.Fields.FullSize;
            MainImageAlt = "";// productPage.Fields.MainImageAlt;
            Description = productPage.Fields.Description;
            Type = productPage.Fields.ProductType;
            Source = productPage.Fields.LightSource;
            Depth = productPage.Fields.FixtureDepthDom;
            ApretureSize = productPage.Fields.ApertureFamilyDom;
            FormFactor = productPage.Fields.FormFactor;
            Wattage = productPage.Fields.LumensWatts;
            DeliveredLumens = productPage.Fields.LumensWatts;
            BeamSpread = productPage.Fields.BeamAngle;
            OpticalDistribution = productPage.Fields.BeamAngle;
            ProductRelationships = productPage.Fields.ProductRelationships;
            NodeHasChildren = productPage.NodeHasChildren;
            Children = productPage.Children;
            Application = productPage.Application;
            LightingApplication = productPage.LightingApplication;
            ProductFilterQueryString = string.Empty;
            TrimShape = productPage.TrimShape;
            Construction = productPage.Construction;
            FlangeType = productPage.FlangeType;
            Regress = productPage.Regress;
            FixtureType = productPage.FixtureType;
            Profile = productPage.Profile;
            LightSource = productPage.Fields.LightSource;
            OpMounting = productPage.OpMounting;
            ModelNumber = productPage.ModelNumberDom;
            SearchResultsDescription = productPage.SearchResultsDescription;
            ProductAttrbiteKeyValuePairList = new List<KeyValuePair<string, string>>();
            //if (!string.IsNullOrEmpty(Depth))
            //{
            //    ProductFilterQueryString = "&Depth=" + Depth;
            //}
            //if (!string.IsNullOrEmpty(ApretureSize))
            //{
            //    ProductFilterQueryString = "&ApretureSize=" + ApretureSize;
            //}
            //if (!string.IsNullOrEmpty(Wattage))
            //{
            //    ProductFilterQueryString = "&Wattage=" + Wattage;
            //}
            //if (!string.IsNullOrEmpty(DeliveredLumens))
            //{
            //    ProductFilterQueryString = "&DeliveredLumens=" + DeliveredLumens;
            //}
            //if (!string.IsNullOrEmpty(BeamSpread))
            //{
            //    ProductFilterQueryString = "&BeamSpread=" + BeamSpread;
            //}
            if (!string.IsNullOrEmpty(Source))
            {
                ProductFilterQueryString = "lightsource=" + Source;
                ProductAttrbiteKeyValuePairList.Add(new KeyValuePair<string, string>("lightsource", Source));
            }
            if (!string.IsNullOrEmpty(Type))
            {
                ProductFilterQueryString = "producttype=" + Type;
                ProductAttrbiteKeyValuePairList.Add(new KeyValuePair<string, string>("producttype", Type));
            }
            if (!string.IsNullOrEmpty(ApretureSize))
            {
                ProductFilterQueryString = "aperturefamilydom=" + ApretureSize;
                ProductAttrbiteKeyValuePairList.Add(new KeyValuePair<string, string>("aperturefamilydom", ApretureSize));
            }
            if (!string.IsNullOrEmpty(FormFactor))
            {
                ProductFilterQueryString = "formfactor=" + FormFactor;
                ProductAttrbiteKeyValuePairList.Add(new KeyValuePair<string, string>("formfactor", FormFactor));
            }
            if (!string.IsNullOrEmpty(Application))
            {
                ProductFilterQueryString += "&application=" + Application;
                ProductAttrbiteKeyValuePairList.Add(new KeyValuePair<string, string>("application", Application));
            }
            if (!string.IsNullOrEmpty(TrimShape))
            {
                ProductFilterQueryString += "&trimshape=" + TrimShape;
                ProductAttrbiteKeyValuePairList.Add(new KeyValuePair<string, string>("trimshape", TrimShape));
            }
            if (!string.IsNullOrEmpty(Regress))
            {
                ProductFilterQueryString += "&regress=" + Regress;
                ProductAttrbiteKeyValuePairList.Add(new KeyValuePair<string, string>("regress", Regress));
            }
            if (!string.IsNullOrEmpty(FixtureType))
            {
                ProductFilterQueryString += "&fixturetype=" + FixtureType;
                ProductAttrbiteKeyValuePairList.Add(new KeyValuePair<string, string>("fixturetype", FixtureType));
            }
            if (!string.IsNullOrEmpty(FlangeType))
            {
                ProductFilterQueryString += "&flangetype=" + FlangeType;
                ProductAttrbiteKeyValuePairList.Add(new KeyValuePair<string, string>("flangetype", FlangeType));
            }

            if (!string.IsNullOrEmpty(OpMounting))
            {
                ProductFilterQueryString += "&opmounting=" + OpMounting;
                ProductAttrbiteKeyValuePairList.Add(new KeyValuePair<string, string>("opmounting", OpMounting));
            }
            if (!string.IsNullOrEmpty(Construction))
            {
                ProductFilterQueryString += "&construction=" + Construction;
                ProductAttrbiteKeyValuePairList.Add(new KeyValuePair<string, string>("construction", Construction));
            }
        }
        public ProductRecessedViewModel()
        { }
    }
}