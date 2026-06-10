using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;

namespace FacturacionSri.Infrastructure.Email;

public class EmailService(IConfiguration configuration)
{
    public async Task EnviarFacturaAsync(string destino, byte[] pdf, string xml, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(destino))
        {
            return;
        }

        var host = configuration["Smtp:Host"];
        var user = configuration["Smtp:User"];
        var password = configuration["Smtp:Password"];

        if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        using var smtp = new SmtpClient(host)
        {
            Port = int.TryParse(configuration["Smtp:Port"], out var port) ? port : 587,
            Credentials = new NetworkCredential(user, password),
            EnableSsl = true
        };

        using var mail = new MailMessage
        {
            From = new MailAddress(user),
            Subject = "Factura Electronica",
            Body = "Adjuntamos su comprobante electronico autorizado."
        };

        mail.To.Add(destino);
        mail.Attachments.Add(new Attachment(new MemoryStream(pdf), "factura.pdf", "application/pdf"));
        mail.Attachments.Add(new Attachment(new MemoryStream(System.Text.Encoding.UTF8.GetBytes(xml)), "factura.xml", "application/xml"));

        await smtp.SendMailAsync(mail, cancellationToken);
    }
}
