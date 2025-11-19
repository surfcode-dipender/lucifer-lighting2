using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using CMS.DocumentEngine.Types.CMS;
using CMS.DocumentEngine.Types.Lucifer;
using LuciferLighting.Models;

namespace LuciferLighting.Models
{
    public class GalleryViewModel
    {
        public int ImageGalleryID { get; }
        public string GalleryName { get; set; }
        public string GalleryDescription { get; }
        public Guid GalleryTeaserImage { get; }
        public string ImageUrl { get; set; }
        public GalleryImageViewModel galleryImageViewModel { get; set; }
        public List<GalleryImageViewModel> listGalleryImageViewModel { get; set; }
        public List<ImageGalleryImageViewModel> imageGalleryImageViewModel { get; set; }
        public List<RelatedProductViewModel> relatedProductViewModel { get; set; }
        public List<Paging> pagings { get; set; }
        public int TotalRecords { get; set; }

        public GalleryViewModel(CMS.DocumentEngine.Types.CMS.ImageGallery galleryPage)
        {
            ImageGalleryID = galleryPage.ImageGalleryID;
            GalleryName = galleryPage.GalleryName;
            GalleryDescription = galleryPage.GalleryDescription;
            GalleryTeaserImage = galleryPage.GalleryTeaserImage;
            //TotalRecords = galleryPage.TotalRecords;
        }
        public GalleryViewModel()
        {
           
        }
    }
}