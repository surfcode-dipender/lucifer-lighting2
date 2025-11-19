using CMS.DocumentEngine.Types.Lucifer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LuciferLighting.Models
{
    public class GalleryImageViewModel
    {
        public int ImageGalleryID { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public string InteriorExterior { get; set;}
        public string ProjectType { get; set; }
        public string Architecture { get; set; }
        public string InteriorDesign { get; set; }
        public string LightingDesign { get; set; }
        public string LightingApplication { get; set; }
        public string ExcludeFromCulture { get; set; }

        public string NodeName { get; set; }
        public string NodeAliasPath { get; set; }
        public Guid NodeGuid { get; set; }
        public string ImageUrl { get; set; }
        public string ImagesDownload { get; }
        public int TotalRecords { get; set; }        
        public GalleryImageViewModel() { }

        public GalleryImageViewModel(ImageGallery imageGallery)
        {
            ImageGalleryID = imageGallery.ImageGalleryID;
            Name = imageGallery.Name;
            ImagesDownload = imageGallery.ImagesDownload;
            Location = imageGallery.Location;
            InteriorExterior = imageGallery.InteriorExterior;
            ProjectType = imageGallery.ProjectType;
            LightingApplication = imageGallery.LightingApplication;
            ExcludeFromCulture = imageGallery.ExcludeFromCulture;
            LightingDesign = imageGallery.LightingDesign;
            InteriorDesign = imageGallery.InteriorDesign;
            Architecture = imageGallery.Architecture;
            NodeName = imageGallery.NodeName;
            NodeAliasPath = imageGallery.NodeAliasPath;
            NodeGuid = imageGallery.NodeGUID;
            TotalRecords = imageGallery.TotalRows;
            Architecture = imageGallery.Architecture;
            InteriorDesign = imageGallery.InteriorDesign;
            LightingDesign = imageGallery.LightingDesign;
        }
    }
}