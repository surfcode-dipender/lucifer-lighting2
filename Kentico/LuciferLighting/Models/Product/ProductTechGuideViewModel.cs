using CMS.DocumentEngine.Types.Lucifer;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LuciferLighting.Models
{
	public class ProductTechGuideViewModel
    {
        public string Name { get; }
        public int ID { get; }
        public int NodeID { get; }
        public System.Guid GUID { get; }
        public string ResourceName { get; }
        public string ResourceAsset { get; }
        public string ExcludeFromCulture { get; }

        // Maps the data from the techGuide page type's fields to the view model properties
        public ProductTechGuideViewModel(TechGuide techGuide)
        {
            Name = techGuide.DocumentName;
            ID = techGuide.Fields.ID;
            NodeID = techGuide.NodeID;
            GUID = techGuide.NodeGUID;
            ResourceName = techGuide.ResourceName;
            ResourceAsset = techGuide.ResourceAsset;
            ExcludeFromCulture = techGuide.ExcludeFromCulture;
        }
    }
}