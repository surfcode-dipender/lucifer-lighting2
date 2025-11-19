using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using CMS.CustomTables.Types.Customtable_lucifer;

namespace LuciferLighting.Models
{
    public class ProjectTypeViewModel
    {
        public string DisplayName { get; }

        public ProjectTypeViewModel(GalleryProjectTypeItem projectType)
        {
            DisplayName = projectType.DisplayName;
        }
    }
}