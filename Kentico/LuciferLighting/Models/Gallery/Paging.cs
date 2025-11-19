using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using CMS.DocumentEngine.Types.CMS;
using CMS.DocumentEngine.Types.Lucifer;
using LuciferLighting.Models;

namespace LuciferLighting.Models
{
    public class Paging
    {
        public int CurrentPage { get; set; }
        public int FirstIndex { get; set; }
        public int LastIndex { get; set; }
        public int LastPage { get; set; }
        public string QueryString { get; set; }
        public int PageSize { get; set; }
        public int TotalRecords { get; set; }
    }
}
