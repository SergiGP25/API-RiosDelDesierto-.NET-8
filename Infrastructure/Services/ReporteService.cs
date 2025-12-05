
using System.Text;
using System.Globalization;
using Application.Interfaces;
using Domain.Entities;
using ClosedXML.Excel;

public class ReporteService : IReporteService
{
    // Implementación para la exportación de un solo cliente
    public Task<byte[]> ExportarClienteAsync(Cliente cliente, ExportFormat format)
    {
        // Usaremos StringBuilder para construir el contenido del archivo
        var sb = new StringBuilder();

        // 1. Cabecera (Headers)
        sb.AppendLine("Campo,Valor");

        // 2. Datos del Cliente
        sb.AppendLine($"Tipo Documento,{cliente.TipoDocumento.Codigo}");
        sb.AppendLine($"Número Documento,{cliente.NumeroDocumento}");
        sb.AppendLine($"Nombre Completo,{cliente.Nombre} {cliente.Apellido}");
        sb.AppendLine($"Correo,{cliente.Correo}");
        sb.AppendLine($"Teléfono,{cliente.Telefono}");
        sb.AppendLine("---,---");

        // 3. Cabecera de Compras
        sb.AppendLine("ID Compra,Fecha,Monto,Descripción");

        // 4. Datos de Compras
        foreach (var compra in cliente.Compras.OrderByDescending(c => c.FechaCompra))
        {
            var montoFormato = compra.MontoTotal.ToString("N0", CultureInfo.GetCultureInfo("es-CO")); // Formato 1.000.000
            sb.AppendLine($"{compra.CompraId},{compra.FechaCompra.ToShortDateString()},{montoFormato},{compra.Descripcion}");
        }

        // Convertir el contenido a bytes
        var fileBytes = Encoding.UTF8.GetBytes(sb.ToString());

        // Devolvemos el array de bytes que el controlador retornará como archivo
        return Task.FromResult(fileBytes);
    }

    // El método de reporte de fidelización se implementará en el siguiente paso
    /// <summary>
    /// Crea un reporte en Excel con datos básicos de clientes que superan 5'000.000 COP en el último mes.
    /// </summary>
    public Task<byte[]> GenerarReporteFidelizacionAsync(List<Cliente> clientes)
    {
        using (var workbook = new XLWorkbook())
        {
            // Nombre y configuración de la hoja de cálculo
            var worksheet = workbook.Worksheets.Add("Clientes Fidelizables");

            // 1. Definición de Cabeceras
            worksheet.Cell(1, 1).Value = "Número Documento";
            worksheet.Cell(1, 2).Value = "Nombre Completo";
            worksheet.Cell(1, 3).Value = "Correo";
            worksheet.Cell(1, 4).Value = "Teléfono";
            worksheet.Cell(1, 5).Value = "Monto Total Compras (Último Mes)"; // Requerimiento

            // Estilo de la cabecera
            worksheet.Range("A1:E1").Style.Font.Bold = true;
            worksheet.Range("A1:E1").Style.Fill.BackgroundColor = XLColor.LightGray;

            // 2. Llenado de Filas con datos de clientes fidelizables
            int currentRow = 2;
            foreach (var cliente in clientes)
            {
                // Calcular el monto total de las compras del último mes (ya filtrado en el repositorio)
                var montoTotalUltimoMes = cliente.Compras.Sum(c => c.MontoTotal);

                // Columna A: Número Documento
                worksheet.Cell(currentRow, 1).Value = cliente.NumeroDocumento;
                // Columna B: Nombre Completo
                worksheet.Cell(currentRow, 2).Value = $"{cliente.Nombre} {cliente.Apellido}";
                // Columna C: Correo
                worksheet.Cell(currentRow, 3).Value = cliente.Correo;
                // Columna D: Teléfono
                worksheet.Cell(currentRow, 4).Value = cliente.Telefono;
                // Columna E: Monto Total de Compras (Formato de moneda COP)
                worksheet.Cell(currentRow, 5).Value = montoTotalUltimoMes;
                worksheet.Cell(currentRow, 5).Style.NumberFormat.Format = "$ #,##0.00"; // Formato de moneda

                currentRow++;
            }

            // Ajustar el ancho de las columnas
            worksheet.Columns().AdjustToContents();

            // 3. Devolver el archivo como array de bytes
            using (var stream = new MemoryStream())
            {
                workbook.SaveAs(stream);
                return Task.FromResult(stream.ToArray());
            }
        }
    }

}