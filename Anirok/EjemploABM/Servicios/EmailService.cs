using System;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Text;
using System.Data.SqlClient;
using EjemploABM.Controladores;
using System.IO;

namespace EjemploABM.Servicios
{
    internal static class EmailService
    {
        public static bool Configurado { get { return !string.IsNullOrWhiteSpace(GetSetting("ANIROK_SMTP_HOST")); } }

        public static void EnviarContraseñaTemporal(string destinatario, string nombre, string temporal)
        {
            var asunto = "Anirok - contraseña temporal";
            var cuerpo = "Hola " + nombre + ",\n\nTu contraseña temporal es: " + temporal + "\n\nIngresá y cambiala cuanto antes.";
            var id = Registrar("Reset contraseña", destinatario, asunto, cuerpo);
            try { EnviarInterno(destinatario, asunto, cuerpo); Marcar(id, "Enviado", null); }
            catch (Exception ex) { Marcar(id, "Fallido", ObtenerDetalle(ex)); throw; }
        }

        public static void EnviarContraseñaActualizada(string destinatario, string nombre, string contraseña, bool esTemporal)
        {
            var asunto = esTemporal ? "Anirok - contraseña temporal" : "Anirok - contraseña actualizada";
            var cuerpo = esTemporal
                ? "Hola " + nombre + ",\n\nTu contraseña temporal es: " + contraseña + "\n\nIngresá y cambiala cuanto antes."
                : "Hola " + nombre + ",\n\nLa contraseña de tu cuenta de Anirok fue actualizada por administración.\n\nTu nueva contraseña es: " + contraseña + "\n\nSi no reconocés este cambio, contactá a administración.";
            var id = Registrar(esTemporal ? "Reset contraseña" : "Cambio contraseña", destinatario, asunto, cuerpo);
            try { EnviarInterno(destinatario, asunto, cuerpo); Marcar(id, "Enviado", null); }
            catch (Exception ex) { Marcar(id, "Fallido", ObtenerDetalle(ex)); throw; }
        }

        public static void Reintentar(int id)
        {
            string destino = null, asunto = null, cuerpo = null, nombreAdjunto = null;
            byte[] adjunto = null;
            using (var c = CreateConnection())
            using (var q = new SqlCommand("SELECT destinatario, asunto, cuerpo, adjunto, nombre_adjunto FROM email_envio WHERE id=@id", c))
            {
                q.Parameters.AddWithValue("@id", id);
                c.Open();
                using (var r = q.ExecuteReader())
                {
                    if (!r.Read()) throw new InvalidOperationException("No se encontró el envío.");
                    destino = r.GetString(0); asunto = r.GetString(1); cuerpo = r.GetString(2);
                    if (!r.IsDBNull(3)) adjunto = (byte[])r[3];
                    if (!r.IsDBNull(4)) nombreAdjunto = r.GetString(4);
                }
            }
            try { IncrementarIntento(id); Marcar(id, "Pendiente", null); EnviarInterno(destino, asunto, cuerpo, adjunto, nombreAdjunto); Marcar(id, "Enviado", null); } catch(Exception ex) { Marcar(id,"Fallido",ObtenerDetalle(ex)); throw; }
        }

        private static void EnviarInterno(string destinatario, string asunto, string cuerpo, byte[] adjunto = null, string nombreAdjunto = null)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            var host = GetSetting("ANIROK_SMTP_HOST");
            var user = GetSetting("ANIROK_SMTP_USER");
            var password = (GetSetting("ANIROK_SMTP_PASSWORD") ?? string.Empty).Replace(" ", string.Empty);
            var from = GetSetting("ANIROK_SMTP_FROM") ?? user;
            var port = 587; int.TryParse(GetSetting("ANIROK_SMTP_PORT"), out port);
            if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(from)) throw new InvalidOperationException("SMTP no está configurado.");
            try
            {
                using (var message = new MailMessage(from, destinatario, asunto, cuerpo))
                using (var client = new SmtpClient(host, port))
                {
                    if (adjunto != null && adjunto.Length > 0) message.Attachments.Add(new Attachment(new MemoryStream(adjunto), nombreAdjunto ?? "adjunto.pdf", "application/pdf"));
                    using (var vistaHtml = CrearVistaHtml(asunto, cuerpo))
                    {
                        message.AlternateViews.Add(vistaHtml);
                        client.EnableSsl = true; client.Timeout = 20000; client.Credentials = new NetworkCredential(user, password); client.Send(message);
                    }
                }
            }
            catch (SmtpException ex)
            {
                var detalle = ObtenerDetalle(ex);
                if (detalle.IndexOf("net_io_connectionclosed", StringComparison.OrdinalIgnoreCase) >= 0 || detalle.IndexOf("transporte", StringComparison.OrdinalIgnoreCase) >= 0)
                    throw new InvalidOperationException("Gmail cerró la conexión SMTP. Verificá que la contraseña de aplicación siga activa y que ANIROK_SMTP_PASSWORD contenga únicamente los 16 caracteres de esa contraseña (sin espacios).", ex);
                throw;
            }
        }

        private static SqlConnection CreateConnection()
        {
            return DB_Controller.CrearConexion();
        }
        private static AlternateView CrearVistaHtml(string asunto, string cuerpo)
        {
            var html = new StringBuilder();
            html.Append("<!doctype html><html><body style='margin:0;background:#f3f4f6;font-family:Arial,Helvetica,sans-serif;color:#202124;'>");
            html.Append("<div style='padding:28px 12px;'><table role='presentation' width='100%' cellspacing='0' cellpadding='0'><tr><td align='center'>");
            html.Append("<table role='presentation' width='620' cellspacing='0' cellpadding='0' style='max-width:620px;background:#ffffff;border-radius:14px;overflow:hidden;border:1px solid #e5e7eb;'>");
            html.Append("<tr><td style='background:#c90000;padding:22px 28px;text-align:center;'><img src='cid:anirok-logo' alt='Anirok' style='max-width:180px;max-height:72px;background:#ffffff;border-radius:10px;padding:8px;'></td></tr>");
            html.Append("<tr><td style='padding:30px 34px 20px;'><div style='font-size:12px;letter-spacing:2px;color:#c90000;font-weight:bold;text-transform:uppercase;'>ANIROK · MANGAS &amp; MORE</div>");
            html.Append("<h1 style='margin:10px 0 22px;color:#202124;font-size:25px;line-height:1.25;'>" + System.Net.WebUtility.HtmlEncode(asunto) + "</h1>");
            foreach (var linea in (cuerpo ?? string.Empty).Replace("\r", string.Empty).Split('\n'))
            {
                if (string.IsNullOrWhiteSpace(linea)) continue;
                html.Append("<p style='margin:0 0 14px;font-size:15px;line-height:1.65;color:#4b5563;'>" + System.Net.WebUtility.HtmlEncode(linea) + "</p>");
            }
            html.Append("</td></tr><tr><td style='padding:18px 34px 25px;border-top:1px solid #f0f0f0;color:#9ca3af;font-size:12px;line-height:1.5;'>Este mensaje fue enviado automáticamente por Anirok.<br>Si no reconocés esta acción, contactá a administración.</td></tr>");
            html.Append("</table></td></tr></table></div></body></html>");
            var vista = AlternateView.CreateAlternateViewFromString(html.ToString(), Encoding.UTF8, MediaTypeNames.Text.Html);
            var logo = BuscarLogo();
            if (!string.IsNullOrWhiteSpace(logo))
            {
                var recurso = new LinkedResource(logo, "image/png") { ContentId = "anirok-logo", TransferEncoding = TransferEncoding.Base64 };
                vista.LinkedResources.Add(recurso);
            }
            return vista;
        }
        private static string BuscarLogo()
        {
            var actual = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            while (actual != null)
            {
                var candidato = Path.Combine(actual.FullName, "AnirokWeb", "Content", "Images", "logo_anirok.png");
                if (File.Exists(candidato)) return candidato;
                actual = actual.Parent;
            }
            return null;
        }
        private static string GetSetting(string key)
        {
            var value = Environment.GetEnvironmentVariable(key);
            if (!string.IsNullOrWhiteSpace(value)) return value.Trim();
            foreach (var start in new[] { AppDomain.CurrentDomain.BaseDirectory, Environment.CurrentDirectory })
            {
                var directory = new DirectoryInfo(start);
                while (directory != null)
                {
                    var file = Path.Combine(directory.FullName, ".env.local");
                    if (File.Exists(file))
                    {
                        foreach (var line in File.ReadAllLines(file))
                        {
                            var clean = line.Trim();
                            if (clean.StartsWith(key + "=", StringComparison.OrdinalIgnoreCase))
                                return clean.Substring(key.Length + 1).Trim().Trim('"');
                        }
                    }
                    directory = directory.Parent;
                }
            }
            return null;
        }
        private static string ObtenerDetalle(Exception ex)
        {
            var baseException = ex.GetBaseException();
            return baseException == null ? ex.Message : baseException.Message;
        }
        private static int Registrar(string tipo,string destino,string asunto,string cuerpo){using(var c=CreateConnection())using(var q=new SqlCommand("INSERT INTO email_envio(tipo,destinatario,asunto,cuerpo,estado,intentos,ultimo_intento) OUTPUT INSERTED.id VALUES(@t,@d,@a,@c,'Pendiente',1,SYSDATETIME())",c)){q.Parameters.AddWithValue("@t",tipo);q.Parameters.AddWithValue("@d",destino);q.Parameters.AddWithValue("@a",asunto);q.Parameters.AddWithValue("@c",cuerpo);c.Open();return(int)q.ExecuteScalar();}}
        private static void IncrementarIntento(int id){using(var c=CreateConnection())using(var q=new SqlCommand("UPDATE email_envio SET intentos=intentos+1,ultimo_intento=SYSDATETIME() WHERE id=@id",c)){q.Parameters.AddWithValue("@id",id);c.Open();q.ExecuteNonQuery();}}
        private static void Marcar(int id,string estado,string error){using(var c=CreateConnection())using(var q=new SqlCommand("UPDATE email_envio SET estado=@e,error=@x,ultimo_intento=SYSDATETIME() WHERE id=@id",c)){q.Parameters.AddWithValue("@e",estado);q.Parameters.AddWithValue("@x",(object)error??DBNull.Value);q.Parameters.AddWithValue("@id",id);c.Open();q.ExecuteNonQuery();}}
    }
}
