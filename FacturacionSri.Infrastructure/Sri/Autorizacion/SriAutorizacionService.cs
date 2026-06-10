using System.Globalization;
using System.Text;
using System.Xml.Linq;
using FacturacionSri.DTOs;
using Microsoft.Extensions.Configuration;

namespace FacturacionSri.Sri.Autorizacion;

public class SriAutorizacionService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
{
    public async Task<SriAutorizacionResult> ConsultarAsync(string claveAcceso, CancellationToken cancellationToken = default)
    {
        var endpoint = configuration["Sri:AutorizacionUrl"]
            ?? throw new InvalidOperationException("Sri:AutorizacionUrl no esta configurado.");

        var envelope = $"""
            <soapenv:Envelope xmlns:soapenv="http://schemas.xmlsoap.org/soap/envelope/" xmlns:ec="http://ec.gob.sri.ws.autorizacion">
              <soapenv:Header/>
              <soapenv:Body>
                <ec:autorizacionComprobante>
                  <claveAccesoComprobante>{claveAcceso}</claveAccesoComprobante>
                </ec:autorizacionComprobante>
              </soapenv:Body>
            </soapenv:Envelope>
            """;

        using var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
        request.Content = new StringContent(envelope, Encoding.UTF8, "text/xml");
        request.Headers.Add("SOAPAction", "");

        var response = await httpClientFactory.CreateClient().SendAsync(request, cancellationToken);
        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            return new SriAutorizacionResult("ERROR", null, null, null, content);
        }

        var xml = XDocument.Parse(content);
        var autorizacion = xml.Descendants().FirstOrDefault(x => x.Name.LocalName == "autorizacion");
        var estado = autorizacion?.Descendants().FirstOrDefault(x => x.Name.LocalName == "estado")?.Value;
        var numero = autorizacion?.Descendants().FirstOrDefault(x => x.Name.LocalName == "numeroAutorizacion")?.Value;
        var fechaRaw = autorizacion?.Descendants().FirstOrDefault(x => x.Name.LocalName == "fechaAutorizacion")?.Value;
        var comprobante = autorizacion?.Descendants().FirstOrDefault(x => x.Name.LocalName == "comprobante")?.Value;
        var mensaje = autorizacion?.Descendants().FirstOrDefault(x => x.Name.LocalName == "mensaje")?.Value;

        DateTime? fecha = DateTime.TryParse(fechaRaw, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out var parsed)
            ? parsed
            : null;

        return new SriAutorizacionResult(estado, numero, fecha, comprobante, mensaje);
    }
}
