using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using TsSecurity.Application.Configuration;
using TsSecurity.Application.DTOs.Email;
using TsSecurity.Application.Interfaces.Services.Core;

namespace TsSecurity.Application.Services.Core
{
    public class EmailService : IEmailService
    {
        private readonly EmailSetting _emailSetting;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IOptionsMonitor<EmailSetting> emailSetting,
            ILogger<EmailService> logger
            )
        {
            _emailSetting = emailSetting.CurrentValue;
            _logger = logger;
        }

        public async Task<bool> SendMailAsync(EmailDto emailRequest, CancellationToken cancellationToken = default)
        {
            if (emailRequest == null ||
                emailRequest.To == null || !emailRequest.To.Any() ||
                string.IsNullOrWhiteSpace(emailRequest.Message?.Subject) ||
                string.IsNullOrWhiteSpace(emailRequest.Message?.Body?.Value))
            {
                _logger.LogWarning("Parámetros inválidos para envío de correo.");
                return false;
            }

            // Asignar remitente por defecto si no viene
            var fromName = string.IsNullOrWhiteSpace(emailRequest.FromName) ? _emailSetting.FromName : emailRequest.FromName;
            var fromEmail = string.IsNullOrWhiteSpace(emailRequest.From) ? _emailSetting.FromEmail : emailRequest.From;

            try
            {
                var message = new MimeMessage();

                // From
                message.From.Add(new MailboxAddress(fromName, fromEmail));

                // To
                foreach (var to in emailRequest.To.Where(x => !string.IsNullOrWhiteSpace(x)))
                {
                    message.To.Add(MailboxAddress.Parse(to));
                }

                // Cc
                foreach (var cc in emailRequest.Cc.Where(x => !string.IsNullOrWhiteSpace(x)))
                {
                    message.Cc.Add(MailboxAddress.Parse(cc));
                }

                // Bcc
                foreach (var bcc in emailRequest.Bcc.Where(x => !string.IsNullOrWhiteSpace(x)))
                {
                    message.Bcc.Add(MailboxAddress.Parse(bcc));
                }

                // Subject
                message.Subject = emailRequest.Message.Subject;

                // Body
                var bodyBuilder = new BodyBuilder();

                if (emailRequest.Message.Body.Format == EnumBodyMail.Html)
                    bodyBuilder.HtmlBody = emailRequest.Message.Body.Value;
                else
                    bodyBuilder.TextBody = emailRequest.Message.Body.Value;

                // Attachments
                foreach (var attachment in emailRequest.Message.Attachment)
                {
                    if (!string.IsNullOrWhiteSpace(attachment.Value))
                    {
                        try
                        {
                            byte[] fileBytes = Convert.FromBase64String(attachment.Value);
                            bodyBuilder.Attachments.Add(attachment.FileName, fileBytes);
                        }
                        catch (FormatException fe)
                        {
                            _logger.LogWarning(fe, "Adjunto con base64 inválido: {FileName}", attachment.FileName);
                        }
                    }
                }

                message.Body = bodyBuilder.ToMessageBody();

                using var smtp = new MailKit.Net.Smtp.SmtpClient();
                smtp.CheckCertificateRevocation = false;
                smtp.ServerCertificateValidationCallback = (s, c, h, e) => true;

                await smtp.ConnectAsync(_emailSetting.SmtpServer, _emailSetting.SmtpPort, SecureSocketOptions.StartTls, cancellationToken);
                await smtp.AuthenticateAsync(_emailSetting.SmtpUser, _emailSetting.SmtpPass, cancellationToken);
                await smtp.SendAsync(message, cancellationToken);
                await smtp.DisconnectAsync(true, cancellationToken);

                _logger.LogInformation("Correo enviado correctamente a {Recipients}", string.Join(", ", emailRequest.To));
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al enviar correo con MailKit");
                return false;
            }
        }


        public async Task<bool> SendMailAsync2(EmailDto emailDto, CancellationToken cancellationToken)
        {
            if (emailDto == null ||
                emailDto.To == null || !emailDto.To.Any() ||
                string.IsNullOrWhiteSpace(emailDto.Message?.Subject) ||
                string.IsNullOrWhiteSpace(emailDto.Message?.Body?.Value))
            {
                _logger.LogWarning("Parámetros inválidos para el envío de correo.");
                return false;
            }

            var fromEmail = string.IsNullOrWhiteSpace(emailDto.From) ? _emailSetting.FromEmail : emailDto.From;
            var fromName = string.IsNullOrWhiteSpace(emailDto.FromName) ? _emailSetting.FromName : emailDto.FromName;

            try
            {
                System.Net.Mail.MailAddress fromAddress;
                try
                {
                    fromAddress = string.IsNullOrWhiteSpace(fromName)
                        ? new System.Net.Mail.MailAddress(fromEmail)
                        : new System.Net.Mail.MailAddress(fromEmail, fromName);
                }
                catch (FormatException ex)
                {
                    _logger.LogError(ex, "Formato inválido en el correo remitente: {From}", fromEmail);
                    return false;
                }

                using var message = new System.Net.Mail.MailMessage
                {
                    From = fromAddress,
                    Subject = emailDto.Message.Subject,
                    Body = emailDto.Message.Body.Value,
                    IsBodyHtml = emailDto.Message.Body.Format == EnumBodyMail.Html
                };

                // Agregar destinatarios
                foreach (var to in emailDto.To.Where(x => !string.IsNullOrWhiteSpace(x)))
                    message.To.Add(to);

                foreach (var cc in emailDto.Cc.Where(x => !string.IsNullOrWhiteSpace(x)))
                    message.CC.Add(cc);

                foreach (var bcc in emailDto.Bcc.Where(x => !string.IsNullOrWhiteSpace(x)))
                    message.Bcc.Add(bcc);

                // Agregar adjuntos en base64
                foreach (var attachment in emailDto.Message.Attachment)
                {
                    if (!string.IsNullOrWhiteSpace(attachment.Value))
                    {
                        try
                        {
                            byte[] fileBytes = Convert.FromBase64String(attachment.Value);
                            var stream = new MemoryStream(fileBytes);
                            var mailAttachment = new System.Net.Mail.Attachment(stream, attachment.FileName);
                            message.Attachments.Add(mailAttachment);
                        }
                        catch (FormatException ex)
                        {
                            _logger.LogWarning(ex, "Adjunto con base64 inválido: {FileName}", attachment.FileName);
                        }
                    }
                }

                using var smtp = new System.Net.Mail.SmtpClient(_emailSetting.SmtpServer, _emailSetting.SmtpPort)
                {
                    EnableSsl = true,
                    Credentials = new System.Net.NetworkCredential(_emailSetting.SmtpUser, _emailSetting.SmtpPass),
                    DeliveryMethod = System.Net.Mail.SmtpDeliveryMethod.Network
                };

                await smtp.SendMailAsync(message, cancellationToken);
                _logger.LogInformation("Correo enviado correctamente a {Recipients}", string.Join(", ", emailDto.To));
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al enviar correo (SendMailAsync2)");
                return false;
            }
        }




    }
}