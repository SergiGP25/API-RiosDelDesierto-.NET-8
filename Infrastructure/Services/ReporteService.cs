
using System.Text;
using System.Globalization;
using Application.Interfaces;
using Domain.Entities;
using ClosedXML.Excel;

public class ReporteService : IReporteService
{
    public Task<byte[]> ExportarClienteAsync(Cliente cliente, ExportFormat format)
    {
        var sb = new StringBuilder();

        // BLOQUE DE DATOS DEL CLIENTE

        sb.AppendLine("Tipo Documento,Numero Documento,Nombre,Apellido,Correo,Telefono");

        sb.AppendLine(
            $"{cliente.TipoDocumento.Codigo}," +
            $"{cliente.NumeroDocumento}," +
            $"{cliente.Nombre}," +
            $"{cliente.Apellido}," +
            $"{cliente.Correo}," +
            $"{cliente.Telefono}"
        );

        // Línea vacía entre bloques
        sb.AppendLine();

        // BLOQUE DE COMPRAS

        sb.AppendLine("Fecha Compra,Monto,Descripcion");

        decimal totalCompras = 0;

        foreach (var compra in cliente.Compras.OrderByDescending(c => c.FechaCompra))
        {
            totalCompras += compra.MontoTotal;

            // Evitar comas en la descripción para no romper el CSV
            var descripcionLimpia = compra.Descripcion?.Replace(",", " ");

            sb.AppendLine(
                $"{compra.FechaCompra:yyyy-MM-dd HH:mm:ss}," +
                $"{compra.MontoTotal.ToString(CultureInfo.InvariantCulture)}," +
                $"{descripcionLimpia}"
            );
        }

        // TOTAL FINAL

        sb.AppendLine();
        sb.AppendLine($"TOTAL,{totalCompras.ToString(CultureInfo.InvariantCulture)},");

        // Convertir a bytes
        var fileBytes = Encoding.UTF8.GetBytes(sb.ToString());

        return Task.FromResult(fileBytes);
    }
    public Task<byte[]> GenerarReporteFidelizacionAsync(List<Cliente> clientes)
    {
        using (var workbook = new XLWorkbook())
        {
            var worksheet = workbook.Worksheets.Add("Clientes Fidelizables");

            //  TÍTULO PRINCIPAL DEL REPORTE
            worksheet.Cell("A1").Value = "REPORTE DE CLIENTES FIDELIZABLES";
            worksheet.Range("A1:E1").Merge();
            worksheet.Range("A1:E1").Style.Font.Bold = true;
            worksheet.Range("A1:E1").Style.Font.FontSize = 16;
            worksheet.Range("A1:E1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            // Subtítulo (fecha de generación)
            worksheet.Cell("A2").Value = $"Fecha de generación: {DateTime.Now:dd/MM/yyyy}";
            worksheet.Range("A2:E2").Merge();
            worksheet.Range("A2:E2").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            
            worksheet.Cell(4, 1).Value = "Número Documento";
            worksheet.Cell(4, 2).Value = "Nombre Completo";
            worksheet.Cell(4, 3).Value = "Correo";
            worksheet.Cell(4, 4).Value = "Teléfono";
            worksheet.Cell(4, 5).Value = "Monto Total Compras (Último Mes)";

            var headerRange = worksheet.Range("A4:E4");
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#D9D9D9");
            headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            
            int currentRow = 5;

            foreach (var cliente in clientes)
            {
                var montoTotalUltimoMes = cliente.Compras.Sum(c => c.MontoTotal);

                worksheet.Cell(currentRow, 1).Value = cliente.NumeroDocumento;
                worksheet.Cell(currentRow, 2).Value = $"{cliente.Nombre} {cliente.Apellido}";
                worksheet.Cell(currentRow, 3).Value = cliente.Correo;
                worksheet.Cell(currentRow, 4).Value = cliente.Telefono;
                worksheet.Cell(currentRow, 5).Value = montoTotalUltimoMes;

                // Formato moneda
                worksheet.Cell(currentRow, 5).Style.NumberFormat.Format = "$ #,##0.00";

                currentRow++;
            }

            var tableRange = worksheet.Range($"A4:E{currentRow - 1}");

            // Bordes de la tabla
            tableRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            tableRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

            // Filtros automáticos
            worksheet.Range($"A4:E4").SetAutoFilter();

            // Congelar fila de cabecera
            worksheet.SheetView.FreezeRows(4);

            // Ajuste automático de columnas
            worksheet.Columns().AdjustToContents();

            
            using (var stream = new MemoryStream())
            {
                workbook.SaveAs(stream);
                return Task.FromResult(stream.ToArray());
            }
        }
    }

}