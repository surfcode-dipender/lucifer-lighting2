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
    public class ProductFinderController : Controller
    {
        // GET: ProductFinder
        public ActionResult Index()
        {
            try
            {
                string preferredCultureCode = !string.IsNullOrEmpty(CultureHelper.GetOriginalPreferredCulture()) ? CultureHelper.GetOriginalPreferredCulture() : CultureHelper.PreferredUICultureInfo.Name;

                List<ProductCategoryFilterOptionViewModel> productCategoryFilterOptionsVM = new List<ProductCategoryFilterOptionViewModel>();
                var uniqueCatg = new List<string>();
                var whereClause = "IncludeInProductFinder = 'True'";
                string tableNameFilterCategories = "customtable_lucifer.ProductFilterCategories";
                DataClassInfo customTableProductFilterCategories = DataClassInfoProvider.GetDataClassInfo(tableNameFilterCategories);
                if (customTableProductFilterCategories != null)
                {
                    //var whereClause = "ItemID>0";
                    //pass order by also
                    var records = CustomTableItemProvider.GetItems(tableNameFilterCategories).Where(whereClause).OrderBy("ItemOrder");
                    
                    //Get Unieque categories from ProductFilterOptions for this ProductFamily
                    if (records.Count > 0)
                    {
                        foreach (var record in records)
                        {
                            uniqueCatg.Add( Convert.ToString(record["FilterCategoryCode"]));
                        }
                    }
                }
                string customTableClassName = ProductFilterOptionsItem.CLASS_NAME;
                // Gets the custom table
                DataClassInfo customTable = DataClassInfoProvider.GetDataClassInfo(customTableClassName);
                if (customTable != null)
                {
                    
                    //pass order by also
                    //var records = CustomTableItemProvider.GetItems(customTableClassName, whereClause, "FilterCategory ASC");
                    var records = CustomTableItemProvider.GetItems(customTableClassName).Where(whereClause).OrderBy("FilterOrder");
                    
                    //Get filter checkboxes for Unieque categories from ProductFilterOptions for this ProductFamily
                    foreach (var catg in uniqueCatg)
                    {
                        ProductCategoryFilterOptionViewModel cFilterOptions = new ProductCategoryFilterOptionViewModel();
                        cFilterOptions.FilterCategory = catg;
                       var fOptions = new List<ProductFilterOptionViewModel>();
                        foreach (var record in records)
                        {
                            if (record["FilterCategory"].ToString() == catg)
                            {
                                var fOption = new ProductFilterOptionViewModel();
                                fOption.ItemID = Convert.ToInt16(record["ItemID"]);
                                fOption.FilterCategory = Convert.ToString(record["FilterCategory"]);
                                fOption.FilterCategoryDisplayName = Convert.ToString(record["FilterCategory"]);
                                fOption.FilterOption = Convert.ToString(record["FilterOption"]);
                                fOption.FilterOptionValue = Convert.ToString(record["FilterOptionValue"]);
                                fOption.FilterOptionImage = Convert.ToString(record["FilterOptionImage"]);
                                fOption.Culture= Convert.ToString(record["Culture"]);
                                fOption.ProductFamilies =Convert.ToString(record["ProductFamilies"]);
                                fOptions.Add(fOption);
                            }
                        }
                        cFilterOptions.FilterOptions = fOptions;
                        cFilterOptions.FilterCategoryDisplayName = catg;
                        cFilterOptions.FilterCategoryDisplayName = ResHelper.GetString("LL_" + catg);
                        productCategoryFilterOptionsVM.Add(cFilterOptions);
                    }
                }

                return View(productCategoryFilterOptionsVM);
            }
            catch (Exception ex)
            {
                EventLogProvider.LogEvent(EventType.INFORMATION, "ProductFinderController.cs > Index", "", ex.Message);
                return null;
            }
        }
    }
}