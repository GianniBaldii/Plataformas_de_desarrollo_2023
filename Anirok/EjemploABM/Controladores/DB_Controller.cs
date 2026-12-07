using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjemploABM.Controladores
{
    public static class DB_Controller
    {

        private const string LocalPassword = "Anirok_dev_2026!";

        private static string connectionString = "";
        public static SqlConnection connection;

        public static void initialize()
        {
            // Desktop usa siempre la instancia SQL Server del contenedor local.
            // No se toma una variable heredada por Visual Studio porque puede
            // contener una contraseña antigua y provocar "Login failed for user 'sa'".
            var builder = new SqlConnectionStringBuilder
            {
                DataSource = "localhost,1433",
                InitialCatalog = "anirok2",
                UserID = "sa",
                Password = LocalPassword,
                TrustServerCertificate = true
            };

            connectionString = builder.ToString();

            connection = new SqlConnection(connectionString);

            Trace.WriteLine("Conexion a la DB: servidor localhost,1433 / base anirok2");

        }

        public static SqlConnection CrearConexion()
        {
            // Cada operación obtiene una conexión nueva y determinística. Esto
            // evita reutilizar una conexión estática creada con una configuración
            // anterior por Visual Studio.
            return new SqlConnection(
                "Server=localhost,1433;Initial Catalog=anirok2;User ID=sa;Password="
                + LocalPassword + ";TrustServerCertificate=True");
        }

        public static void AsegurarTablasWeb()
        {
            const string script = @"
IF OBJECT_ID('dbo.contacto', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.contacto
    (
        id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        asunto NVARCHAR(80) NOT NULL,
        email NVARCHAR(150) NOT NULL,
        mensaje NVARCHAR(MAX) NOT NULL,
        fecha DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        estado NVARCHAR(20) NOT NULL DEFAULT 'Pendiente'
    );
END;
IF OBJECT_ID('dbo.email_envio', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.email_envio
    (
        id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        tipo NVARCHAR(30) NOT NULL,
        destinatario NVARCHAR(150) NOT NULL,
        asunto NVARCHAR(200) NOT NULL,
        cuerpo NVARCHAR(MAX) NOT NULL,
        adjunto VARBINARY(MAX) NULL,
        nombre_adjunto NVARCHAR(160) NULL,
        estado NVARCHAR(20) NOT NULL DEFAULT 'Pendiente',
        error NVARCHAR(1000) NULL,
        intentos INT NOT NULL DEFAULT 0,
        fecha DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        ultimo_intento DATETIME2 NULL
    );
END;";
            using (var db = CrearConexion())
            using (var command = new SqlCommand(script, db))
            {
                db.Open();
                command.ExecuteNonQuery();
            }
        }

    }
}
