using System.Net;
using System.Net.Mail;
using PowerByte.Web.Models;

namespace PowerByte.Web.Services
{
    public interface IEmailService
    {
        Task<bool> SendContactEmailAsync(ContactViewModel contact);
        Task<bool> SendNewsletterWelcomeEmailAsync(string email);
    }

    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<bool> SendContactEmailAsync(ContactViewModel contact)
        {
            try
            {
                // Configuración SMTP desde appsettings.json
                var smtpHost = _configuration["EmailSettings:SmtpHost"] ?? "mail.powerbytelatam.com";
                var smtpPort = int.Parse(_configuration["EmailSettings:SmtpPort"] ?? "25");
                var smtpUsername = _configuration["EmailSettings:SmtpUsername"] ?? "contacto@powerbytelatam.com";
                var smtpPassword = _configuration["EmailSettings:SmtpPassword"] ?? "";
                var fromEmail = _configuration["EmailSettings:FromEmail"] ?? "contacto@powerbytelatam.com";
                var toEmail = _configuration["EmailSettings:ToEmail"] ?? "contacto@powerbytelatam.com";

                // Crear el mensaje de email
                var mailMessage = new MailMessage
                {
                    From = new MailAddress(fromEmail, "PowerByte Latam"),
                    Subject = $"Nuevo mensaje de contacto de {contact.Name}",
                    Body = CreateContactEmailBody(contact),
                    IsBodyHtml = true,
                    Priority = MailPriority.High
                };

                mailMessage.To.Add(toEmail);

                // Configurar el cliente SMTP
                using var smtpClient = new SmtpClient
                {
                    Host = smtpHost,
                    Port = smtpPort,
                    EnableSsl = false, // Ajustar según el proveedor
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(smtpUsername, smtpPassword)
                };

                // Enviar el email
                await smtpClient.SendMailAsync(mailMessage);
                
                _logger.LogInformation($"Email de contacto enviado exitosamente de {contact.Email}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error al enviar email de contacto de {contact.Email}");
                return false;
            }
        }

        public async Task<bool> SendNewsletterWelcomeEmailAsync(string email)
        {
            try
            {
                var smtpHost = _configuration["EmailSettings:SmtpHost"] ?? "mail.powerbytelatam.com";
                var smtpPort = int.Parse(_configuration["EmailSettings:SmtpPort"] ?? "25");
                var smtpUsername = _configuration["EmailSettings:SmtpUsername"] ?? "contacto@powerbytelatam.com";
                var smtpPassword = _configuration["EmailSettings:SmtpPassword"] ?? "";
                var fromEmail = _configuration["EmailSettings:FromEmail"] ?? "contacto@powerbytelatam.com";

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(fromEmail, "PowerByte Latam"),
                    Subject = "¡Bienvenido a PowerByte Latam!",
                    Body = CreateNewsletterWelcomeBody(),
                    IsBodyHtml = true,
                    Priority = MailPriority.Normal
                };

                mailMessage.To.Add(email);

                using var smtpClient = new SmtpClient
                {
                    Host = smtpHost,
                    Port = smtpPort,
                    EnableSsl = false,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(smtpUsername, smtpPassword)
                };

                await smtpClient.SendMailAsync(mailMessage);
                
                _logger.LogInformation($"Email de bienvenida enviado exitosamente a {email}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error al enviar email de bienvenida a {email}");
                return false;
            }
        }

        private string CreateContactEmailBody(ContactViewModel contact)
        {
            var whatsappInfo = !string.IsNullOrEmpty(contact.WhatsApp) 
                ? $"<p><strong>WhatsApp:</strong> {contact.WhatsApp}</p>" 
                : "";

            return $@"
                <html>
                <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>
                    <div style='max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #ddd; border-radius: 8px;'>
                        <h2 style='color: #2c3e50; border-bottom: 2px solid #3498db; padding-bottom: 10px;'>
                            Nuevo mensaje de contacto - PowerByte Latam
                        </h2>
                        
                        <div style='background-color: #f8f9fa; padding: 15px; border-radius: 5px; margin: 20px 0;'>
                            <h3 style='color: #2c3e50; margin-top: 0;'>Información del contacto:</h3>
                            <p><strong>Nombre:</strong> {contact.Name}</p>
                            <p><strong>Email:</strong> {contact.Email}</p>
                            {whatsappInfo}
                            <p><strong>Fecha:</strong> {contact.SentDate:dd/MM/yyyy HH:mm}</p>
                        </div>
                        
                        <div style='margin: 20px 0;'>
                            <h3 style='color: #2c3e50;'>Mensaje:</h3>
                            <div style='background-color: #fff; padding: 15px; border-left: 4px solid #3498db; border-radius: 0 5px 5px 0;'>
                                {contact.Message.Replace("\n", "<br>")}
                            </div>
                        </div>
                        
                        <div style='margin-top: 30px; padding-top: 20px; border-top: 1px solid #eee; font-size: 12px; color: #666;'>
                            <p>Este mensaje fue enviado desde el formulario de contacto de la página web de PowerByte Latam.</p>
                            <p>Para responder, utiliza el email: {contact.Email}</p>
                        </div>
                    </div>
                </body>
                </html>";
        }

        private string CreateNewsletterWelcomeBody()
        {
            return $@"
                <html>
                <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>
                    <div style='max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #ddd; border-radius: 8px;'>
                        <h2 style='color: #2c3e50; text-align: center;'>
                            ¡Bienvenido a PowerByte Latam!
                        </h2>
                        
                        <div style='text-align: center; margin: 30px 0;'>
                            <p style='font-size: 18px; color: #3498db;'>
                                Gracias por suscribirte a nuestro boletín informativo
                            </p>
                        </div>
                        
                        <div style='background-color: #f8f9fa; padding: 20px; border-radius: 5px; margin: 20px 0;'>
                            <h3 style='color: #2c3e50; margin-top: 0;'>¿Qué recibirás?</h3>
                            <ul style='color: #555;'>
                                <li>Últimas noticias sobre desarrollo web y tecnología</li>
                                <li>Tips y consejos para tu negocio digital</li>
                                <li>Ofertas especiales en nuestros servicios</li>
                                <li>Casos de éxito de nuestros clientes</li>
                            </ul>
                        </div>
                        
                        <div style='text-align: center; margin: 30px 0;'>
                            <a href='https://powerbytelatam.com' style='background-color: #3498db; color: white; padding: 12px 24px; text-decoration: none; border-radius: 5px; display: inline-block;'>
                                Visitar nuestro sitio web
                            </a>
                        </div>
                        
                        <div style='margin-top: 30px; padding-top: 20px; border-top: 1px solid #eee; font-size: 12px; color: #666; text-align: center;'>
                            <p>PowerByte Latam - Soluciones digitales a la medida</p>
                            <p>Si no deseas recibir más emails, puedes <a href='#'>desuscribirte aquí</a></p>
                        </div>
                    </div>
                </body>
                </html>";
        }
    }
}

