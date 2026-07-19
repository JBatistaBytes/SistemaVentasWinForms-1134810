using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System;
using System.Configuration;
using System.Threading.Tasks;

namespace Sistema.Negocios
{
    public class CorreoService
    {
        public static async Task<string> EnviarCodigoRecuperacionAsync(string correoDestino, string codigo)
        {
            try
            {
                string host = ConfigurationManager.AppSettings["CorreoHost"];
                int puerto = Convert.ToInt32(ConfigurationManager.AppSettings["CorreoPuerto"]);
                string correoUsuario = ConfigurationManager.AppSettings["CorreoUsuario"];
                string correoClave = ConfigurationManager.AppSettings["CorreoClave"];
                string correoNombre = ConfigurationManager.AppSettings["CorreoNombre"];

                MimeMessage mensaje = new MimeMessage();

                mensaje.From.Add(new MailboxAddress(correoNombre, correoUsuario));
                mensaje.To.Add(MailboxAddress.Parse(correoDestino));
                mensaje.Subject = "Código de recuperación de contraseña";

                BodyBuilder cuerpo = new BodyBuilder();

                cuerpo.HtmlBody = $@"
                    <div style='font-family: Arial, sans-serif; padding: 20px;'>
                        <h2>Recuperación de contraseña</h2>

                        <p>Hola,</p>

                        <p>Recibimos una solicitud para restablecer tu contraseña.</p>

                        <p>Tu código de recuperación es:</p>

                        <h1 style='letter-spacing: 4px; color: #2c3e50;'>{codigo}</h1>

                        <p>Este código vence en 10 minutos.</p>

                        <p>Si no solicitaste este cambio, puedes ignorar este mensaje.</p>

                        <br/>

                        <p>Atentamente,</p>
                        <p><strong>Sistema de Ventas</strong></p>
                    </div>
                ";

                cuerpo.TextBody = $"Tu código de recuperación es: {codigo}. Este código vence en 10 minutos.";

                mensaje.Body = cuerpo.ToMessageBody();

                using (SmtpClient cliente = new SmtpClient())
                {
                    await cliente.ConnectAsync(host, puerto, SecureSocketOptions.SslOnConnect);

                    await cliente.AuthenticateAsync(correoUsuario, correoClave);

                    await cliente.SendAsync(mensaje);

                    await cliente.DisconnectAsync(true);
                }

                return "OK";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}