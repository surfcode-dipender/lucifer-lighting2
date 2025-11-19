using System;
using System.Web;
using System.Web.Hosting;
using CMS.GlobalHelper;

namespace LuciferLighting
{
    /// <summary>
    /// Summary description for IpGeoCheck
    /// </summary>
    public class IpGeoCheck
    {
        public static void VerifyIpGeoLocation(object sender, EventArgs e)
        {
            if (HttpContext.Current.Request.Cookies["userCulture"] != null) return;

            // No cookie? Assume this is the user's first visit. Determine Ip2Location region.
            var ip2Location = new IP2Location.Component
            {
                IPDatabasePath = HostingEnvironment.MapPath(@"~\bin\IP2Location\IP-COUNTRY.BIN"),
                IPLicensePath = HostingEnvironment.MapPath(@"~\bin\IP2Location\license.key")
            };

            // Query to Database based on IP address to get country information.
            var result = new IP2Location.IPResult();
            result = ip2Location.IPQuery(HTTPHelper.UserHostAddress);

            // If verifiably not US or Canada, assign to International site. Otherwise, place in Domestic site
            var userCulture = "dom";
            if (result.Status == "OK" && result.CountryShort != "-")
            {
                if (result.CountryShort != "US" && result.CountryShort != "CA")
                {
                    userCulture = "int";
                }
            }
            
            // Write result to cookie. This cookie is also used on JS app side.
            var userCultureCookie = new HttpCookie("userCulture")
            {
                Value = userCulture,
                Expires = DateTime.Now.AddYears(1),
                HttpOnly = false,
                Path = "/",
                Secure = false
            };
            HttpContext.Current.Response.Cookies.Add(userCultureCookie);

            // Redirect user to International site if necessary
            if (userCulture == "int")
            {
                HttpContext.Current.Response.Redirect(UrlWithCulture(HttpContext.Current.Request.Url, userCulture));
            }
        }

        private static string UrlWithCulture(Uri original, string userCulture)
        {
            return String.Format("{0}://{1}{2}/{3}{4}",
                original.Scheme,
                original.Host,
                original.Port == 80 ? "" : original.Port.ToString(":0"),
                userCulture,
                original.PathAndQuery.Replace("/dom/", "/").Replace("/int/", "/"));
        }
    }   
}