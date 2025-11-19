using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CMS.DataEngine;
using CMS.Helpers;
using LuciferLighting.Models;

namespace LuciferLighting.Controllers
{
    public class PagingController : Controller
    {
        #region Paging Control
        /// <summary>
        /// 
        /// </summary>
        /// <param name="totalRecords"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [ChildActionOnly]
        public ActionResult Paging(int totalRecords, int pageSize = -1, int currentPage = -1,string queryString="")
        {
            currentPage = QueryHelper.GetInteger("page", 1);
            if (pageSize == -1)
            {
                pageSize = SettingsKeyInfoProvider.GetIntValue("gallery_pagesize");
            }
            if (currentPage <= 0)
            {
                if (QueryHelper.GetInteger("page", 0) < 0)
                {
                    currentPage = 1;
                }
            }

            if (totalRecords <= 0 || totalRecords <= pageSize) { return PartialView("Paging"); }

            Paging paging = new Paging
            {
                LastPage = totalRecords = PageCount(totalRecords, pageSize)
            };

            if (currentPage < 1)
            {
                currentPage = 1;
            }
            paging.FirstIndex = currentPage < 3 ? 1 : currentPage - 2;

            if (paging.FirstIndex > totalRecords - 4)
                paging.FirstIndex = totalRecords - 3;
            paging.LastIndex = paging.FirstIndex + 4;
            if (paging.FirstIndex < 1)
            {
                paging.FirstIndex = 1;
            }
            paging.CurrentPage = currentPage;
            {
                if(string.IsNullOrEmpty(queryString))
                    queryString=System.Web.HttpContext.Current.Request.Url.AbsoluteUri;
                var url = queryString;// System.Web.HttpContext.Current.Request.Url.AbsoluteUri;
                if (url.Contains("getGalleriesData"))
                {
                    url = url.Replace("getGalleriesData", string.Empty);
                }
                if (url.Contains("Search/GetResourceData"))
                {
                    url = url.Replace("Search/GetResourceData", "Search-Results").Replace("&currenttab=null", "").Replace("&currenttab=media", "").Replace("&currenttab=project", "")+ "&currenttab=resource";
                }
                if (url.Contains("Search/GetProjectData"))
                {
                    url = url.Replace("Search/GetProjectData", "Search-Results").Replace("&currenttab=null", "").Replace("&currenttab=media", "").Replace("&currenttab=resource", "") + "&currenttab=project";
                }
                if (url.Contains("getProjectTypeAndLightingApplicationGalleries"))
                {
                    url = url.Replace("getProjectTypeAndLightingApplicationGalleries", "General");
                }
                if (url.Contains("GetSearchedProduct"))
                {
                    url = url.Replace("/GetSearchedProduct", "") + "?SearchText=" + TempData["SearchText"];
                }
                if(url.Contains("getDownloadFiltersData"))
                {
                    url = url.Replace("getDownloadFiltersData", "General");
                }
                paging.QueryString = RemoveQueryStringByKey(url, "page");
            }
            return PartialView(paging);

        }
        static string RemoveQueryStringByKey(string url, string key)
        {
            var uri = new Uri(url);

            // this gets all the query string key value pairs as a collection
            var newQueryString = HttpUtility.ParseQueryString(uri.Query);

            // this removes the key if exists
            newQueryString.Remove(key);

            // this gets the page path from root without QueryString
            string pagePathWithoutQueryString = uri.GetLeftPart(UriPartial.Path) + "?";

            return newQueryString.Count > 0
                ? String.Format("{0}{1}", pagePathWithoutQueryString, newQueryString)
                : pagePathWithoutQueryString;
        }
        public int PageCount(int total, int pageSize)
        {
            return total % pageSize == 0 ? total / pageSize : total / pageSize + 1;

        }
        #endregion

    }
}
