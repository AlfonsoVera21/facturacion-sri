using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Xml;

namespace FacturacionSri.Sri.Firma;

public class FirmaXmlService
{
    public XmlDocument Firmar(string xml, string certificadoRuta, string certificadoPassword)
    {
        if (string.IsNullOrWhiteSpace(certificadoRuta))
        {
            throw new InvalidOperationException("La ruta del certificado digital no esta configurada.");
        }

        var certificate = X509CertificateLoader.LoadPkcs12FromFile(
            certificadoRuta,
            certificadoPassword,
            X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.Exportable);

        var document = new XmlDocument { PreserveWhitespace = true };
        document.LoadXml(xml);

        using var rsa = certificate.GetRSAPrivateKey()
            ?? throw new InvalidOperationException("El certificado no contiene llave privada RSA.");

        var signedXml = new SignedXml(document)
        {
            SigningKey = rsa
        };

        signedXml.SignedInfo!.CanonicalizationMethod = SignedXml.XmlDsigCanonicalizationUrl;
        signedXml.SignedInfo.SignatureMethod = SignedXml.XmlDsigRSASHA256Url;

        var reference = new Reference
        {
            Uri = "#comprobante",
            DigestMethod = SignedXml.XmlDsigSHA256Url
        };
        reference.AddTransform(new XmlDsigEnvelopedSignatureTransform());
        reference.AddTransform(new XmlDsigC14NTransform());
        signedXml.AddReference(reference);

        var keyInfo = new KeyInfo();
        keyInfo.AddClause(new KeyInfoX509Data(certificate));
        signedXml.KeyInfo = keyInfo;
        signedXml.ComputeSignature();

        document.DocumentElement!.AppendChild(document.ImportNode(signedXml.GetXml(), true));
        return document;
    }
}
