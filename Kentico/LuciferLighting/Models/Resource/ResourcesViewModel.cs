using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using CMS.DocumentEngine.Types.CMS;
using CMS.DocumentEngine.Types.Lucifer;
using LuciferLighting.Models;

namespace LuciferLighting.Models
{
    public class LiteratureResourcesViewModel
    {
        public int LiteratureResourceID { get; }
        public string ResourceParent { get; set; }
        public string ResourceName { get; set; }
        public string Category { get; set; }
        public string Thumbnail { get; set; }
        public string ResourceAsset { get; set; }
        public string Description { get; set; }
        public string ExcludeFromCulture { get; set; }
        public LiteratureResourcesViewModel literatureResourcesViewModel { get; set; }
        public List<LiteratureResourcesViewModel> listLiteratureResourcesViewModel { get; set; }
        public LiteratureResourcesViewModel()
        {
                   
        }
    }

    public class TechGuideResourcesViewModel
    {
        public int TechGuideID { get; }
        public string ResourceParent { get; set; }
        public string ResourceName { get; set; }
        public string ResourceAsset { get; set; }
        public string SearchTerms { get; set; }
        public string ExcludeFromCulture { get; set; }
        public List<TechGuideResourcesViewModel> listTechGuideResourcesViewModel { get; set; }
        public TechGuideResourcesViewModel()
        {
            
        }
    }
    public class PressResourcesViewModel
    {
        public int PressArticleID { get; }
        public string ResourceParent { get; set; }
        public string Title { get; set; }
        public string Name { get; set; }
        public string Date { get; set; }
        public string LinkText { get; set; }
        public string Link { get; set; }
        public string Image { get; set; }
        public PressResourcesViewModel pressResourcesViewModel { get; set; }
        public List<PressResourcesViewModel> listPressResourcesViewModel { get; set; }
        public PressResourcesViewModel()
        {

        }
    }

    public class PhotometryResourcesViewModel
    {
        public int LuciferPhotometryID { get; }
        public string ResourceParent { get; set; }
        public string ResourceName { get; set; }
        public string ResourceAsset { get; set; }
        public string ExcludedFromCulture { get; set; }
        public List<PhotometryResourcesViewModel> listPhotometryResourcesViewModel { get; set; }
        public PhotometryResourcesViewModel()
        {

        }
    }

    public class CommonResourceModel
    {
        public string Name { get; set; }
        public string ResourceParent { get; set; }
        public string ResourceAsset { get; set; }
        public string Image { get; set; }
        public string LinkText { get; set; }
    }
}