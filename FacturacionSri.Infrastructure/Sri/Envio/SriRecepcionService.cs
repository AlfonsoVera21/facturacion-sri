using System.Text;
using System.Xml.Linq;
using FacturacionSri.DTOs;
using Microsoft.Extensions.Configuration;

namespace FacturacionSri.Sri.Envio;

public class SriRecepcionService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
{
    public async Task<SriRecepcionResult> EnviarAsync(string xmlFirmado, CancellationToken cancellationToken = default)
    {
        var endpoint = configuration["Sri:RecepcionUrl"]
            ?? throw new InvalidOperationException("Sri:RecepcionUrl no esta configurado.");

        var envelope = $"""
            <soapenv:Envelope xmlns:soapenv="http://schemas.xmlsoap.org/soap/envelope/" xmlns:ec="http://ec.gob.sri.ws.recepcion">
              <soapenv:Header/>
              <soapenv:Body>
                <ec:validarComprobante>
                  <xml>{Convert.ToBase64String(Encoding.UTF8.GetBytes(xmlFirmado))}</xml>
                </ec:validarComprobante>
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
            return new SriRecepcionResult("ERROR", content);
        }

        var xml = XDocument.Parse(content);
        var estado = xml.Descendants().FirstOrDefault(x => x.Name.LocalName == "estado")?.Value ?? "SIN_ESTADO";
        var mensaje = xml.Descendants().FirstOrDefault(x => x.Name.LocalName == "mensaje")?.Value;
        return new SriRecepcionResult(estado, mensaje);
    }
}
