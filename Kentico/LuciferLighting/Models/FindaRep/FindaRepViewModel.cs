using System;
using System.Collections.Generic;
using CMS.DocumentEngine.Types.Lucifer;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LuciferLighting.Models
{
    public class FindaRepViewModel 
    {
        public int ItemID { get; set; }
        public string RepState { get; set; }
        public string RepName { get; set; }
        public string RepAddress { get; set; }
        public string RepAddress2 { get; set; }
        public string RepAddress3 { get; set; }
        public string RepAddress4 { get; set; }
        public string RepPhone { get; set; }
        public string RepFax { get;  set; }
        public string RepContact { get;  set; }
        public string RepWebsite { get;  set; }
        public bool  NoAction { get; set; }
    }
}