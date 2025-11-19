using ICSharpCode.SharpZipLib.Zip;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Hosting;

/// <summary>
/// Summary description for FileHelper
/// </summary>
public static class FileDownloadHelper
{
    //public static string GetSecureFileRootPath()
    //{
    //    string retval = string.Empty;

    //    string setting = ConfigurationManager.AppSettings["ciiSecureFileRoot"];
    //    if (!string.IsNullOrEmpty(setting))
    //    {
    //        if (setting.StartsWith("/") || setting.StartsWith("~/"))
    //        {
    //            //relative URL path
    //            return HttpContext.Current.Server.MapPath(setting);
    //        }
    //        else
    //        {
    //            //assume path as-is
    //            return setting;
    //        }
    //    }

    //    return retval;
    //}


    public static void StreamSecureFile(List<string> files)
    {            
        HttpContext.Current.Response.AddHeader("Content-Disposition", "inline; filename=download.zip");
        HttpContext.Current.Response.ContentType = "application/zip";

        using (var zipStream = new ZipOutputStream(HttpContext.Current.Response.OutputStream))
        {
            foreach (string filePath in files)
            {
                string file = filePath.IndexOf("?") > 0 ? HttpContext.Current.Server.UrlDecode(filePath.Substring(0,filePath.LastIndexOf("?"))).Trim() : HttpContext.Current.Server.UrlDecode(filePath).Trim();
                if (File.Exists(HttpContext.Current.Server.MapPath(file)))
                {
                    byte[] fileBytes = System.IO.File.ReadAllBytes(HttpContext.Current.Server.MapPath(file));

                    var fileEntry = new ZipEntry(Path.GetFileName(file))
                    {
                        Size = fileBytes.Length
                    };

                    zipStream.PutNextEntry(fileEntry);
                    zipStream.Write(fileBytes, 0, fileBytes.Length);
                }
            }

            zipStream.Flush();
            zipStream.Close();
        }
        HttpContext.Current.Response.End();
    }


}