using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Configuration;
using System.IO;

namespace AnirokWeb.Models
{
    public class AnirokDbContext : DbContext
    {
        public AnirokDbContext() : base(ResolveConnectionString())
        {
            Database.SetInitializer<AnirokDbContext>(null);
            this.Configuration.LazyLoadingEnabled = false;
        }

        internal static string ResolveConnectionString()
        {
            const string nombreVariable = "ANIROK_DB_CONNECTION";
            var conexion = Environment.GetEnvironmentVariable(nombreVariable);
            if (!string.IsNullOrWhiteSpace(conexion)) return conexion.Trim();

            // Permite iniciar desde Visual Studio sin depender del entorno de PowerShell.
            foreach (var inicio in new[] { AppDomain.CurrentDomain.BaseDirectory, Environment.CurrentDirectory })
            {
                var carpeta = new DirectoryInfo(inicio);
                while (carpeta != null)
                {
                    var archivo = Path.Combine(carpeta.FullName, ".env.local");
                    if (File.Exists(archivo))
                    {
                        foreach (var linea in File.ReadLines(archivo))
                        {
                            var texto = linea.Trim();
                            if (!texto.StartsWith(nombreVariable + "=", StringComparison.OrdinalIgnoreCase)) continue;
                            conexion = texto.Substring(nombreVariable.Length + 1).Trim().Trim('"');
                            if (!string.IsNullOrWhiteSpace(conexion)) return conexion;
                        }
                    }
                    carpeta = carpeta.Parent;
                }
            }

            // IIS Express iniciado desde Visual Studio no siempre hereda las
            // variables de PowerShell. Web.config mantiene la configuración
            // local necesaria para ese escenario y sigue siendo reemplazable
            // por ANIROK_DB_CONNECTION en producción.
            var configuracion = ConfigurationManager.ConnectionStrings["AnirokDbContext"];
            if (configuracion != null && !string.IsNullOrWhiteSpace(configuracion.ConnectionString))
                return configuracion.ConnectionString.Trim();

            throw new ConfigurationErrorsException(
                "Configurá ANIROK_DB_CONNECTION en las variables de entorno o en .env.local antes de iniciar Anirok Web.");
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();
            base.OnModelCreating(modelBuilder);
        }


        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Producto> Productos { get; set; }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<DetalleVenta> DetallesVenta { get; set; }

    }
}
