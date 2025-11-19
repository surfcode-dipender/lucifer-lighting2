using CMS.DocumentEngine.Types.Lucifer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LuciferLighting.Models
{
	public class ProductFamilyAwardViewModel
    {
        public string Name { get; }
        public int ID { get; }
        public int NodeID { get; }
        public System.Guid GUID { get; }
        public string Image { get; }
        public string ImageAltText { get; }
        public string Description { get; }
        public bool IsFeaturedInteractiveImage { get; }
        public string InteractiveGroup { get; }
        public string InteractiveOption { get; }
        public int ItemOrder { get; }

        // Maps the data from the ProductFamilyAwardViewModel page type's fields to the view model properties
        public ProductFamilyAwardViewModel(ProductFamilyAwards productFamilyAward)
        {
            ItemOrder = 1;
            Name = productFamilyAward.DocumentName;
            ID = productFamilyAward.Fields.ID;
            NodeID = productFamilyAward.NodeID;
            GUID = productFamilyAward.NodeGUID;
            Image = productFamilyAward.Image;
            ImageAltText = productFamilyAward.ImageAltText;
            Description = productFamilyAward.Description;
            IsFeaturedInteractiveImage = productFamilyAward.IsFeaturedInteractiveImage;
            InteractiveGroup = productFamilyAward.InteractiveGroup;
            InteractiveOption = productFamilyAward.InteractiveOption;
            ItemOrder = Convert.ToInt16(productFamilyAward.ItemOrder);
        }
    }
}