using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LuciferLighting.Models
{
    public class RelatedProductViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string Description { get; set; }
        public string AliasPath { get; set; }
        public Guid NodeGuid { get; set; }
        public string Image { get; set; }
        public string ProductFilterQueryString { get; set; }
        //public RelatedProductViewModel(List<RelatedProductViewModel>)
        //ProductId =
        //}
    }

}