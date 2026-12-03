using System.Web;
using System.Web.Mvc;

namespace AnirokWeb.Controllers
{
    public class ErrorController : Controller
    {
        public ActionResult NoEncontrado()
        {
            Response.StatusCode = 404;
            Response.TrySkipIisCustomErrors = true;
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            return View("~/Views/Shared/NoEncontrado.cshtml");
        }
    }
}
