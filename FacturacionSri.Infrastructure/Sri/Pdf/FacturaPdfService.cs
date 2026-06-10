using System.Text;
using FacturacionSri.Domain.Entities;

namespace FacturacionSri.Sri.Pdf;

public class FacturaPdfService
{
    public byte[] Generar(Factura factura)
    {
        var lines = new List<string>
        {
            factura.Empresa.RazonSocial,
            $"RUC: {factura.Empresa.Ruc}",
            $"Factura: {factura.Numero}",
            $"Clave de acceso / QR data: {factura.ClaveAcceso}",
            $"Cliente: {factura.Cliente.RazonSocial} - {factura.Cliente.Identificacion}",
            $"Subtotal: {factura.SubtotalSinImpuestos:0.00}",
            $"IVA: {factura.Iva:0.00}",
            $"Total: {factura.Total:0.00}"
        };

        lines.AddRange(factura.Detalles.Select(d =>
            $"{d.Cantidad:0.##} x {d.Descripcion} @ {d.PrecioUnitario:0.00} = {d.Total:0.00}"));

        return MinimalPdf.Create(lines);
    }

    private static class MinimalPdf
    {
        public static byte[] Create(IEnumerable<string> lines)
        {
            var escapedLines = lines.Select(EscapePdfText).ToArray();
            var content = new StringBuilder();
            content.AppendLine("BT");
            content.AppendLine("/F1 11 Tf");
            content.AppendLine("50 790 Td");

            foreach (var line in escapedLines)
            {
                content.AppendLine($"({line}) Tj");
                content.AppendLine("0 -18 Td");
            }

            content.AppendLine("ET");
            var stream = content.ToString();

            var objects = new List<string>
            {
                "<< /Type /Catalog /Pages 2 0 R >>",
                "<< /Type /Pages /Kids [3 0 R] /Count 1 >>",
                "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Resources << /Font << /F1 4 0 R >> >> /Contents 5 0 R >>",
                "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>",
                $"<< /Length {Encoding.ASCII.GetByteCount(stream)} >>\nstream\n{stream}endstream"
            };

            var pdf = new StringBuilder("%PDF-1.4\n");
            var offsets = new List<int> { 0 };

            for (var i = 0; i < objects.Count; i++)
            {
                offsets.Add(Encoding.ASCII.GetByteCount(pdf.ToString()));
                pdf.AppendLine($"{i + 1} 0 obj");
                pdf.AppendLine(objects[i]);
                pdf.AppendLine("endobj");
            }

            var xrefOffset = Encoding.ASCII.GetByteCount(pdf.ToString());
            pdf.AppendLine("xref");
            pdf.AppendLine($"0 {objects.Count + 1}");
            pdf.AppendLine("0000000000 65535 f ");

            foreach (var offset in offsets.Skip(1))
            {
                pdf.AppendLine($"{offset:0000000000} 00000 n ");
            }

            pdf.AppendLine("trailer");
            pdf.AppendLine($"<< /Size {objects.Count + 1} /Root 1 0 R >>");
            pdf.AppendLine("startxref");
            pdf.AppendLine(xrefOffset.ToString());
            pdf.AppendLine("%%EOF");

            return Encoding.ASCII.GetBytes(pdf.ToString());
        }

        private static string EscapePdfText(string text)
            => text.Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)");
    }
}
