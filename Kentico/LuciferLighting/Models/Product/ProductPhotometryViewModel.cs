using CMS.DocumentEngine.Types.Lucifer;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LuciferLighting.Models
{
	public class ProductPhotometryViewModel
    {
        public string Name { get; }
        public int ID { get; }
        public int NodeID { get; }
        public System.Guid GUID { get; }
        public string ResourceName { get; }
        public string ResourceAsset { get; }
        public string ExcludeFromCulture { get; }
        public string SheetLink { get; set; }
        // Maps the data from the ProductPhotometry page type's fields to the view model properties
        public ProductPhotometryViewModel(LuciferPhotometry luciferPhotometry)
        {
            Name = luciferPhotometry.DocumentName;
            ID = luciferPhotometry.Fields.ID;
            NodeID = luciferPhotometry.NodeID;
            GUID = luciferPhotometry.NodeGUID;
            ResourceName = luciferPhotometry.ResourceName;
            ResourceAsset = luciferPhotometry.ResourceAsset;
            ExcludeFromCulture = luciferPhotometry.ExcludeFromCulture;
            SheetLink = "";
        }
    }
}