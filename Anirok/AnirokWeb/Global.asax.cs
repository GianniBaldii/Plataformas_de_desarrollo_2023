using AnirokWeb.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace AnirokWeb
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            // Desactiva la creación automática de la base de datos
            Database.SetInitializer<AnirokDbContext>(null);
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }

        protected void Application_Error()
        {
            var error = Server.GetLastError();
            if (error == null || new HttpException(null, error).GetHttpCode() != 404) return;

            Server.ClearError();
            MostrarPaginaNoEncontrada();
        }

        protected void Application_EndRequest()
        {
            // HttpNotFound() devuelve un estado 404 sin lanzar una excepción.
            if (Response.StatusCode == 404) MostrarPaginaNoEncontrada();
        }

        private void MostrarPaginaNoEncontrada()
        {
            const string clave = "Anirok.PaginaNoEncontrada";
            if (Context.Items[clave] != null) return;
            Context.Items[clave] = true;

            Response.Clear();
            Response.ContentType = "text/html";
            var ruta = new RouteData();
            ruta.Values["controller"] = "Error";
            ruta.Values["action"] = "NoEncontrado";

            using (var controller = new Controllers.ErrorController())
            {
                ((IController)controller).Execute(new RequestContext(new HttpContextWrapper(Context), ruta));
            }
        }
    }
}
