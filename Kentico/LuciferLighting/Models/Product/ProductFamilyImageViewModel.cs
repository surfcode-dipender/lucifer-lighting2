using CMS.DocumentEngine.Types.Lucifer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LuciferLighting.Models
{
	public class ProductFamilyImageViewModel
    {
        public string Name { get; }
        public int ID { get; }
        public int NodeID { get; }
        public System.Guid GUID { get; }
        public string Image { get; }
        public string ImageFullSize { get; }
        public string ImageAltText { get; }
        public string Description { get; }
        public bool IsFeaturedInteractiveImage { get; }
        public string InteractiveGroup { get; }
        public string InteractiveOption { get; }
        public int ItemOrder { get; }

        // Maps the data from the ProductFamilyImage page type's fields to the view model properties
        public ProductFamilyImageViewModel(ProductFamilyImages productFamilyImage)
        {
            ItemOrder = 1;
            Name = productFamilyImage.DocumentName;
            ID = productFamilyImage.Fields.ID;
            NodeID = productFamilyImage.NodeID;
            GUID = productFamilyImage.NodeGUID;
            Image = productFamilyImage.Image;
            ImageFullSize = productFamilyImage.ImageFullSize;
            ImageAltText = productFamilyImage.ImageAltText;
            Description = productFamilyImage.Description;
            IsFeaturedInteractiveImage = productFamilyImage.IsFeaturedInteractiveImage;
            InteractiveGroup = productFamilyImage.InteractiveGroup;
            InteractiveOption = productFamilyImage.InteractiveOption;
            ItemOrder = Convert.ToInt16(productFamilyImage.ItemOrder);
        }
    }
}