using CMS.DocumentEngine.Types.Lucifer;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LuciferLighting.Models
{
	public class ProductSpecSheetViewModel
    {
        public string Name { get; }
        public int ID { get; }
        public int NodeID { get; }
        public System.Guid GUID { get; }
        public string CultureType { get; }
        public string Type { get; }
        public string Sheet { get; }
        public string SheetLink { get; set; }
        public string ExcludeFromCulture { get; }

        // Maps the data from the ProductSpecSheetViewModel page type's fields to the view model properties
        public ProductSpecSheetViewModel(SpecSheets specSheets)
        {
            Name = specSheets.DocumentName;
            ID = specSheets.Fields.ID;
            NodeID = specSheets.NodeID;
            GUID = specSheets.NodeGUID;
            CultureType = specSheets.CultureType;
            Type = specSheets.Type;
            Sheet = specSheets.Sheet;
            ExcludeFromCulture = specSheets.ExcludeFromCulture;
            SheetLink = "";
        }
    }
}