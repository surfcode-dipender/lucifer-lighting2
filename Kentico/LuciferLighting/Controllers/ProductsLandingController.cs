using System.Collections.Generic;
using System.Web.Mvc;
using CMS.DocumentEngine.Types.Lucifer;
using CMS.Helpers;
using CMS.SiteProvider;
using Kentico.PageBuilder.Web.Mvc;
using Kentico.Web.Mvc;
using LuciferLighting.Models;
using CMS.EventLog;
using System;

namespace LuciferLighting.Controllers
{
    public class ProductsLandingController : Controller
    {
        // GET: ProductsLanding
        public ActionResult Index()
        {
            try
            {
                var currentCulture = CultureHelper.GetOriginalPreferredCulture();
                var isInterNational = Convert.ToString(Request.QueryString["int"]) == "true" ? true : false;
                currentCulture = isInterNational ? "en-GB" : currentCulture;
                // Retrieves the Product Landing page using the 'GetProductsLanding' method from the page type's generated provider
                ProductsLanding productsLandingNode = ProductsLandingProvider.GetProductsLanding("/Products", "", SiteContext.CurrentSiteName)
                                            .Columns("DocumentName", "DocumentID");

                // Returns a 404 error if retrieval is unsuccessful
                if (productsLandingNode == null)
                {
                    return HttpNotFound();
                }

                // Creates a new ProductLandingViewModel instance based on the page data
                var productsLandingVM = new ProductsLandingViewModel(productsLandingNode);

                //Get the Pages under Products folder and categories the ProductFamilies
                var pfDDLVM = new List<ProductFamilyViewModel>();
                var pfVM = new List<ProductFamilyViewModel>();
                // var childProductsFolders = ProductsLandingProvider.GetProductsLandings();
                var productFamilyVMs = ProductFamilyProvider.GetProductFamilies().Culture(currentCulture).OrderBy("ItemOrder");
                var listCategory = new List<string> {
                   "RECESSED",
                   "SURFACE MOUNT",
                   "PATHWAY LIGHTING",
                   "PUK",
                   "LIGHTING STRIP"
            };
                foreach (var catg in listCategory)
                {
                    foreach (var productFamilyVM in productFamilyVMs)
                    {
                        //Get Parent's Parent because we have parent folder with same name as of ProductFamily then parent category folder (Recessed/Surface Mount)
                        var parentTreeNode = productFamilyVM.Parent.Parent;
                        if (catg == parentTreeNode.DocumentName.ToUpper().Trim())
                        {
                            ProductFamilyViewModel tPFVM = new ProductFamilyViewModel(productFamilyVM);
                            tPFVM.ProductFamilyParent = parentTreeNode.DocumentName.ToUpper().Trim();
                            tPFVM.Category = parentTreeNode.DocumentName.ToUpper().Trim();
                            pfDDLVM.Add(tPFVM);
                        }

                    }
                }
                foreach (var productFamilyVM in productFamilyVMs)
                {
                    //Get Parent's Parent because we have parent folder with same name as of ProductFamily then parent category folder (Recessed/Surface Mount)
                    var parentTreeNode = productFamilyVM.Parent.Parent;
                        ProductFamilyViewModel tPFVM = new ProductFamilyViewModel(productFamilyVM);
                        tPFVM.ProductFamilyParent = parentTreeNode.DocumentName.ToUpper().Trim();
                        tPFVM.Category = parentTreeNode.DocumentName.ToUpper().Trim();
                        pfVM.Add(tPFVM);
                }
                productsLandingVM.productFamilyDDLVM = pfDDLVM;
                productsLandingVM.productFamilyVM = pfVM;

                // Initializes the page builder with the DocumentID of the page
                HttpContext.Kentico().PageBuilder().Initialize(productsLandingNode.DocumentID);

                return View(productsLandingVM);
            }
            catch (Exception ex)
            {
                EventLogProvider.LogEvent(EventType.INFORMATION, "ProductsLandingController.cs > Index", "", ex.Message);
                return null;
            }
        }
    }

}