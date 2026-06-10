namespace FacturacionSri.Sri.Xml;

public class ClaveAccesoGenerator
{
    public string Generar(
        DateTime fechaEmision,
        string tipoComprobante,
        string ruc,
        string ambiente,
        string serie,
        string secuencial,
        string codigoNumerico,
        string tipoEmision = "1")
    {
        var baseClave = string.Concat(
            fechaEmision.ToString("ddMMyyyy"),
            tipoComprobante,
            ruc,
            ambiente,
            serie,
            secuencial,
            codigoNumerico.PadLeft(8, '0')[..8],
            tipoEmision);

        return baseClave + CalcularModulo11(baseClave);
    }

    private static int CalcularModulo11(string clave)
    {
        var factor = 2;
        var suma = 0;

        for (var i = clave.Length - 1; i >= 0; i--)
        {
            suma += (clave[i] - '0') * factor;
            factor = factor == 7 ? 2 : factor + 1;
        }

        var digito = 11 - (suma % 11);
        return digito switch
        {
            11 => 0,
            10 => 1,
            _ => digito
        };
    }
}
