using System.Collections.Generic;
using System.Web.Mvc;
using CMS.DocumentEngine.Types.Lucifer;
using CMS.SiteProvider;
using Kentico.PageBuilder.Web.Mvc;
using Kentico.Web.Mvc;
using LuciferLighting.Models;
using CMS.CustomTables.Types.Customtable_lucifer;
using CMS.CustomTables;
using System;
using System.Text;
using CMS.DataEngine;
using CMS.Helpers;
using CMS.DocumentEngine;
using CMS.MediaLibrary;
using CMS.EventLog;

namespace LuciferLighting.Controllers
{
    public class FindaRepController : Controller
    {
        // GET: FindaRep
        public ActionResult Index()
        {
            try
            {
                string preferredCultureCode = !string.IsNullOrEmpty(CultureHelper.GetOriginalPreferredCulture()) ? CultureHelper.GetOriginalPreferredCulture() : CultureHelper.PreferredUICultureInfo.Name;

                List<FindaRepViewModel> findaRepViewModelVM = new List<FindaRepViewModel>();
                var repItems = new List<FindaRepViewModel>();
                string tableNameFilterStates = "customtable_lucifer.LuciferReps";
                DataClassInfo customTableLuciferReps = DataClassInfoProvider.GetDataClassInfo(tableNameFilterStates);
                var isInterNational = preferredCultureCode.ToLower() == "en-gb" ? true : false;
                var whereClause = isInterNational ? " int=1" : " IsNull(int,0) <> 1";
                if (customTableLuciferReps != null)
                {
                    var records = CustomTableItemProvider.GetItems(tableNameFilterStates).Where(whereClause).OrderBy("ItemOrder");
                    //Get Unieque state from reps
                    if (records.Count > 0)
                    {
                        foreach (var record in records)
                        {
                            var repItem = new FindaRepViewModel();
                            repItem.ItemID = Convert.ToInt16(record["ItemID"]);
                            repItem.RepState= Convert.ToString(record["RepState"]);
                            repItem.RepName = Convert.ToString(record["RepName"]);
                            repItem.RepAddress = Convert.ToString(record["RepAddress"]);
                            repItem.RepAddress2 = Convert.ToString(record["RepAddress2"]);
                            repItem.RepAddress3 = Convert.ToString(record["RepAddress3"]);
                            repItem.RepAddress4 = Convert.ToString(record["RepAddress4"]);
                            repItem.RepPhone = Convert.ToString(record["RepPhone"]);
                            repItem.RepFax = Convert.ToString(record["RepFax"]);
                            repItem.RepContact = Convert.ToString(record["RepContact"]);
                            repItem.RepWebsite = Convert.ToString(record["RepWebsite"]);
                            repItem.NoAction = Convert.ToBoolean(record["NoAction"]);

                            repItems.Add(repItem);
                        }
                    }
                 

                }
                return View(repItems);
            }
            catch (Exception ex)
            {

                EventLogProvider.LogEvent(EventType.INFORMATION, "FindaRepController.cs > Index", "", ex.Message);
                return null;
            }
          
        }
    }
}