using CMS.DocumentEngine.Types.Lucifer;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LuciferLighting.Models
{
	public class ProductVideoViewModel
    {
        public string DisplayName { get; set; }
        public int ID { get; set; }
       // public int NodeID { get; set; }
       // public System.Guid GUID { get; set; }
        public string VideoURL { get; set; }
        public string VideoThumbnail { get; set; }
        //public string ExcludeFromCulture { get; }

        // Maps the data from the Video page type's fields to the view model properties
        //public ProductVideoViewModel(TechGuide techGuide)
        //{
        //    DisplayName = techGuide.DocumentName;
        //    ID = techGuide.Fields.ID;
        //    NodeID = techGuide.NodeID;
        //    GUID = techGuide.NodeGUID;
        //    VideoURL = techGuide.ResourceName;
        //    VideoThumbnail = techGuide.ResourceAsset;
        //    //ExcludeFromCulture = techGuide.ExcludeFromCulture;
        //}
    }
}