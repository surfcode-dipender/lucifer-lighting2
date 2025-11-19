using CMS.DocumentEngine.Types.Lucifer;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LuciferLighting.Models
{
	public class ProductBaseViewModel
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
        public bool NodeHasChildren { get; }
        public CMS.DocumentEngine.TreeNodeCollection Children { get; }

        // Maps the data from the Base Product page type's fields to the view model properties
        public ProductBaseViewModel(Product productPage)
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
            //Type = productPage.Fields.ProductType;
            Source = productPage.Fields.LightSource;
           // Depth = productPage.Fields.FixtureDepthDom;
           // ApretureSize = productPage.Fields.ApertureFamilyDom;
            Wattage = productPage.Fields.LumensWatts;
            DeliveredLumens = productPage.Fields.LumensWatts;
            BeamSpread = productPage.Fields.BeamAngle;
            OpticalDistribution = productPage.Fields.BeamAngle;
            //ProductRelationships = productPage.Fields.ProductRelationships;
            NodeHasChildren = productPage.NodeHasChildren;
            Children = productPage.Children;
        }
    }
}