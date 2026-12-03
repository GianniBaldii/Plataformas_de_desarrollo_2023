using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace AnirokWeb
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
                name: "ImagenProducto",
                url: "Producto/Imagen",
                defaults: new { controller = "Producto", action = "Imagen" }
            );

            routes.MapRoute(
                name: "BuscarProducto",
                url: "Producto/Buscar",
                defaults: new { controller = "Producto", action = "Buscar" }
            );

            // Nueva ruta para manejar las categorías de productos
            routes.MapRoute(
                name: "Categoria",
                url: "Producto/{nombreCategoria}",
                defaults: new { controller = "Producto", action = "Categoria", nombreCategoria = UrlParameter.Optional }
            );

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}
