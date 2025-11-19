using System.Web.Mvc;

namespace LuciferLighting.Controllers
{
    public class HttpErrorsController : Controller
    {
        public ActionResult NotFound()
        {
            Response.StatusCode = 404;

            //return HttpNotFound();
            return View();
        }
    }
}