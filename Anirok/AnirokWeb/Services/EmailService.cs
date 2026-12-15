using System;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Text;
using System.Data.SqlClient;

namespace AnirokWeb.Services
{
    public static class EmailService
    {
        public static bool Configurado { get { return !string.IsNullOrWhiteSpace(GetSetting("ANIROK_SMTP_HOST")); } }

        public static void EnviarComprobante(string destinatario, int ventaId, byte[] pdf)
        {
            Enviar(destinatario, "Anirok - comprobante de compra #" + ventaId, "Gracias por tu compra. Adjuntamos el comprobante de tu pedido.", "Anirok-venta-" + ventaId + ".pdf", pdf);
        }

        private static void Enviar(string destinatario, string asunto, string cuerpo, string nombreAdjunto, byte[] adjunto)
        {
            var connectionString = AnirokWeb.Models.AnirokDbContext.ResolveConnectionString();
            var id = Registrar(connectionString, "Compra", destinatario, asunto, cuerpo, nombreAdjunto, adjunto);
            try { EnviarInterno(destinatario, asunto, cuerpo, nombreAdjunto, adjunto); Marcar(connectionString, id, "Enviado", null); }
            catch (Exception ex) { Marcar(connectionString, id, "Fallido", ObtenerDetalle(ex)); throw; }
        }

        private static void EnviarInterno(string destinatario, string asunto, string cuerpo, string nombreAdjunto, byte[] adjunto)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            var host = GetSetting("ANIROK_SMTP_HOST");
            var user = GetSetting("ANIROK_SMTP_USER");
            var password = (GetSetting("ANIROK_SMTP_PASSWORD") ?? string.Empty).Replace(" ", string.Empty);
            var from = GetSetting("ANIROK_SMTP_FROM") ?? user;
            var port = 587;
            int.TryParse(GetSetting("ANIROK_SMTP_PORT"), out port);
            if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(from)) throw new InvalidOperationException("SMTP no está configurado.");
            try
            {
                using (var message = new MailMessage(from, destinatario, asunto, cuerpo))
                using (var stream = new MemoryStream(adjunto ?? new byte[0]))
                {
                    message.Attachments.Add(new Attachment(stream, nombreAdjunto, "application/pdf"));
                    using (var client = new SmtpClient(host, port))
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
                    throw new InvalidOperationException("Gmail cerró la conexión SMTP. Verificá la contraseña de aplicación de 16 caracteres configurada en ANIROK_SMTP_PASSWORD.", ex);
                throw;
            }
        }

        private static int Registrar(string cs, string tipo, string destino, string asunto, string cuerpo, string nombre, byte[] adjunto) { using(var c=new SqlConnection(cs)) using(var q=new SqlCommand("INSERT INTO email_envio(tipo,destinatario,asunto,cuerpo,adjunto,nombre_adjunto,estado,intentos,ultimo_intento) OUTPUT INSERTED.id VALUES(@t,@d,@a,@c,@f,@n,'Pendiente',1,SYSDATETIME())",c)){q.Parameters.AddWithValue("@t",tipo);q.Parameters.AddWithValue("@d",destino);q.Parameters.AddWithValue("@a",asunto);q.Parameters.AddWithValue("@c",cuerpo);q.Parameters.Add("@f",System.Data.SqlDbType.VarBinary,-1).Value=(object)adjunto??DBNull.Value;q.Parameters.AddWithValue("@n",(object)nombre??DBNull.Value);c.Open();return (int)q.ExecuteScalar();} }
        private static void Marcar(string cs,int id,string estado,string error) { using(var c=new SqlConnection(cs)) using(var q=new SqlCommand("UPDATE email_envio SET estado=@e,error=@x,ultimo_intento=SYSDATETIME() WHERE id=@id",c)){q.Parameters.AddWithValue("@e",estado);q.Parameters.AddWithValue("@x",(object)error??DBNull.Value);q.Parameters.AddWithValue("@id",id);c.Open();q.ExecuteNonQuery();} }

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
            var logo = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Content", "Images", "logo_anirok.png");
            if (File.Exists(logo)) vista.LinkedResources.Add(new LinkedResource(logo, "image/png") { ContentId = "anirok-logo", TransferEncoding = TransferEncoding.Base64 });
            return vista;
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
    }
}
