using CMS.DocumentEngine.Types.Lucifer;

namespace LuciferLighting.Models
{
    public class ImageGalleryImageViewModel
    {
        public int ImageGalleryImageID { get; }
        public string FullSize { get; set; }
        public string Description { get; }
        public string PhotoCredit { get; set; }
        public string PartNumber { get; set; }
        public string ProductTags { get; }        
        //public bool IsEligibleProdDetailImg { get; }
        //public long OrderNumber { get; }
        public string SpecSheet { get; set; }

        public ImageGalleryImageViewModel(ImageGalleryImage imageGalleryImage)
        {
            ImageGalleryImageID = imageGalleryImage.ImageGalleryImageID;
            FullSize = imageGalleryImage.FullSize;
            Description = imageGalleryImage.Description;
            ProductTags = imageGalleryImage.ProductTags;
            //IsEligibleProdDetailImg = imageGalleryImage.IsEligibleProdDetailImg;
            //OrderNumber = imageGalleryImage.OrderNumber;
            SpecSheet = imageGalleryImage.SpecSheet;
            PhotoCredit = imageGalleryImage.PhotoCredit;
            PartNumber = imageGalleryImage.PartNumber;
        }
        public ImageGalleryImageViewModel()
        {
        }
    }
}
