using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using CMS.CustomTables.Types.Customtable_lucifer;
namespace LuciferLighting.Models
{
    public class LightingApplicationviewModel
    {

        public string DisplayName { get;}
        public LightingApplicationviewModel(GalleryLightingApplicationItem gallaryLightingApplication)
        {
            DisplayName = gallaryLightingApplication.DisplayName;
        }
    }
}