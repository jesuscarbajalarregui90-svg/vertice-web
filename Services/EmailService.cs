using MailKit.Net.Smtp;
using Microsoft.Extensions.Configuration;
using MimeKit;

namespace vertice_web.Services
{
    public class EmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task EnviarCorreoAsync(
            string nombre,
            string empresa,
            string correo,
            string telefono,
            string mensaje)
        {
            var email = new MimeMessage();

            email.From.Add(MailboxAddress.Parse(_configuration["EmailSettings:Usuario"]));
            email.To.Add(MailboxAddress.Parse(_configuration["EmailSettings:Destinatario"]));
            email.Subject = "Nuevo contacto desde la página web";

            email.Body = new TextPart("html")
            {
                Text = $@"
                    <h2>Nuevo mensaje desde la página web</h2>

                    <p><strong>Nombre:</strong> {nombre}</p>
                    <p><strong>Empresa:</strong> {empresa}</p>
                    <p><strong>Correo:</strong> {correo}</p>
                    <p><strong>Teléfono:</strong> {telefono}</p>

                    <hr>

                    <p><strong>Mensaje:</strong></p>

                    <p>{mensaje}</p>"
            };

            using var smtp = new SmtpClient();

            await smtp.ConnectAsync(
                _configuration["EmailSettings:Servidor"],
                int.Parse(_configuration["EmailSettings:Puerto"]!),
                MailKit.Security.SecureSocketOptions.StartTls);

            await smtp.AuthenticateAsync(
                _configuration["EmailSettings:Usuario"],
                _configuration["EmailSettings:Contraseña"]);

            await smtp.SendAsync(email);

            await smtp.DisconnectAsync(true);
        }
    }
}