using CMS.Helpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Mvc;

namespace LuciferLighting.Helpers
{
    public class CultureFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var currentCulture = Convert.ToString(filterContext.HttpContext.Request.QueryString["int"]);
            var cultureCode = "en-US";
            if (!String.IsNullOrEmpty(currentCulture))
            {
                var isInterNational = currentCulture == "true" ? true : false;
                HttpCookie cultureCookie = new HttpCookie("CMSPreferredUICulture");
                cultureCookie.Value = isInterNational ? "en-GB" : "en-US";
                cultureCode = isInterNational ? "en-GB" : "en-US";
                filterContext.HttpContext.Response.Cookies.Add(cultureCookie);
            }
            else
            {
                HttpCookie cookie = filterContext.HttpContext.Request.Cookies.Get("CMSPreferredCulture");
                if (cookie != null)
                    cultureCode = cookie.Value;


            }
            filterContext.Controller.ViewBag.CurrentCulture = cultureCode;
            CultureHelper.SetPreferredUICultureCode(cultureCode);
            CultureHelper.SetPreferredCulture(cultureCode);
            base.OnActionExecuting(filterContext);
        }
    }
}